# 1.0.29 / platform preview.39 - Redux ticket-award crash

Fixes the `invalid char_id=0` crash when buying a Show ticket with the Redux Keys menu disabled, including Topolla Theater in Fourside and the other ticket vendor. The flag check no longer destroys the selected item recipient on this specific legacy key-award branch. Normal flag commands, Original scripts and item-register conventions are unchanged.

Existing saves, installed game data and achievements remain compatible. No ROM or game assets are distributed. Desktop users can use the launcher's Updates page; Android users install the matching APK over the existing app (ARM64 for phones/tablets/handhelds, x64 for x64 Android emulators).

Verification: reproduced the exact pre-fix fatal error in the compiled Redux ticket-award tail; all12 combinations of both vendors, three recipients and physical/key-pool routes pass after the fix. Original/Redux flag behavior, earlier courier handoffs, receipt slots, full-inventory refusal and native launcher/input/audio contracts pass. The dialogue source reconstructs through all27 registered patches from pinned upstream. These are isolated script fixtures, not a full purchase-scene or campaign playthrough. Platform build/package checks are recorded separately in validation/release-1.0.29.json after publication.
