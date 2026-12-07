# 1.0.43 / platform preview.50 - RecompLauncher Easy Setup

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you, on Windows, Linux and Mac.
- **Android:** install the matching APK over the existing app.

## What's new

- **RecompLauncher can set EarthBound Companion up for you.** In RecompLauncher's Easy Setup you pick your EarthBound (USA) ROM once. RecompLauncher checks it against the known-good dump (3,145,728 bytes, CRC32 `dc9bb451`: the same copy the launcher's own SHA-256 and RetroAchievements identify) and then builds the game data before the first Play, with no window. A wrong ROM is sent back to Easy Setup with the reason, so you can pick another. RecompLauncher runs this step again after each update; when your game data is already current it finishes at once.
- **How it works:** a new windowless option in the Windows, Linux and Mac launchers, `--recomplauncher-prepare --rom=<ROM>`, uses the launcher's own ROM check and game-data build. It does not download the soundtrack; get that from **Audio → Install / repair soundtrack** or from the Zeldix thread described in the README. MaternalBound Redux is still set up from the launcher.
- **README:** the release-history line about the old 46 offline achievements now says they were replaced by RetroAchievements in 1.0.31.

Ordinary launches are unchanged. The game is the tested 1.0.41 build.

## Verification

- `recomplauncher.json` passes RecompLauncher's current schema. The ROM's size and CRC32 come from a copy whose SHA-256 matches the launcher's recorded clean USA ROM and whose MD5 matches RetroAchievements' fingerprint.
- The packaged launcher's setup step built the game data from a clean US ROM in a scratch folder, printed progress, and on a second run reported "Already built". A wrong file was reported as `wrong-input game` with the reason; a missing ROM with nothing built failed with a plain message.
- The packaged Windows updater test passes.
