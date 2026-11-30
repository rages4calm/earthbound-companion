# 1.0.33 (Windows) - file-menu Copy

## How to get it

- **Windows 1.0.28 or later:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder; later updates can use **Updates**.
- **Linux, macOS, Android:** this is a Windows-only release. The fix arrives with the next platform preview.

## Fix

- **Copy on the file menu copies the save** ([#25](https://github.com/rages4calm/earthbound-companion/issues/25)). Copy was never implemented in the port: choosing it only closed the menu, and picking an empty slot afterwards started a new game. It now works as on the SNES: "Copy to where?" lists the free slots, the chosen slot receives an exact copy of the save (both stored copies, so Redux six-letter names and food are kept), and B returns to Continue / Copy / Delete / Set Up. Copy is only offered when a slot is free, as before.

## Verification

- Original: slot 1 copied to slot 3; slot 3 is byte-identical to slot 1, slot 2 untouched, and the file list shows the copy.
- MaternalBound Redux: with only slot 2 free the box lists just "2:"; B returns to the file's menu; Copy again fills slot 2 with a byte-identical copy.
- The clean 31-patch source matches pinned upstream plus patches exactly; ROM-free selftests pass; the packaged Windows updater test passes locally.

Saves, RetroAchievements and settings are otherwise unchanged from 1.0.32.
