# 1.0.48 / platform preview.55 - newest Redux and launcher fixes

## How to get it

- **Windows 1.0.28 or later, Linux:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you on Windows and Linux.
- **Android:** install the matching APK over the existing app.
- **Mac:** there is no new Mac build this time. Keep using [preview.53](https://github.com/rages4calm/earthbound-companion/releases/tag/v0.5.0-ports-preview.53). The macOS files attached to the 1.0.48 release are the same preview.53 files, kept there so RecompLauncher can still install the game on a Mac.

## Redux players: one more step

The Redux changes are in its game data, so update that too:

- **Windows:** **Game Mode**, then **Update Redux game data**.
- **Linux and Android:** **Game & setup**, then **Set up Redux from ROM**.

You need your own clean USA ROM, as before. Phone saves are kept, and existing Story Shuffle seeds and translations keep working. A quick save made while walking brings your progress and position along. One made in a menu, a conversation or a battle can't be loaded after the update, so load it and save by phone **before** you update.

## What's new in Redux

- **ShadowOne333's current version**, which now includes the fixes we sent him.
- **Black cinematic bars** open and close properly in the scenes with Venus, Mr. Fork, Lier X. Agerate after the ending, and Paula in the cabin when everyone's bags are full. In 1.0.47 they no longer flashed there, but they were missing.
- **The Tiny ruby** can also be used by Ness, Paula and Jeff.

## Launcher fixes, all by g8x0

- **Controls:** the key you press is the key that gets bound, on any keyboard layout. Enter, Tab, the arrow keys and Right Shift work too.
- **Moved or renamed game folder:** Redux and translations are found again instead of "Game data missing".
- **Use original assets** also turns Redux off, so achievements work again.
- **Presets** are named correctly when "Disable Redux sprint stamina" was on.
- **Story Shuffle:** settings you change while playing a seed are no longer lost.
- **MSU soundtrack** plays when the folder name has letters like ü or é.
- **A failed update** is reported once, not at every start.
- **Export current profile** now includes the letterbox and stamina options.

Original EarthBound itself is unchanged.

Thank you to g8x0 for the launcher fixes, ShadowOne333 for MaternalBound Redux, hanming for the bar fixes in it, and PSI David for filming the scenes.

## Verification

- All ten changed scenes were run with the old and new Redux data on Windows; the bars open and close cleanly in each.
- The Tiny ruby was used on the museum guard in Summers.
- Phone saves, quick saves, seeds and translations were carried through the Redux update from 1.0.46/1.0.47 data and from older data.
- g8x0's fixes have their own checks, and those pass. A real foreign keyboard was not available to try.
- Linux and Android use the same game code, but were not played on real devices.
