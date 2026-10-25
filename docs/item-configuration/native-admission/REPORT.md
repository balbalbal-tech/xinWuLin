# Native equipment eligibility: bounded static recovery

Original GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`; data-only unpacked ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original executable, loader, server or gameplay code was run. `pin_native.py` rechecks the entire ELF, exact FDE ranges, bytes and registration pairs. Names for non-exported helpers are analytical labels; misleading objdump nearest-symbol labels were removed.

## Confirmed native branches

The function `0x763f18..0x764c52` contains the literal `CanEquip` script call near its end. It is a multi-gate eligibility candidate, not a recovered single pure sex/body predicate or proof of the complete equip transaction.

Within this function (all comparisons below use the machine widths shown):

1. **Route-associated field** `0x764429..0x764469`: if signed16 item+`0x9c` > 0, it must equal sign-extended signed8 actor+`0xd2`, otherwise returns zero.
2. **Sex-associated field** `0x76489a..0x7648da`: if signed16 item+`0x8e` > 0, it must equal sign-extended signed8 actor+`0xd1`, otherwise returns zero.
3. **Body-associated field** `0x7648da..0x76491a`: if signed16 item+`0x90` >= 0, it must equal sign-extended signed8 actor+`0xd0`, otherwise returns zero. A negative field bypasses this check; zero does NOT bypass it.
4. **Additional sex gates** `0x76491a..0x76499a`: the item secondary-key getter `0x74cf86` returns byte item+`0x62d`; value8 with actor sex byte2 returns zero; value10 with actor sex byte1 returns zero. These branches exist independently of the ordinary positive sex requirement. Do not replace the whole eligibility function with only three equality checks.

Actor field names are independently anchored to exact Lua registration pairs and bodies:
- `GetSex` -> `0xe5876c`: returns signed actor+`0xd1` directly.
- `GetBody` -> `0xe63134`: returns signed actor+`0xd0` **plus one**.
- `GetPlayerRoute` -> `0xe653a2`: returns signed actor+`0xd2` directly.

Thus applying the table body number directly to the internal actor byte would be wrong. The numeric identities of this reconstruction's appearance aliases are not interchangeable with these original native fields.

## Loader/construction progress, explicitly partial

The original `\\settings\\item\\weapon.txt` string is passed to `0x78a288` by the load sequence at `0x78a089..0x78a093`. This loader is shared with other item tables. In the generic branch, integer column16 is written into template-buffer offset`0xd4`; column17 into offset`0xd8`; at `0x78b91d..0x78b926` that second value is decremented by one. Other item-domain branches also exist, including packed-pair readers. The template is then copied through `0x792988`/`0x792a30` into the indexed catalog.

Construction `0x77aea6` obtains a template through `0x78c5c2` and copies 0x114 bytes to a local buffer. The ordinary default block at `0x77b66d` transfers the template local corresponding to offset`0xd4` into signed16 item+`0x8e`, offset`0xd8` into item+`0x90`, and offset`0xf0` into item+`0x9c`. This aligns with the observed sex/body/route comparisons, but complete genre/detail branch reachability, the template adapter copy contract and every table getter's empty-cell/default behavior have not yet all been closed.

## Why no live enforcement change

The predicate includes many earlier gates, recursion, inventory/actor lookup, item-domain special cases and a final script callback; none can be discarded on the strength of this bounded slice. Original table-to-template adapters, actor initialization/numeric domains and reconstruction save/receipt compatibility must be closed before changing admission. Existing test items deliberately admit legacy restricted rows; silently activating restrictions would change accepted saves/loadouts.

## Next concrete recovery

Inspect exact `0x792988` and `0x792a30` adapter copies, `0x78c5c2` lookup and `0x4bab46` virtual table getter binding to establish column numbering/default zero; then trace the ordinary genre0/detail0..14 branch through `0x78a288` and `0x77aea6`. Verify source sex/body/route initialization versus the reconstruction's actor fields. Keep the recovered predicate separate from live admission until a compatibility policy is explicit.

Artifacts: `NATIVE_PINS.json`, `bounded-native-disassembly.txt`, `pin_native.py`. Static byte/range checks pass. No compilation/gameplay testing is claimed for this documentation-only recovery.
