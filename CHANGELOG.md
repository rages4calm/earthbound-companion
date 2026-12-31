# 1.0.49 / platform preview.56 - staff credits photographs

The photographs in the staff credits now match the original game (issue 38). The border sat to the left of its picture on every screen shape; the photographs never slid; people who were not part of a picture appeared and vanished, and some walked about; and places that change during the story used the wrong colours. Compared with the original ROM for all 32 photographs, and checked in 16:9, 4:3, 21:9, the wide field of view and Redux. A quick save made during the credits loads correctly. Native patch 41: native-credits-photographs.patch. The Redux input is unchanged. In `recomplauncher.json`, Play opens the Companion. Windows, Linux and Android; Mac stays on preview.53.

# 1.0.48 / platform preview.55 - newest Redux and launcher fixes

The Redux input moves to ShadowOne333's `6acd0d0e` plus one fix offered upstream (pull request 36, two Mr. Jones scenes), pinned as fork commit `2195d15d`; the finished pack is `7d3f4a5a...`. ShadowOne333 has merged the fixes the previous pin carried (30, 31, 32, 34) and the smoother walking speed (35), and applied hanming's letterbox corrections. Compared with 1.0.46 the game data changes in the cinematic bars of the scenes PSI David filmed, two Mr. Jones scenes, and who may use the Tiny ruby (now also Ness, Paula and Jeff). The upstream walking-speed edit does not reach the player, which has its own smooth movement. Updating copies phone and quick saves and keeps the earlier data for existing seeds and translations; a quick save made in a menu, a conversation or a battle has to be finished on the earlier version first. No native patch changes; the Redux setup helper is rebuilt.

Launcher fixes by g8x0 (pull requests 31 to 35): the Controls page binds the key that was pressed on any keyboard layout, including Enter, Tab, the arrows and Right Shift; a moved or renamed game folder keeps its Redux and translation data; "Use original assets" also ends Redux, so achievements come back; presets reset the sprint stamina option; settings changed during a Story Shuffle seed are kept; the MSU soundtrack plays from folders with accented letters; a failed update is reported once; and profile export includes every option. Windows, Linux and Android; Mac stays on preview.53.

# 1.0.47 / platform preview.54 - Redux cinematic bars and the Tiny ruby

Redux's black bars no longer slide in twice, or flash in and out, in eight scenes PSI David filmed: Dr. Andonuts, Mr. Jones (two), Venus, Lier X. Agerate, Mr. Fork, Paula in the cabin and the Star Master with the Hawk eye. The player now ignores a second open or close, so existing Redux game data needs no update. Using the Tiny ruby from the Key Items menu on the Summers museum guard now works; it is used by Poo when he is in the party. Native patch 40: native-redux-letterbox-ruby.patch. Offered upstream as pull request 35; hanming's pull request 29 fixes the same letterbox scenes there. Windows, Linux and Android; Mac stays on preview.53.

# 1.0.46 / platform preview.53 - Redux updated to ShadowOne333's newest version

The Redux input moves from `897d0083` to ShadowOne333's `ee106660` plus four fixes offered upstream (pull requests 30, 31, 32, 34), pinned as fork commit `dec29f4e`. Redux setup downloads that commit and checks its SHA-256; the finished pack is `c4d872cd...`. Native patches 38 and 39: native-redux-update.patch (Moonside HP and window colour routines, Saturn font check, the larger ending card, hidden party members on the bicycle) and native-redux-safe-upgrade.patch (quick saves record which Redux they belong to; one from another version restores progress and position only when the party was walking freely, and is refused otherwise). The launcher copies phone and quick saves to the updated Redux and keeps the earlier data for existing seeds and translations. This Redux version no longer uses its scripted enemy AI (190 enemies), so enemies follow the original attack order. Original EarthBound and RecompLauncher/store integration are unchanged. Mac is included again. See [release notes](docs/RELEASE-1.0.46.md).

# 1.0.45 / platform preview.52 - option to turn off Redux sprint stamina

New Gameplay option, "Disable Redux sprint stamina" (issue #30), in the Windows launcher and the Linux/Mac/Android launcher. When it is on, Redux keeps the party's stamina at its rested value every frame, so running never tires them and they never become exhausted. Running, the run sprites and the Sprint speed setting still work. It is off by default, does nothing in Original, and is stored as `no_redux_stamina` in earthbound.ini. Native patch 37, native-redux-stamina-option.patch. Saves and RecompLauncher/store integration are unchanged. Windows, Linux and Android only: there is no new Mac build, so Mac stays on 1.0.44 / preview.51 and RecompLauncher keeps offering those same Mac files. See [release notes](docs/RELEASE-1.0.45.md).

# 1.0.44 / platform preview.51 - For Sale Sign buyers

The four For Sale Sign buyers were pointed at the sign's own "a customer is coming" line instead of their own text (the shop bank's MSG_SHOP1_DELIVERY_CUSTOMER_A-D), and a buyer who gave up was pointed at the sign's "expired" line instead of MSG_SHOP1_DELIVERY_NO_ITEMS_SCOLD. Each buyer's real text clears that buyer's delivery flag and starts the offer to buy; without it the buyer walked up, said nothing and left, and the flag stayed set, so Escargo Express refused to come. Checked against the original ROM bytes at every corrected address. Upstream bug, so it affected every platform. RecompLauncher/store integration is unchanged. See [release notes](docs/RELEASE-1.0.44.md).

# 1.0.43 / platform preview.50 - RecompLauncher Easy Setup

RecompLauncher can set the game up: recomplauncher.json asks for the player's EarthBound (USA) ROM, checks it against the known-good dump (3,145,728 bytes, CRC32 dc9bb451, the same copy the launcher's SHA-256 and RetroAchievements' MD5 identify) and runs a new windowless setup step, `--recomplauncher-prepare --rom=<ROM>`, in the Windows, Linux and Mac launchers. The step reuses the launcher's own ROM check and game-data build, reports a wrong ROM back to Easy Setup, prints progress, and says "Already built" when the game data is current, since RecompLauncher runs it after every update. The soundtrack is not downloaded by the step. Ordinary launches are unchanged. See [release notes](docs/RELEASE-1.0.43.md).

# 1.0.42 / platform preview.49 - RetroAchievements note on RecompLauncher

recomplauncher.json declares "retroachievements": true, so RecompLauncher's store page shows "Works with RetroAchievements (casual)". EarthBound Companion already meets those rules with its own integration: Casual mode only, the official set unchanged, its own User-Agent, a sign-in token rather than the password, and RetroAchievements off for Redux, Story Shuffle and custom packs. The README, CREDITS.md and RETROACHIEVEMENTS.md carry the credit "RetroAchievements support powered by RetroAchievements (retroachievements.org)"; CREDITS.md no longer describes the retired Companion Achievements engine. The game is unchanged from 1.0.41. See [release notes](docs/RELEASE-1.0.42.md).

# 1.0.41 / platform preview.48 - upstream gameplay and save fixes

Fix homesickness changing the wrong status, pathfinding overwriting courier routes, and invalid battle targets causing an undefined bit shift. Quicksave loading now rejects malformed state before changing the running game, while preserving Companion's v16 layout and expanded menus. Original and Redux checks include normal saves and quicksaves from 1.0.40. Save namespaces and RecompLauncher/store integration are unchanged. See [release notes](docs/RELEASE-1.0.41.md).

# 1.0.38 / platform preview.45 - Retina and display size on Mac

The game window on macOS is now high-DPI, so Retina Macs render at the panel's full resolution instead of upscaling a half-resolution image. The Linux/Mac launcher reads the display's size: a first start uses it instead of a fixed 1920 × 1080 (larger than most laptop screens, especially in Mac points), the Display page shows it, and Match this display sets the window size from it. Windows is unchanged apart from the version. See [release notes](docs/RELEASE-1.0.38.md).

# 1.0.37 / platform preview.44 - setup on non-English Windows

First-run setup failed on Windows set to Japanese (and other non-UTF-8 system languages) with "'cp932' codec can't decode byte 0x94": the setup helpers read their bundled UTF-8 data with the system's code page. Both helpers (ebtools-setup and redux-setup) are rebuilt in Python UTF-8 mode, and the data loaders name UTF-8 explicitly (issue #26). The Linux glibc requirement in recomplauncher.json is corrected to the measured 2.38. See [release notes](docs/RELEASE-1.0.37.md).

# 1.0.36 / platform preview.43 - RecompLauncher on Linux and Mac

RecompLauncher installs only from a project's latest full release, and on a Mac only from a .zip. Each full release now also carries the Linux and Mac builds under RecompLauncher's names (EarthBound-Companion-Linux-x64.tar.gz, EarthBound-Companion-macOS-arm64.zip and -x64.zip, built from the same commit as preview.43); the preview downloads and the launcher's own update channel are unchanged and ignore these files. recomplauncher.json now starts the Linux and Mac launchers, backs up the preview data folder on those systems, and names the oldest supported Linux glibc and macOS. The Linux/Mac launcher's updater stays off when RecompLauncher manages it. See [release notes](docs/RELEASE-1.0.36.md).

# 1.0.35 (Windows) - RecompLauncher fixes

RecompLauncher backups now cover the whole UserData folder, so Redux and Story Shuffle saves (kept under UserData/ContentProfiles and UserData/Seeds) are included; 1.0.34 backed up only Game/saves and settings.json. The launcher's updater also stays off in a folder RecompLauncher installed (it has a recompdata folder) when the launcher is opened by hand, not only when RecompLauncher starts it. See [release notes](docs/RELEASE-1.0.35.md).

# 1.0.34 (Windows) - RecompLauncher support

The Windows ZIP includes recomplauncher.json, so RecompLauncher starts the Companion launcher and backs up Game/saves and UserData/settings.json. When RecompLauncher starts it (RECOMPLAUNCHER=1), the launcher's own update check and install are off, since RecompLauncher installs updates; run directly, nothing changes. See [release notes](docs/RELEASE-1.0.34.md).

# 1.0.33 (Windows) - file-menu Copy

Copy on the file menu works: it opens "Copy to where?" with the free slots and copies the save, both stored copies included, so Redux names and food are kept. B returns to the file's menu. Copy was previously not implemented and only closed the menu (issue #25). Windows only; Linux, macOS and Android get the fix with the next platform preview. See [release notes](docs/RELEASE-1.0.33.md).

# 1.0.32 / platform preview.42 - dialogue layout and stability

Talk to and Check close the command menu, money and HP/PP windows before the dialogue opens, so the box no longer hides half the widened menu. Clicking the current launcher tab no longer rebuilds it. SDL RawInput controllers are disabled when the game runs without a window, fixing a window-object leak (about 250 per second) in headless and hidden-window runs; normal play is unchanged. See [release notes](docs/RELEASE-1.0.32.md).

# 1.0.31 / platform preview.41 - RetroAchievements

Sign in to RetroAchievements in the launcher and earn the official EarthBound set while playing Original, in Casual mode: the main set plus the Camera Shy, Rare Drops and Low Level Run subsets. The game evaluates the set with rcheevos against a virtual SNES memory built from its own state. Replaces the earlier 46 built-in achievements (their files are left in place). Fixes a crash during dialogue word-wrap caused by a misaligned text buffer, and records the music track even without an audio device. Windows logs a stack trace to game.log if the game crashes. See [release notes](docs/RELEASE-1.0.31.md).

# 1.0.30 / platform preview.40 - F1 settings and MSU-1 toggle

F1 now hands the screen to the launcher, which opens in front of the game; after Apply the game returns to the front. When the game was started without the launcher, F1 resumes after three seconds instead of pausing indefinitely. Adds a bindable MSU-1 soundtrack toggle (default M, controller unbound) that switches soundtracks anywhere, matching Set Up. Existing key bindings are preserved. See [release notes](docs/RELEASE-1.0.30.md) for bounded verification scope.

# 1.0.29 / platform preview.39 - Redux ticket-award crash

Preserve the chosen recipient across Redux Keys-off conditional key-item awards. Fixes the `invalid char_id=0` crash at both ticket sellers without changing ordinary event-flag semantics, retail scripts, saves or item register conventions. The compiled award tails, courier regressions and native build pass; full purchase scenes were not verified. See docs/RELEASE-1.0.29.md for the bounded verification scope.

# 1.0.28 / platform preview.38 — Threed NPCs and launcher updates

Restore two Threed NPC appearance gates in Original, matching the already corrected Redux records. Adds launcher updates: desktop packages install in place with SHA-256 checks and rollback; private game packs, saves, settings, seeds and music stay intact. Android checks for and opens its architecture-specific APK download.

# Changelog

## 1.0.27 / platform preview.37 - money window and comfort options

Show the carried-money window below the taller command menu, and show HP/PP and money as soon as the menu opens. Add three opt-in options, all off by default: press to finish the dialogue page being typed, pause while another window has focus, and hide the Windows launcher while playing. All platforms use the same 25-patch native source. See [release notes](docs/RELEASE-1.0.27.md) for bounded verification scope.

## 1.0.26 / platform preview.36 - encounter and launch recovery

Fix enemy-count underflow across room transitions, including empty Fire Spring rooms; recover impossible counts in existing quick saves. Restore the maintained Windows runtime after 1.0.25 shipped an older EXE that rejected launcher arguments. Keep the Starman sprite fix and increased Sword of Kings odds. All platforms use the same corrected patch stack. See [release notes](docs/RELEASE-1.0.26.md) for bounded verification scope.

## 1.0.4 / platform preview.15 - battle palettes and Windows icon

Fix incorrect brown/gray battle backgrounds and orange HP/PP card borders in Original and MaternalBound Redux. SNES Mode 0 background layers now select their own color banks. New games initialize the normal HP/PP border palette; affected existing saves display normally without restarting.

The Windows game executable now uses the Companion icon, matching the launcher. Saves, achievements, game data and the pinned Redux source remain compatible. No ROM or game assets are included.

Focused before/after battle fixtures reproduced the palette problems locally on Windows with both editions. Additional gameplay, Android-device and emulator tests were skipped at the owner's request; community testing is needed on the rebuilt packages.


## 1.0.3 / platform preview.14 — Tessie save recovery

Fix a save-loading repair that marked Jeff as having reunited with Ness during his solo Winters chapter. That made the tent cook skip enabling Tessie. Existing affected Redux phone saves and quick-saves recover on loading: visit the cook, accept the stew/sleep again, then walk onto the shore tip.

The fix is shared across Windows, Linux/SteamOS, macOS Intel/Apple Silicon and Android ARM64/x64. Game data, saves, achievements and the pinned Redux source remain compatible. No ROM or game assets are included.

The fix was reproduced and checked locally on Windows before publication. This release rebuild runs no additional gameplay or runtime tests, as requested; community testing is needed on the other platforms. Prior releases' test results are not presented as tests of these packages.


## v1.0.2 / v0.5.0-ports-preview.13

Correct Android's touch Settings button, which previously triggered close-up zoom. Keep Wide FOV On for the zoomed-out wide view through dialogue and menus; if the old button already zoomed in, use the game's own Set Up → Wide FOV and switch Off then On once. Fix the Android Settings return race that could leave the game paused after resuming. Correct the portable Controls labels without changing Windows bindings. Extend Redux battle Lifeup across widescreen; other PSI retains its existing target bounds. Saves, game packs, achievements and the pinned Redux input are unchanged.

## v0.5.0-ports-preview.12 — Android touch controls

- Add a saved **Show touch controls** option under Controls for Android handhelds and controllers.
- Hide the entire touch overlay when disabled. Android Back reveals the buttons temporarily so Settings remains reachable.
- Apply the preference when returning from Settings and retain it after restarting the app. Existing installations keep touch controls enabled until changed.
- Retain the preview.11 native game core, direct ROM setup, saves and achievements. Windows 1.0.1 and Linux/macOS preview.11 remain current.

## v1.0.1 / v0.5.0-ports-preview.11

Fix community reports of warped NPC/map-object pixels and disappearing foreground outlines during party overlap. Smooth the scripted Onett building pan after New Game. Keep native and HQ music playing at normal speed during held or toggled fast-forward. Retain existing assets, saves, settings and achievement progress; Android retains direct ROM setup.

## v1.0.0 — official Windows release

- Complete the supported Companion feature set and move to focused bug-fix maintenance.
- Retain the tested dev.38 native player, setup helpers, pinned Redux data, save formats, Story Shuffle recipes and achievement progress.
- Update launcher release status, setup wording and Story Shuffle v4 information.
- Keep Linux, macOS and Android on community preview.9; newer upstream Redux changes are separate updates.
- [Release verification and scope](docs/RELEASE-1.0.0.md).

## v0.5.0-redux-dev.38 / v0.5.0-ports-preview.9

- Restore upstream padding and sprite priority for Redux battle portraits; the HP/PP box covers the lower body. Thanks to **raid_rgb (Discord)** for reporting it.
- Preserve saves, data, controls and achievement progress.
- Add a native widescreen source map and review of Shadow's supplied CCS reference.

## v0.5.0-redux-dev.37 / v0.5.0-ports-preview.8

- Preserve shared black outlines on foreground sprites overlapping Ness or the party.
- Keep fractional scenery position while scripted event fades reuse the displayed sprite frame, including the initial coffee/tea fade.
- Preserve ordinary building/dialogue transitions, independent cutscene framing, saves and achievement progress.

## v0.5.0-redux-dev.36 / v0.5.0-ports-preview.7

- Fix party/NPC overlap masks by retaining each sprite's original OAM slot through renderer optimization.
- Retain fractional scenery position through ordinary door/teleport fades while the overworld camera remains active.
- Make the controller fast-forward binding work while held, including L2/LT and R2/RT; keyboard toggle behavior is unchanged.
- Add a 46-entry in-game achievement browser under Set Up, with earned icons, progress, dates and paging.
- Add an optional generated unlock chime. Existing progress loads silently; saves, achievement IDs and recorded dates are preserved.


## v0.5.0-redux-dev.35 / v0.5.0-ports-preview.6

- Keep the overworld's fractional camera phase during ordinary dialogue and
  menu routines, fixing the small scenery jump when an interaction opens/closes.
- Composite text and window pixels at fixed screen coordinates with the party;
  preserve layer priority, opaque window fill and text colors.
- Preserve separate framing for battles, transitions and dedicated screens.
  Pack identities, saves, achievement IDs and randomizer recipes are unchanged.

## v0.5.0-redux-dev.34 / v0.5.0-ports-preview.5

- Add 46 original offline achievements spanning Onett through the credits,
  all eight Sanctuaries, photography, exploration, levels and battle wins.
- Add native notifications and launcher lists with categories, dates and progress.
- Preserve the five pilot unlocks and dates; reconcile supported milestones
  from existing saves quietly. Loading an old game save does not revoke unlocks.
- Keep Original, Redux and both Shuffle editions separate, with local per-game
  progress. No accounts or server are required. [Complete set](docs/ACHIEVEMENTS.md).

## v0.5.0-redux-dev.33

- Carry fractional camera position into world presentation and preserve party/background occlusion.
- Improve Windows deadline pacing; corrected scrolling is always active where applicable.
- Extend horizontal enemy spawning across the native viewport.
- Add bundled and external Slang finishing shader presets, D3D11 runtime and fallback.
- Preserve packs, saves and recipe algorithms. [Focused checks and limits](docs/RELEASE-dev33.md).

## October 8, 2026 - feature freeze and maintenance closeout

- Wrap active feature development at dev.32; accept community reports and focused fixes in the existing scope.
- Reconcile README v4 rules/current Redux release and retain campaign, randomizer, hardware/audio and exact patch-parity coverage limits.
- Add community testing guidance, a clearer bug form and maintenance instructions. Historical audits remain references; no new broad audit or owner replay is required.
- Documentation/GitHub metadata only. No game code, release ZIP, installed binary, pack or save changes; no new runtime testing claimed.

## 0.5.0-redux-dev.32 - Story Shuffle v4

- Mix ordinary gifts and drops across categories, including rare/priceless gear, money gifts and Cookie drops. Randomize ordinary first shop slots; retain required trade stock rather than globally fixing every copy of a food.
- Add bounded wild encounter lineup replacement while retaining maps, spawn flags/odds/weights, battle-group data and scripted boss lineups.
- Preserve byte-identical v3 recipe output and identity; use separate v4 saves. Keep the dev.31 native player, base packs and save format16.
- Verify 1,000 seeds and 62 combinations per edition, deliberate corruption controls, native chooser states, opening/cold saves and prepared complete encounters. [Rules and limits](docs/RELEASE-dev32.md).
- Record applicable rendering and comparison-testing methods from Matthew Stanley and RetroPortingToolKit; no engine migration.

## 0.5.0-redux-dev.31 - cast names and resumed audit

- Correct Original/Redux party cast-table extraction to ROM offset 0x3FDB5. Repair the two exact legacy tables at runtime without changing installed packs, save format or namespaces.
- Accept corrected fresh-setup packs with reviewed content identities; existing dev.30 packs remain current and need no automatic rebuild. Guard optional story-save import by the exact eight-byte presentation change.
- Add source-coordinate/glyph/print/cold cast checks, all 32 camera script transactions per edition with status/time and cold-save controls, and 68 evolving encounter cases with source AI contracts and matching warm/cold endpoints.
- Retain historical failed diagnostic runs and identify fixture corrections: AI entry observation, unused Original group473, adequate offense, sufficient input replay and translated enemy text-pointer comparisons.
- Verify fresh code-only compilation, old/new pack compatibility and bounded release regressions. [Release evidence and limits](docs/RELEASE-dev31.md).

## Dev.30 release readiness follow-up

- Verify a fresh pinned public-source build without ROM/assets and first-run setup of the exact published dev.30 ZIP. Preserve the current download and installed playthrough.
- Add repeatable credits, PSI, Giygas-allocation and offscreen presentation regressions. Shipping/clean-source runtime and prepared scenarios pass 76 checks; the display matrix passes 90 cases. PSI samples every arrangement change across 612 cases and 16,494 frames.
- Verify post-cleanup packaging from canonical launcher source. Require an explicit tested native candidate instead of silently selecting an old default build.
- Record the user-reported Redux campaign, final-test boosts and remaining natural-story, randomized, physical hardware and listening limits. [Readiness report](docs/RELEASE-READINESS-dev30.md).

## 0.5.0-redux-dev.30 - credits photos and widescreen PSI

- Prevent normal map transfers and animation writes from overwriting the credits photograph frame; restore its immutable graphics after cold checkpoint loading.
- Center active PSI effects in the native battle slice and restore the inactive layer's wider background behavior. Existing checkpoints derive the corrected viewport again.
- Verify all 32 prepared photo scenes in Original and Redux and bounded PSI geometry. See [release evidence](docs/RELEASE-dev30.md).

## 0.5.0-redux-dev.29 - Giygas fight sprite repair

- Rebind live battlers after sprite repacking so Giygas/Porky drawing uses the current allocation rather than stale tile/palette indices. Preserve existing checkpoints. [Release evidence](docs/RELEASE-dev29.md).

## 0.5.0-redux-dev.28 - Sound Stone and Magicant presentation

- Suspend the parent letterbox and gameplay zoom during the full Sound Stone composition; reuse sanctuary graphics space during Magicant's return transition. [Release evidence](docs/RELEASE-dev28.md).

## 0.5.0-redux-dev.27 - museum NPC loading

- Restore the missing Fourside museum quest NPC by repairing native entity-loading behavior, including the reported checkpoint. [Release evidence](docs/RELEASE-dev27.md).

## 0.5.0-redux-dev.26 - geysers, equipment text and transition presentation

- Preserve persistent sprite-animation state during explicit frame rendering; restore hidden idle geysers, including older checkpoints, while retaining earthquake eruption animation and collision.
- Render comparison values and their arrow together without erasing partial digits. Share the trailing percent sign during resistance changes to prevent next-row overflow.
- Correct Lumine Hall half-step ordering and reconstruct lower phases for older packed mid-animation saves without a save-format change.
- Keep fully black staging maps black in the expanded viewport, preserving objects/text and ordinary terrain. Reproduce and remove the cave fragment on the actual hole-to-Underworld transfer.
- Verify 206 usable gear previews for four characters, Original/Redux scroll canvases, copied gameplay/cold continuations and the reported transition. See [bounded verification](docs/RELEASE-dev26.md). Preserve current player progress; a whole campaign remains unverified.

## 0.5.0-redux-dev.25 - independent title-screen choice

- Add Game Mode's Original EarthBound title-screen switch while retaining Redux gameplay; persist it in settings and supported mod profiles. Original mode keeps its normal title.
- Read ten title presentation entries transactionally from the locally built Original pack. Restore the original palette gradients and sprite animation, and redirect only eleven title entity IDs. Keep gameplay assets, disk packs, seed hashes and save format 16 unchanged.
- Preserve the C4 title registry across intro-first and cold-gameplay loading orders, avoiding duplicate banks and shifted saved script indices.
- Publish a complete bullet list of game/PC features and clarify existing Redux stamina, current New Beginnings plans and the title request in issue #1.
- Verify both production animation paths, Original-versus-selected title frames, malformed donor rejection, story/seed launcher paths and copied existing checkpoints. Full campaign/randomizer/hardware/audio coverage remains open.

## 0.5.0-redux-dev.24 - fix Lumine Hall wall-writing crash

- Correct a native work-buffer overflow before the Lumine Hall wall-writing animation after Electro Specter. Decode into bounded transient storage and pack both scroll phases inside the existing serialized 20 KB buffer; retain save format 16 and unchanged assets/seed identities.
- Stream the full text without circular VWF wrap, preserve partial glyphs and original character spacing, use the US alternating phase order, and update the horizontal BG1 map with proper wrap instead of overwriting the BG3 menu layer.
- Reproduce dev.23’s access violation from a copied pre-boss F6 checkpoint and observe the out-of-bounds write with a debugger. The corrected production build completes the boss, walked cave route, recording event and return to roaming. A save made during the wall animation cold-loads and completes.
- Run six name-length/font-width fixtures each in Redux player, Redux observer and Original player. Compare every viewport word against an independent linear pixel canvas and verify the BG1 destination, unrelated VRAM, buffer tail and completion timing. Complete story/randomized playthroughs and physical audio coverage remain unverified.

## 0.5.0-redux-dev.23 - preserve returning party progress

- Prevent the native first-join catch-up routine from resetting Paula or Poo on later story reentries. Check the historical join bit before key-item migration records it; skip catch-up when the character already exceeds the target.
- Execute real native add/remove/readd and duplicate-add paths in 13 prepared cases per suite: Redux player, Redux observer and Original player. Preserve levels, EXP, stats, HP/PP and known PSI; retain first-join catch-up and unchanged Jeff behavior. The prior Redux build reproduces the reset.
- Recover the owner's exact latest F6 checkpoint privately from her historical level 65 stats plus all 513,723 EXP earned after the faulty rejoin: native growth and the packed EXP table yield level 70. Current items/equipment, other characters, story and RNG are retained. This exact-save repair is not a release cheat or automatic save rewrite.
- Keep packs, save format 16, seed identities, settings and MSU setup unchanged. Dev.22 graphics and earlier fixes remain included. Full story/randomized playthroughs remain unverified.

## 0.5.0-redux-dev.22 - post-battle teleport graphics

- Honor the original overworld graphics-cache invalidation alongside the native loader cache. Same-tileset teleports after combat now restore the room instead of retaining battle graphics.
- Reproduce the Clumsy Robot return defect in previous Original and Redux builds. Verify corrected full prepared encounters, ordinary battle returns and five cache states in player/observer builds, preserving identical battle outcomes and rewards.
- Recover the owner's reported checkpoint privately by replacing only the saved map-graphics range. Phone save, position, party, items, story flags and all other state sections are preserved. This exact-save repair is not a release cheat or general graphics rewrite on F6 load.
- Keep game packs, save format 16, seed identities, settings and MSU setup unchanged. Full story/randomized and comprehensive audio/device coverage remain open.

## 0.5.0-redux-dev.21 - battle PSI categories

- Restore Offense, Recover and Assist together in the battle PSI menu. An incorrectly added Other category caused unnecessary pagination and hid Recover/Assist on later pages.
- Recover recognizable old F6 category/ability menus after cold load, preserving active ability selection. Keep the four-category Status menu and learned abilities unchanged.
- Verify 45 prepared category layouts, copied battle-menu recovery, real player/observer category inputs and Original controls. Record the original per-spawn enemy fleeing rule and a 256-value Foppy decision check.
- Retain dev.20 fixes, game packs, save format, seed identities, settings and MSU setup. Full playthrough coverage remains open.

## 0.5.0-redux-dev.20 - shop inventory and AUTO cleanup

- Match Redux shared inventory to the pinned source's Keys menu. Suporma, Exit mice, Brain stone, letters and other ordinary key-category records now stay in character Goods, preserving duplicates and per-character shop previews.
- Recover affected items from old phone/F6 saves into free active character slots. Full inventories retain pending ownership, source find/take/select access and retry when space becomes available; no original owner can be reconstructed from the old shared pool.
- Clear Redux AUTO at its relocated position after combat, including after the battle flag is reset. Repair exact stale AUTO tiles in older idle roaming states while preserving other window tiles and active battles.
- Keep the dev.18 data pack, save format 16, current story/seed namespaces, settings and MSU setup unchanged. No new game data or ROM is included.
- Verify 49 inventory fixtures in player/observer, the Original classifier, nine prepared Auto Fight battle/recovery runs and six shop transactions. Full playthrough coverage remains open.

## 0.5.0-redux-dev.19 - party names and equipped-item transfers

- Integrate the exact complete native candidate previously tested privately: preserve accented character-name glyphs in Goods/PSI and service target labels, including highlight and cold restore.
- Correct full-bag self-Give equipment slots and cross-character armor transfer stat recalculation. These are deliberate Companion QoL changes for behavior reproduced in the original source.
- Keep the dev.18 asset pack, save format 16, story save namespace and all seed/content policies unchanged.
- Publish the completed private party/Give evidence and prepared special-mode parent tests with their actual runtime identities. Retain bounded/incomplete diagnostic work as such.
- Stop the autonomous audit and agents. Continue development through playtesting reports; complete story/randomized and full audio/device coverage remain unverified.
- Verify the clean tester ZIP and preserve the owner's current phone/F6 saves, settings, mods and complete soundtrack.

## 0.5.0-redux-dev.18 - presentation, titles and cold Continue

- Convert Town Maps/Map label, gas-station intro art, Starman teleport frames and the 31 changed swirl payloads; implement the second transition window and cold cache restoration.
- Preserve extended title/file-slot glyphs and use a pure save peek for occupied-slot detection after fresh-process F6.
- Recognize current Original data during setup, preventing unwanted rebuilds and another starter seed.
- Guard the exact 41-asset presentation upgrade and compatible story-save copying; retain existing seed bases and save format 16.
- Freeze final player/observer, independent compiled-source presentation comparisons, all sprite-frame uploads, all equipment IDs, runtime and instrumented scenes, real owner-ROM setup and randomizer guards.
- Separate known party-target glyph and intentional equipped-Give follow-up work from shipped fixes. Full conversion and full story/seed playthroughs remain unfinished. See [the dev.18 audit](docs/NATIVE-AUDIT-dev18.md).

## 0.5.0-redux-dev.17 - item menus, transitions and Redux battle art

- Make pooled Keys selectable by actual inventory callers; verify the Monkey Cave King banana trade, Tracy storage and eligible retail sale/rejection paths, including full bags and cold menu continuations.
- Correct shared pagination, right-column label rendering and standard Yes/No defaults/confirmation sound requests.
- Match source integer transition trigonometry and wrapped scrolling arithmetic; align mapped native asset buffers and clean up partial loads.
- Import all 103 Redux battle-background graphics entries and correct four palette lengths. Verify actual native backgrounds and PSI animation consumers against compiled source, and preserve cached old mid-battle saves until the next battle load.
- Add a guarded old-profile backup and compatible story-save copy for the new graphics pack. Existing randomizer seeds retain their exact original base; new seeds use the corrected content policy.
- Expand source-backed, independent-machine and instrumented QA. Publish actual earlier audio-delivery evidence under its unchanged dev.16 v9 identity.
- Preserve save format 16. Town Map art, accented title glyphs and broader story/service/combat coverage remain active work. Full conversion and full story/seed playthroughs are not complete. See [the dev.17 audit](docs/NATIVE-AUDIT-dev17.md).

## 0.5.0-redux-dev.16 - random rolls and expanded native audit

- Fix Redux bulk-buy inventory reservations so capacity failures abort and refund rather than charging for items that cannot fit. Test actual purchases, quantity overflow, cash refunds, equip/sell decisions, reversed Moonside choices and cold menu continuations. Original item classification stays source-specific.

- Build the native runtime directly from checked-in assembly constants without extracted JSON or `ebtools`; keep the asset-dependent developer pipeline separate. Verify the complete public patch in a fresh source tree and run the explicit synthetic loader fixture.

- Match source fine-direction lookup and actual encounter advantage, including solo Jeff/Poo leader selection in Redux.
- Preserve sprite-render return values and C0A4A8 transient frame-zero semantics consumed by event-script branches; prevent child animations entering a neighboring script.
- Initialize transforming item timers on real Continue/new-game finalization. Keep chicks/chickens in ordinary bags and recover legacy pooled copies without dropping items when active bags are full.

- Honor the original KO skip-cleanup branch after Carbon Dog's actual transformation final action, preserving Diamond Dog's second form. Keep ordinary death cleanup controls.
- Allow the two exact audited Original base hashes in both the launcher policy and frozen Redux setup helper; verify the full local source build with updated Original data.

- Correct Bomb/Super Bomb's empty/NPC right-neighbor guard, preventing extra damage-child dispatch and random-roll consumption; reproduce it in both modes before the fix.
- Re-derive Original story protections for the exact updated pack while retaining the prior audited hash. Check 1,000 seeds/all 30 option combinations for each Original pack and Redux.
- Fix stale launcher quick-save recovery metadata to actual native format 16. Verify backup/restore using a real copied checkpoint and native loading; retain obsolete-format rejection.

- Replace remaining gameplay C-library random rolls with source-specific consumers of the serialized game RNG; verify warm and cold restores in both modes.
- Correct normal encounter probability to the source's scaled byte formula. Retain the separate butterfly formula and original zero-divisor behavior.
- Reproduce each mode's follower spacing rules and use serialized RNG for dissolve tile selection. Independent machine comparisons and ordinary Redux walking/running traces pass.
- Extract Original mode's missing possession script from the owner's clean ROM without changing asset IDs or old script-bank indices. Safely recover the recognized unresolved mini-ghost state on old Original F6 loads. Updated setup can rebuild legacy Original data when supplied the ROM; older seed packs retain their own data.
- Expand real battle callback testing, full prayer cinematics, Mom's ending transaction and final-letter sequences; retain executed runtime identities and explicit scenario limits.
- Preserve the Redux pack, seed namespaces, save format and owner story/quick saves. Full story/randomized playthroughs, complete turns and audiovisual parity remain unverified. See [the dev.16 audit](docs/NATIVE-AUDIT-dev16.md).

## 0.5.0-redux-dev.15 - battle, music and scenario audit

- Bind NPC HP/replacement, consolation and targeting tables at their actual consumers, including cold mid-action saves. Both packs pass 680 targeted bound/cold cases.
- Match full-group summon eligibility and preload artwork for zero-count group entries. Both packs pass 3,584 actual-dispatch/art checks; all 484 groups per pack pass capacity and pointer bounds.
- Resolve special battle background tables after cold entry; clear Redux portraits at exact prayer/Pokey stages and suspend/resume them around Poo's entrance. Preserve the 12-byte state format and older checkpoints; Original controls remain unchanged.
- Match unsigned conditional map-music branches for boarding school, department store and Ness's home. Compare actual original/pinned Redux CPU execution and linked native warm/cold restores.
- Match wrapped/logical single-point ladder coordinates. Independent helper and entity comparisons record their precise scope and unchanged original inputs.
- Add reusable food/condiment/Lucky Sandwich, hotel purchase/decline/insufficient funds and all 13 first-night Jeff repair scenarios; continue selected battle callback coverage.
- Preserve owner saves, profile/seed identities and existing MSU files during installation. Complete story/randomizer, all action branches and audiovisual parity remain unverified. See docs/NATIVE-AUDIT-dev15.md.
- Match the original signed terrain/Skip Sandwich quantization and wrapped position addition; retain sprint/collision safeguards and use independently recorded original-machine deltas in the movement regression test.
- Fix repeated Redux Offense Up increments against the current offense, with exact wrapped arithmetic; retain the Original formula. Verify real dispatch and untouched original/pinned CPU execution.
- Update map-track globals for dialogue music commands and resolve zero SFX operands through argument memory. Both profiles pass actual APU-initialized command controls.
- Use the serialized game RNG for Jeff repair chances; all broken records pass warm/fresh-process controls in both editions. Other RNG consumers and the full game timeline remain under audit.

## 0.5.0-redux-dev.14 - native audit and source-backed corrections

- Fix scripted hotel wake-up overlaps in the swept movement guard; retain rejection of newly entered walls and cliff escapes. Preserve the reported save and all content/save identities.
- Match original 16-bit wrapped/logical collision coordinates. Compare 11,088 prepared helper cases with original SNES machine code, reproducing 1,731 prior discrepancies.
- Preserve full scaled results in damage/healing variance. Original CPU comparisons reproduce 254 prior errors across 1,152 cases.
- Adapt the exact six-row Redux naming keyboard and prevent glyph/label VRAM overlap. Check normal inputs, converted font pixels, names/food and save/cold restores; retain Original behavior.
- Match stationary Redux HP/PP boxes/digits, no damage undraw, AUTO placement/clearing and portrait reset at actual encounter entry. Retain Original UI behavior.
- Correct unused CC 1A10 item quantity API widths, empty slots and party bounds; reproduce eight old dispatcher failures and pass all 19 cases.
- Correct the pinned Gauss Labs End input-lock deadlock with a narrowly identified native adaptation. Verify actual Dad/Gauss Continue/End flows and cold title continuation.
- Add reproducible source/data reviews, subsystem/catalog tests and selected independent SNES micro-oracles. Retain explicit incomplete story, randomizer and full semantic coverage. See docs/NATIVE-AUDIT.md.

## 0.5.0-redux-dev.13 - stair entry and landing movement

- Correct the ascending direction condition and accept the cardinal components or diagonal toward each of the four stair variants. Moving away does not start stair entry.
- Recover a real type-4 trigger inside the current collision footprint when a landing puts it behind the requested leading edge. Retain normal alignment, callbacks and swept free-walking collision protection.
- Replay all 72 type-4 endpoints in Original and Redux, independently in player and observer builds (288 checks). Verify cold continuation and the first real stair exit, plus copied-save up/down parity and progress preservation.
- Repeat direction, collision, save, encounter/audio and Redux Winters regressions. Preserve assets, settings, format-16 saves and content/seed identities. Complete story and randomized playthrough coverage remains incomplete.

## 0.5.0-redux-dev.12 - Winters companion progression

- Gate the female monkey's departure event on the completed rope milestone. The wider native viewport could load her while Jeff approached Brick Road, triggering departure before the rope cave. The shared fix covers Original EarthBound and pinned MaternalBound Redux.
- Recover older saves only when Jeff is alone, has acquired Bubble Gum and crossed Tessie, and has not completed the rope or joined Ness. Restore the actual follower through native party creation; keep the rope puzzle unfinished. Do not restore the monkey after the intended departure.
- Bind enemy/item battle-action asset tables on every cold boot so using Bubble Gum or overworld PSI after an F6 load can run its actual action.
- Reproduce premature departure in an isolated baseline with the two departure corrections disabled. Verify gum/menu use, rope animation, climbing, normal departure, reload and migration exclusions in both editions and both native builds. Repeat encounter, bicycle and sound-effect regressions.
- Retain asset packs, state format 16, content/seed identities and user settings. Full story and randomized playthrough coverage remains incomplete.

## 0.5.0-redux-dev.11 - sprint and cliff collision

- Validate the actual accepted free-walking segment after directional collision and corner nudges, sampling its leading edge and feet at pixel intervals. Prevent unchecked corner slides through solid tiles at normal, sprint and Skip Sandwich speeds in both editions and Story Shuffle packs.
- Keep existing movement speeds, scripted collision bypass and door/ladder transition handling. No content or save-layout migration is required; quick-save format 16 and seed identities are unchanged.
- Reproduce a captured cliff crossing with the archived dev.10 engine; verify the corrected player and observer stay on traversable tiles. Check 12,288 prepared corner/cliff paths and 144 free-speed/surface cases per edition/build, plus scripted movement bypass.
- Verify an isolated recovery to the captured party's own pre-crossing path, preserving story flags, party stats/items, money and the phone save. This is a specific recovery fixture, not an automatic teleport or general recovery feature.
- Repeat shared encounter, bicycle and sound-effect regressions. A full story/randomized playthrough remains unverified.

## 0.5.0-redux-dev.10 - faster playtest progression

- Add 1×–16× experience and battle-money options, and 2×–16× Tab fast-forward targets. Preserve the former 3× default and existing settings.
- Add Gameplay → Fast playtest settings: 16× rewards, 8× Tab target, 2× sprint, quick dialogue, no homesickness and no Dad reminder calls. Display, input bindings and content selection are retained.
- Use the chosen target for both frame pacing and render skipping while running every game-logic frame. Normal speed, story events and quest items are unchanged. High rewards change combat balance and full scene compatibility remains unverified.
- Share bounded reward multiplication across regular and automatic victories, preserve ceiling party splits, and avoid ATM deposit overflow.
- Keep the corrected pack, state format 16, story saves and randomizer identities unchanged. Check copied-save restores and accelerated playback separately from full-story coverage.

## 0.5.0-redux-dev.9 - encounter and audio reliability

- Fix an overlapping enemy starting another encounter during instant-win victory processing. Guard the shared contact path, cancel stale encounter slots before indexing entity data, limit encounter-list appends, and repair nested camera-shake backups. This applies across maps, original/Redux editions and Story Shuffle packs.
- Prevent sector-music lookups from fading the bicycle song after ordinary or instant-win combat. Explicit dismount still selects map music normally.
- Wait for the SPC engine to acknowledge each sound-effect command before sending another. Drain at audio-frame cadence as well as host cadence, protect the queue with the shared audio mutex, and handle suspended-playback overflow without an empty/full ring alias. Cash-register, equipment, menu and bell effects no longer disappear from unread-command overwrites.
- Verify 1,178 prepared encounter checks, four bicycle audio cases, 42 effect-delivery cases and a 256-request callback-cadence replay per edition/build. Real Redux shop/Goods/equipment replays check expected script effects with SPC and MSU music. Preserve upstream shop-specific sound choices.
- Rebuild player, observer and frozen setup helper together. Keep the corrected pack, state format 16 and story/seed identities unchanged. Testing is isolated from owner saves; full story/randomized playthroughs remain unverified.


## 0.5.0-redux-dev.8 - application icon and clearer tab names

- Add original red-cap planet artwork and a transparent, multi-resolution Windows ICO with entries from 16 to 256 pixels. Record the source artwork, generation prompt and reproducible ICO exporter.
- Embed the icon in the published launcher executable and apply it to the main window, setup, input-binding and save-restore dialogs. Include a standalone ICO in portable packages for shortcuts.
- Rename Solo Play to Play and Redux Port to Game Mode throughout the launcher and player guides. Put the edition-selection buttons first on Game Mode.
- Keep the dev.7 native engine, setup helpers, corrected content pack and save/seed identities unchanged; this is a launcher branding update.

## 0.5.0-redux-dev.7 - all-container checks and launcher guidance

- Check all 177 placed containers in both original EarthBound and the pinned Redux edition against their source loot, opened flags, text mappings and map placements. Preserve the two source-defined empty containers and Redux's documented Broken iron â†’ Broken gadget replacement.
- Replay every reward and repeat-opening path with unmodified packs. Prepare full inventories for every item container and verify rejection/retry, the separate key-item pool or the source-defined permanent Tools/Keys flags. Record the fixture boundary; these checks are not a full map walk or story playthrough.
- Also replay Fly Honey and all three ending-letter gifts in both editions, including full inventory and repeat checks: 714 reward cases total. Check eight exact scripted-battle entries and eight inert-scenery interactions; 153 representative player/observer checkpoints match.
- Give all eight launcher tabs visible purpose descriptions, hover help and accessible descriptions. Clarify story versus seed saves, Redux edition switching, native packs and settings profiles. Reset page scrolling after layout so newly selected pages start at their headings.
- Retain the verified dev.6 native engine and setup helper, corrected content pack, state format 16 and seed identities. The release contains launcher/documentation changes and new validation evidence; it does not claim additional Redux features were ported.

## 0.5.0-redux-dev.6 - rest stamina hooks

- Connect hotel, full-recovery and hot-spring script entries to native stamina reset. Preserve their existing healing bodies, converted pack, quick-save format 16 and seed identities. Rest loop continuations do not reset stamina repeatedly.
- Reproduce the missing reset in dev.5. Twelve prepared four-member cases pass in dev.6; 24 player/observer checkpoints match and the production VM now passes 112 checks, including six rest-entry/continuation cases. Original-profile regressions pass.
- Follow-up checks review 29 compiled writes in five controls/terrain/Spy/stat-buff/cast modules. The prepared Spy action displays all three stats, awards one Cookie and returns through 21 cold-restored stages with exact player/observer parity; add an unedited 1080p production capture. The parity tool now records absent phone saves explicitly.
- Record the exact three active recovery writes and their native adaptation. Ordinary testing of every resting location, the remaining all-module audit and complete story/randomized playthroughs remain unfinished. Jev exploration stays stopped.

## 0.5.0-redux-dev.5 - present reward fix

- Create the deferred Redux gift window before writing item/cash registers, preserving silent empty Talk/Check behavior. Reproduce two lost present rewards on dev.4, then verify source-defined rewards, opened flags, window cleanup and no duplicate gifts on dev.5. A prepared $123 cash gift also passes.
- Rebuild player/observer engines and the setup helper together; keep the corrected pack, state format 16 and seed identities unchanged. Previously opened presents are not automatically compensated.
- Record 15 additional literal-hook reviews, exact retained movement commands, shack/cave exploration and process-pointer-aware observer comparisons. Complete story, randomized story and all-module conversion parity remain unfinished.
- Stop Jev exploration at the owner’s request; subsequent gift regressions use deterministic ordinary inputs with no TypeSafe requests.

## 0.5.0-redux-dev.4 - script width fix and active bugfix review

- Correct Redux `CC 1D 15` variable-argument handling to use the low word stored by the upstream assembly fix. The real dispatcher reproduces eight failures before the correction; all 25 operand/party-position cases now pass, raising the VM suite to 106 checks.
- Record all 36 active bugfix imports against the exact source pin, with native bindings, execution differences, targeted coverage and remaining branch tests. This is source review, not full compatibility certification.
- Rebuild the player engine, QA engine and frozen setup helper together. Fresh movement/combat/original-profile checks, a clean upstream patch check, and 20 natural-combat observer parity checkpoints pass.
- Extend bounded Jev navigation through shop menus, City Hall, the guard and the mayor’s ordinary Shack Key award. Add expected door-destination checks and alternative NPC approaches. Full story and randomized playthroughs remain unverified.
- Keep dev.3’s corrected pack and quick-save format 16, preserving content and seed identities. Existing dev.2 story imports remain restricted to the exact checked names-only pack change.

## 0.5.0-redux-dev.3 - PSI names, combat UI and save-restore fixes

- Read the PSI-name table from CoilSnake's patched assembly pointer. The former fixed address held unrelated script bytes, producing names such as `103`. Validate the pointer and names during conversion.
- Recreate the PSI list in front of the pause menu and repaint older format-16 PSI-menu checkpoints after loading. Lifeup heals Ness and spends 5 PP through ordinary inputs.
- Add a checked dev.2 â†’ dev.3 story-save importer for the exact names-only content change. Require empty destination saves, preserve the previous installation and reject other content pairs; randomizer seeds remain on their original content.
- Apply Redux's delayed Talk/Check window creation: empty space no longer leaves an invisible window behind later battle text, and the removed quick-check sound stays removed.
- Suspend cutscene letterbox updates during battles. Repair the distinctive bad masks in older Redux quick saves without restarting the fight or changing progression.
- Reload the stat-growth asset cache when resuming between level-up messages; fix an attacker-name stack-buffer overread with six-character Redux names.
- Fix managed Redux story backup identity and use one production launch path for story and seed sessions, covered by launcher regression checks.
- Add optional structured QA observations and a bounded Jev runner. Actual copied Starman combat, level-ups and post-fight dialogue return to roaming; normal NPC conversation and empty Talk/Check â†’ natural Onett combat/victory also pass. Player and observer state match at 66 combined checkpoints. Full story and randomized playthroughs remain unverified.

## 0.5.0-redux-dev.2 - audio, door timing and gameplay checks

- Reviewed README, credits, setup, HD/widescreen, randomizer descriptions and source/license status against the current build. Recorded the retained native foundation and upstream license review; private visibility is explicitly a precaution, not permission to distribute.
- Refreshed player documentation in the tester ZIP and added the source/license notes. Package documentation links now point to shipped documents or the repository, so source-only reports and screenshots do not become broken local paths.
- Fixed a native MSU transition bug: a previous SPC Sound Stone recording could continue underneath its PCM replacement. The native music command now stops that sequence while retaining SPC effects.
- Added verified checks for all eight recordings, SPC effects under MSU, missing-track fallback, all 164 real PCM loop/end boundaries and fast, slow, quarter-volume and full-volume fades.
- Added doubled exit/entrance transition timers as Companion QoL, following upstream's optional `fast_doors.ccs` hook (disabled in the pinned upstream import list). Twenty-one native exit/palette/brightness cases pass for Redux and original EarthBound, with the original profile retaining its timing.
- Added normal-button gameplay from naming through house doors/stairs, Mom's dialogue, the clothes-change warp and outdoor movement, for both Redux story and a generated seed. Replays observe the wandering NPC and cold-restore between checkpoints. Added an actual 1080p capture.
- Native development checks and original-profile regressions pass with the updated engine. Full story/randomized playthroughs, soundtrack listening and every story audio transition remain unverified.

## 0.5.0-redux-dev.1 - private development tester

- Added guided owner-ROM setup for a separate MaternalBound Redux profile. A frozen helper downloads the pinned source, repairs compiler compatibility, compiles and converts locally; testers need neither Python nor Git.
- Converted the complete reachable dialogue graph, maps, shops, enemies, SPC tracks, expanded PSI, enemy and party artwork, names, cast, credits and photo data for the pinned active-source target.
- Added native typed commands and movement helpers, Redux controls/stamina, all eleven inventory-free Jeff Tools, expanded equipment/resistance previews and native combat/item/stat fixes.
- Fixed scene completion, invisible controllers, mosaic fade, object allocation, teleport cleanup, bicycle leader/revival behavior, door bounds, interrupted stairs and cast scrolling.
- Ported font-aware menu highlights and the delivery letterbox hook; delivery music starts after its fourteen-frame opening.
- Added quick-save format 16 with ending continuation and pointer reconstruction. Original, Redux and randomized adventures keep separate save namespaces.
- Added Story Shuffle v3 with separate original/Redux progression policies, exact content hashes and independent whole-pack checks. Each edition passes 1,000 seeds and all 30 option combinations; unknown packs remain locked.
- Fixed fresh MSU downloads so output handles close before checksum verification and installation. Setup can repair invalid or interrupted tracks without discarding verified files.
- Added actual launcher/gameplay captures, source/compiler patches, reproducible package tooling and metadata validation reports. The clean ZIP test uses a headered owner ROM, no Python on PATH, a real soundtrack repair, native story/randomized openings and save-isolation checks.
- Accounted for all 105 dialogue-excluded spans in a source-pinned ledger. Classification is not complete assembly equivalence or full gameplay verification.
- **Full MaternalBound compatibility remains incomplete.** Full story/randomized playthroughs, all combat combinations, listening/transition coverage, live photo collection and developer/debug parity remain unverified. The older v0.4 package remains the original-story preview.

## 0.4.0 — private preview

- Added a ROM-free first-run setup flow with clean-USA-ROM validation.
- Bundled a standalone extractor so testers do not need Python.
- Added optional installation and repair of the complete 164-track MSU pack with per-file integrity checks.
- Added the Story Shuffle v2 native randomizer, deterministic recipes, isolated saves, progression guards and recovery tools.
- Added 1080p through 4K and ultrawide presets, expanded field of view, Scale2x, color grading, depth effect and scanlines.
- Added controller remapping, hotplug, analog movement, sprint, quick dialogue and configurable gameplay conveniences.
- Added crash-safe quick-save banks, automatic session backups and guided save restoration.
- Added ROM-derived-content gates to release packaging and the checked-in repository audit.

See [validation/TESTER-PACKAGE-REPORT.md](validation/TESTER-PACKAGE-REPORT.md) for the exact archive hash and bounded validation results.
