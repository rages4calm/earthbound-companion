using System.Text.Json;

namespace EarthBoundCompanion;

// Data-only, exact-base patches. They never replace the installed edition.
static class TranslationPacks {
 internal sealed record Edit(int Asset, int Offset, string BeforeSha256, byte[] Data);
 internal sealed record Manifest(int Format, string Name, string Language, string Edition,
  string BaseSha256, string ResultSha256, Edit[] Edits);
 const int Limit=16*1024*1024;
 static string Root=>Path.Combine(Settings.User,"Translations");
 static readonly HashSet<int> Allowed=LoadAllowed();
 static HashSet<int> LoadAllowed(){
  var assembly=typeof(TranslationPacks).Assembly;
  using var stream=assembly.GetManifestResourceStream(assembly.GetManifestResourceNames().Single(x=>x.EndsWith("translation-assets.json")))!;
  return JsonSerializer.Deserialize<Dictionary<string,int>>(stream)!.Values.ToHashSet();
 }
 internal static Manifest Read(string path){
  if(new FileInfo(path).Length>Limit)throw new InvalidDataException("Translation pack exceeds 16 MB.");
  var m=JsonSerializer.Deserialize<Manifest>(File.ReadAllBytes(path))??throw new InvalidDataException("Missing translation manifest.");
  if(m.Format!=1||string.IsNullOrWhiteSpace(m.Name)||m.Name.Length>120||string.IsNullOrWhiteSpace(m.Language)||m.Language.Length>40||
     (m.Edition!="earthbound-usa"&&m.Edition!=ReduxProfileService.ContentId)||!Hash(m.BaseSha256)||!Hash(m.ResultSha256)||m.Edits==null||m.Edits.Length==0||m.Edits.Length>100000)
   throw new InvalidDataException("Unsupported or incomplete translation manifest.");
  return m;
 }
 static bool Hash(string? value)=>value?.Length==64&&value.All(Uri.IsHexDigit);
 static string BasePath(Manifest m)=>m.Edition=="earthbound-usa"?Path.Combine(Settings.BaseGame,"assets.pak"):ReduxProfileService.BasePack(m.BaseSha256)??ReduxProfileService.Pack;
 internal static byte[] Apply(Manifest m,byte[] source){
  if(!StoryShuffle.Hash(source).Equals(m.BaseSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("This translation needs a different base pack. Ask its author for a version matching your installed edition.");
  if(ProgressionGuard.CheckBase(source).ContentId!=m.Edition)throw new InvalidDataException("Translation edition does not match its base.");
  var result=(byte[])source.Clone();int count=BitConverter.ToInt32(source,8);long start=44L+count*8L;
  long lastEnd=-1;
  foreach(var e in m.Edits){
   if(e==null||!Allowed.Contains(e.Asset)||e.Asset<0||e.Asset>=count||e.Offset<0||e.Data==null||e.Data.Length==0||!Hash(e.BeforeSha256))throw new InvalidDataException("Invalid translation edit.");
   long length=BitConverter.ToUInt32(source,48+e.Asset*8),offset=start+BitConverter.ToUInt32(source,44+e.Asset*8)+e.Offset;
   if((long)e.Offset+e.Data.Length>length||offset+e.Data.Length>source.Length||offset<lastEnd)throw new InvalidDataException("Translation edits overlap, are out of order, or exceed their asset.");
   if(!StoryShuffle.Hash(source.AsSpan((int)offset,e.Data.Length).ToArray()).Equals(e.BeforeSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Translation source bytes do not match.");
   e.Data.CopyTo(result,(int)offset);lastEnd=offset+e.Data.Length;
  }
  if(!StoryShuffle.Hash(result).Equals(m.ResultSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Translation output checksum does not match.");
  return result;
 }
 internal static string Import(string path,Settings settings){
  var m=Read(path);var result=Apply(m,File.ReadAllBytes(BasePath(m)));
  // Hash-addressed paths avoid untrusted names/paths and keep re-imports stable.
  var folder=Path.Combine(Root,m.ResultSha256.ToLowerInvariant());ReduxStoryUpgrade.Physical(folder);Directory.CreateDirectory(Root);
  if(!Directory.Exists(folder)){
   string staging=Path.Combine(Root,".import-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(staging);
   try{File.WriteAllBytes(Path.Combine(staging,"assets.pak"),result);File.WriteAllText(Path.Combine(staging,"translation.json"),JsonSerializer.Serialize(m,Settings.JsonOptions));Directory.Move(staging,folder);}
   finally{if(Directory.Exists(staging))Directory.Delete(staging,true);}
  }
  var selected=new Settings{AssetPack=Path.Combine(folder,"assets.pak"),ReduxDevelopmentEnabled=m.Edition==ReduxProfileService.ContentId};
  if(!ValidateSelected(selected,out _))throw new InvalidDataException("Stored translation metadata is missing.");
  settings.AssetPack=selected.AssetPack;settings.ReduxDevelopmentEnabled=selected.ReduxDevelopmentEnabled;settings.Save();return m.Name;
 }
 internal static bool ValidateSelected(Settings settings,out bool redux){
  redux=false;if(string.IsNullOrEmpty(settings.AssetPack))return false;
  string pak=Path.GetFullPath(settings.Pak),root=Path.GetFullPath(Root)+Path.DirectorySeparatorChar;
  if(!pak.StartsWith(root,OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal))return false;
  ReduxStoryUpgrade.Physical(pak);
  if(!Path.GetFileName(pak).Equals("assets.pak",StringComparison.Ordinal))throw new InvalidDataException("Invalid installed translation path.");
  var m=Read(Path.Combine(Path.GetDirectoryName(pak)!,"translation.json"));
  if(!Path.GetFileName(Path.GetDirectoryName(pak)!).Equals(m.ResultSha256,StringComparison.OrdinalIgnoreCase)||!StoryShuffle.HashFile(pak).Equals(m.ResultSha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Installed translation changed. Re-import the original translation package.");
  // Revalidate against the audited base so a crafted sidecar cannot bypass the edition guard.
  Apply(m,File.ReadAllBytes(BasePath(m)));redux=m.Edition==ReduxProfileService.ContentId;
  return true;
 }
}
