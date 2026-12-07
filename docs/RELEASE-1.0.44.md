# 1.0.44 / platform preview.51 - For Sale Sign buyers

## How to get it

- **Windows 1.0.28 or later, Linux, macOS:** open the launcher, choose **Updates**, then **Install update**. Saves, settings and game data are kept.
- **Windows 1.0.27 or older:** download this release once and extract it over your existing folder.
- **Installed through RecompLauncher:** RecompLauncher installs this update for you, on Windows, Linux and Mac.
- **Android:** install the matching APK over the existing app.

## What's fixed

- **For Sale Sign buyers make their offer again.** After you used the For Sale Sign, the buyer walked up, said nothing and left. Escargo Express then said it couldn't come because someone was already on the way. The game was sending each buyer to the wrong line of dialogue: the sign's own "a customer is coming" line instead of the buyer's text. The buyer's text is what starts the offer to buy and marks that buyer as finished. The same mix-up affected the message for a buyer who gives up. Both now use the original game's text.
- **Saves that are already stuck:** the save still remembers a buyer as on the way, which is why Escargo Express refuses. With this update, that flag is cleared properly whenever a buyer arrives or gives up. The emulator round-trip some players used also still works. We haven't yet tested an already-stuck save directly, so please report it if Escargo Express keeps refusing after a buyer has come and gone.

This was a bug in the upstream port, so it affected Windows, Linux, macOS and Android alike. Nothing else changes: RecompLauncher setup, saves and settings are as in 1.0.43.

## Verification

- Every corrected text address was checked against the original ROM: each buyer's entry clears that buyer's delivery flag and calls the offer-to-buy conversation, and the give-up entry clears all four buyers' flags.
- In scripted runs of the patched game, using the sign calls a buyer as before, and a buyer who cannot reach you retries and gives up exactly as in 1.0.43.
- The packaged Windows updater test passes.
