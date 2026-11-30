# 1.0.34 (Windows) - RecompLauncher support

## How to get it

- **Windows 1.0.28 or later:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you.
- **Linux, macOS, Android:** Windows-only release; nothing changes for the previews.

## What's new

- **RecompLauncher support.** EarthBound Companion is listed on [RecompLauncher](https://recomplauncher.com/game/earthbound-companion-2). The ZIP now carries `recomplauncher.json`, which tells RecompLauncher to start the Companion launcher (so setup, Original/Redux and settings work exactly as usual) and which files to back up: `Game/saves` and `UserData/settings.json`.
- **One updater at a time.** When RecompLauncher starts the launcher (it sets `RECOMPLAUNCHER=1`), the launcher does not check for or install updates and its Updates page says RecompLauncher keeps the copy up to date. Two updaters replacing the same folder would break RecompLauncher's version tracking. Run the ZIP yourself and the Updates page works as before.

The game, saves, RetroAchievements and settings are unchanged from 1.0.33.
