# 1.0.45 / platform preview.52 - option to turn off Redux sprint stamina

## How to get it

- **Windows 1.0.28 or later, Linux:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you on Windows and Linux.
- **Android:** install the matching APK over the existing app.
- **Mac:** there is no new Mac build this time, so Mac doesn't have this option yet. Keep using [preview.51](https://github.com/rages4calm/earthbound-companion/releases/tag/v0.5.0-ports-preview.51). The macOS files attached to the 1.0.45 release are the same preview.51 files, kept there so RecompLauncher can still install the game on a Mac.

## What's new

- **Disable Redux sprint stamina** ([issue #30](https://github.com/rages4calm/earthbound-companion/issues/30)). In the launcher, open **Gameplay** and tick **Disable Redux sprint stamina**. Running in Redux then never tires the party and they never get exhausted. You can still run, the running sprites still show, and your **Sprint speed** setting still applies. The option is off by default, so Redux plays as designed unless you choose it. It has no effect in Original, which has no stamina.

Nothing else changes: saves, other settings and RecompLauncher setup are as in 1.0.44.

## Verification

- The game's own self-tests pass: with the option on, 2,000 frames of running keep stamina full and running available, even starting from an exhausted party; with it off, the original drain and recovery timing is unchanged (945 frames to tire, 521 to recover).
- The full 37-patch native stack applies cleanly to the pinned upstream source.
- The packaged Windows updater test passes.
