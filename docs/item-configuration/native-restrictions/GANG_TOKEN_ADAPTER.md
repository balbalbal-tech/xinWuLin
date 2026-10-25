# Gang-token: generic restriction producer with a closed post-copy helper path

This source-evidence adapter adds only `settings/item/gang_tokens.txt`, genre 0 /
detail 155. `RecoveredGangTokenSubset` is appended at ordinal 14 after left-pearl.
It does not enable equip, grants, inventory mutation, scripts, saves or admission.

## Exact source scope

Original revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
The table contains 20 numeric descriptors in 22 physical rows (header plus one
non-descriptor row), 30 columns and 4,232 bytes, GB18030 / CRLF / final CRLF.

- SHA256: `53ee7d03105c0c579b36b184a330569fa6f67d34889069a8e33d60fdca8d7470`
- Git blob: `5aab431902a5304bb117ad67ff5db0f3e7aa3db5`
- All 60 authored restriction cells (columns 16, 17, 28) are empty. The native
  integer getter supplies zero; body is decremented before low16 construction.
  Stored values are sex 0, body -1, route 0. They are not immediate constructor
  constants, and blanks are still retained as raw evidence rather than rewritten.

The adapter uses the unchanged default CRLF reader. A wrong explicit LF format
is rejected, not normalized. Every physical row hash, exact table length, SHA256,
Git blob, tuple and full raw configuration is authenticated. No canonical source
identity or winner-selection policy changes.

## Native producer and constructor

`GANG_TOKEN_PINS.json` authenticates the entire data-only ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, 16 complete
FDEs and selected byte windows. Previously established getter/default/template-copy
closure is independently rechecked. `gang-token-disassembly.txt` contains those
complete bounded functions; no original binary or Lua was executed.

1. Initializer literal `\settings\item\gang_tokens.txt` at 0x13ef0c0 is passed
   by relative call 0x78a222 to loader 0x78a288.
2. Genre 0/detail 155 bypasses the book, genre-2, armory, ornament,
   genre-1/genre-2, and left-pearl branches. It reaches generic 0x78b627 and
   shared restriction producer 0x78b87f. Column16/default0 -> template+d4;
   genre-1 scaling is bypassed; column17/default0 -> +d8, then decrement at
   0x78b923; common column28/default0 at 0x78bdb6..0x78bdf5 -> +f0.
3. Constructor 0x77aea6 writes the genre/detail keys through setters 0x74cf32
   and 0x74cf68, preserving detail 155 as an unsigned byte. Its genre-0 path
   bypasses special details 107/112, 113..117, 119..121 and 122. Generic block
   0x77b66d copies low16 template+d4 / +d8 / +f0 into item+8e / +90 / +9c
   at 0x77b680..0x77b6cc.
4. Unlike the preceding left-pearl family, this path then **calls 0x77c27e**
   at 0x77b6ec. Merely observing the initial three stores would not close the
   post-copy behavior. Its selected path and every called routine are addressed
   below, without executing them.
5. After the helper returns, construction copies item+8a to +96, calls the
   pinned flags-only setter 0x74cee6 (writes item+624), and copies other fields
   into +564..+56c. Detail 155 skips the <=14 special store. The final property
   store targets +78 before jumping to stack epilogue 0x77c0c2. None overwrites
   +8e, +90 or +9c.

The static `g_nItemEquipMap` relocation resolves GOT 0x1e896c0 to map0x1e96400.
Its 72-byte hash is
`5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848`;
detail155 occurs at index20. This is default-slot classification, not permission
to equip, a successful runtime table load, or a selected source-tuple winner.

## Closing helper 0x77c27e without running RNG or claiming state ownership

The entire helper FDE is 0x77c27e..0x77c6ee. On its genre0/detail155 path:

- 0x74cf50, 0x74cf86 and 0x74cfbe are pinned read-only key getters for item
  +62c/+62d/+62e. Their complete FDEs contain no item-memory writes.
- The book-detail checks fail. Read-only predicates 0x74d1fe (genre0/details
  113..117), 0x74d250 (119..121) and 0x7552b2 (122) all return false for
  detail155. Complete predicate bodies and their getter callees are pinned.
- The helper obtains a template via the already-pinned 0x78c5c2 and copies
  0x114 bytes to a **local** buffer, not onto the item. On the selected
  valid-template path its direct item writes are only +70 and +8a.
- Detail155 bypasses the <=14 branch at 0x77c475..0x77c488. At
  0x77c598..0x77c600 it also fails both supported ranges 100..122 and
  152..154, taking the jump to 0x77c6d8. The property helper 0x77c6ee and
  book helper 0x77c9da are therefore not called on this selected path.
- Calls to 0xf62943, 0xf628b4 and 0xf628c6 have separately pinned complete
  FDEs. Static inspection shows they read/write the fixed DWORD at0x1e9cda0
  and stack locals; no item pointer is accepted or item memory written.
  The helper saves the read DWORD to a local and passes that saved value to
  0xf628b4 at0x77c6dd before returning. This is a **static control/data-flow
  observation only**: no RNG was executed, no runtime seed/state was sampled,
  and no state ownership, concurrency safety, generation result or restoration
  behavior in a live process is claimed or implemented.

These pins close the restriction-field preservation slice only. They are not
an implementation of the helper's random properties, template lookup success,
complete constructor, equipment predicate or transaction.

## Compatibility and bounded verification

Only two production files change: the exact family registry and the authenticated
three-field adapter's detail allowlist. The byte-reader LF opt-in from left-pearl
is a required prior dependency and is unchanged here. Strict numeric parsing,
ordinary compatibility type, separate Book view and all old enum values remain
unchanged. Full raw source data is retained.

All 38,339 canonical descriptors are reclassified without identity changes:
17,748 Equipment + 273 Book + 20,318 unsupported = 18,021 partial source views.
The previous ten-family 18,001-row evidence and actual default JSON query output
is unchanged. The same snapshot program is independently compiled against the
pre-change left-pearl Host and the candidate. Baseline SHA256:
`9a2b34adbbc3073b5e21e0c8f1f6389ffe0b018c3ad4e2f9f8111cd1b8feec9c`.

```sh
python tools/source-gang-token-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/gang-token-pins
dotnet build tools/source-gang-token-restriction-check/SourceGangTokenRestriction.Check.csproj -c Release -m:1
dotnet tools/source-gang-token-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
```

The Python source projection is independent of the compiled query; all20 rows
are compared exactly. Checks are configuration-only, covering every new row,
all canonical classifications, old-family parity and wrong-format rejection.
No full regression, Host entry point, original GS/Lua, actor, gameplay, equip
predicate, RNG or script execution is invoked. Remaining unsupported families
stay unsupported; source-declared reward/drop/task candidates are not grants.

Recorded result: real Host Release compile passed with 0 warnings / 0 errors;
662 Host PDB documents matched with 0 mismatches. The checker passed
76,928 pure assertions, all20 independent Python-pinned row comparisons and the
unchanged 18,001-row old-ten-family digest. No full regression was run.
