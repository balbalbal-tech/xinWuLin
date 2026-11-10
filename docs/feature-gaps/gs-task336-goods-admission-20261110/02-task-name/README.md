# Task slot336 explains the 74f234 equipment prerequisite

This is a separate follow-up source candidate, not an amendment to the frozen83-byte helper report. No GS/Lua/native instruction was executed. Existing ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf and original GS revision5988037fa7f800370581c30c23d3b12a37655a9c are fixed throughout.

## Stronger field identity, from two independent sources

The former unnamed indexed read is the same saved-task storage exposed by original Lua GetTask, not evidence of a generic combat attribute:
- Exact registration pair at1e9ad70 contains the string pointer154da8c (`GetTask\0`) and functione3b51d. Both were read directly from the hash-verified ELF.
- Complete FDE e3b51d–e3b60b reads the requested numeric slot and calls4e76b6 at e3b5dd after selecting a player. Existing context audit separately describes explicit/current PlayerIndex selection; this follow-up does not reimplement that authorization.
- Complete FDE4e76b6–4e76df adds+68f8 and passes the unchanged key to7e61e2. This is the identical getter and layout used by74f234 with constant0x150=336. The existing player-cohort construction report also proves the corresponding0x40000-byte storage is initialized, without granting later gameplay authority.
- Fixed original `script/lib/globalfunctions.lua`, blob ad7881bad03bc7b8a2d4af627899b694ca70f7f6, SHA2562bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae, uses `SetTask(336, GetTask(336)+nCount)` in `ShiMen`, with message 师门威望. Overflow from the Popur reward path uses the same slot and label. A separate reward type4 adds nValue to336 and calls it 师门贡献度. The actual raw lines and exact GBK-decoded excerpts are preserved in evidence.json. These two authored labels are both retained, rather than silently normalized.

Thus this prerequisite compares item-like DWORD+4dc against a saved task336 value associated by original reward scripts with 师门威望/师门贡献度. It is not the independent required-level field+8c and should not be implemented as `player.Level >= weapon.RequiredLevel`. The native read is signed32 and the check is <=. No synthetic positivity condition, reward policy, permission, decrement or purchase cost is inferred.

## Still missing on the item side

A bounded displacement search of the already relevant item-code interval74c000–78c678 found the known consumer and a complete-FDE copy routine7842d4–784b9e. At7847da/7847e4 this routine copies source DWORD+4dc to destination DWORD+4dc. Exact full function bytes/hash are included. This proves propagation, not the first producer, table column, default, or selected weapon value. The scan is deliberately not a full-ELF proof that no other writer exists; computed addressing, bulk initialization and writers outside the interval remain possible.

The earlier caller passes a nested pointer from outer+8. Saved-task layout is now identified, but this report does not establish the current ownership/lifetime of that nested pointer or every path reaching the predicate. No new server or client admission is enabled. A passing leaf is not full CanEquip, same-slot transaction permission or original behavior parity.

## Useful implementation consequence

Keep an explicit gap for original faction-related saved-task prerequisites and item-side threshold production, separate from level/gender/career metadata. A NEW two-stick trial may deliberately omit original gameplay prerequisites only with its own documented policy; it must not claim the omission is proved original permissiveness. Future second-prototype planning cannot infer these thresholds from blank weapon-table cells.

Artifacts are4 fixed-span asm files, evidence.json and this report. Exact source SHA/blob, registration bytes, function FDEs, call encodings and Lua excerpts are included. They are source audit evidence, not tests of a running GS or any reconstructed gameplay implementation.
