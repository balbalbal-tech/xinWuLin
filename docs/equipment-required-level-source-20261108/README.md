# Equipment required-level column: conditional initial storage

This recovers one additional source transformation, not a CanEquip rule.
Physical column15 (`要求等级`, zero-based14) in the five source equipment tables
feeds template+D0; the ordinary genre0 constructor branch writes its low16 bits
to item+8C. Blank input supplies the native getter's caller-default zero.

**No runtime reader, item admission, actor-level check or inventory is changed.**
The existing strict OriginalEquipmentSource reader must continue rejecting
missing RequiredLevel. An initial zero is not proof that the item can be worn at
level zero/one, that its final level remains zero, or that other restrictions pass.

## Exact provenance and control flow

GS source commit5988037fa7f800370581c30c23d3b12a37655a9c. Original tables are the
existing exact-byte weapon/cloth/cap/shoe/ring witnesses. Each table's full byte
length, SHA256 and Git blob is verified. REPORT.json supplies original GitHub URLs,
all-row projection digests, and all843 empty-level row identities/hashes.

This audit uses **archived data-only disassembly**, not execution or a fresh read
of the original ELF. It reconstructs machine bytes from the disassembly, requires
complete address coverage, and matches the prior pinned whole-function hashes for
loader78a288..78c11d, constructor77aea6..77c0cc, both payload-copy adapters,
lookup78c5c2, integer getterf5afd8 and cell getterf5b6f0. Their original ELF identity
is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

Exact checked operands:

- 78b852 selects integer-getter vtable slot50.
- 78b866 supplies template+D0;78b870 supplies default0.
- 78b875 selects one-based column15;78b87d invokes the getter.
- Constructor local template base is rbp-140;D0 therefore maps to rbp-70.
- 77b66d reads that DWORD;77b679 writes DX to item+8C, preserving low16 bits.

The existing complete loader writer inventory has no later direct or getter
write overlapping D0..D3 after78b87d. This fact is checked without changing that
inventory. Family route proof is inherited explicitly from
../item-configuration/native-restrictions/REPORT.md, CLOTH_ADAPTER.md and
FAMILY_ADAPTERS.md: genre0/detail0..14,100/109,101/110,103/108,102 reaches the generic
loader and constructor branches. Matching header names alone do not establish
that path. Existing getter and payload-copy proof is CLOSURE_PINS.json.

These are conditional declaration projections: exact declaration selection,
duplicate winner and the eventual full native runtime state are not simulated.
Only empty or canonical signed Int32 spelling is projected. Missing columns,
noncanonical text, Unicode numbers and out-of-range values remain unsupported.
Blank is retained as parsedInt32=null, unlike authored zero; getterInt32 is0 for
both. Low16 bits are represented unsigned, not interpreted as a gameplay limit.

## Actual source coverage

15,163 genre0 equipment rows:

- Weapon2738 rows:0 blank levels.
- Cloth3639 rows:357 blanks (detail100:355;detail109:2).
- Cap3444 rows:276 blanks (detail103).
- Shoe3234 rows:210 blanks (detail101).
- Ring2108 rows:0 blanks.

The843 rows are fixed in REPORT.json by family, physical line, tuple, name and
raw-row hash, with raw/parsed/getter/initial-bit values. Their other fields,
including missing weight, script path and body/faction rules, are not repaired.

## Precise remaining blocker

The proof ends at the source-derived initial item+8C store. For example, the
same constructor subsequently calls77c27e at77b6ec and74cee6 at77b721. This audit
does not establish every later helper's preservation of+8C, nor follow the full
actor-level comparison or all native CanEquip/script branches. A future bounded
initialization projection can expose this provenance separately; changing current
RequiredLevel parsing or admitting these rows requires separate consumer closure.

All-branch checks found existing adjacent sex/body/route adapters and columns5/6
initial-write projections, but no explicit column15 initial-write projection.
The earlier source-coverage audit835adf4b inventories selection coverage; this
change proves a specific additional transformation rather than repeating counts.

## Reproduction and verification

    python tools/equipment-required-level-source/verify.py . > report.json
    python tools/equipment-required-level-source/test_verify.py

Five unittest methods pass, covering real source closure,843 exact empty cases,
blank versus authored zero, signed extrema/low16 narrowing, unsupported spelling
and range, missing/conflicting disassembly bytes, instruction-byte corruption and
original-table corruption. Corruption is in memory; no witness is edited.
Two final complete runs produced byte-identical JSON. git diff --check passed.
No original executable, Lua, guding resource, C# build, Host, Client, Store or scene
was read/executed for this slice. Only the allowed source tables and already
tracked disassembly/pins were read. Reused clean worktree; available space stayed
2.5GiB, no new checkout or large stage. Base is main b40e2c878.
