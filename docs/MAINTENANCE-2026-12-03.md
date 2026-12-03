# December 3: translation support and gold-mine investigation

Base reviewed: `6212244`, Windows 1.0.38 / platform preview.45. The current
33-patch native tree, RetroAchievements integration, updater, setup fixes and
RecompLauncher packaging were reviewed before changing the launcher.

## Issue 28: community translation path

The owner explicitly requested implementation. Windows and the shared portable
UI now import `.ebtranslation.json` text/font deltas targeting an audited Original
or Redux base. The author tool provides `find`, `edit`, `extract` and `create`;
the [language-mod guide](TRANSLATION-PACKS.md) documents the format and limits.
No complete Spanish translation, launcher localization, arbitrary ROM patch
compatibility, script relocation or translated item/enemy name tables are claimed.

Checks on this change:

- Windows launcher and portable core/UI builds: passed, no warnings/errors.
- Five ROM-free author-tool tests: passed.
- Private Original/Redux integration fixture: passed exact reconstruction,
  base/output/source-byte hash rejection, unsupported asset/range/overlap
  rejection, import/reimport, cold selection, independent saves, unchanged donor
  packs, and RA/Story Shuffle exclusion.
- Both generated translation packs started the native runtime for three headless
  frames. This is startup coverage, not a translated scene or full playthrough.
- Portable settings/recovery tests and all 40 existing updater checks: passed.
- Maintained native build and launcher/input/audio contract: passed.

Initial startup attempts incorrectly supplied `--ra-offline` without its required
JSON argument and failed. Corrected invocations used `--no-achievements` and
passed; those failed attempts are not gameplay failures.

No physical Android, Linux or Mac gameplay was exercised in this task.

## Issue 29: gold mine

The exact reported Android save is still needed. A comment requests it and asks
whether the miner accepted the food and whether the manager had already been
visited. No speculative progression repair is included.

`scripts/check_gold_mine.py` runs the actual compiled Redux scripts with supplied
menu choices and accelerated text waits. Six cases cover three donors and both
event orders. The delayed route runs its compiled Fourside activation script.
The fixture also reloads the desert tileset with flag 174 off/on/off and confirms
that mine graphics and collision change, then restore. All passed. It does not
walk the complete world route, test an Android device, or reproduce the reporter's
saved state. Issue 29 must stay open until the blocking condition is understood.

The native gameplay implementation and assets were not changed.

## RecompLauncher / store preservation

`recomplauncher.json`, startup filenames/arguments, updater ownership detection,
and release asset names are unchanged. Integration tests confirm
`RECOMPLAUNCHER=1`, install-root `recompdata`, and the Mac app/sibling marker still
identify managed installations. Translation data and saves are under `UserData`,
already covered by the manifest's save preservation rules. No owner installation,
personal save, ROM or installed donor pack was modified.

The initial change was source-only; 1.0.39 / preview.46 packages the importer and
author guide. Apple Silicon release CI uses the macOS 26 runner after the macOS 15
runner repeatedly stayed queued; the macOS deployment target remains 12.0.
See [release notes](RELEASE-1.0.39.md) and the
[release receipt](../validation/release-1.0.39.json) for publication verification.
Releases retain the existing
Windows ZIP plus Linux tarball and both Mac ZIPs on the full release, alongside
the separate platform preview assets, as documented in the release workflow.
