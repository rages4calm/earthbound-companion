# RetroAchievements

EarthBound Companion earns the official [EarthBound set on RetroAchievements](https://retroachievements.org/game/264) while you play Original EarthBound. It replaces the earlier built-in achievement list.

RetroAchievements support powered by RetroAchievements (retroachievements.org).

## Turning it on

1. Open EarthBound Companion and choose **Achievements** in the sidebar (Linux/macOS: the **Achievements** section).
2. Sign in with your [retroachievements.org](https://retroachievements.org) username and password. No account yet? Use **Create an account**.
3. Play Original EarthBound. A pop-up confirms the sign-in and shows how many achievements you have, and each unlock appears the same way.

Your password is sent once, over HTTPS, to retroachievements.org to get a sign-in token. Only your username and that token are stored on this computer. **Sign out** removes them.

## What to expect

- **Original EarthBound only.** RetroAchievements identifies the game by the clean US ROM that setup already requires. MaternalBound Redux, Story Shuffle seeds and custom asset packs are different games as far as the set is concerned, so achievements stay off there.
- **Casual mode.** RetroAchievements records unlocks from PC ports as Casual (softcore). Hardcore is not available.
- **Internet needed.** Unlocks are sent as they happen. If the connection drops briefly, they are retried; a pop-up says when you are offline and when they have been sent.
- **Quick saves.** Loading a quick save (F7) restarts any achievement that was partway through, from the loaded moment, as RetroAchievements requires.
- **Android.** The Android preview cannot connect to RetroAchievements yet.

## How it works

The RetroAchievements set watches the SNES game's memory. This port runs EarthBound as native code rather than in an emulator, so the game presents a virtual SNES memory built from its own state: the save data keeps the original layout, other values are translated, and a few moments the set detects through the SNES CPU stack are recorded by the port's own code at the same point in the game. The official [rcheevos](https://github.com/RetroAchievements/rcheevos) library (MIT licence) evaluates the set exactly as an emulator would.

## Earlier built-in achievements

The previous 46 local achievements are retired. Their progress files were left untouched in `UserData/Achievements` but are no longer read.
