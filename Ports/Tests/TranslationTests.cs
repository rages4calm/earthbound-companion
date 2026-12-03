using System.Text;
using System.Text.Json;
using EarthBoundCompanion;

static class TranslationTests {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Reject(Action action){try{action();}catch(InvalidDataException){return;}throw new Exception("Invalid translation was accepted");}
 internal static void Run(string original,string redux,string root){
  if(Directory.Exists(root))throw new IOException("Use a fresh fixture folder.");
  Settings.OverrideRoot=Path.GetFullPath(root);Directory.CreateDirectory(Settings.BaseGame);Directory.CreateDirectory(ReduxProfileService.DirectoryPath);
  File.Copy(original,Path.Combine(Settings.BaseGame,"assets.pak"));File.Copy(redux,ReduxProfileService.Pack);
  try{
   var settings=new Settings();settings.Save();string originalSession=Settings.Game;
   File.WriteAllText(Settings.PathTo("saves/sentinel"),"original");
   foreach(var edition in new[]{"earthbound-usa",ReduxProfileService.ContentId}){
    byte[] source=File.ReadAllBytes(edition=="earthbound-usa"?original:redux);
    int asset=146,start=44+BitConverter.ToInt32(source,8)*8,offset=start+(int)BitConverter.ToUInt32(source,44+asset*8),size=(int)BitConverter.ToUInt32(source,48+asset*8);
    byte[] before=Encoding.ASCII.GetBytes("Hello").Select(x=>(byte)(x+0x30)).ToArray();int literal=source.AsSpan(offset,size).IndexOf(before);
    Check(literal>=0,"Missing fixture literal");
    byte[] after=Encoding.ASCII.GetBytes("Hola ").Select(x=>(byte)(x+0x30)).ToArray(),target=(byte[])source.Clone();after.CopyTo(target,offset+literal);
    var edit=new TranslationPacks.Edit(asset,literal,StoryShuffle.Hash(before),after);
    var m=new TranslationPacks.Manifest(1,"Spanish fixture","es",edition,StoryShuffle.Hash(source),StoryShuffle.Hash(target),[edit]);
    string package=Path.Combine(root,edition+".ebtranslation.json");File.WriteAllText(package,JsonSerializer.Serialize(m));
    Check(TranslationPacks.Apply(m,source).SequenceEqual(target),"Delta reconstruction mismatch");
    Reject(()=>TranslationPacks.Apply(m with{BaseSha256=new string('0',64)},source));
    Reject(()=>TranslationPacks.Apply(m with{ResultSha256=new string('0',64)},source));
    Reject(()=>TranslationPacks.Apply(m with{Edits=[edit with{Asset=112}]},source));
    Reject(()=>TranslationPacks.Apply(m with{Edits=[edit,edit]},source));
    Reject(()=>TranslationPacks.Apply(m with{Edits=[edit with{Offset=int.MaxValue}]},source));
    Reject(()=>TranslationPacks.Apply(m with{Edits=[edit with{BeforeSha256=new string('0',64)}]},source));
    TranslationPacks.Import(package,settings);string session=Settings.Game;Check(session!=originalSession,"Translation shares Original saves");
    Check(!RetroAchievementsAccount.Supported(settings,false),"Translation enables RA");
    Reject(()=>ProgressionGuard.CheckBase(File.ReadAllBytes(settings.Pak)));
    Check(ReduxProfileService.AllowDevelopmentLaunch(settings)==(edition==ReduxProfileService.ContentId),"Edition launch flag mismatch");
    File.WriteAllText(Settings.PathTo("saves/sentinel"),edition);
    var cold=Settings.Load();Check(cold.Pak==settings.Pak&&Settings.Game==session,"Cold selection/save identity lost");
    TranslationPacks.Import(package,settings);Check(Settings.Game==session&&File.ReadAllText(Settings.PathTo("saves/sentinel"))==edition,"Reimport changed saves");
    byte[] corrupt=(byte[])target.Clone();corrupt[^1]^=1;File.WriteAllBytes(settings.Pak,corrupt);Reject(()=>TranslationPacks.ValidateSelected(settings,out _));File.WriteAllBytes(settings.Pak,target);
    Check(File.ReadAllBytes(edition=="earthbound-usa"?Path.Combine(Settings.BaseGame,"assets.pak"):ReduxProfileService.Pack).SequenceEqual(source),"Installed base modified");
   }
   settings.AssetPack="";settings.ReduxDevelopmentEnabled=false;settings.Save();Check(Settings.Game==originalSession&&File.ReadAllText(Settings.PathTo("saves/sentinel"))=="original","Returning to Original lost save");
   Check(UpdateService.IsRecompLauncherInstall(root,"1"),"Managed environment not detected");
   Directory.CreateDirectory(Path.Combine(root,"recompdata"));Check(UpdateService.IsRecompLauncherInstall(root,null),"Managed install not detected");
   Directory.CreateDirectory(Path.Combine(root,"Game.app"));Check(UpdateService.IsRecompLauncherInstall(Path.Combine(root,"Game.app"),null),"Managed Mac layout not detected");
   Console.WriteLine("PASS: Original/Redux translation import, hash/edition/range/overlap rejection, cold selection, reimport, save isolation, RA/shuffle exclusion, untouched bases, RecompLauncher detection. Full translated playthrough not tested.");
  }finally{Settings.OverrideRoot=null;Settings.SessionDirectory=null;new Settings().ConfigureContentSession();}
 }
}
