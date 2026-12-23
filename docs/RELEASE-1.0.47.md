# 1.0.47 / platform preview.54 - Redux cinematic bars and the Tiny ruby

## How to get it

- **Windows 1.0.28 or later, Linux:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you on Windows and Linux.
- **Android:** install the matching APK over the existing app.
- **Mac:** there is no new Mac build this time. Keep using [preview.53](https://github.com/rages4calm/earthbound-companion/releases/tag/v0.5.0-ports-preview.53). The macOS files attached to the 1.0.47 release are the same preview.53 files, kept there so RecompLauncher can still install the game on a Mac.

These fixes are in the game itself, so they need no new Redux game data. If you skipped that step in 1.0.46, it is still worth doing for Shadow's newest story: **Game Mode**, then **Update Redux game data** on Windows, or **Game & setup**, then **Set up Redux from ROM** on Linux, Mac and Android.

## What's fixed in Redux

- **Black cinematic bars** no longer slide in twice, or flash in and out, in eight scenes: Dr. Andonuts, two with Paula's dad (Mr. Jones), Venus, Lier X. Agerate after the ending, Mr. Fork, Paula in the cabin when everyone's bags are full, and the Star Master with the Hawk eye.
- **The Tiny ruby** works from the Key Items menu on the museum guard in Summers. It used to say "Ness could not use the Tiny ruby very well"; now Poo uses it when he is in the party.

Original EarthBound is unchanged.

Thanks to PSI David for filming these scenes. hanming fixed the same bar scenes for the ROM hack, and we have sent ShadowOne333 the Tiny ruby fix for it.

## Verification

- All eight scenes were run in 1.0.46 and in this version on Windows. The old one showed the problem each time, the new one did not.
- The Tiny ruby was used on the guard in both versions, and in Shadow's own ROM hack in an emulator with the matching fix.
- The game's own key item, Redux script and quick save self-tests pass.
- Linux and Android use the same game code, but were not played on real devices.
