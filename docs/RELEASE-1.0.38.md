# 1.0.38 / platform preview.45 - Retina and display size on Mac

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you, on Windows, Linux and Mac.
- **Android:** install the matching APK over the existing app.

## Fixes

- **Sharp on Retina Macs.** The game window was not marked high-DPI, so macOS gave the game half the panel's pixels and upscaled the picture, which looked soft. It now renders at the panel's full resolution. Framing and widescreen are unchanged: they follow the screen's shape, not its pixel count.
- **The Linux/Mac launcher knows your display.** It used a fixed 1920 × 1080 window size, larger than most laptop screens, especially on a Mac where window sizes are in points (a 14-inch MacBook Pro is about 1512 × 982). On first start it now uses your display's size, the **Display** page shows it, and **Match this display** sets the window size from it at any time. Fullscreen, the default, always uses the whole display.

Windows is unchanged apart from the version number.

## Verification

- The game sizes everything from the renderer's pixel output and frames by its aspect ratio, so a full-resolution Retina output changes sharpness only.
- On Windows the portable launcher's Display page read this PC's 1920 × 1080 display and offered Match this display; macOS divides by the screen's backing scale (Avalonia reports pixels and a scaling factor), giving the points the game window uses.
- Mac builds compile and pass their launcher checks on GitHub's macOS machines; how the game looks on a Retina panel has not been checked by us on real hardware.
