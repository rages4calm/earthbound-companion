// SPDX-License-Identifier: GPL-3.0-or-later
using Avalonia.Controls;
namespace EarthBoundCompanion;

public sealed partial class MainView {
 Control Achievements() {
  var panel=Page();panel.Children.Add(Text("RetroAchievements · the official EarthBound set on retroachievements.org"));
  var account=new StackPanel{Spacing=10};panel.Children.Add(account);
  void Update() {
   account.Children.Clear();
   if(settings.RaToken.Length>0) {
    account.Children.Add(new TextBlock{Text=$"Signed in as {settings.RaUser}",FontWeight=Avalonia.Media.FontWeight.Bold});
    Check(account,"Use RetroAchievements (applies next launch)",()=>settings.RetroAchievements,v=>settings.RetroAchievements=v);
    account.Children.Add(Action("Sign out",()=>{settings.RaUser="";settings.RaToken="";settings.RetroAchievements=false;settings.Save();Update();status.Text="Signed out of RetroAchievements.";return Task.CompletedTask;}));
    return;
   }
   var user=new TextBox{Watermark="Username",MaxLength=63};
   var password=new TextBox{Watermark="Password",PasswordChar='•',MaxLength=256};
   account.Children.Add(user);account.Children.Add(password);
   account.Children.Add(Text("Your password is sent once to retroachievements.org to get a sign-in token. The password itself is never saved."));
   account.Children.Add(Action("Sign in",async()=>{
    var result=await RetroAchievementsAccount.SignInAsync(user.Text??"",password.Text??"");
    password.Text="";
    if(result.Ok){settings.RaUser=result.User;settings.RaToken=result.Token;settings.RetroAchievements=true;settings.Save();Update();}
    status.Text=result.Message;
   }));
  }
  Update();
  panel.Children.Add(Text("Only Original EarthBound has a RetroAchievements set. Redux, Story Shuffle seeds and custom asset packs play without achievements. Unlocks count in Casual mode, as RetroAchievements requires for PC ports. Play needs an internet connection."));
  if(OperatingSystem.IsAndroid())panel.Children.Add(Text("This Android preview cannot connect to RetroAchievements yet; use the Windows, Linux or macOS build to earn achievements."));
  panel.Children.Add(Text("Earlier built-in achievement progress is no longer used. Its files were left in place."));return panel;
 }
}
