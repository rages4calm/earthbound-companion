using System.Text.Json;

namespace EarthBoundCompanion;

static class ReduxUpgradeTests {
 internal static void Run(string oldPath,string newPath,string checkpointPath,string phonePath,string scratch) {
  scratch=Path.GetFullPath(scratch);if(Directory.Exists(scratch))throw new IOException("Use a fresh isolated upgrade-test directory.");
  var inputPaths=new[]{oldPath,newPath,checkpointPath,phonePath}.Select(Path.GetFullPath).ToArray();
  var inputHashes=inputPaths.ToDictionary(p=>p,StoryShuffle.HashFile);
  byte[] oldPack=File.ReadAllBytes(oldPath),newPack=File.ReadAllBytes(newPath),checkpoint=File.ReadAllBytes(checkpointPath),phone=File.ReadAllBytes(phonePath);
  string oldHash=StoryShuffle.Hash(oldPack),newHash=StoryShuffle.Hash(newPack);
  var checks=new List<string>();
  void Require(bool value,string reason){if(!value)throw new InvalidDataException(reason);checks.Add(reason);}
  void Refused(Action action,string reason){bool rejected=false;try{action();}catch(Exception e)when(e is IOException or InvalidDataException){rejected=true;}Require(rejected,reason);}
  Require(ReduxStoryUpgrade.Validate(oldPack,newPack)==oldHash,"Exact reviewed pair and per-asset differences accepted");
  Require(phone.Length==8192&&SaveRecovery.ValidQuick(checkpoint),"Read-only actual phone and format-16 F6 inputs valid");
  byte[] bad=(byte[])newPack.Clone();bad[^1]^=1;Refused(()=>ReduxStoryUpgrade.Validate(oldPack,bad),"Unknown changed pack refused");
  Refused(()=>ReduxStoryUpgrade.Validate(newPack,oldPack),"Reverse upgrade refused");
  string? priorOverride=Settings.OverrideRoot;string? priorSession=Settings.SessionDirectory;
  Directory.CreateDirectory(scratch);string source=Path.Combine(scratch,"previous"),target=Path.Combine(scratch,"current");
  string SourceSaves()=>Path.Combine(source,"UserData","ContentProfiles",oldHash,"Game","saves");
  string TargetSaves()=>Path.Combine(target,"UserData","ContentProfiles",newHash,"Game","saves");
  try {
   Settings.OverrideRoot=target;Settings.SessionDirectory=null;
   string priorPack=Path.Combine(source,"Profiles",ReduxProfileService.ContentId,"assets.pak");Directory.CreateDirectory(Path.GetDirectoryName(priorPack)!);File.WriteAllBytes(priorPack,oldPack);
   Directory.CreateDirectory(ReduxProfileService.DirectoryPath);File.WriteAllBytes(ReduxProfileService.Pack,newPack);
   Refused(()=>ReduxStoryUpgrade.Import(source),"Missing story saves refused");
   Require(ReduxStoryUpgrade.CopyStorySaves(source,oldHash,newHash,false)==0,"Setup without earlier saves copies no files");
   Directory.CreateDirectory(SourceSaves());File.WriteAllBytes(Path.Combine(SourceSaves(),"earthbound.srm"),phone);
   File.WriteAllBytes(Path.Combine(SourceSaves(),"quicksave_1.bin.0"),checkpoint);File.WriteAllBytes(Path.Combine(SourceSaves(),"quicksave_1.bin.1"),checkpoint);
   string seed=Path.Combine(source,"UserData","Seeds","preserved-seed","Game","saves");Directory.CreateDirectory(seed);File.WriteAllBytes(Path.Combine(seed,"earthbound.srm"),phone);
   File.WriteAllText(Path.Combine(SourceSaves(),"unrelated.txt"),"do not import");
   var before=Directory.GetFiles(source,"*",SearchOption.AllDirectories).ToDictionary(p=>p,StoryShuffle.HashFile);
   Require(ReduxStoryUpgrade.Import(source)==3,"Phone and two F6 checkpoint generations imported");
   Require(File.ReadAllBytes(Path.Combine(TargetSaves(),"earthbound.srm")).SequenceEqual(phone),"Phone bytes copied exactly");
   Require(new[]{"quicksave_1.bin.0","quicksave_1.bin.1"}.All(n=>File.ReadAllBytes(Path.Combine(TargetSaves(),n)).SequenceEqual(checkpoint)),"Both F6 generations copied exactly");
   Require(Directory.GetFiles(TargetSaves()).Length==3&&!Directory.Exists(Path.Combine(target,"UserData","Seeds")),"Unrelated files and randomizer seeds excluded");
   using(var receipt=JsonDocument.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(TargetSaves())!,"redux-story-import.json"))))Require(receipt.RootElement.GetProperty("PreviousContentHash").GetString()==oldHash&&receipt.RootElement.GetProperty("CurrentContentHash").GetString()==newHash,"Import receipt binds exact old and new profiles");
   Refused(()=>ReduxStoryUpgrade.Import(source),"Existing destination saves refused without overwrite");
   Require(before.All(x=>StoryShuffle.HashFile(x.Key)==x.Value),"Previous installation and seed bytes remain unchanged");
   Require(new[]{"quicksave_1.bin.0","quicksave_1.bin.1"}.All(n=>File.ReadAllBytes(Path.Combine(TargetSaves(),n)).SequenceEqual(checkpoint)),"Rejected repeat import leaves current F6 bytes unchanged");
   Settings.OverrideRoot=Path.Combine(scratch,"corrupt-checkpoint-target");Directory.CreateDirectory(ReduxProfileService.DirectoryPath);File.WriteAllBytes(ReduxProfileService.Pack,newPack);
   byte[] corrupt=(byte[])checkpoint.Clone();corrupt[^1]^=1;File.WriteAllBytes(Path.Combine(SourceSaves(),"quicksave_1.bin.0"),corrupt);
   Refused(()=>ReduxStoryUpgrade.Import(source),"Corrupt F6 CRC refused before destination mutation");
   Require(!Directory.Exists(Path.Combine(Settings.User,"ContentProfiles",newHash,"Game","saves")),"Corrupt checkpoint creates no destination saves");
   File.WriteAllBytes(Path.Combine(SourceSaves(),"quicksave_1.bin.0"),checkpoint);File.WriteAllBytes(Path.Combine(SourceSaves(),"earthbound.srm"),phone[..^1]);
   Refused(()=>ReduxStoryUpgrade.Import(source),"Wrong phone size refused before destination mutation");
   File.WriteAllBytes(Path.Combine(SourceSaves(),"earthbound.srm"),phone);
   File.WriteAllText(Path.Combine(ReduxProfileService.DirectoryPath,"profile.json"),JsonSerializer.Serialize(new{contentId=ReduxProfileService.ContentId,assetPackSha256=newHash}));
   Directory.CreateDirectory(Settings.BaseGame);var settings=new Settings();ReduxProfileService.Select(settings);
   Require(Path.GetFileName(Path.GetDirectoryName(Settings.Game))==newHash,"New profile selects its actual save namespace");
   File.WriteAllText(Path.Combine(ReduxProfileService.DirectoryPath,"profile.json"),JsonSerializer.Serialize(new{contentId=ReduxProfileService.ContentId,assetPackSha256=oldHash}));
   Refused(()=>ReduxProfileService.Select(settings),"Mismatched metadata refused even for a compatible legacy hash");
   if(ReduxStoryUpgrade.IsCurrent(newHash))KeptContent(oldPack,newPack,phone,checkpoint,Path.Combine(scratch,"kept"),Require,Refused);
   Require(inputHashes.All(x=>StoryShuffle.HashFile(x.Key)==x.Value),"All supplied pack and owner save inputs unchanged");
   File.WriteAllText(Path.Combine(scratch,"results.json"),JsonSerializer.Serialize(new{Passed=true,OldPackSha256=oldHash,NewPackSha256=newHash,ActualCheckpointSha256=StoryShuffle.Hash(checkpoint),PhoneSha256=StoryShuffle.Hash(phone),Checks=checks,FullPlaythroughVerified=false,Limits=new[]{"Actual launcher import logic on private copies; no natural full story or randomized playthrough claim.","Native cold-load/movement verification is performed separately on the copied checkpoint."}},Settings.JsonOptions));
  } finally {Settings.OverrideRoot=priorOverride;Settings.SessionDirectory=priorSession;}
 }
 // The whole in-place update: saves move forward while seeds, translations and
 // backups made on the earlier version keep working.
 static void KeptContent(byte[] oldPack,byte[] newPack,byte[] phone,byte[] checkpoint,string root,Action<bool,string> require,Action<Action,string> refused) {
  Settings.OverrideRoot=root;Settings.SessionDirectory=null;
  string oldHash=StoryShuffle.Hash(oldPack),newHash=StoryShuffle.Hash(newPack);
  void Profile(string folder,byte[] pack){Directory.CreateDirectory(folder);File.WriteAllBytes(Path.Combine(folder,"assets.pak"),pack);File.WriteAllText(Path.Combine(folder,"profile.json"),JsonSerializer.Serialize(new{contentId=ReduxProfileService.ContentId,assetPackSha256=StoryShuffle.Hash(pack)}));}
  Directory.CreateDirectory(Settings.BaseGame);Profile(ReduxProfileService.DirectoryPath,oldPack);
  require(ReduxProfileService.UpdateNeeded,"Earlier Redux version is offered the update");
  var settings=new Settings();ReduxProfileService.Select(settings);string oldGame=Settings.Game;
  require(ReduxProfileService.AllowDevelopmentLaunch(settings),"Earlier version stays playable before updating");
  Directory.CreateDirectory(Path.Combine(oldGame,"saves"));File.WriteAllBytes(Path.Combine(oldGame,"saves","earthbound.srm"),phone);File.WriteAllBytes(Path.Combine(oldGame,"saves","quicksave_1.bin.0"),checkpoint);
  string backup=Settings.Backup(true,oldGame);
  var seed=StoryShuffle.Generate("before update",new());File.WriteAllBytes(Path.Combine(seed.Session,"saves","earthbound.srm"),phone);
  string recipe=Path.Combine(root,"before.ebseed.json");File.Copy(Path.Combine(seed.Folder,"recipe.ebseed.json"),recipe);
  int asset=JsonSerializer.Deserialize<Dictionary<string,int>>(typeof(TranslationPacks).Assembly.GetManifestResourceStream(typeof(TranslationPacks).Assembly.GetManifestResourceNames().Single(x=>x.EndsWith("translation-assets.json")))!)!.Values.First();
  int start=44+BitConverter.ToInt32(oldPack,8)*8+(int)BitConverter.ToUInt32(oldPack,44+asset*8);var changed=(byte[])oldPack.Clone();changed[start]^=1;
  string translation=Path.Combine(root,"before.ebtranslation.json");
  File.WriteAllText(translation,JsonSerializer.Serialize(new TranslationPacks.Manifest(1,"Test","xx",ReduxProfileService.ContentId,oldHash,StoryShuffle.Hash(changed),[new(asset,0,StoryShuffle.Hash([oldPack[start]]),[changed[start]])])));
  TranslationPacks.Import(translation,settings);string translated=settings.AssetPack;ReduxProfileService.Select(settings);
  var before=Directory.GetFiles(Path.Combine(root,"UserData"),"*",SearchOption.AllDirectories).Where(f=>f.StartsWith(Path.GetDirectoryName(oldGame)!)||f.StartsWith(seed.Folder)).ToDictionary(f=>f,StoryShuffle.HashFile);

  string staged=Path.Combine(root,"Profiles",".staged");Profile(staged,newPack);
  ReduxStoryUpgrade.CopyStorySaves(root,oldHash,newHash,false); // interrupted right after the save copy
  require(ReduxProfileService.InstallUpdate(staged)==2,"Interrupted update resumes and reports both saves");
  ReduxProfileService.Select(settings);
  require(!ReduxProfileService.UpdateNeeded&&Path.GetFileName(Path.GetDirectoryName(Settings.Game))==newHash,"Updated version is selected with its own save folder");
  require(File.ReadAllBytes(Path.Combine(Settings.Game,"saves","earthbound.srm")).SequenceEqual(phone)&&File.ReadAllBytes(Path.Combine(Settings.Game,"saves","quicksave_1.bin.0")).SequenceEqual(checkpoint),"Both saves arrive byte for byte");
  require(before.All(f=>StoryShuffle.HashFile(f.Key)==f.Value),"Earlier story and seed files are untouched by the update");
  require(ReduxProfileService.BasePack(oldHash)!=null&&ReduxProfileService.BasePack(new string('0',64))==null,"Earlier pack is kept and found only by its exact hash");
  var listed=StoryShuffle.List().Single();StoryShuffle.Verify(listed);require(listed.Id==seed.Id,"Seed made before the update still verifies");
  var r=StoryShuffle.ImportRecipe(recipe);require(StoryShuffle.Generate(r.Seed,r.Options,r.BaseHash,r.Version).Id==seed.Id,"Earlier recipe reproduces the same seed");
  var next=StoryShuffle.Generate("after update",new());StoryShuffle.Verify(next);require(next.BaseHash==newHash,"New seeds use the updated version");
  TranslationPacks.Import(translation,settings);require(settings.AssetPack==translated&&ReduxProfileService.AllowDevelopmentLaunch(settings),"Translation made before the update still opens");
  ReduxProfileService.Select(settings);
  refused(()=>SaveRecovery.Restore(backup,Settings.Game,false),"Earlier quick saves in a backup are refused");
  File.WriteAllBytes(Path.Combine(Settings.Game,"saves","earthbound.srm"),new byte[8192]);
  require(SaveRecovery.Restore(backup,Settings.Game,true).Files==1&&File.ReadAllBytes(Path.Combine(Settings.Game,"saves","earthbound.srm")).SequenceEqual(phone),"Phone save restores from an earlier version's backup");
  settings.AssetPack="";settings.ReduxDevelopmentEnabled=false;settings.Save();
  refused(()=>StoryShuffle.Verify(listed),"Redux seed is refused while Original is selected");
 }
}
