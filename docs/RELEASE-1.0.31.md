# 1.0.31 / platform preview.41 - RetroAchievements

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. This replaces the launcher too, so the new **Achievements** sign-in page appears after the launcher restarts. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** these versions have no updater. Download 1.0.31 below once and extract it over your existing folder (or into a new one). Later updates can then use **Updates**.
- **Android:** install the matching APK over the existing app. RetroAchievements is not available on Android yet.

## RetroAchievements

- **Earn the official EarthBound set.** Choose **Achievements** in the launcher, sign in with your [retroachievements.org](https://retroachievements.org) account, and play Original EarthBound. The main set and its Camera Shy, Rare Drops and Low Level Run subsets load together: 163 achievements.
- **Casual mode.** RetroAchievements records unlocks from PC ports as Casual. Hardcore is not available.
- **Original only.** MaternalBound Redux, Story Shuffle seeds and custom asset packs have no matching set, so achievements stay off there. Android cannot connect yet.
- **Your password is not stored.** It is sent once to retroachievements.org to get a sign-in token; only the username and token are kept. **Sign out** removes them.
- **Replaces the built-in achievements.** The earlier 46 local achievements and the in-game Achievements list are retired. Their progress files are left untouched in `UserData/Achievements`.

The set reads the SNES game's memory. This port presents a virtual SNES memory built from its own state: save data keeps the original layout, other values are translated, and a few moments the set detects through the SNES CPU stack or screen registers are recorded at the same point in the port's code. The official [rcheevos](https://github.com/RetroAchievements/rcheevos) library (v12.5.0, MIT) evaluates the set as an emulator would. Details: [RETROACHIEVEMENTS.md](RETROACHIEVEMENTS.md).

## Fixes

- **Crash during dialogue word-wrap.** The text buffer was defined with 4-byte alignment but declared without one, so optimised code used 16-byte aligned stores on it and crashed whenever the linker placed it off a 16-byte boundary. It affected 1.0.30 and earlier, mostly with Quick dialogue off.
- **Music track without an audio device.** The current track is now recorded even when no audio device opens, so scenes and achievements that depend on it still work.
- **Crash log on Windows.** If the game crashes, `game.log` now records the exception and a stack trace for bug reports.

## Verification

- A ROM-free selftest checks the address translation byte by byte (run by the existing launcher contract check and CI).
- The live set (all 163 official achievements) parses and loads; every memory address it and its rich presence read is translated.
- With the owner's account in spectator mode (nothing submitted): sign-in, game identification (EarthBound, game 264) and all four sets loading, with every achievement active.
- 32 story-checkpoint saves load with no crashes and no false unlocks; translated values match the set authors' code notes (for example, Dr. Saturn's room).
- A real unlock, "These Are Free, Right?", fired at the moment Ness ate a Jar of hot sauce.
- The clean 29-patch source builds from pinned upstream with and without rcheevos, and every input pattern that crashed 1.0.30 runs clean.

Only one achievement was driven to an actual unlock; the rest rely on the translation checks above. Linux and macOS use libcurl and were built and tested by CI only. This is bounded verification, not a playthrough of every achievement.
