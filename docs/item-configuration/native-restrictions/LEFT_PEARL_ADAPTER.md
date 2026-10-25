# Left-pearl: separately traced producer and constructor, exact LF source bytes

This adds only `settings/item/left_pearl.txt`, genre 0 / detail 122, to the
source-only partial restriction query. `RecoveredLeftPearlSubset` is appended at
ordinal 13; prior ordinals and query shapes stay unchanged. It does not implement
or enable equip, grants, scripts, actors, inventory writes, saves or admission.

## Source identity and the real format boundary

Original revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.
The table has 879 numeric descriptors in 880 physical rows (including header),
30 columns and **178,095 bytes, GB18030 with LF separators and a final LF**.

- SHA256: `d67cd2dbce78df56327c9c2e2d208af25fcc40e424bd82af08d7c92d96b04c05`
- Git blob: `0b581f96b93e27880a86e9ceed189597febceb51`
- The 2,637 authored restriction cells (columns 16, 17 and 28) are all empty.
  The proven integer getter supplies zero; body is subsequently decremented.
  This yields stored sex 0, body -1 and route 0. These are **source defaults and
  a decrement**, not the direct constructor constants used by the book adapter.

The previously CRLF-only `CanonicalItemSourceBytes` could not reconstruct this
family. An explicit `CanonicalItemSourceLineEnding` parameter now allows LF;
its default remains CRLF for every existing caller. Only this pinned family
opts into LF. Unsupported enum values are rejected. No newline autodetection,
normalization, fallback, row-identity change or broad byte acceptance was added.
All row SHA256 checks, length, table SHA256 and Git blob checks still apply.

The wrong CRLF-with-final-CRLF reconstruction is 178,975 bytes and hashes to
`e49b9df508709b0ce82c780d0f557f1699e11c083b924a076382ca29fe37a827`.
Both default and explicit CRLF calls are rejected for this table. Explicit LF
is rejected for the existing book table, and unsupported enum values fail closed.
The checker also verifies old default/explicit CRLF book bytes are identical.

## Native evidence, not header inference

`LEFT_PEARL_PINS.json` authenticates the data-only ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, the complete
initializer, loader and constructor FDEs, selected instruction windows and the
previously proven getter/default/copy closure. `left-pearl-disassembly.txt` contains
those complete bounded functions. No original binary or Lua was executed.

1. The initializer passes literal `\settings\item\left_pearl.txt` at 0x13ef159
   through relative call 0x78a281 to loader 0x78a288.
2. Genre 0 / detail 122 bypasses the book 107/112, genre-2, armory 113..116,
   ornament 119..121 and genre-1/genre-2 special branches. The explicit test
   0x78b4bf..0x78b4dd selects detail 122. Its dedicated property mapping ends
   with a jump at 0x78b622 to the shared restriction producer 0x78b87f.
   This is not an assertion that the whole loader is generic.
3. Integer column 16, default 0, is written to template+d4 at
   0x78b87f..0x78b8be. The subsequent genre-1 scaling is bypassed because
   genre is zero. Column 17, default 0, writes template+d8 at
   0x78b8de..0x78b91d, then the int32 value is decremented at 0x78b923.
   The common column-28 integer read at 0x78bdb6..0x78bdf5 writes template+f0
   with default 0. None of the intervening path writes replaces these fields.
4. The established 0x114-byte template-copy and lookup closure preserves these
   offsets into the constructor's local buffer. In its genre-0 branch, after
   rejecting the earlier special details, 0x77b5ac..0x77b5b9 explicitly selects
   detail 122. At 0x77b60f..0x77b648 it copies low16 template+d4 / +d8 / +f0
   into item+8e / +90 / +9c. These are the sex/body/route fields anchored by
   the existing native restriction comparison evidence.
5. The subsequent two immediate 100 stores target item+96 and +8a, not the
   restriction fields. The jump at 0x77b668 goes **directly to 0x77c0c2**, the
   stack epilogue. No post-copy property function or flag setter can overwrite
   these three fields on this selected path.

The same data-only ELF's `g_nItemEquipMap` relocation at GOT 0x1e896c0 resolves
to 0x1e96400. The 72-byte map hash remains
`5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848`;
detail 122 occupies indices 29..35. This is native default-slot classification,
not equip permission or proof that every source template was successfully loaded.
No comparison or placement routine is run by this change.

## Compatibility and deliberate limits

The existing three-authored-cell evidence mapping is reused only after separately
closing the producer and constructor path. Its strict numeric grammar and all
previous mappings are unchanged. The guarded domain is extended from detail
119..121 to 119..122; the caller still authenticates exact path, SHA256, Git blob,
genre/detail, physical row, raw-row hash and full raw configuration. The ordinary
weapon compatibility view remains unchanged, and book retains its independent
constant-versus-authored evidence type.

All 38,339 canonical descriptors retain their identities. There are now 17,728
Equipment views, 273 separate Book views and 20,338 unsupported-family views:
18,001 partial source views total. The previous nine-family 17,122-row serialized
query, raw configuration and internal numeric-reason output is hashed by one
snapshot program, compiled unchanged against the pre-change and candidate Host.
Expected SHA256: `d06d6fb50b3dc977ea6dce9170402aa1854dc2a8c21ae75e7008f08f67ff55c3`.

The source family has property IDs, pools, classes, levels and other fields not
interpreted by this adapter. None is promoted to a gameplay rule. Gang-token,
appearance and the remaining non-supported families remain separate work.
Existing source-declared reward/drop/task candidates are not grants. Unknown
runtime gates, ambiguous winners and native admission remain unchanged.

## Bounded reproducibility

```sh
python tools/source-left-pearl-restriction-check/pin_source.py . /path/to/verified-derived.data /tmp/left-pearl-pins
dotnet build tools/source-left-pearl-restriction-check/SourceLeftPearlRestriction.Check.csproj -c Release -m:1
dotnet tools/source-left-pearl-restriction-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll
```

Python independently authenticates every source row and exact table bytes, and
emits 879 pinned row projections. The C# checker reads only immutable configuration;
it checks every new row, all canonical classifications, wrong-line-ending rejection,
old-family parity and missing-key behavior. This is configuration integrity only,
not full regression, gameplay, equipment eligibility, actor, RNG, script or original
executable testing. Build and bounded check results are recorded alongside this file.

Recorded result: real Host Release compile passed with 0 warnings / 0 errors;
662 Host PDB documents matched with 0 mismatches. The checker passed
87,240 pure assertions, 879 independent Python-pinned row comparisons and the
unchanged 17,122-row old-nine-family digest. No full regression was run.
