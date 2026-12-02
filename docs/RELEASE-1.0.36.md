# 1.0.36 / platform preview.43 - RecompLauncher on Linux and Mac

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you, now on Windows, Linux and Mac.
- **Android:** install the matching APK over the existing app.

## What's new

- **RecompLauncher can install the Linux and Mac builds.** RecompLauncher installs only from a project's latest full release, and on a Mac only from a `.zip`, so it could only see the Windows build. Each full release now also carries `EarthBound-Companion-Linux-x64.tar.gz`, `EarthBound-Companion-macOS-arm64.zip` and `EarthBound-Companion-macOS-x64.zip`, built from the same commit as this platform preview. The preview downloads and the launcher's own update channel are unchanged and ignore these files.
- **`recomplauncher.json` covers every system.** It starts the Windows, Linux or Mac launcher, backs up the preview data folder on Linux and Mac (`~/.local/share` and `~/Library/Application Support`, `EarthBoundCompanionPreview`), and names the oldest supported Linux (glibc 2.39) and macOS (12).
- **One updater at a time on Linux and Mac too.** When RecompLauncher manages the Linux or Mac launcher, its Updates page says RecompLauncher keeps the copy up to date and it never checks or installs updates itself. On a Mac this includes an app bundle sitting beside RecompLauncher's `recompdata` folder.

## Verification

- `recomplauncher.json` passes RecompLauncher's schema; portable updater tests pass (40 checks, including the Mac bundle cases).
- The Mac zips are unpacked again on the Mac build machines and their signatures re-verified; the Linux package lists `recomplauncher.json` at its top.
- The packaged Windows updater test passes.

The game and saves are unchanged from 1.0.35.
