// SPDX-License-Identifier: GPL-3.0-or-later
namespace EarthBoundCompanion;

sealed partial class MainForm {
 string draftRaUser="";
 bool raSigningIn;
 void AchievementsPage() {
  Header("RetroAchievements.","Earn the official EarthBound set on retroachievements.org while you play Original EarthBound.");
  bool signedIn=settings.RaToken.Length>0;
  if(signedIn) {
   var who=Theme.Text($"Signed in as {settings.RaUser}",13,Theme.Gold);who.Font=Theme.Font(13,FontStyle.Bold);page.Controls.Add(who);
   Check("Use RetroAchievements","Load the EarthBound set when you play Original. Changes apply the next time the game starts.",settings.RetroAchievements,v=>settings.RetroAchievements=v);
   Actions(Theme.Button("Sign out",()=>{settings.RaUser="";settings.RaToken="";settings.RetroAchievements=false;Try(()=>settings.Save());ShowPage("Achievements");Notify("Signed out of RetroAchievements.");}));
  } else {
   var user=new TextBox{Text=draftRaUser,MaxLength=63,BackColor=Theme.Surface,ForeColor=Theme.Ink,Font=Theme.Font(12),BorderStyle=BorderStyle.FixedSingle,AccessibleName="RetroAchievements username",Enabled=!raSigningIn};
   user.TextChanged+=(_,_)=>draftRaUser=user.Text;
   Row("Username","Your retroachievements.org account name.",user);
   var password=new TextBox{UseSystemPasswordChar=true,MaxLength=256,BackColor=Theme.Surface,ForeColor=Theme.Ink,Font=Theme.Font(12),BorderStyle=BorderStyle.FixedSingle,AccessibleName="RetroAchievements password",Enabled=!raSigningIn};
   Row("Password","Sent once to retroachievements.org to get a sign-in token. The password itself is never saved.",password);
   async void SignIn(){
    if(raSigningIn)return;
    raSigningIn=true;Notify("Signing in to RetroAchievements...");
    var result=await RetroAchievementsAccount.SignInAsync(user.Text,password.Text);
    password.Text="";raSigningIn=false;
    if(result.Ok){settings.RaUser=result.User;settings.RaToken=result.Token;settings.RetroAchievements=true;Try(()=>settings.Save());draftRaUser="";}
    ShowPage("Achievements");Notify(result.Message,!result.Ok);
   }
   password.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter){e.Handled=e.SuppressKeyPress=true;SignIn();}};
   Actions(Theme.Button(raSigningIn?"Signing in...":"Sign in",SignIn,true),Theme.Button("Create an account",()=>Try(()=>System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://retroachievements.org/createaccount.php"){UseShellExecute=true}))));
  }
  Section("How it works");
  page.Controls.Add(Theme.Text("Only Original EarthBound has a RetroAchievements set. Redux, Story Shuffle seeds and custom asset packs play without achievements.\nUnlocks count in Casual mode, as RetroAchievements requires for PC ports.\nPlay needs an internet connection; unlocks made while briefly offline are sent when it returns.\nLoading a quick save restarts in-progress achievement checks from the loaded moment.",11,Theme.Muted));
  page.Controls.Add(Theme.Text("Earlier built-in achievement progress is no longer used. Its files were left in place under UserData\\Achievements.",10,Theme.Muted));
 }
}
