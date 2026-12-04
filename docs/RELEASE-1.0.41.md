# 1.0.41 / platform preview.48 — upstream gameplay and save fixes

Four focused backports from BrianPugh/earthbound, adapted to Companion's Original and MaternalBound Redux runtime:

- Homesickness now changes the homesickness status instead of the shield status. The No homesickness option still works.
- Temporary pathfinding output no longer overwrites saved courier routes, including Mach Pizza delivery paths.
- Invalid battle targets, such as a paralyzed Auto Fight turn's no-target sentinel, cannot cause an undefined bit shift.
- Quicksave loading validates section sizes, required sections, mode IDs and critical indices before applying state. Invalid states are rejected without partially replacing the running game; the existing valid backup slot remains available.

No game-data rebuild or new playthrough is needed. Companion's v16 quicksave layout, normal saves, save namespaces, Redux data and Story Shuffle recipes are unchanged. Normal saves round-trip correctly, and quicksaves from 1.0.40 were loaded in isolated fixtures. This does not promise compatibility with arbitrary older or modified builds.

**Updating:** Windows/Linux/macOS users can use Companion's Updates page or download the appropriate package. Android users should install the matching APK over the existing app without clearing app data (ARM64 for most devices, x64 for compatible devices/emulators). RecompLauncher/store installations should update through RecompLauncher.

## Verification

Both editions passed the new compiled-runtime checks for homesickness, valid/invalid targets, courier path generation/reversal and preservation, normal save round-trips, and malformed quicksave rejection. Quicksaves captured by the published 1.0.40 executable loaded and re-saved successfully. The complete 35-patch stack applied cleanly and the changed source files matched the maintained build.

An additional 23 bounded regression checks passed across Original/Redux, including save recovery, key items, encounters, transitions, Redux VM/AI/combat/movement, courier letterboxing/item handoff, and the recent theater-ticket fixes. Tests use private packs and isolated outputs; no owner saves/installations were changed. Courier routing used a synthetic open collision grid, not a full delivery quest or campaign playthrough.

Release packages passed archive and launch-path checks on Windows, Linux and both Mac architectures. Packaged updater tests preserved nine protected fixture files and restarted successfully on all four desktop targets; Mac signatures also verified. RecompLauncher manifests and managed-update guards remain unchanged. Both signed Android APKs passed package checks, and the Android emulator passed launcher/native startup, input and MSU selftests. These are bounded checks, not physical-device gameplay or a fresh RecompLauncher client installation. See the [release verification receipt](https://github.com/rages4calm/earthbound-companion/blob/main/validation/release-1.0.41.json).

## Upstream credits

- [Homesickness status group](https://github.com/BrianPugh/earthbound/commit/7b42f9ed6c3c3397f9bdf9cd591b68b95c3815a8)
- [Separate pathfinding output from delivery paths](https://github.com/BrianPugh/earthbound/commit/7b74df97715ac2b559542c24542080d9f2121461)
- [Invalid battle target guard](https://github.com/BrianPugh/earthbound/commit/13dd9e1186d9917083f8f1189408ec1089739134)
- [Quicksave layout validation](https://github.com/BrianPugh/earthbound/commit/bc05e9a07), [mode validation](https://github.com/BrianPugh/earthbound/commit/a9ae8a451), [index validation](https://github.com/BrianPugh/earthbound/commit/4abcd82296433b21dc9333dc20ffb61500876953)

The backport deliberately preserves Companion's serialized structures instead of importing upstream's newer save format or unrelated refactors.
