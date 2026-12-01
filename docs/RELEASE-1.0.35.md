# 1.0.35 (Windows) - RecompLauncher fixes

## How to get it

- **Windows 1.0.28 or later:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you.
- **Linux, macOS, Android:** Windows-only release; nothing changes for the previews.

## Fixes

- **RecompLauncher now backs up every save.** MaternalBound Redux and Story Shuffle keep their saves inside `UserData` (under `ContentProfiles` and `Seeds`), not in `Game/saves`, so 1.0.34's backups missed them. `recomplauncher.json` now lists the whole `UserData` folder; RecompLauncher already leaves out ZIPs, logs, programs, screenshots and anything over 64 MB.
- **The updater stays off in a RecompLauncher folder opened by hand.** RecompLauncher only marks the launcher as managed when it starts it. A folder it installed also has a `recompdata` folder, so the launcher now treats that as managed too: no update check, and the Updates page says RecompLauncher keeps the copy up to date. Ordinary installs never have that folder and are unchanged.

## Verification

- `recomplauncher.json` passes RecompLauncher's schema.
- Portable updater tests: 38 checks pass, including the new RecompLauncher cases (variable, `recompdata` folder, refused install).
- The launcher opened by hand in a copy with a `recompdata` folder shows only the RecompLauncher note; without it, the Updates page is unchanged. The packaged Windows updater test passes locally.

The game is unchanged from 1.0.34.
