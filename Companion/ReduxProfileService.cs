using System.Diagnostics;
using System.Text.Json;

namespace EarthBoundCompanion;

static class ReduxProfileService {
 internal const string ContentId="maternalbound-redux-897d0083";
 internal static string DirectoryPath=>Path.Combine(Settings.Root,"Profiles",ContentId);
 internal static string Pack=>Path.Combine(DirectoryPath,"assets.pak");
 internal static bool Ready=>File.Exists(Pack)&&File.Exists(Path.Combine(DirectoryPath,"profile.json"));
 internal static bool UpdateNeeded=>Ready&&!ReduxStoryUpgrade.IsCurrent(StoryShuffle.HashFile(Pack));
 // Seeds and translations stay bound to the exact pack they were made from.
 // Updating keeps that pack in the -backup- folder, so find it there by hash.
 internal static string? BasePack(string hash){
  hash=hash.ToLowerInvariant();
  if(hash.Length!=64||!hash.All(Uri.IsHexDigit))return null;
  if(File.Exists(Pack)&&StoryShuffle.HashFile(Pack)==hash)return Pack;
  string parent=Path.GetDirectoryName(DirectoryPath)!;
  if(Directory.Exists(parent))foreach(string folder in Directory.EnumerateDirectories(parent,ContentId+"-backup-"+hash[..8]+"-*")){
   string pack=Path.Combine(folder,"assets.pak");if(!File.Exists(pack))continue;
   ReduxStoryUpgrade.Physical(pack);if(StoryShuffle.HashFile(pack)==hash)return pack;
  }
  return null;
 }
 // Swap in a verified new profile folder. Saves are copied first and the old
 // profile is only renamed, so every step leaves the previous story intact.
 internal static int InstallUpdate(string staged){
  byte[] previous=File.ReadAllBytes(Pack),next=File.ReadAllBytes(Path.Combine(staged,"assets.pak"));
  string previousHash=ReduxStoryUpgrade.Validate(previous,next);
  int imported=ReduxStoryUpgrade.CopyStorySaves(Settings.Root,previousHash,StoryShuffle.Hash(next),false);
  string backup=DirectoryPath+"-backup-"+previousHash[..8]+"-"+Guid.NewGuid().ToString("N");
  Directory.Move(DirectoryPath,backup);
  try{Directory.Move(staged,DirectoryPath);}catch{Directory.Move(backup,DirectoryPath);throw;}
  return imported;
 }
 internal static void Select(Settings settings){
  var policy=ProgressionGuard.CheckBase(File.ReadAllBytes(Pack));
  using var profile=JsonDocument.Parse(File.ReadAllText(Path.Combine(DirectoryPath,"profile.json")));
  if(policy.ContentId!=ContentId||profile.RootElement.GetProperty("contentId").GetString()!=ContentId||
     !profile.RootElement.GetProperty("assetPackSha256").GetString()!.Equals(StoryShuffle.HashFile(Pack),StringComparison.OrdinalIgnoreCase))
   throw new InvalidDataException("Redux profile metadata does not match its audited asset pack.");
  settings.AssetPack=Pack;settings.ReduxDevelopmentEnabled=true;settings.Save();
 }
 internal static bool AllowDevelopmentLaunch(Settings settings){
  if(TranslationPacks.ValidateSelected(settings,out bool translatedRedux))return translatedRedux;
  var bytes=File.ReadAllBytes(settings.Pak);
  ProgressionPolicy policy;
  try{policy=ProgressionGuard.CheckBase(bytes);}catch(InvalidDataException){return false;}
  if(policy.ContentId!=ContentId)return false;
  if(!settings.ReduxDevelopmentEnabled)throw new InvalidDataException("Select MaternalBound Redux from Game Mode before playing. It uses separate saves.");
  return true;
 }
 internal static async Task BuildAsync(string rom,IProgress<SetupProgress>? progress=null,CancellationToken cancel=default){
  bool upgrade=Ready;
  byte[]? previousPack=null,previousMetadata=null;string? previousHash=null;
  if(upgrade){
   previousPack=File.ReadAllBytes(Pack);previousHash=StoryShuffle.Hash(previousPack);
   if(ReduxStoryUpgrade.IsCurrent(previousHash)){progress?.Report(new("Redux","The current MaternalBound Redux profile is already built."));return;}
   if(!ReduxStoryUpgrade.CanUpgrade(previousHash))throw new InvalidDataException("This Redux pack is outside the reviewed update path. Preserve it and use a fresh installation.");
   previousMetadata=File.ReadAllBytes(Path.Combine(DirectoryPath,"profile.json"));
  } else if(Directory.Exists(DirectoryPath))throw new IOException("An incomplete Redux profile exists. Preserve its diagnostics and choose a fresh profile directory before rebuilding.");
  string outputDirectory=upgrade?Path.Combine(Path.GetDirectoryName(DirectoryPath)!,".redux-upgrade-"+Guid.NewGuid().ToString("N")):DirectoryPath;
  ReduxStoryUpgrade.Physical(DirectoryPath);ReduxStoryUpgrade.Physical(outputDirectory);
  string helper=HostRuntime.Executable("redux-setup");
  if(!File.Exists(helper))throw new IOException("The Redux setup helper is missing. Use the complete EarthBound Companion package.");
  var start=new ProcessStartInfo(helper){WorkingDirectory=Settings.Root,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
  foreach(var argument in new[]{"--rom",Path.GetFullPath(rom),"--base-assets",Path.Combine(Settings.BaseGame,"assets.pak"),"--output-directory",outputDirectory})start.ArgumentList.Add(argument);
  using var process=Process.Start(start)??throw new IOException("Redux setup did not start.");
  using var stopped=cancel.Register(()=>{try{if(!process.HasExited)process.Kill(true);}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}});
  string log=Path.Combine(Settings.User,"redux-setup.log");Directory.CreateDirectory(Settings.User);
  var errors=process.StandardError.ReadToEndAsync();
  var lines=new List<string>();
  while(await process.StandardOutput.ReadLineAsync() is string line){
   lines.Add(line);
   try{using var data=JsonDocument.Parse(line);if(data.RootElement.TryGetProperty("stage",out var stage))progress?.Report(new("Redux","Building Redux: "+stage.GetString()!.Replace('-',' ')));}catch(JsonException){}
  }
  await process.WaitForExitAsync();string stderr=await errors;File.WriteAllText(log,string.Join(Environment.NewLine,lines)+Environment.NewLine+stderr);
  cancel.ThrowIfCancellationRequested();
  string builtPack=Path.Combine(outputDirectory,"assets.pak"),builtMetadata=Path.Combine(outputDirectory,"profile.json");
  if(process.ExitCode!=0||!File.Exists(builtPack)||!File.Exists(builtMetadata))throw new InvalidDataException("Redux setup failed. Existing games and saves are unchanged. See UserData/redux-setup.log.");
  byte[] newPack=File.ReadAllBytes(builtPack);var builtPolicy=ProgressionGuard.CheckBase(newPack);
  using var builtProfile=JsonDocument.Parse(File.ReadAllText(builtMetadata));
  string builtHash=StoryShuffle.Hash(newPack);
  if(builtPolicy.ContentId!=ContentId||!ReduxStoryUpgrade.IsCurrent(builtHash)||builtProfile.RootElement.GetProperty("contentId").GetString()!=ContentId||!builtProfile.RootElement.GetProperty("assetPackSha256").GetString()!.Equals(builtHash,StringComparison.OrdinalIgnoreCase))
   throw new InvalidDataException("The generated Redux profile differs from the reviewed current pack. Diagnostics were preserved.");
  int imported=0;
  if(upgrade){
   if(!File.ReadAllBytes(Pack).SequenceEqual(previousPack!)||!File.ReadAllBytes(Path.Combine(DirectoryPath,"profile.json")).SequenceEqual(previousMetadata!))throw new IOException("The existing profile changed while the update was building. Nothing was replaced.");
   imported=InstallUpdate(outputDirectory);
   progress?.Report(new("Redux",$"Redux updated; {imported} story save files copied unchanged. The old profile, seeds and translations keep their original data."));
  } else progress?.Report(new("Redux","MaternalBound Redux profile ready."));
 }
 internal static void Test(string pack,string scratch){
  string root=Path.GetFullPath(scratch);if(Directory.Exists(root))throw new IOException("Use a fresh test directory.");
  string previousRoot=Settings.Root;Settings.OverrideRoot=root;Settings.SessionDirectory=null;
  try{
   Directory.CreateDirectory(Settings.BaseGame);Directory.CreateDirectory(DirectoryPath);File.Copy(pack,Pack);
   var policy=ProgressionGuard.CheckBase(File.ReadAllBytes(Pack));
   if(policy.ContentId!=ContentId)throw new InvalidDataException("Use the audited Redux pack.");
   File.WriteAllText(Path.Combine(DirectoryPath,"profile.json"),JsonSerializer.Serialize(new {contentId=ContentId,assetPackSha256=StoryShuffle.HashFile(Pack)}));
   var original=new Settings();original.Save();string originalGame=Settings.Game;
   File.WriteAllText(Path.Combine(originalGame,"saves","sentinel.srm"),"original-save");
   Select(original);string reduxGame=Settings.Game;
   if(reduxGame==originalGame||!AllowDevelopmentLaunch(original))throw new InvalidDataException("Redux profile did not isolate its session.");
   File.WriteAllText(Path.Combine(reduxGame,"saves","sentinel.srm"),"redux-save");
   var cold=Settings.Load();if(Settings.Game!=reduxGame||!cold.ReduxDevelopmentEnabled)throw new InvalidDataException("Cold profile restore failed.");
   Settings.SessionDirectory=Path.Combine(root,"seed-session");cold.Save();if(Settings.Game!=Settings.SessionDirectory)throw new InvalidDataException("Seed session did not override story session.");Settings.SessionDirectory=null;
   cold.AssetPack="";cold.ReduxDevelopmentEnabled=false;cold.Save();
   if(Settings.Game!=originalGame||File.ReadAllText(Path.Combine(originalGame,"saves","sentinel.srm"))!="original-save"||File.ReadAllText(Path.Combine(reduxGame,"saves","sentinel.srm"))!="redux-save")throw new InvalidDataException("Profile switch changed a save.");
   File.WriteAllText(Path.Combine(root,"results.json"),JsonSerializer.Serialize(new {Passed=true,Checks=new[]{"Exact Redux content identity","Development launch flag","Original/Redux save isolation","Cold profile restore","Seed session override","Return to original preserves both saves"},FullPlaythroughVerified=false},Settings.JsonOptions));
  }finally{Settings.SessionDirectory=null;Settings.OverrideRoot=previousRoot;new Settings().ConfigureContentSession();}
 }
}
