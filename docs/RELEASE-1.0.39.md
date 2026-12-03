# 1.0.39 / platform preview.46 — community translation packs

Import community text/font translations without rebuilding the native runtime.

- **Windows:** Mods & saves → Import / select translation.
- **Linux, macOS, Android:** Game & setup → Import / select translation.
- **Authors:** [Language-mod guide](https://github.com/rages4calm/earthbound-companion/blob/main/docs/TRANSLATION-PACKS.md) covers finding text, editing UTF-8 source files, fonts/accents, generating a shareable delta, and testing it.

Original and MaternalBound Redux are supported, with exact base-pack checks and
separate saves. Original game data and existing saves remain untouched. Format 1
preserves asset lengths and script addresses; translations must fit the existing
text spans. No complete Spanish translation, launcher localization or arbitrary
translated-ROM support is bundled. RetroAchievements and Story Shuffle are
unavailable for translated packs.

## Updating

- RecompLauncher users: update through RecompLauncher. The main release includes
  Windows, Linux and both Mac packages with the existing manifest and launch paths.
- Standalone desktop users: use Companion's Updates page, or download your package.
- Android: install the matching APK over the existing app; keep your app data.

The RecompLauncher-managed copy continues to leave updating to RecompLauncher.
Translation data and saves are under the existing preserved `UserData` paths.

## Verification and remaining report

Windows/shared launcher builds, focused translation tests, save-isolation checks,
existing updater tests and bounded native startup checks passed during development.
Release CI rebuilt all platforms and passed packaged updater/restart checks,
Mac signatures/layout, Android signing/content and emulator startup. All nine
public downloads were verified, along with each platform's live update selection.
The [release receipt](https://github.com/rages4calm/earthbound-companion/blob/main/validation/release-1.0.39.json)
records the completed build runs, archive checks and uploaded asset checksums.

No complete translated playthrough or physical Android/Retina gameplay check is
claimed. Issue #29 (gold mine) remains open: compiled Redux progression and map
refresh checks passed without reproducing the reported blocker; the reporter's
save has been requested. This release does not claim a gold-mine fix.
