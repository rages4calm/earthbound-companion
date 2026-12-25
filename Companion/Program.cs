using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;
namespace EarthBoundCompanion;

static class Program {
 [STAThread]static void Main(string[] args){
  if(UpdateService.HandleHelper(args))return;
  if(UpdateFixture.Handle(args))return;
  ApplicationConfiguration.Initialize();
  int layoutTest=Array.IndexOf(args,"--layout-test");if(layoutTest>=0){try{LauncherLayoutTests.Run(args[layoutTest+1]);}catch(Exception e){File.WriteAllText(Path.Combine(args[layoutTest+1],"failure.txt"),e.ToString());Environment.ExitCode=1;}return;}
  int dataRoot=Array.IndexOf(args,"--data-root");if(dataRoot>=0){if(dataRoot+1>=args.Length)throw new ArgumentException("Supply an isolated data directory.");Settings.OverrideRoot=Path.GetFullPath(args[dataRoot+1]);}
  if(RecompLauncherPrepare.Handle(args))return;
  int directTest=Array.IndexOf(args,"--direct-launch-test");if(directTest>=0){try{DirectLaunchTests.Run(args[directTest+1],args[directTest+2],args[directTest+3]);Environment.ExitCode=0;}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int originalSetupTest=Array.IndexOf(args,"--original-setup-state-test");if(originalSetupTest>=0){try{if(originalSetupTest+3>=args.Length)throw new ArgumentException("Supply legacy/current Original packs and a fresh test directory.");OriginalSetupStateTests.Run(args[originalSetupTest+1],args[originalSetupTest+2],args[originalSetupTest+3]);}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int upgradeTest=Array.IndexOf(args,"--redux-upgrade-test");if(upgradeTest>=0){try{if(upgradeTest+5>=args.Length)throw new ArgumentException("Supply previous/current packs, an actual F6 checkpoint, a phone save and a fresh test directory.");ReduxUpgradeTests.Run(args[upgradeTest+1],args[upgradeTest+2],args[upgradeTest+3],args[upgradeTest+4],args[upgradeTest+5]);}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int checkpointTest=Array.IndexOf(args,"--checkpoint-recovery-test");if(checkpointTest>=0){try{if(checkpointTest+3>=args.Length)throw new ArgumentException("Supply a content pack, native checkpoint and fresh test directory.");CheckpointRecoveryTests.Run(args[checkpointTest+1],args[checkpointTest+2],args[checkpointTest+3]);}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int importRedux=Array.IndexOf(args,"--import-redux-story");if(importRedux>=0){try{if(importRedux+1>=args.Length)throw new ArgumentException("Supply the previous Redux installation folder.");int count=ReduxStoryUpgrade.Import(args[importRedux+1]);Console.WriteLine($"Imported {count} Redux story save files. Previous saves and seeds are unchanged.");}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int launcherProfileTest=Array.IndexOf(args,"--launcher-profile-test");if(launcherProfileTest>=0){try{if(launcherProfileTest+3>=args.Length)throw new ArgumentException("Supply a Redux pack, installed Game directory and new scratch directory.");LauncherProfileTests.Run(args[launcherProfileTest+1],args[launcherProfileTest+2],args[launcherProfileTest+3]);}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int profileTest=Array.IndexOf(args,"--profile-test");if(profileTest>=0){try{if(profileTest+2>=args.Length)throw new ArgumentException("Supply a Redux pack and isolated output directory.");ReduxProfileService.Test(args[profileTest+1],args[profileTest+2]);}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int setupRedux=Array.IndexOf(args,"--setup-redux");if(setupRedux>=0){try{if(setupRedux+1>=args.Length)throw new ArgumentException("Supply a clean EarthBound (USA) ROM path.");var report=new Progress<SetupProgress>(p=>Console.WriteLine(p.Detail));var result=SetupService.InstallGameAsync(args[setupRedux+1],args.Contains("--with-msu"),true,report).GetAwaiter().GetResult();if(result.SoundtrackWarning!=null)Console.WriteLine(result.SoundtrackWarning);ReduxProfileService.Select(Settings.Load());Console.WriteLine("MaternalBound Redux profile ready.");}catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}return;}
  int contentTest=Array.IndexOf(args,"--randomizer-content-test");if(contentTest>=0){try{if(contentTest+2>=args.Length)throw new ArgumentException("Supply a content pack and isolated output directory.");StoryShuffleV4Tests.Run(args[contentTest+1],args[contentTest+2]);}catch(Exception e){Console.Error.WriteLine(e.ToString());Environment.ExitCode=1;}return;}
  int legacyTest=Array.IndexOf(args,"--randomizer-legacy-content-test");if(legacyTest>=0){try{if(legacyTest+2>=args.Length)throw new ArgumentException("Supply a content pack and isolated output directory.");ContentRandomizerTests.Run(args[legacyTest+1],args[legacyTest+2]);}catch(Exception e){Console.Error.WriteLine(e.ToString());Environment.ExitCode=1;}return;}
  int nativeRecovery=Array.IndexOf(args,"--native-recovery-test");if(nativeRecovery>=0&&nativeRecovery+1<args.Length){NativeRecoveryTests.Run(args[nativeRecovery+1]);return;}
  int checkSeed=Array.IndexOf(args,"--check-seed");if(checkSeed>=0){try{if(checkSeed+1>=args.Length)throw new ArgumentException("Supply a saved seed folder.");var seed=StoryShuffle.Read(args[checkSeed+1]);StoryShuffle.Verify(seed);Console.WriteLine(JsonSerializer.Serialize(new {seed.Seed,seed.Version,seed.ContentId,seed.ContentName,Safety=seed.Version>=4?StoryShuffleV4.Report(File.ReadAllBytes(Settings.Load().Pak)):ProgressionGuard.Report(File.ReadAllBytes(Settings.Load().Pak))},Settings.JsonOptions));}catch(Exception e)when(e is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException or JsonException){Console.Error.WriteLine(e.Message);Environment.ExitCode=1;}return;}
 int shuffleTest=Array.IndexOf(args,"--randomizer-test");if(shuffleTest>=0&&shuffleTest+1<args.Length){RandomizerTests.Run(args[shuffleTest+1]);return;}
  int setupRom=Array.IndexOf(args,"--setup-rom");if(setupRom>=0){try{if(setupRom+1>=args.Length)throw new ArgumentException("Supply an EarthBound (USA) ROM path.");var result=SetupService.InstallGameAsync(args[setupRom+1],args.Contains("--with-msu"),false,new Progress<SetupProgress>(p=>Console.WriteLine(p.Detail))).GetAwaiter().GetResult();if(result.SoundtrackWarning!=null)Console.WriteLine(result.SoundtrackWarning);Console.WriteLine("Setup complete.");}catch(Exception e){Console.Error.WriteLine(e.Message);Environment.ExitCode=1;}return;}
  int seedArgument=Array.IndexOf(args,"--generate-seed"),recipeArgument=Array.IndexOf(args,"--recipe");
  if(seedArgument>=0||recipeArgument>=0){
   try {
    SeedRecord seed;
    if(recipeArgument>=0){if(recipeArgument+1>=args.Length)throw new ArgumentException("Supply a Companion seed recipe path.");var recipe=StoryShuffle.ImportRecipe(args[recipeArgument+1]);seed=StoryShuffle.Generate(recipe.Seed,recipe.Options,recipe.BaseHash,recipe.Version);}
    else{if(seedArgument+1>=args.Length)throw new ArgumentException("Supply a seed number or phrase.");seed=StoryShuffle.Generate(args[seedArgument+1],new ShuffleOptions {Mode=args.Contains("--surprise")?"Surprise":"Balanced"});}
    Console.WriteLine(Path.Combine(seed.Folder,"seed.json"));
   }catch(Exception e)when(e is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException or JsonException){Console.Error.WriteLine(e.Message);Environment.ExitCode=1;}
   return;
  }
  Input.Init();
  if(args.Contains("--configure")){Settings.Load().Save();Input.Quit();return;}
  if(args.Contains("--selftest")){SelfTest.Run();Input.Quit();return;}
  if(args.Contains("--play-original")||args.Contains("--play-redux")){
   try{
    if(args.Contains("--play-original")&&args.Contains("--play-redux"))throw new ArgumentException("Choose either --play-original or --play-redux.");
    using var form=new MainForm(Array.Empty<string>());
    using var context=new DirectGameContext(form);
    form.LaunchDirect(args.Contains("--play-redux"));
    Application.Run(context);
   }catch(Exception e){Environment.ExitCode=1;MessageBox.Show(e.Message,"EarthBound Companion",MessageBoxButtons.OK,MessageBoxIcon.Error);}
   finally{Input.Quit();}
   return;
  }
  Application.Run(new MainForm(args));Input.Quit();
 }
}
static class Theme {
 public static Color Canvas=Color.FromArgb(26,24,42),Rail=Color.FromArgb(18,16,31),Surface=Color.FromArgb(42,38,62),Ink=Color.FromArgb(247,243,255),Muted=Color.FromArgb(194,182,216),Line=Color.FromArgb(80,72,104),Gold=Color.FromArgb(250,216,112),Green=Color.FromArgb(158,219,179),Error=Color.FromArgb(255,166,162);
 public static Font Font(float size=11,FontStyle style=FontStyle.Regular)=>new("Segoe UI",size,style);
 public static Label Text(string text,float size=11,Color? color=null)=>new(){Text=text,AutoSize=true,Font=Font(size),ForeColor=color??Ink,Margin=new Padding(0,0,0,8),MaximumSize=new Size(730,0)};
 public static Button Button(string text,Action click,bool primary=false){var b=new ActionButton(){Text=text,UseMnemonic=false,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,MinimumSize=new Size(190,44),Padding=new Padding(12,6,12,6),Size=new Size(190,44),FlatStyle=FlatStyle.Flat,BackColor=primary?Gold:Surface,ForeColor=primary?Rail:Ink,Font=Font(11,FontStyle.Bold),Cursor=Cursors.Hand,Margin=new Padding(0,4,12,8)};b.FlatAppearance.BorderColor=primary?Gold:Line;b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(255,230,150):Color.FromArgb(63,55,89);b.Click+=(_,_)=>click();return b;}
}
sealed class ActionButton : Button {
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);bool hover=Enabled&&ClientRectangle.Contains(PointToClient(Cursor.Position));e.Graphics.Clear(hover?FlatAppearance.MouseOverBackColor:BackColor);using var pen=new Pen(FlatAppearance.BorderColor);e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Enabled?ForeColor:Theme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8),ForeColor,BackColor);}
}
sealed class NavigationButton : Button {
 public required string Description{get;init;}
 readonly Font descriptionFont=Theme.Font(10);
 protected override void OnPaint(PaintEventArgs e){
  base.OnPaint(e);bool hover=Enabled&&ClientRectangle.Contains(PointToClient(Cursor.Position));
  e.Graphics.Clear(hover?FlatAppearance.MouseOverBackColor:BackColor);
  using var pen=new Pen(FlatAppearance.BorderColor);e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);
  var flags=TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
  TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(10,6,Width-20,TextRenderer.MeasureText("Ag",Font).Height),ForeColor,flags);
  TextRenderer.DrawText(e.Graphics,Description,descriptionFont,new Rectangle(10,8+TextRenderer.MeasureText("Ag",Font).Height,Width-20,TextRenderer.MeasureText("Ag",descriptionFont).Height),Theme.Muted,flags);
  if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8),ForeColor,BackColor);
 }
 protected override void Dispose(bool disposing){if(disposing)descriptionFont.Dispose();base.Dispose(disposing);}
}
sealed class Scene : Control {
 Image? image;
 public Scene(){DoubleBuffered=true;Height=232;Margin=new Padding(0,8,0,24);TabStop=false;string p=Path.Combine(Settings.Root,"Media","onett.png");if(File.Exists(p))image=Image.FromFile(p);}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);e.Graphics.Clear(Theme.Rail);if(image==null){PaintFallback(e.Graphics);return;}e.Graphics.InterpolationMode=InterpolationMode.NearestNeighbor;
  float r=Math.Max((float)Width/image.Width,(float)Height/image.Height);int w=(int)(image.Width*r),h=(int)(image.Height*r);e.Graphics.DrawImage(image,new Rectangle((Width-w)/2,(Height-h)/2,w,h));}
 void PaintFallback(Graphics g){
  g.SmoothingMode=SmoothingMode.AntiAlias;using var sky=new LinearGradientBrush(ClientRectangle,Color.FromArgb(35,25,78),Color.FromArgb(232,115,116),LinearGradientMode.Vertical);g.FillRectangle(sky,ClientRectangle);
  using var moon=new SolidBrush(Color.FromArgb(255,236,166));g.FillEllipse(moon,Width-150,24,74,74);
  using var stars=new SolidBrush(Color.FromArgb(225,243,225));foreach(var p in new[]{new Point(65,37),new Point(160,68),new Point(274,32),new Point(390,75),new Point(535,42),new Point(660,65)})g.FillEllipse(stars,p.X,p.Y,3,3);
  using var far=new SolidBrush(Color.FromArgb(74,65,103));g.FillEllipse(far,-90,112,420,210);g.FillEllipse(far,220,105,510,240);g.FillEllipse(far,590,120,420,220);
  using var ground=new SolidBrush(Color.FromArgb(42,72,68));g.FillRectangle(ground,0,158,Width,Height-158);
  using var road=new SolidBrush(Color.FromArgb(199,162,117));g.FillPolygon(road,new Point[]{new(Width/2-55,158),new(Width/2+55,158),new(Width/2+235,Height),new(Width/2-235,Height)});
  using var house=new SolidBrush(Color.FromArgb(244,215,164));using var roof=new SolidBrush(Color.FromArgb(132,55,72));using var light=new SolidBrush(Theme.Gold);
  foreach(int x in new[]{85,235,Width-305,Width-155}){g.FillRectangle(house,x,139,85,53);g.FillPolygon(roof,new Point[]{new(x-8,141),new(x+42,108),new(x+93,141)});g.FillRectangle(light,x+18,154,15,16);g.FillRectangle(light,x+53,154,15,16);}
 }
 protected override void Dispose(bool disposing){if(disposing)image?.Dispose();base.Dispose(disposing);}
}
sealed partial class MainForm : Form {
 Settings settings=Settings.Load();readonly FlowLayoutPanel nav=new(),page=new();readonly Label status=new();
 readonly System.Windows.Forms.Timer timer=new(){Interval=350};readonly Dictionary<string,Button> navigation=[];readonly ToolTip navigationHelp=new(){AutoPopDelay=15000};
 bool directLaunch;
 Process? game;string current="Play";bool settingsRequested;bool captureMode;int captureIndex;string captureDir="",capturePython="",captureHelper="";bool capturePrepared;bool captureScrolled;
 readonly string[] pages=["Play","Randomizer","Game Mode","Display","Audio","Gameplay","Controls","Mods & saves","Achievements"];
 readonly (string Short,string Help)[] pageHelp=[
  ("Play / resume story","Start or resume the normal story in your selected EarthBound edition. Choose its look and convenience preset here."),
  ("Create / replay seeds","Generate Story Shuffle adventures, choose what gets randomized, replay saved seeds and manage their separate saves."),
  ("Choose game edition","Choose original EarthBound or MaternalBound Redux. Each edition has separate saves; Redux setup and conversion details are here too."),
  ("Screen & visual effects","Choose resolution, fullscreen, widescreen framing, pixel filtering and finishing effects."),
  ("Music & volume","Enable MSU music, adjust game and soundtrack volume, install the soundtrack and view its credits."),
  ("Movement & assists","Set sprint, quick dialogue, homesickness, reminder calls, battle rewards and your quick-save bank."),
  ("Keyboard & gamepad","Rebind keyboard and controller inputs, tune the left-stick deadzone and choose controller face labels."),
  ("Packs & save backups","Import or export settings profiles, choose compatible native asset packs and back up or restore saves."),
  ("RetroAchievements","Sign in to RetroAchievements and earn the official EarthBound set while playing Original.")];
 public MainForm(string[] args){
  SuspendLayout();
  AppIcon.Apply(this);
  AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
  Text="EarthBound Companion";Font=Theme.Font();BackColor=Theme.Canvas;ForeColor=Theme.Ink;ClientSize=new Size(1120,800);MinimumSize=new Size(600,400);StartPosition=FormStartPosition.CenterScreen;
  if(args.Contains("--compact"))ClientSize=new Size(990,760);
  var layout=new TableLayoutPanel(){Dock=DockStyle.Fill,ColumnCount=2,RowCount=2};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,210));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,76));Controls.Add(layout);
  nav.Dock=DockStyle.Fill;nav.FlowDirection=FlowDirection.TopDown;nav.WrapContents=false;nav.AutoScroll=true;nav.BackColor=Theme.Rail;nav.Padding=new Padding(24,24,18,20);layout.Controls.Add(nav,0,0);layout.SetRowSpan(nav,2);
  var brand=Theme.Text("EarthBound",17,Theme.Gold);brand.Font=Theme.Font(17,FontStyle.Bold);brand.AutoSize=false;brand.Size=new Size(166,34);nav.Controls.Add(brand);nav.Controls.Add(Theme.Text("Companion",12,Theme.Muted));nav.Controls.Add(new Panel(){Height=18,Width=160});
  for(int i=0;i<pages.Length;i++){string name=pages[i];var help=pageHelp[i];var b=new NavigationButton(){Text=name,Description=help.Short,AccessibleName=name,AccessibleDescription=help.Help,UseMnemonic=false,Size=new Size(166,58),FlatStyle=FlatStyle.Flat,BackColor=Theme.Rail,ForeColor=Theme.Muted,Font=Theme.Font(11,FontStyle.Bold),Cursor=Cursors.Hand,Margin=new Padding(0,0,0,6)};b.FlatAppearance.MouseOverBackColor=Color.FromArgb(63,55,89);b.Click+=(_,_)=>OpenTab(name);navigationHelp.SetToolTip(b,help.Help);navigation[name]=b;nav.Controls.Add(b);}
  nav.Controls.Add(new Panel(){Height=14,Width=160});nav.Controls.Add(Theme.Text("Windows PC edition",10,Theme.Muted));nav.Controls.Add(Theme.Text("Local. Yours to tune.",10,Theme.Muted));
  page.Dock=DockStyle.Fill;page.FlowDirection=FlowDirection.TopDown;page.WrapContents=false;page.AutoScroll=true;page.Padding=new Padding(32,26,24,12);page.SizeChanged+=(_,_)=>ResizePage();layout.Controls.Add(page,1,0);
  var footer=new TableLayoutPanel(){Dock=DockStyle.Fill,ColumnCount=2,Padding=new Padding(32,9,24,10),BackColor=Theme.Rail};footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,190));layout.Controls.Add(footer,1,1);
  status.Dock=DockStyle.Fill;status.TextAlign=ContentAlignment.MiddleLeft;status.Font=Theme.Font(10);status.ForeColor=Theme.Muted;footer.Controls.Add(status,0,0);footer.Controls.Add(Theme.Button("Apply settings",Apply,true),1,0);
  if(!File.Exists(Path.Combine(Settings.User,"settings.json")))settings.Save();
  ShowPage("Play");Notify("Ready. Your saved settings are loaded.");
  timer.Tick+=Tick;timer.Start();FormClosing+=(_,e)=>{if(directLaunch&&Running){e.Cancel=true;if(settingsRequested)Resume();Hide();return;}if(generating){e.Cancel=true;Notify("Finishing seed generation. You can close the launcher when it is ready.");return;}if(settingsRequested)Resume();};
  FormClosed+=(_,_)=>navigationHelp.Dispose();
  int capture=Array.IndexOf(args,"--capture");if(capture>=0&&capture+1<args.Length){captureMode=true;captureDir=Path.GetFullPath(args[capture+1]);Directory.CreateDirectory(captureDir);}
  int capturePy=Array.IndexOf(args,"--capture-python"),captureScript=Array.IndexOf(args,"--capture-helper");if(capturePy>=0&&capturePy+1<args.Length)capturePython=Path.GetFullPath(args[capturePy+1]);if(captureScript>=0&&captureScript+1<args.Length)captureHelper=Path.GetFullPath(args[captureScript+1]);
  Shown+=(_,_)=>{if(!captureMode&&!args.Contains("--layout-check")&&!SetupService.DataReady){if(File.Exists(Path.Combine(Settings.BaseGame,"redux-setup.exe")))OpenReduxSetup();else OpenSetup(false);}};
  InitializeUpdates(args);
  ResumeLayout(true);
 }
 void ResizePage(){
  int w=Math.Max(200,page.ClientSize.Width-page.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth-4);
  foreach(Control c in page.Controls)ResponsiveLayout.Fit(c,w);
 }
 void Notify(string message,bool error=false){status.Text=message;status.ForeColor=error?Theme.Error:Theme.Muted;}
 void Header(string title,string text){var h=Theme.Text(title,25);h.Font=Theme.Font(25,FontStyle.Bold);h.Margin=new Padding(0,0,0,6);page.Controls.Add(h);page.Controls.Add(Theme.Text(text,11,Theme.Muted));page.Controls.Add(new Panel(){Height=12});}
 void Section(string text){var l=Theme.Text(text,13);l.Font=Theme.Font(13,FontStyle.Bold);l.Margin=new Padding(0,16,0,12);page.Controls.Add(l);}
 FlowLayoutPanel Actions(params Button[] buttons){var f=new FlowLayoutPanel(){AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,WrapContents=true,Margin=new Padding(0,6,0,12)};f.Controls.AddRange(buttons);page.Controls.Add(f);return f;}
 void Row(string title,string help,Control input){
  var row=new TableLayoutPanel(){AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,MinimumSize=new Size(0,78),ColumnCount=2,RowCount=2,Margin=new Padding(0,0,0,8),Padding=new Padding(0,2,0,0)};row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,64));row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,36));row.RowStyles.Add(new RowStyle(SizeType.AutoSize));row.RowStyles.Add(new RowStyle(SizeType.Percent,100));
  var t=Theme.Text(title);t.Margin=new Padding(0);row.Controls.Add(t,0,0);var desc=Theme.Text(help,10,Theme.Muted);desc.MaximumSize=new Size(460,0);row.Controls.Add(desc,0,1);input.Dock=DockStyle.Top;input.Margin=new Padding(12,0,4,0);row.Controls.Add(input,1,0);row.SetRowSpan(input,2);page.Controls.Add(row);
 }
 void Check(string title,string help,bool value,Action<bool> set){var c=new CheckBox(){Text="Enabled",Checked=value,AutoSize=true,ForeColor=Theme.Ink,Height=34,AccessibleName=title};c.CheckedChanged+=(_,_)=>set(c.Checked);Row(title,help,c);}
 void Choice(string title,string help,string[] labels,int value,Action<int> set){var c=new DpiComboBox(){DropDownStyle=ComboBoxStyle.DropDownList,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=24,BackColor=Theme.Surface,ForeColor=Theme.Ink,Font=Theme.Font(),AccessibleName=title};c.Items.AddRange(labels);c.DrawItem+=(_,e)=>{using var brush=new SolidBrush(Theme.Surface);e.Graphics.FillRectangle(brush,e.Bounds);if(e.Index>=0)TextRenderer.DrawText(e.Graphics,c.Items[e.Index]!.ToString(),c.Font,e.Bounds,(e.State&DrawItemState.Selected)!=0?Theme.Gold:Theme.Ink,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);e.DrawFocusRectangle();};c.SelectedIndex=Math.Clamp(value,0,labels.Length-1);c.SelectedIndexChanged+=(_,_)=>set(c.SelectedIndex);Row(title,help,c);}
 void Slider(string title,string help,int value,int max,Action<int> set){var panel=new Panel(){Height=60};var label=Theme.Text(value.ToString(),10,Theme.Gold);label.Dock=DockStyle.Right;label.Width=45;label.AutoSize=false;var bar=new TrackBar(){Minimum=0,Maximum=max,Value=Math.Clamp(value,0,max),TickStyle=TickStyle.None,Dock=DockStyle.Fill,SmallChange=1,LargeChange=5,AccessibleName=title};bar.ValueChanged+=(_,_)=>{set(bar.Value);label.Text=bar.Value.ToString();};panel.Controls.Add(bar);panel.Controls.Add(label);Row(title,help,panel);}
 // Sidebar clicks: the page already showing is left alone, so repeated clicks
 // do not rebuild it. Code that needs a refresh still calls ShowPage directly.
 void OpenTab(string name){if(name!=current)ShowPage(name);}
 void ShowPage(string name){
  current=name;page.SuspendLayout();foreach(Control c in page.Controls.Cast<Control>().ToArray())c.Dispose();page.Controls.Clear();page.AutoScrollPosition=Point.Empty;
  foreach(var (n,b) in navigation){b.BackColor=n==name?Theme.Surface:Theme.Rail;b.ForeColor=n==name?Theme.Gold:Theme.Muted;b.FlatAppearance.BorderColor=n==name?Theme.Line:Theme.Rail;}
  switch(name){case "Updates":UpdatesPage();break;case "Play":PlayPage();break;case "Randomizer":RandomizerPage();break;case "Game Mode":MaternalBoundPage();break;case "Display":DisplayPage();break;case "Audio":AudioPage();break;case "Gameplay":GameplayPage();break;case "Controls":ControlsPage();break;case "Achievements":AchievementsPage();break;default:ModsPage();break;}
  page.Controls.Add(new Panel {Height=32,Margin=Padding.Empty});
  page.ResumeLayout();ResizePage();page.AutoScrollPosition=Point.Empty;
 }
 bool Running=>game!=null&&!game.HasExited;
 void PlayPage(){
  Header("A new trip to Onett.","Start or resume the normal story in your selected edition. Use Randomizer for shuffled games, or Game Mode to switch editions.");var scene=new Scene(){Height=200};page.Controls.Add(scene);
  bool ready=File.Exists(Path.Combine(Settings.BaseGame,"earthbound.exe"))&&File.Exists(settings.Pak);
  if(settings.ReduxDevelopmentEnabled)page.Controls.Add(Theme.Text("MaternalBound Redux · separate story saves",10,Theme.Gold));
  var state=Theme.Text(ready?"Game data ready":"Game data missing",12,ready?Theme.Green:Theme.Error);page.Controls.Add(state);
  string msu=Directory.Exists(Path.Combine(Settings.Root,"msu"))?$"{Directory.GetFiles(Path.Combine(Settings.Root,"msu"),"*.pcm").Length} music tracks installed":"No MSU pack installed";
  page.Controls.Add(Theme.Text($"{(settings.Aspect==1?"4:3":settings.Aspect==2?"21:9":"16:9")}  ·  {settings.Width} × {settings.Height}  ·  {msu}",11,Theme.Muted));
  var play=Theme.Button(Running?"Game is running":"Play EarthBound",()=>Launch(false),true);play.Enabled=ready&&!Running&&!generating;
  var resume=Theme.Button("Resume quick save",()=>Launch(true));resume.Enabled=ready&&!Running&&!generating&&HasQuickSave();Actions(play,resume);
  if(!ready){Actions(Theme.Button("Set up from your ROM",()=>OpenSetup(false),true));page.Controls.Add(Theme.Text("Choose a clean EarthBound (USA) ROM. Companion verifies it and builds the native PC game data locally; your ROM is never copied or uploaded.",10,Theme.Muted));}
  Actions(Theme.Button("Randomized adventure",()=>ShowPage("Randomizer")));page.Controls.Add(Theme.Text("Generate a Story Shuffle, replay a seed and keep a separate adventure save.",10,Theme.Muted));
  Section("Make it your edition");Choice("Presentation preset","Select a starting point, then tune individual settings.",["Enhanced","Classic","CRT","Easygoing","Custom"],settings.PresetIndex(),i=>{if(i<4){settings.Preset(new[]{"Enhanced","Classic","CRT","Easygoing"}[i]);ShowPage("Play");Notify("Preset selected. Apply settings to save it.");}});
  page.Controls.Add(Theme.Text("F1 settings  ·  F6 save  ·  F7 load  ·  F9 pause  ·  F11 fullscreen\nF12 screenshot  ·  Tab fast-forward  ·  M soundtrack  ·  C / right stick changes field of view",10,Theme.Muted));
 }
 bool HasQuickSave()=>File.Exists(Settings.PathTo($"saves/quicksave_{settings.QuickSlot+1}.bin.0"))||File.Exists(Settings.PathTo($"saves/quicksave_{settings.QuickSlot+1}.bin.1"));
 void DisplayPage(){
  Header("Give Onett room.","Expand the scene, choose your screen size and tune the finishing effects.");
  string[] res=["1920 × 1080","2560 × 1440","3840 × 2160","3440 × 1440","1280 × 720"];
  int[] widths=[1920,2560,3840,3440,1280],heights=[1080,1440,2160,1440,720];int selected=Array.IndexOf(widths,settings.Width);if(selected<0)selected=0;
  Choice("Window resolution","Borderless fullscreen uses your monitor's current resolution.",res,selected,i=>{settings.Width=widths[i];settings.Height=heights[i];});
  Check("Cinematic letterboxing","Redux story-scene black bars. Disable to keep the scene unobstructed; timing is preserved.",settings.CinematicLetterbox,v=>settings.CinematicLetterbox=v);
  Check("Borderless fullscreen","Toggle while playing with F11.",settings.Fullscreen,v=>settings.Fullscreen=v);
  Choice("Aspect ratio","Extra scenery is rendered beyond the original frame.",["Widescreen 16:9","Classic 4:3","Ultrawide 21:9"],settings.Aspect,i=>settings.Aspect=i);
  Choice("Image rendering","Scale2x softens pixel edges; Smooth uses bilinear filtering.",["Crisp pixels","Scale2x enhanced","Smooth"],settings.Filter,i=>settings.Filter=i);
  Check("Integer scaling","Use exact pixel multiples; may add bars around the image.",settings.IntegerScale,v=>settings.IntegerScale=v);
  Check("Wide field of view","Show more world scenery. C / right stick cycles the zoom.",settings.WideFov,v=>settings.WideFov=v);
  Check("Miniature depth effect","Keep the center sharp; soften the distant screen edges.",settings.TiltShift,v=>settings.TiltShift=v);
  Check("Color grading","A warmer, richer finishing pass.",settings.ColorGrading,v=>settings.ColorGrading=v);
  Check("CRT scanlines","Add a subtle alternating-row pattern.",settings.Scanlines,v=>settings.Scanlines=v);
  Section("Shader presets");
  string shaderRoot=Path.Combine(Settings.Root,"Shaders");
  string[] shaders=Directory.Exists(shaderRoot)?Directory.GetFiles(shaderRoot,"*.slangp",SearchOption.AllDirectories).Order().ToArray():[];
  string[] shaderPaths=["",..shaders];
  if(settings.ShaderPreset.Length>0&&!shaderPaths.Contains(settings.ShaderPreset))shaderPaths=[..shaderPaths,settings.ShaderPreset];
  Choice("Finishing shader","Applied after scaling. Restart the game after changing this option.",shaderPaths.Select(p=>p.Length==0?"Off":Path.GetFileNameWithoutExtension(p)).ToArray(),Array.IndexOf(shaderPaths,settings.ShaderPreset),i=>settings.ShaderPreset=shaderPaths[i]);
  Actions(Theme.Button("Choose preset file…",()=>{using var pick=new OpenFileDialog(){Filter="Slang shader preset (*.slangp)|*.slangp",Title="Choose a shader preset"};if(pick.ShowDialog(this)==DialogResult.OK){settings.ShaderPreset=pick.FileName;ShowPage("Display");Notify("Shader selected. Apply settings, then restart the game.");}}));
  page.Controls.Add(Theme.Text("Select .slangp presets in their complete shader folder, keeping linked shaders and textures together.\nLegacy .glsl / .glslp files are not supported. Unavailable shaders fall back to ordinary rendering.",10,Theme.Muted));
  page.Controls.Add(Theme.Text("High-resolution output uses the game's original art with the selected effects.\nMenus and fixed artwork retain their designed framing.\nGame Mode also lets Redux use the original EarthBound title screen.",10,Theme.Muted));
 }
 void AudioPage(){
  Header("A bigger sound.","MSU music replaces covered tracks while the original sound effects keep playing.");
  Check("MSU soundtrack","Use the installed fan soundtrack; missing tracks fall back to SPC audio.",settings.HqAudio,v=>settings.HqAudio=v);
  Slider("Master volume","Music and sound effects.",settings.Volume,100,v=>settings.Volume=v);
  Slider("MSU music volume","Balance the upgraded soundtrack against game sound effects.",settings.MusicVolume,100,v=>settings.MusicVolume=v);
  Check("Achievement unlock sound","Play a short chime when a RetroAchievements unlock appears.",settings.AchievementSound,v=>settings.AchievementSound=v);
  Section("Installed soundtrack");page.Controls.Add(Theme.Text("EarthBound MSU-1 fan pack",15));
  int count=Directory.Exists(Path.Combine(Settings.Root,"msu"))?Directory.GetFiles(Path.Combine(Settings.Root,"msu"),"*.pcm").Length:0;
  page.Controls.Add(Theme.Text($"{count} PCM tracks · 44.1 kHz stereo\nLoop points, one-shot jingles and music fades are handled natively.",11,Theme.Muted));
  Actions(Theme.Button("Install / repair soundtrack",()=>OpenSetup(true),true),Theme.Button("Open soundtrack folder",()=>Open(Path.Combine(Settings.Root,"msu"))),Theme.Button("Soundtrack credits",()=>Open(Path.Combine(Settings.Root,"CREDITS.md"))));
  page.Controls.Add(Theme.Text("To try another MSU pack, replace the PCM files in the msu folder while the game is closed. Keep a single filename prefix in that folder.",11,Theme.Muted));
 }
 void GameplayPage(){
  Header("Less friction. More adventure.","Choose the conveniences you want. Changes apply to native game logic.");
  Choice("Sprint speed","Hold Shift or the west controller button while walking.",["Off","1.5× movement","2× movement"],settings.Sprint,i=>settings.Sprint=i);
  Check("Quick dialogue","Skip character typing delays; retain scripted scene pauses.",settings.InstantText,v=>settings.InstantText=v);
  Check("Press to finish dialogue","With Quick dialogue off, press confirm or cancel while text is typing to show the rest of the page at once.",settings.PressSkipText,v=>settings.PressSkipText=v);
  Check("Pause in the background","Pause the game and its audio while another window has focus; resume when you return.",settings.PauseUnfocused,v=>settings.PauseUnfocused=v);
  Check("Hide launcher while playing","Close this window when the game starts. F1 in the game still opens these settings; the launcher exits with the game.",settings.CloseLauncherOnPlay,v=>settings.CloseLauncherOnPlay=v);
  Check("Disable homesickness","Keep Ness focused without periodic homesickness rolls.",settings.NoHomesickness,v=>settings.NoHomesickness=v);
  Check("Disable Redux sprint stamina","Redux only: running never tires the party. Sprint speed still applies.",settings.NoReduxStamina,v=>settings.NoReduxStamina=v);
  Check("Disable Dad's reminder calls","Suppress unsolicited playtime reminders; phone saving stays available.",settings.NoDadCalls,v=>settings.NoDadCalls=v);
  Choice("Experience rewards","Future battles only. High values speed testing and change battle balance.",Enumerable.Range(1,16).Select(i=>i==1?"Original rewards":$"{i}× experience").ToArray(),settings.Exp-1,i=>settings.Exp=i+1);
  Choice("Battle money","Multiply future battle ATM deposits; shop prices and quest gifts stay unchanged.",Enumerable.Range(1,16).Select(i=>i==1?"Original rewards":$"{i}× money").ToArray(),settings.Money-1,i=>settings.Money=i+1);
  Choice("Fast-forward speed","Tap the keyboard binding to toggle. Hold the controller binding for temporary fast-forward; release for normal speed. Target depends on PC performance.",Enumerable.Range(2,15).Select(i=>$"{i}× speed{(i==3?" (original)":"")}").ToArray(),settings.FastForward-2,i=>settings.FastForward=i+2);
  Actions(Theme.Button("Fast playtest settings",()=>{settings.Exp=settings.Money=16;settings.FastForward=8;settings.Sprint=2;settings.InstantText=settings.NoHomesickness=settings.NoDadCalls=true;ShowPage("Gameplay");Notify("16× rewards and 8× Tab speed selected. Apply settings to enable.");}));
  Choice("Quick-save bank","Each bank has two crash-safe generations. F6 saves; F7 loads.",["Bank 1","Bank 2","Bank 3","Bank 4","Bank 5"],settings.QuickSlot,i=>settings.QuickSlot=i);
  Section("Playtest coverage");page.Controls.Add(Theme.Text("High rewards help reach later story content. They change combat balance.\nFast-forward advances normal game frames; it does not skip quests or grant key items.\nReduce rewards for battle-balance checks; tap Tab off to inspect glitches or audio.",11,Theme.Muted));
  Section("Built into the native engine");page.Controls.Add(Theme.Text("Save anywhere · Separate key-item storage · Party join-level fixes\nController hotplug · Left-stick movement · Fast-forward · Screenshot capture",11,Theme.Muted));
 }
 void ControlsPage(){
  Header("Your hands. Your controls.","Select a keyboard or controller binding, then press the input you want to use.");
  string[] actions=["Command menu / confirm","Cancel / status","Town map","Sprint","Talk / interact / confirm","Bicycle bell","Start / title confirm","Select / status","Move up","Move down","Move left","Move right","Fast-forward (controller: hold)","Quick save","Load quick save","Fullscreen","Pause","Screenshot","Show FPS","Open PC settings","Cycle field of view","Toggle MSU-1 soundtrack"];
  var grid=new DataGridView(){Height=400,BackgroundColor=Theme.Canvas,BorderStyle=BorderStyle.None,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,ReadOnly=true,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.CellSelect,MultiSelect=false,Font=Theme.Font(10),EnableHeadersVisualStyles=false,AccessibleName="Input bindings"};
  grid.DefaultCellStyle.BackColor=Theme.Canvas;grid.DefaultCellStyle.ForeColor=Theme.Ink;grid.DefaultCellStyle.SelectionBackColor=Theme.Surface;grid.DefaultCellStyle.SelectionForeColor=Theme.Gold;grid.DefaultCellStyle.Padding=new Padding(7,4,7,4);grid.GridColor=Theme.Line;grid.RowTemplate.Height=32;grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells;grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
  grid.ColumnHeadersDefaultCellStyle.BackColor=Theme.Rail;grid.ColumnHeadersDefaultCellStyle.ForeColor=Theme.Muted;grid.ColumnHeadersHeight=36;
  grid.Columns.Add("action","Action");grid.Columns.Add(new DataGridViewButtonColumn(){Name="key",HeaderText="Keyboard",FlatStyle=FlatStyle.Flat});grid.Columns.Add(new DataGridViewButtonColumn(){Name="pad",HeaderText="Controller",FlatStyle=FlatStyle.Flat});
  for(int i=0;i<actions.Length;i++)grid.Rows.Add(actions[i],Input.KeyName(settings.Keys[i]),Input.ButtonName(settings.Buttons[i]));
  void Bind(int row,int col){if(row<0||col<1)return;using var dialog=new BindForm(actions[row],col==2);if(dialog.ShowDialog(this)!=DialogResult.OK)return;if(col==1)settings.Keys[row]=dialog.Value;else settings.Buttons[row]=dialog.Value;grid.Rows[row].Cells[col].Value=col==1?Input.KeyName(dialog.Value):Input.ButtonName(dialog.Value);Notify("Binding changed. Apply settings to save it.");}
  grid.CellContentClick+=(_,e)=>Bind(e.RowIndex,e.ColumnIndex);grid.KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Enter&&grid.CurrentCell!=null){e.Handled=true;Bind(grid.CurrentCell.RowIndex,grid.CurrentCell.ColumnIndex);}};page.Controls.Add(grid);
  Actions(Theme.Button("Reset bindings",()=>{var d=new Settings();settings.Keys=d.Keys;settings.Buttons=d.Buttons;ShowPage("Controls");Notify("Default bindings selected. Apply settings to save.");}));
  Slider("Left-stick deadzone","Percentage of travel before a direction registers.",settings.Deadzone*100/32767,90,v=>settings.Deadzone=Math.Clamp(v*32767/100,2000,30000));
  Check("Nintendo face labels","Swap south/east and west/north after applying bindings.",settings.NintendoFaceLabels,v=>settings.NintendoFaceLabels=v);
  page.Controls.Add(Theme.Text("By default: south talks, east cancels, north opens the map, west sprints.\nThe left stick moves independently of the D-pad bindings.\nBind Fast-forward to L2/LT or R2/RT to speed up only while held. Choose the speed under Gameplay.",10,Theme.Muted));
 }
 void ModsPage(){
  Header("Make room for the extras.","Import or export settings profiles, select compatible native game data, and back up or restore your story saves. Randomizer manages seed saves.");
  Section("Native mod profiles");page.Controls.Add(Theme.Text("Profiles combine supported gameplay and visual options. Import .ebmod.json files to apply them without rebuilding the game.",11,Theme.Muted));
  Actions(Theme.Button("Import mod profile",ImportMod),Theme.Button("Export current profile",ExportMod));
  Section("Community translations");
  page.Controls.Add(Theme.Text("Import a compatible .ebtranslation.json from its author. Translations use separate saves; Story Shuffle and RetroAchievements are unavailable. No complete translation is bundled.",10,Theme.Muted));
  Actions(Theme.Button("Import / select translation",ImportTranslation));
  Section("Game art and data");page.Controls.Add(Theme.Text(string.IsNullOrEmpty(settings.AssetPack)?"Using your original ROM's extracted assets.":"Using asset pack: "+Path.GetFileName(settings.AssetPack),11,Theme.Muted));
  Actions(Theme.Button("Choose native .pak",ChoosePak),Theme.Button("Use original assets",()=>{if(Running||generating){Notify("Close the game before changing its data profile.",true);return;}settings.AssetPack="";settings.ReduxDevelopmentEnabled=false;ShowPage(current);Notify("Original assets selected. Apply to save.");}));
  page.Controls.Add(Theme.Text("A pack must match this native engine's asset layout. Use Game Mode to build or select the MaternalBound Redux edition. ROM patches (.IPS / .BPS) cannot be loaded here; their instruction changes need native code ports. The research notes track conversion coverage.",10,Theme.Muted));
  Section("Saves and recovery");Actions(Theme.Button("Back up saves now",()=>BackupSession(Settings.Game)),Theme.Button("Open save folder",()=>Open(Settings.PathTo("saves"))));
  Actions(Theme.Button("Restore save backup",()=>RestoreSession(Settings.Game)));
  Actions(Theme.Button("Open backups",()=>Open(Path.Combine(Settings.User,"Backups"))),Theme.Button("Read research notes",()=>Open(Path.Combine(Settings.Root,"RESEARCH.md"))));
  page.Controls.Add(Theme.Text("A dated backup is made before every session. Quick saves are build-specific; normal in-game saves are kept separately. Copies of older backups stay available.",10,Theme.Muted));
 }
 void Try(Action action){try{action();}catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or JsonException or ArgumentException or System.ComponentModel.Win32Exception){Notify(e.Message,true);}}
 void Open(string path){Try(()=>{if(!File.Exists(path)&&!Directory.Exists(path))throw new IOException("This file is not available yet: "+Path.GetFileName(path));Process.Start(new ProcessStartInfo(path){UseShellExecute=true});});}
 void OpenSetup(bool soundtrackOnly){if(Running){Notify("Close the game before running setup.",true);return;}using var dialog=new SetupForm(soundtrackOnly);dialog.ShowDialog(this);if(dialog.Completed){settings=Settings.Load();ShowPage(soundtrackOnly?"Audio":"Play");Notify("Setup complete. Your native PC edition is ready.");}}
 void OpenReduxSetup(){if(Running||generating)return;using var dialog=new SetupForm(reduxDevelopment:true);dialog.ShowDialog(this);if(dialog.Completed)Try(()=>{ReduxProfileService.Select(settings);ShowPage("Play");Notify("MaternalBound Redux selected. Its story saves remain separate.");});}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool AllowSetForegroundWindow(int processId);
 void LetGameForeground(){try{if(Running)AllowSetForegroundWindow(game!.Id);}catch(InvalidOperationException){}}
 void Apply(){Try(()=>{settings.Save();if(Running){LetGameForeground();File.WriteAllText(Settings.PathTo("settings.applied"),"apply");settingsRequested=false;Notify("Settings applied. Game resumed.");}else Notify("Settings saved. Ready for your next session.");});}
 void Resume(){LetGameForeground();File.WriteAllText(Settings.PathTo("settings.applied"),"resume");settingsRequested=false;}
 internal void LaunchDirect(bool redux,IReadOnlyList<string>? testArguments=null){
  if(!SetupService.DataReady)throw new IOException("Set up Original once in EarthBound Companion before using this shortcut.");
  if(redux){if(!ReduxProfileService.Ready)throw new IOException("Build MaternalBound Redux once under Game Mode in EarthBound Companion before using this shortcut.");ReduxProfileService.Select(settings);}
  else{settings.AssetPack="";settings.ReduxDevelopmentEnabled=false;settings.Save();}
  game=GameLaunch.Start(settings,false,null,testArguments);directLaunch=true;
 }
 void Launch(bool resume,SeedRecord? seed=null){Try(()=>{
  if(Running||generating)return;
  try {game=GameLaunch.Start(settings,resume,seed);activeSeed=seed;}
  catch{Settings.SessionDirectory=null;activeSeed=null;throw;}
  Notify(seed==null?"Game running. F1 opens these settings; F9 pauses.":$"Story Shuffle running: {seed.Seed}. F1 opens settings; saves stay with this seed.");ShowPage(seed==null?"Play":"Randomizer");
  if(settings.CloseLauncherOnPlay){directLaunch=true;Hide();}
 });}
 void ImportMod(){using var d=new OpenFileDialog(){Filter="EarthBound profiles (*.ebmod.json)|*.ebmod.json|JSON files (*.json)|*.json"};if(d.ShowDialog(this)!=DialogResult.OK)return;Try(()=>{settings.ImportProfile(d.FileName);ShowPage(current);Notify("Profile imported. Apply settings to enable it.");});}
 void ExportMod(){using var d=new SaveFileDialog(){Filter="EarthBound profile|*.ebmod.json",FileName="My EarthBound.ebmod.json"};if(d.ShowDialog(this)!=DialogResult.OK)return;Try(()=>{var mod=new ModProfile(){Name="My EarthBound",Description="Native visual and gameplay profile"};foreach(string k in new[]{"Filter","Aspect","Scanlines","TiltShift","WideFov","ColorGrading","OriginalTitleScreen","HqAudio","Sprint","InstantText","NoHomesickness","NoDadCalls","Exp","Money","FastForward","IntegerScale"})mod.Options[k]=JsonSerializer.SerializeToElement(typeof(Settings).GetProperty(k)!.GetValue(settings));File.WriteAllText(d.FileName,JsonSerializer.Serialize(mod,Settings.JsonOptions));Notify("Profile exported.");});}
 void ImportTranslation(){if(Running||generating){Notify("Close the game before changing its translation.",true);return;}using var d=new OpenFileDialog(){Filter="Companion translation|*.ebtranslation.json"};if(d.ShowDialog(this)!=DialogResult.OK)return;Try(()=>{string name=TranslationPacks.Import(d.FileName,settings);ShowPage(current);Notify(name+" selected with separate saves.");});}
 void ChoosePak(){if(Running||generating){Notify("Close the game before changing its data profile.",true);return;}using var d=new OpenFileDialog(){Filter="Native EarthBound asset pack|*.pak"};if(d.ShowDialog(this)!=DialogResult.OK)return;Try(()=>{string old=settings.AssetPack;settings.AssetPack=d.FileName;try{settings.ValidatePak();}catch{settings.AssetPack=old;throw;}settings.ReduxDevelopmentEnabled=false;settings.Save();ShowPage(current);Notify("Compatible pack selected with separate saves.");});}
 void Tick(object? sender,EventArgs args){
  if(captureMode){if(captureIndex<=pages.Length+4){bool bottom=captureIndex>pages.Length;string name=bottom?(captureIndex==pages.Length+4?"Display":captureIndex==pages.Length+3?"Gameplay":captureIndex==pages.Length+2?"Game Mode":"Randomizer"):pages[captureIndex%pages.Length];if(!capturePrepared){ShowPage(name);WindowState=FormWindowState.Normal;Show();Activate();Refresh();capturePrepared=true;return;}if(bottom&&!captureScrolled){page.AutoScrollPosition=new Point(0,page.VerticalScroll.Maximum);Refresh();captureScrolled=true;return;}string root=Path.GetFullPath(Path.Combine(Settings.Root,".."));var p=new ProcessStartInfo(string.IsNullOrEmpty(capturePython)?Path.Combine(root,"native-source",".venv","Scripts","python.exe"):capturePython){UseShellExecute=false,CreateNoWindow=true};p.ArgumentList.Add(string.IsNullOrEmpty(captureHelper)?Path.Combine(root,"tools","capture_owned_window.py"):captureHelper);p.ArgumentList.Add(Handle.ToInt64().ToString());p.ArgumentList.Add(Path.Combine(captureDir,$"{captureIndex}-{name.Replace(" & ","-")}{(bottom?"-bottom":"")}.png"));using var capture=Process.Start(p);capture?.WaitForExit();captureIndex++;capturePrepared=captureScrolled=false;}else{captureMode=false;Close();}return;}
  if(game!=null&&game.HasExited){int code=game.ExitCode;game.Dispose();game=null;if(directLaunch){Environment.ExitCode=code;Close();return;}settings.ReadEngine();Settings.SessionDirectory=null;activeSeed=null;ShowPage(current);Notify(code==0?"Game closed. Your saves are stored locally.":"The game stopped. See game.log in this game's session folder for details.",code!=0);}
  if(Running&&File.Exists(Settings.PathTo("settings.request"))){File.Delete(Settings.PathTo("settings.request"));settings.ReadEngine();settingsRequested=true;ShowPage("Display");Show();WindowState=FormWindowState.Normal;TopMost=true;TopMost=false;Activate();Notify("Game paused. Apply settings to resume, or press F9 in the game.");}
 }
}
// An invisible application context keeps Steam's process alive until the game
// exits. The existing form/timer opens settings only when the player requests it.
sealed class DirectGameContext : ApplicationContext {
 readonly MainForm form;
 internal DirectGameContext(MainForm form){this.form=form;_ = form.Handle;form.FormClosed+=(_,_)=>ExitThread();}
 protected override void Dispose(bool disposing){if(disposing)form.Dispose();base.Dispose(disposing);}
}
sealed class BindForm : Form {
 public int Value{get;private set;}readonly bool controller;readonly System.Windows.Forms.Timer timer=new(){Interval=25};HashSet<int> initially=[];
 public BindForm(string action,bool pad){
  AppIcon.Apply(this);
  controller=pad;Text="Bind "+action;ClientSize=new Size(540,245);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;StartPosition=FormStartPosition.CenterParent;BackColor=Theme.Canvas;ForeColor=Theme.Ink;Font=Theme.Font();KeyPreview=true;
  var panel=new FlowLayoutPanel(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(26)};Controls.Add(panel);panel.Controls.Add(Theme.Text(action,18));panel.Controls.Add(Theme.Text(pad?"Press a controller button or trigger.\nRelease any held buttons first.":"Press a key. Escape cancels.\nEach binding uses one physical key.",11,Theme.Muted));
  var buttons=new FlowLayoutPanel(){Width=480,Height=58};buttons.Controls.Add(Theme.Button("Clear binding",()=>Finish(pad?-1:0)));buttons.Controls.Add(Theme.Button("Cancel",()=>{DialogResult=DialogResult.Cancel;Close();}));panel.Controls.Add(buttons);
  initially=Input.Held().ToHashSet();timer.Tick+=(_,_)=>{if(!controller)return;var held=Input.Held();initially.IntersectWith(held);foreach(int b in held)if(!initially.Contains(b)){Finish(b);return;}};timer.Start();
  KeyDown+=(_,e)=>{if(e.KeyCode==Keys.Escape){DialogResult=DialogResult.Cancel;Close();}};FormClosed+=(_,_)=>timer.Dispose();
 }
 // Runs before the dialog's own Enter, Tab and arrow-key handling, so those keys can be bound too.
 protected override bool ProcessCmdKey(ref Message msg,Keys keyData){
  if(controller||(keyData&Keys.KeyCode)==Keys.Escape)return base.ProcessCmdKey(ref msg,keyData);
  int scan=Input.Scan(msg.LParam);if(scan>0)Finish(scan);return true;
 }
 void Finish(int value){Value=value;DialogResult=DialogResult.OK;Close();}
}
