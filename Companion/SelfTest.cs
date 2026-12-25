using System.Text.Json;
namespace EarthBoundCompanion;
static class SelfTest {
 public static void Run(){
  var s=new Settings(){Width=-1,Height=9000,Keys=[1],Exp=500,Money=500,FastForward=500,QuickSlot=99};s.Validate();
  if(s.Width!=640||s.Height!=4320||s.Keys.Length!=Settings.ActionCount||s.Exp!=16||s.Money!=16||s.FastForward!=16||s.QuickSlot!=4)throw new Exception("Settings bounds failed");
  s.Preset("Classic");if(s.Aspect!=1||s.WideFov||s.InstantText||s.PresetIndex()!=1)throw new Exception("Classic preset failed");s.Preset("Enhanced");if(!s.WideFov||s.Filter!=1||s.Sprint!=1||s.PresetIndex()!=0)throw new Exception("Enhanced preset failed");s.NoDadCalls=true;if(s.PresetIndex()!=4)throw new Exception("Custom preset identification failed");s.NoDadCalls=false;
  foreach(var (hardware,scan) in new[]{(0x1E,4),(0x2C,29),(0x15,28),(0x1C,40),(0x3B,58),(0x58,69),(0x14B,80),(0x4B,92),(0x2A,225),(0x36,229)})if(Input.Scan(hardware<<16)!=scan)throw new Exception("Key mapping failed "+hardware);
  var legacy=new Settings{Keys=[..new Settings().Keys[..^1]],Buttons=[..new Settings().Buttons[..^1]]};legacy.Keys[0]=7;legacy.Validate();if(legacy.Keys.Length!=Settings.ActionCount||legacy.Keys[0]!=7||legacy.Keys[^1]!=16||legacy.Buttons[^1]!=-1)throw new Exception("Legacy binding migration failed");
  var taken=new Settings{Keys=[..new Settings().Keys[..^1]]};taken.Keys[1]=16;taken.Validate();if(taken.Keys[^1]!=0)throw new Exception("Duplicate MSU key accepted");
  var copy=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(s))!;if(copy.Keys[4]!=s.Keys[4])throw new Exception("Binding serialization failed");
  s.ShaderPreset="C:\\Shaders with spaces\\Warm.slangp";s.Validate();if(s.PresetIndex()!=4)throw new Exception("Shader custom preset identification failed");
  foreach(var bad in new[]{"preset\nvolume=0","preset\rtest","preset\0test",new string('é',512)}){var invalid=new Settings{ShaderPreset=bad};invalid.Validate();if(invalid.ShaderPreset!="")throw new Exception("Unsafe shader path accepted");}
  s.ValidatePak();
  byte[] originalAssets=File.ReadAllBytes(s.Pak);
  string report=Path.Combine(Settings.Root,"companion-selftest.txt");
  string temp=Path.Combine(Path.GetTempPath(),"EarthBoundCompanionTest-"+Guid.NewGuid());
  Settings.OverrideRoot=temp;
  try{
   Directory.CreateDirectory(Settings.Game);Directory.CreateDirectory(Settings.PathTo("saves"));File.WriteAllBytes(Settings.PathTo("saves/earthbound.srm"),[1,2,3]);
   File.WriteAllBytes(Settings.PathTo("assets.pak"),originalAssets);
   s.Exp=s.Money=16;s.FastForward=8;s.OriginalTitleScreen=true;s.Save();var loaded=Settings.Load();if(!loaded.WideFov||loaded.Filter!=1||loaded.Keys[4]!=27||loaded.Exp!=16||loaded.Money!=16||loaded.FastForward!=8||!loaded.OriginalTitleScreen)throw new Exception("Native settings persistence failed");
   string ini=File.ReadAllText(Settings.PathTo("earthbound.ini"));if(!ini.Contains("fast_forward_multiplier=8")||!ini.Contains("exp_multiplier=16")||!ini.Contains("money_multiplier=16"))throw new Exception("Playtest native INI failed");
   if(loaded.ShaderPreset!=s.ShaderPreset||!ini.Contains("shader_preset="+s.ShaderPreset))throw new Exception("Shader path persistence failed");
   loaded.Preset("Enhanced");if(loaded.ShaderPreset!="")throw new Exception("Shader preset reset failed");
   loaded.NoReduxStamina=true;loaded.Preset("Enhanced");if(loaded.PresetIndex()!=0)throw new Exception("Preset left the Redux stamina option");
   string pack=Path.Combine(temp,"Profiles","redux","assets.pak");Directory.CreateDirectory(Path.GetDirectoryName(pack)!);File.WriteAllBytes(pack,originalAssets);
   string stored=Path.Combine(Settings.User,"settings.json"),kept=File.ReadAllText(stored);File.WriteAllText(stored,JsonSerializer.Serialize(new Settings{AssetPack="C:\\Old place\\Profiles\\redux\\assets.pak"}));
   if(Settings.Load().AssetPack!=pack)throw new Exception("Pack not found after moving the folder");File.WriteAllText(stored,kept);Settings.Load();
   if(File.ReadAllBytes(Settings.PathTo("settings.dat")).Length!=16)throw new Exception("Engine blob size failed");
   string music=File.ReadLines(Settings.PathTo("earthbound.ini")).Single(line=>line.StartsWith("msu_dir="))[8..];if(Path.IsPathRooted(music)||Path.GetFullPath(music,Settings.Game)!=Path.GetFullPath(Path.Combine(temp,"msu")))throw new Exception("Soundtrack folder is not relative to the game folder");
   var profile=Path.Combine(temp,"test.ebmod.json");File.WriteAllText(profile,"{\"Schema\":1,\"Name\":\"Test\",\"Options\":{\"Exp\":2,\"TiltShift\":false,\"FastForward\":16}}");loaded.ImportProfile(profile);if(loaded.Exp!=2||loaded.TiltShift||loaded.FastForward!=16)throw new Exception("Profile import failed");
   File.WriteAllText(profile,"{\"Schema\":1,\"Name\":\"Bad\",\"Options\":{\"Exp\":4,\"ArbitraryCode\":true}}");bool rejected=false;try{loaded.ImportProfile(profile);}catch(InvalidDataException){rejected=true;}if(!rejected||loaded.Exp!=2)throw new Exception("Profile rejection failed");
   new Settings{CinematicLetterbox=false,NoReduxStamina=true}.ExportProfile(profile);var imported=new Settings();imported.ImportProfile(profile);if(imported.CinematicLetterbox||!imported.NoReduxStamina)throw new Exception("Profile export left options out");
   string zip=Settings.Backup(true);using var archive=System.IO.Compression.ZipFile.OpenRead(zip);if(archive.GetEntry("saves/earthbound.srm")==null)throw new Exception("Save backup failed");
   string story=Path.Combine(temp,"other.pak");File.WriteAllBytes(story,[..originalAssets,0]);loaded.AssetPack=story;loaded.Sprint=0;loaded.Save();
   Settings.SessionDirectory=Path.Combine(temp,"seed");loaded.Sprint=2;loaded.Save();Settings.SessionDirectory=null;if(Settings.Load().Sprint!=2)throw new Exception("Settings changed during a seed were lost");
  }finally{Settings.OverrideRoot=null;if(temp.StartsWith(Path.GetTempPath(),StringComparison.OrdinalIgnoreCase)&&Path.GetFileName(temp).StartsWith("EarthBoundCompanionTest-"))Directory.Delete(temp,true);}
  File.WriteAllText(report,"PASS: bounds, presets, keyboard mapping, binding serialization, asset layout, native settings persistence, shader paths/reset, profile import and rejection, save backup\n");
 }
}
