# Redux theater ticket follow-up

Fix for [the follow-up on issue #15](https://github.com/rages4calm/earthbound-companion/issues/15#issuecomment-7359936678). Published in [1.0.40 / platform preview.47](RELEASE-1.0.40.md); see the [release verification](../validation/release-1.0.40.json).

The earlier fix prevented a crash while awarding a Show ticket. It did not check the complete purchase and theater-entry sequence. With Redux's Keys option off, the source script gives a physical ticket, but the native inventory moved it into a shared key-item pool. Redux's Keys menu reads flag 788 instead, so the ticket was invisible in both menus. The doorman's physical-ticket script also lost the selected character register while checking the Keys setting.

`native-redux-show-ticket.patch` keeps Redux physical Show tickets in Goods and preserves the character/slot registers for the exact legacy inventory-read branch. Keys-on purchases still use Redux's existing flag-based menu. Original's key-item handling is unchanged.

The existing recovery routine now moves previously hidden Redux tickets back into an available active-party Goods slot when loading or returning to idle overworld play. If every bag is full, it retains the ticket until room is available; repeated recovery does not duplicate it. No save-format or asset rebuild is required.

## Verification

- Reproduced the money deduction and hidden ticket using both compiled vendor scripts before the fix.
- Passed 12 complete purchase branches and doorman acceptance checks: both vendors, both Keys settings, and three possible recipients. Money decreases by $30; physical tickets are consumed and the theater entry flag is set.
- Passed recovery with full bags, a freed slot in a later party member's bag, and repeated recovery.
- Passed the earlier 12 award-tail checks, Original flag/pool checks, and Zombie Paper/register regression checks in both editions.
- Native build checks passed. All 34 patches reconstruct the two modified files exactly from pinned upstream. Both Windows and portable bootstrap lists include the new patch.

These are isolated native Windows fixtures using private assets. The purchase fixture starts at the actual purchase branch after the menu choice. The two doorman walking subroutines are stubbed only in a private RAM copy because this fixture does not load movement banks. It verifies ownership, consumption and entry flags, not a full walking route, hardware Android gameplay, or every platform binary. Owner saves and installations were not changed.

See [machine-readable results](../validation/issue15-ticket-ownership.json). RecompLauncher/store integration, launch arguments, updater behavior and translation packs are unchanged.
