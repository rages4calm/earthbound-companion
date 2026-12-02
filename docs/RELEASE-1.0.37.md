# 1.0.37 / platform preview.44 - setup on non-English Windows

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you, on Windows, Linux and Mac.
- **Android:** install the matching APK over the existing app.

## Fix

- **First-run setup works on Windows set to Japanese or another non-UTF-8 language** ([#26](https://github.com/rages4calm/earthbound-companion/issues/26)). Building the game data stopped with "'cp932' codec can't decode byte 0x94": the setup helpers read their bundled data, which is UTF-8, using the system's code page. Both helpers (`ebtools-setup` for Original and `redux-setup` for MaternalBound Redux) are rebuilt to run in Python's UTF-8 mode whatever the system language, and the data loaders now name UTF-8 explicitly. A frozen helper ignores the `PYTHONUTF8` setting, so the mode is built into the helpers themselves.

## Also

- `recomplauncher.json` states the Linux build's real minimum, glibc 2.38 (measured from the game binary), instead of 2.39.

## Verification

- A probe built with the same PyInstaller version and option reports UTF-8 mode on a cp1252 system; without the option it follows the system code page, which is how a cp932 (Japanese) system failed.
- Full Redux setup (Original game data, then the Redux build) from a clean US ROM completes with the packaged launcher and both new helpers, in an isolated data folder.
- The clean 32-patch source builds from pinned upstream; the packaged Windows updater test passes.

The game and saves are unchanged from 1.0.36.
