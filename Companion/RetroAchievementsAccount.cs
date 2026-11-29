// SPDX-License-Identifier: GPL-3.0-or-later
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;

namespace EarthBoundCompanion;

/// <summary>RetroAchievements sign-in. The password is sent once to RetroAchievements
/// over HTTPS to obtain a login token; only the username and token are stored.</summary>
public static class RetroAchievementsAccount {
 const string Endpoint="https://retroachievements.org/dorequest.php";
 public const string GameHash="a864b2e5c141d2dec1c4cbed75a42a85";
 public const int GameId=264;

 public sealed record Result(bool Ok,string User,string Token,string Message);

 public static string UserAgent {
  get {
   string version=Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion?.Split('+')[0]??"1.0";
   string os=OperatingSystem.IsWindows()?"Windows":OperatingSystem.IsMacOS()?"macOS":OperatingSystem.IsAndroid()?"Android":"Linux";
   return $"EarthBoundCompanion/{version} ({os}) Launcher";
  }
 }

 static HttpClient Client(){
  var client=new HttpClient{Timeout=TimeSpan.FromSeconds(30)};
  client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
  return client;
 }

 /// <summary>Usernames and tokens are plain ASCII on RetroAchievements; reject anything that
 /// could break the game's configuration file.</summary>
 public static bool SafeValue(string? value)=>!string.IsNullOrEmpty(value)&&value.Length<64&&value.All(c=>c>32&&c<127&&c!='='&&c!='#'&&c!=';');

 public static async Task<Result> SignInAsync(string user,string password,CancellationToken cancel=default){
  user=user.Trim();
  if(user.Length==0||password.Length==0)return new(false,"","","Enter your RetroAchievements username and password.");
  try{
   using var http=Client();
   using var form=new FormUrlEncodedContent(new Dictionary<string,string>{["r"]="login2",["u"]=user,["p"]=password});
   using var response=await http.PostAsync(Endpoint,form,cancel);
   string body=await response.Content.ReadAsStringAsync(cancel);
   return Parse(body,(int)response.StatusCode);
  }catch(TaskCanceledException){return new(false,"","","RetroAchievements did not answer. Check your connection and try again.");}
  catch(HttpRequestException){return new(false,"","","Could not reach RetroAchievements. Check your connection and try again.");}
 }

 /// <summary>Parses a login2 response. Separate from the network call for tests.</summary>
 public static Result Parse(string body,int status){
  try{
   using var json=JsonDocument.Parse(body);
   var root=json.RootElement;
   bool success=root.TryGetProperty("Success",out var s)&&s.ValueKind==JsonValueKind.True;
   if(success&&root.TryGetProperty("User",out var u)&&root.TryGetProperty("Token",out var t)){
    string user=u.GetString()??"",token=t.GetString()??"";
    if(SafeValue(user)&&SafeValue(token))return new(true,user,token,$"Signed in as {user}.");
    return new(false,"","","RetroAchievements returned an account name this launcher cannot store.");
   }
   string error=root.TryGetProperty("Error",out var e)?e.GetString()??"":"";
   return new(false,"","",error.Length>0?error:$"Sign-in failed (HTTP {status}).");
  }catch(JsonException){return new(false,"","",$"RetroAchievements sent an unexpected reply (HTTP {status}).");}
 }

 /// <summary>RetroAchievements has a set only for the unmodified Original game:
 /// not Redux, not a Story Shuffle seed, not a custom asset pack.</summary>
 public static bool Supported(Settings settings,bool seed)=>!seed&&!settings.ReduxDevelopmentEnabled&&string.IsNullOrEmpty(settings.AssetPack);
}
