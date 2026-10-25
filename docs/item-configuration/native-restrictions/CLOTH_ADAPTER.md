# Cloth restriction adapter: traced common native branch

The canonical restriction reader now exposes `Equipment` as the common
`SourceEquipmentRestrictionEvidence`, retaining `OrdinaryWeapon` as a compatibility
view only for weapon rows. `RecoveredClothSubset` is explicitly partial, like
`RecoveredOrdinaryWeaponSubset`; neither is an Equip decision. Raw descriptors are
unchanged. No saves, admission policy, or live equipment callers change.

## Native closure (not matching labels)

Verified data-only original ELF SHA256 is recorded in CLOTH_PINS.json. Its literal
`\settings\item\cloth.txt` at VA 0x13eee7a is loaded into RSI at 0x78a063 and
passed to loader 0x78a288 at 0x78a06d. Exact enclosing FDE functions and hashes are
included, with stripped misleading nearest-symbol names in cloth-disassembly.txt.

Pinned cloth rows have genre 0, detail 100 or 109. Loader extracts these key bytes
from native columns 2 and 3 (0x78a38b..0x78a42d). Both values follow:

- 0x78a591: exclude genre-0 details 107/112;
- 0x78aa6c and 0x78add2: exclude genre-2 branches;
- 0x78af31: exclude genre-0 details 113..116;
- 0x78b0ec: exclude genre-0 details 119..121;
- 0x78b20a: exclude genre 1 and genre-2 alternatives;
- 0x78b4bf: exclude detail 122, reaching 0x78b627 then 0x78b87f.

The shared getter at KTabFile vtable +0x50 is already pinned in CLOSURE_PINS.json:
1-based row/column, supplied default zero for empty/missing cells, atoi for populated
cells. Adapter deliberately supports only canonical signed-int32/blank spellings.
Native column 16 writes template +0xd4; genre 0 avoids the genre-1 scaling branch
at 0x78b8be. Column 17 writes +0xd8 and subtracts one at 0x78b923. Column 28 writes
+0xf0 at 0x78bdf3. These are zero-based source indices 15, 16 and 27.

The same template lookup/payload copy is pinned in CLOSURE_PINS.json. Constructor
0x77aea6 has template local base rbp−0x140. Genre 0 takes the equipment path;
details 100/109 avoid 107/112, 113..117, 119..121 and 122 branches at
0x77b2aa..0x77b5b3, reaching 0x77b66d. Sex local −0x6c writes low16 to item +0x8e
at 0x77b68c; body local −0x68 writes low16 to +0x90 at 0x77b69f; route local −0x50
writes low16 to +0x9c at 0x77b6c5. Thus raw body zero becomes signed16 −1, not zero.
The existing signed sex/body/route comparisons are unchanged. Detail-8/10 sex
conditions cannot fire for cloth 100/109. This does not prove every other CanEquip
gate, faction behavior, script callback, or save/actor-alias compatibility.

## Exact source domain and validation

Only cloth SHA256 `250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6`
and Git blob `6ca6249ec88f42b7d788f3397bbf98d95263d31c` are admitted to this evidence
view. The owning canonical reader supplies full tuple/physical-origin descriptors;
lazy whole-table reconstruction validates each raw-row hash and final source hash.
Raw origin JSON/hash must agree before adapting. No file fallback is added.

Static exact-byte reconstruction validated all cloth rows, including 2,389 detail-100
and 1,250 detail-109 descriptors (3,639 total), all within the strict numeric domain.
Example physical line 14 is retained verbatim in CLOTH_PINS.json. Combined canonical
query coverage is now 6,377 partial equipment descriptors (2,738 weapon + 3,639 cloth)
and 31,962 unsupported table-family descriptors. Cap/shoe/ring and other families
remain unsupported pending a separately admitted trace/domain patch; matching
headers alone do not enable them.

Actual Host compile: zero warnings/errors. PE/PDB source checks: zero mismatches.
No native binary, Host, gameplay, or predicate was executed.
