# 1.0.40 / platform preview.47 — Redux theater tickets

Fix Show tickets disappearing after purchase in MaternalBound Redux and the doorman rejecting a physical ticket. Both ticket sellers and both Keys settings are covered.

Previously hidden tickets automatically return to an available Goods slot when loading or returning to normal overworld play. If your bags are full, free a slot first. You do not need to start over or rebuild game data. With Redux's Keys option enabled, new tickets continue to appear in its Keys menu.

- **Windows:** download the Windows ZIP or use Companion's Updates page.
- **Linux/macOS:** download the matching platform archive or use Companion's Updates page.
- **Android:** install the matching APK over the existing app. Most devices use ARM64; x64 is for compatible devices/emulators. Keep your app data.
- **RecompLauncher/store:** update through RecompLauncher. The official release includes the existing Windows, Linux and Mac package names and manifest. Managed installs continue to leave updates to RecompLauncher.

Original inventory behavior, translation packs, save locations and launcher integration are unchanged.

Focused native checks passed for 12 purchase/entry combinations, recovery with full inventories, the earlier ticket-award crash, Original inventory handling and Zombie Paper delivery in both editions. The doorman movement routines were stubbed in the isolated dialogue fixture; this is not a full playthrough or physical-device gameplay claim. [Technical details and receipts](https://github.com/rages4calm/earthbound-companion/blob/main/docs/ISSUE15-TICKET-OWNERSHIP.md).

All platform build jobs passed. Packaged desktop update/restart checks preserved nine protected fixture files, both Mac signatures passed, and both Android APKs passed package/signing checks plus emulator startup. All nine public downloads and the six updater selections were verified. The four RecompLauncher/store packages retain their manifest and launch paths. This does not claim a fresh end-to-end install through the RecompLauncher client. [Release verification](https://github.com/rages4calm/earthbound-companion/blob/main/validation/release-1.0.40.json).
