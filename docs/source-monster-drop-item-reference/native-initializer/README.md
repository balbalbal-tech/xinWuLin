# Native initializer path participation — not a winner

The ambiguity for exact drop tuple 2/1/11 now has additional static evidence: `settings/item/other.txt` is explicitly passed to the common native template loader in the traced initializer; `settings/item/other1.txt` is not listed in that initializer. **Both exact corpus matches remain in the result. Neither is automatically selected or admitted.**

## Proven chain

- Fixed GS revision: 5988037fa7f800370581c30c23d3b12a37655a9c. Derived data-only ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
- Startup call slice 0x4b0b9a–0x4b0ba9 loads GOT 0x1e8d660, then calls initializer 0x78a040. ELF `R_X86_64_GLOB_DAT` relocation names that slot `g_ItemTemplate` (symbol value 0x29373a0).
- Drop constructor/dispatcher slice 0x77aed9–0x77aefc loads the same GOT slot for lookup 0x78c5c2. This connects the initializer and lookup receiver; it does not prove a runtime startup succeeded.
- Full initializer FDE [0x78a040,0x78a288) contains 30 ordered literal-path calls. Twenty-nine call common loader 0x78a288. `surface.txt` calls different loader 0x78c11e and is explicitly distinguished, not assumed to populate the same map.
- Other literal at VA 0x13eef0f is `\settings\item\other.txt`; call 0x78a0df passes it to 0x78a288. All 30 literals/call addresses are recorded in evidence.json and the query module. Source path comparison is exact, ordinal, with only the documented virtual-root/backslash spelling represented as repository paths.
- Common loader passes its path argument to file/table open at 0x78a2c7. On table availability, it traverses physical rows starting at 2. Column 2 is narrowed to key byte 0, column 3 to key byte 1, and column 4 to key WORD at +2. Negative read results skip the row. This matches the tuple fields used by the lookup key, rather than inferring Genre solely from the file name.
- At 0x78bfd1 the loader probes the same receiver/key map helper 0x792926 used by lookup. It constructs key+payload and attempts insertion at 0x78c08b. The initializer annotation does not emulate parsing, insertion, duplicate precedence or load success.

## API

`exactQuery.ReadInitializerEvidence()` retains the exact query, every row, and every candidate object. Each candidate receives zero or more original initializer calls and one participation status: common loader, different loader, or not listed in this initializer. It never filters/ranks candidates, normalizes a tuple, mutates a reference, performs native lookup or issues an item. All result RuntimeEnabled flags are false.

Not-listed is bounded negative evidence about this one initializer, not universal exclusion. Literal absence is not proof against dynamic paths, other initialization or configuration versions. Raw ambiguity, canonical opaque data, parser eligibility, native duplicate precedence, source file availability, category dispatch, ownership and item transactions remain distinct unresolved questions. Previously recovered normalized lookup-key projection remains separate.

## Verification

The bounded actual Host build uses existing compiled dependencies, without stubs. The repeatable checker takes the pinned referenced-content-index path, annotates all 383 drop INIs, verifies candidate identity/count/order preservation, and checks the drop027 other/other1 split without selecting a winner. Only configuration and static source evidence are examined; no original binary or gameplay is executed. Attached configuration-check-result.json records exact counts.

Shared investigation: native initializer/common-loader offsets were cross-checked against the item worker's cloth-disassembly/CLOTH_PINS; this overlay adds the startup/global closure and non-destructive candidate annotation rather than modifying restriction adapters.
