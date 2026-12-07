// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text;
namespace EarthBoundCompanion;

/* RecompLauncher's setup step (recomplauncher.json "prepare"): builds the Original game
 * data from the player's ROM with no window. It prints "progress <0-1> <text>" lines in
 * UTF-8, reports a wrong ROM as "wrong-input game <reason>", and, because RecompLauncher
 * runs the step again after every release, prints "progress 1 Already built" when the
 * game data is already current. Ordinary launches never pass the flag. */
internal static class RecompLauncherPrepare {
 internal const string Flag="--recomplauncher-prepare";

 internal static bool Handle(string[] args) {
  if(!args.Contains(Flag))return false;
  Environment.ExitCode=Run(args);
  return true;
 }

 sealed class Lines(TextWriter output):IProgress<SetupProgress> {
  public void Report(SetupProgress value){if(!value.Detail.StartsWith("Checking",StringComparison.Ordinal))output.WriteLine("progress 0.3 "+value.Detail.Replace('\n',' ').TrimEnd('…','.'));}
 }

 static string? Rom(string[] args) {
  foreach(string arg in args)if(arg.StartsWith("--rom=",StringComparison.Ordinal))return arg[6..];
  int i=Array.IndexOf(args,"--rom");
  return i>=0&&i+1<args.Length?args[i+1]:null;
 }

 static int Run(string[] args) {
  using var output=new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false)){AutoFlush=true};
  try {
   if(SetupService.DataReady&&!SetupService.OriginalMovementUpdateNeeded){output.WriteLine("progress 1 Already built");return 0;}
   string? rom=Rom(args);
   if(string.IsNullOrWhiteSpace(rom)) {
    output.WriteLine("The game data has not been built yet and no ROM was given.");
    output.WriteLine("Choose your EarthBound (USA) ROM in Easy Setup, then set up again.");
    return 1;
   }
   output.WriteLine("progress 0.05 Checking your ROM");
   try {SetupService.ValidateRomAsync(rom,CancellationToken.None).GetAwaiter().GetResult();}
   catch(Exception e)when(e is InvalidDataException or IOException or UnauthorizedAccessException) {
    output.WriteLine("wrong-input game "+e.Message.Replace('\n',' '));
    return 2;
   }
   output.WriteLine("progress 0.1 Building the game data from your ROM (a few minutes)");
   SetupService.InstallAsync(rom,false,new Lines(output)).GetAwaiter().GetResult();
   output.WriteLine("progress 1 Game data ready");
   return 0;
  } catch(Exception e) {
   output.WriteLine(e.ToString());
   output.WriteLine("Setup could not build the game data: "+e.Message.Replace('\n',' '));
   output.WriteLine("Open EarthBound Companion.exe from the game's folder to set up there, or report this with the lines above.");
   return 1;
  }
 }
}
