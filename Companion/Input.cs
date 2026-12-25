using System.Runtime.InteropServices;
namespace EarthBoundCompanion;
static class Input {
 [DllImport("kernel32",CharSet=CharSet.Unicode)]static extern bool SetDllDirectory(string path);
 [DllImport("SDL2.dll")]static extern int SDL_Init(uint flags);
 [DllImport("SDL2.dll")]static extern int SDL_NumJoysticks();
 [DllImport("SDL2.dll")]static extern int SDL_IsGameController(int index);
 [DllImport("SDL2.dll")]static extern IntPtr SDL_GameControllerOpen(int index);
 [DllImport("SDL2.dll")]static extern int SDL_GameControllerGetAttached(IntPtr controller);
 [DllImport("SDL2.dll")]static extern void SDL_GameControllerClose(IntPtr controller);
 [DllImport("SDL2.dll")]static extern byte SDL_GameControllerGetButton(IntPtr controller,int button);
 [DllImport("SDL2.dll")]static extern short SDL_GameControllerGetAxis(IntPtr controller,int axis);
 [DllImport("SDL2.dll")]static extern void SDL_GameControllerUpdate();
 [DllImport("SDL2.dll")]static extern int SDL_GetScancodeFromKey(int key);
 [DllImport("SDL2.dll")]static extern IntPtr SDL_GetScancodeName(int scan);
 [DllImport("SDL2.dll")]static extern void SDL_Quit();
 static IntPtr controller;
 public static bool Ready{get;private set;}
 public static void Init(){SetDllDirectory(Settings.Game);try{Ready=SDL_Init(0x2000)==0;}catch(DllNotFoundException){Ready=false;}}
 public static int[] Held(){
  if(!Ready)return [];SDL_GameControllerUpdate();
  if(controller!=IntPtr.Zero&&SDL_GameControllerGetAttached(controller)==0){SDL_GameControllerClose(controller);controller=IntPtr.Zero;}
  if(controller==IntPtr.Zero)for(int i=0;i<SDL_NumJoysticks();i++)if(SDL_IsGameController(i)!=0){controller=SDL_GameControllerOpen(i);break;}
  if(controller==IntPtr.Zero)return [];List<int> held=[];
  for(int i=0;i<15;i++)if(SDL_GameControllerGetButton(controller,i)!=0)held.Add(i);
  if(SDL_GameControllerGetAxis(controller,4)>16000)held.Add(15);if(SDL_GameControllerGetAxis(controller,5)>16000)held.Add(16);return held.ToArray();
 }
 public static string KeyName(int code)=>code==0?"Unbound":Label(code) is string label?label:Ready?Marshal.PtrToStringUTF8(SDL_GetScancodeName(code))??$"Key {code}":$"Key {code}";
 public static string ButtonName(int code)=>code<0?"Unbound":new[]{"South / A / Cross","East / B / Circle","West / X / Square","North / Y / Triangle","View / Select","Guide","Start / Menu","Left stick","Right stick","Left shoulder","Right shoulder","D-pad up","D-pad down","D-pad left","D-pad right","Left trigger","Right trigger"}[Math.Clamp(code,0,16)];
 // SDL scancodes by hardware scan code: the game reads key positions, so a binding must not
 // depend on the letter the active keyboard layout prints there (QWERTZ, AZERTY).
 static readonly byte[] Physical=[
  0,41,30,31,32,33,34,35,36,37,38,39,45,46,42,43,20,26,8,21,23,28,24,12,18,19,47,48,40,224,4,22,
  7,9,10,11,13,14,15,51,52,53,225,49,29,27,6,25,5,17,16,54,55,56,229,85,226,44,57,58,59,60,61,62,
  63,64,65,66,67,72,71,95,96,97,86,92,93,94,87,89,90,91,98,99,0,0,100,68,69];
 static readonly Dictionary<int,int> Extended=new(){[28]=88,[29]=228,[53]=84,[55]=70,[56]=230,[69]=83,[71]=74,[72]=82,[73]=75,[75]=80,[77]=79,[79]=77,[80]=81,[81]=78,[82]=73,[83]=76,[91]=227,[92]=231,[93]=101};
 /// <summary>SDL scancode of the key in a WM_KEYDOWN message's lParam, or 0.</summary>
 public static int Scan(IntPtr keyData){int hardware=(int)((long)keyData>>16&0xff);return ((long)keyData>>24&1)!=0?Extended.GetValueOrDefault(hardware):hardware<Physical.Length?Physical[hardware]:0;}
 [DllImport("user32")]static extern uint MapVirtualKeyW(uint code,uint kind);
 // Letters, digits and punctuation: what the active layout prints on that key.
 static string? Label(int code){
  if(code is not(>=4 and <=39 or >=45 and <=56 or 100))return null;
  uint key=MapVirtualKeyW((uint)Array.IndexOf(Physical,(byte)code),1);char c=(char)(MapVirtualKeyW(key,2)&0xffff);
  return c>32?c.ToString():null;
 }
 public static void Quit(){if(controller!=IntPtr.Zero)SDL_GameControllerClose(controller);if(Ready)SDL_Quit();}
}
