# Reached original template movement byte and refresh

Three complete original functions (9591 bytes) were freshly verified against the fixed ELF; see SOURCE_PINS.json. Original NPC bytes are reused from server-business/Online/CombatTestMap/Resources/npcs.original.txt and verified against SHA256 914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47.

The finite row projection uses the existing raw KTab cell reader: column 2/default 0 is truncated to the kind byte, and column 6/default 0 is truncated to template+4E. Rows are explicit reached parsing observations; this does not recover full template-name admission, key insertion, world selection or NPC construction.

For the separately reached non-kind5 branch at 5ad5fb, the component writes the mutable NPC D5 byte, rereads it as signed for attribute99, then rereads it again as signed for attribute9A. Callback changes between writes are observable. It does not replace these initial writes with refresh60a824. A NEW explicit rejection prevents applying this branch to kind5, whose original control flow bypasses the D5 assignment and instead uses the separate global-base branch.

Tests then invoke the actual restored60a824 on the same held D5. Later changing the observed D5 to200 yields signed-56 and the ordinary refresh lower bound1; it does not reload the original template. Kind7 tests explicitly choose its unlinked ordinary branch, not a fabricated associated player.

Original9061b6 and94d6c2 can subsequently update D5. Those producer gates and configuration lookups are not executed by an arbitrary observed-field change in the test. No claim is made that every source row is a live or enabled NPC, that D5 remains a template constant, or that this reached slice replaces the frozen constructor. No Host or network entry is modified.

Validation: 4941 original non-kind5 row observations with nonempty bounded names, 19773 checks, exit0 in3.01 seconds, no warning/error or guard trigger. Repeated names are deliberately separate reached row observations, not a claim that all become distinct template-map entries. Tests include signed-byte limits, current-byte mutation, callback mutation between99/9A writes, and kind5 branch rejection. Original shared lock and120s/1024MiB/768MiB limits retained.
