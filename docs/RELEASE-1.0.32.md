# 1.0.32 / platform preview.42 - dialogue layout and stability

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder; later updates can use **Updates**.
- **Android:** install the matching APK over the existing app.

## Fixes

- **Talk to / Check no longer hides half the command menu.** The command menu was widened for Keys, Save, Set Up and Quit, so the dialogue box opened on top of its right column. The menu, money and HP/PP windows now close when a conversation starts, as in the original game; they closed afterwards anyway.
- **Clicking the launcher tab you are already on no longer reloads it.** Repeated clicks rebuilt the whole page and caused a short stall each time.
- **Window-object leak when the game runs without a window.** In headless or hidden-window runs (used by automated checks, never by normal play), SDL's RawInput controller support created Windows window-manager objects about 250 times a second until the process reached the 10,000 limit, which can destabilise the desktop. Controllers are now left off in that mode. Normal play with a window was measured flat and is unchanged.

## Verification

- Window objects over 20 seconds after the fix: headless and hidden-window runs stay at 7 (previously over 1,500 within 6 seconds); a real window stays at 28–32, as before.
- Talk to on the Fourside checkpoint save shows the dialogue box with no menu behind it.
- Launcher: a second click on the current tab leaves the page untouched (it was rebuilt before).
- The clean 30-patch source builds from pinned upstream and passes the ROM-free selftests; the packaged Windows updater test passes locally.

This is a bounded maintenance release; RetroAchievements and saves are unchanged from 1.0.31.
