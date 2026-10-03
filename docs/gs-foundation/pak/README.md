# Original GS KAPK static reader

Status: a standalone research/tooling slice. No Godot, gameplay or C# changes.
The original GS executable was **not executed or loaded**, and no `worlddb.bin`
or derived data was used. The two original GS PAK archives are the only content
inputs; the decoder-verified ELF is read-only instruction evidence.

## Verified inputs and output coverage

Original GS repository pin: `5988037fa7f800370581c30c23d3b12a37655a9c`.

| Archive | Original Git blob | Bytes | Members | Decoded bytes |
| --- | --- | ---: | ---: | ---: |
| `settings_s.pak` | `a88deccfd26eadf9faa1763faf4c8dfa9e959aa5` | 3,532,496 | 1,517 | 24,863,158 |
| `maps_s.pak` | `ef81bca6a2989c585b2456036b11f3bec0ad2337` | 27,162,910 | 56,068 | 158,820,183 |

SHA256:
- settings: `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`
- maps: `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`
- decoder-verified ELF: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`

Both archives have passed a full member-by-member decode, including exact input
consumption, end marker and declared output size: **57,585 members, 183,683,341
decoded bytes**. The two fragmented map members also passed. Full decoded
contents were **not** written out. `*-validation.json` records a deterministic
aggregate digest of `(LE32 ID, LE32 output size, SHA256(output))` in directory
order. This is a repeatability fingerprint, not an independently supplied content
checksum or a claim that every member's gameplay semantics has been identified.

`test_gs_pak.py`: 16 tests pass, including every truncation of a fixture stream,
malformed backreferences, output overrun, 300 bounded random malformed inputs,
CRC, directory overlap/bounds, aggregate output limit, fragment bounds, hash
byte semantics and original package samples. No original-GS runtime test, C#
integration, network test or gameplay acceptance was performed in this slice.

## Real names versus inferred method roles

The actual dynamic symbol table preserves:

| Actual symbol | Address |
| --- | --- |
| `KPackList::~KPackList()` | `0xf5e758` |
| `g_EnginePackList` | `0x48fe220` |
| `KPackFile::ms_Recycle` | `0x48fe1a0` |
| `vtable for KPackFile` | `0x1c26840` |
| `XPackFile::ms_ReadCritical` | `0x4904380` |
| `XPackFile::ms_ElemFileCache` | `0x49041e0` |
| `XPackFile::ms_HasInitialize` | `0x4904374` |
| `XPackFile::ms_nNumElemFileCache` | `0x4904370` |
| `__ucl_copyright` | `0x157d040` |

See `dynsym.txt` for the original addresses, sizes and demangled names. The
individual methods below **do not have recovered symbol names**. Their roles
are inferred from instruction/data flow and package validation; address labels
remain authoritative. `objdump`'s nearest-symbol-plus-offset annotations often
say unrelated destructors. Those annotations are **not actual function names**.

| Address | Inferred role and exact evidence |
| --- | --- |
| `0xf5e850` | Pack-list path lookup; prepend `/`, call `0xf56292`, hash, then `0xf5e7de` |
| `0xf5e7de` | Search mounted pack list in order; first successful lookup wins |
| `0xf56292` | Remove an initial slash/backslash, otherwise prepend mutable engine path; normalize dot segments and ASCII case |
| `0xf55cd4`, `0xf55dc7` | Rewrite literal `/../` and `/./` substrings respectively |
| `0xf64d1c` | ASCII-only lowercase, including bytewise treatment of multibyte text |
| `0xf5680b` | Filename hash below |
| `0xf81bc4` | Open/read 32-byte header, check KAPK/count/offsets, read count × 16 directory bytes |
| `0xf82890` | Binary search sorted 32-bit member IDs |
| `0xf82ad4` | Allocate declared decoded length; mask stored size and method, call decode dispatcher |
| `0xf823c4` | Method 0 raw read; method `0x20000000` calls `0xf83c78` |
| `0xf82fca` | Read fragmented member's 8-byte header and count × 12 fragment descriptors |
| `0xf838ca` | Decode needed fragments at member-relative offsets, concatenate by descriptor order |
| `0xf83c78` | Bounded byte-refilled bitstream decompressor; full code through `0xf84062` |

`elf-witness.json` contains exact bytes, file offsets and ranges;
`selected-functions.asm` provides the corresponding read-only disassembly.

## Container and directory

All numeric fields are little-endian.

| Header byte offset | Meaning |
| ---: | --- |
| 0 | ASCII `KAPK`, uint32 `0x4b50414b` |
| 4 | Member count |
| 8 | Directory offset |
| 12 | Data start offset; both supplied packages use 32 |
| 16 | Empirically verified directory CRC32 in both supplied packages |
| 20, 24, 28 | Preserved opaque words; no semantic assumption |

Each directory entry is `(uint32 ID, uint32 absolute offset, uint32 decoded
size, uint32 stored-size-and-flags)`. Both supplied directories are strictly
unsigned-ID ascending, have no duplicate IDs, and occupy the exact file tail.
They contain **no recoverable filename strings**. A known source path can be
hashed and queried, but a 32-bit hash does not uniquely recover an original
filename. Hash matches remain candidate identifications; meaningful decoded
content and original loader paths provide corroboration.

The original loader only bounds header offsets and directory read length; it
does not compare header +16. The offline reader additionally checks the CRC32
because it exactly matches both supplied original directories. This is a
documented validation hardening, not an attributed original runtime check.

Stored size is `flags & 0x07ffffff` (see `0xf82b4b` and `0xf8397d`), **not**
`0x0fffffff`. Bit 27 is unresolved and rejected. Methods:
- 0: stored bytes; decoded size must equal stored size
- `0x20000000`: compressed bytes
- `0x10000000`: fragmented container, not a second compression algorithm
- Other flags fail closed in this reader

Settings contains 35 stored and 1,482 compressed members. Maps contains 158
stored, 55,908 compressed and 2 fragmented members. A fragmented payload starts
with `(uint32 fragment count, uint32 relative directory offset)`, then an array
of 12-byte descriptors `(relative data offset, decoded size, stored size/flags)`
at that offset. Each fragment uses method 0 or `0x20000000`. The two actual
fragmented IDs are `0x074c47b2` and `0x92ae8725`; each has two compressed fragments.

## Filename hash and path boundaries

`0xf5680b` operates on **bytes**, not Unicode code points:
1. Start accumulator `h = 0`, byte position `i = 1`
2. ASCII A–Z becomes a–z; byte `/` becomes `\`
3. Interpret the transformed byte as signed int8 (GBK bytes >=128 are negative)
4. `h = uint32(h + i * signed_byte)`
5. If unsigned `h >= 0x8000000b`, subtract `0x8000000b`
6. `h = uint32(-17 * h)`; advance `i`
7. At the terminating NUL, return `h xor 0x12345678`

The unsigned reduction is applied **after 32-bit wrap**, and the multiplication
also wraps. Do not substitute a Unicode lowercase/hash, unsigned bytes or a
64-bit intermediate without the specified truncations.

This tool's `filename_hash(bytes)` is the direct byte hash. Its lookup helper
accepts only explicit archive-absolute paths (slash or backslash) with no empty
or dot path components. The original relative path lookup depends on mutable
engine working-directory state. We reject that ambiguous subset rather than
guess it. CLI `--path` explicitly encodes the provided text as GBK; the Python
API can query arbitrary original byte paths. No output path is derived from a
member name, and the CLI uses exclusive creation to avoid overwriting files.

## Bitstream compression

Method 2 is a UCL/NRV2B-style 8-bit control stream by instruction equivalence:
the ELF includes the UCL symbols above, but the decoder's exact original symbol
name is unavailable. `decompress_method2` is a readable translation of
`0xf83c78..0xf84062`, rather than a speculative library substitution.

Control-bit refill is `b = nextByte*2+1` when `b & 0x7f == 0`, otherwise
`b = uint32(b*2)`; each bit is `(b >> 8)&1`. A 1 emits one literal byte. A 0
introduces a prefix-coded match offset; prefix 2 reuses the previous offset.
Other prefixes encode `(prefix-3)*256 + nextByte`, where `0xffffffff` ends the
stream; other values are incremented. Length uses two control bits, optionally
an extended prefix, plus one byte, with another byte when offset exceeds
`0xd00`. Backreference copies may overlap their own newly written output.

The tool strengthens original checks around bit refills and final match length,
requires the terminator, exact input consumption, exact declared decoded size,
and valid backward offsets. Limits: 512 MiB archive, 1,000,000 directory entries,
32 MiB decoded member, 512 MiB aggregate declared output, 65,536 fragments per
member. Original data is far below those bounds. Directory and fragment ranges
cannot overlap or escape their enclosing data region. Unsupported container
variants fail closed; this is not a claim about every historical KAPK revision.

## Recovered samples and code pages

`\maps\江南区\泉州.wor` hashes to `0xef51e1bc` and yields 113 exact bytes:
`event=泉州`, `rect=76,85,105,102`, `verson=0`,
`windspeed=0.100000,0.020000,0.000000`. Its SHA256 is
`565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3`.

`\maps\map_list.ini` hashes to `0x27e6088c` and yields 46,414 exact bytes,
SHA256 `53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495`.
Original raw lines include `100=江南区\泉州`, `105=江南区\泉州府西`, and
`108=江南区\泉州府北`. Other `_name` lines contain legacy Vietnamese text
bytes which are not valid GBK throughout. Keep the original bytes; do not
round-trip the complete file through GBK/UTF-8 or silently replace invalid
characters. The precise legacy code page of those labels is not identified.

These are original **GS** resource identifiers; they do not establish any
binding to similarly named Unity scene IDs or old client coordinates. NPC,
region, quest and gameplay interpretations are outside this container slice.

## Reproduce

From this directory (Python standard library only):

```sh
python3 -m unittest -v test_gs_pak.py
python3 verify_witness.py ../../analysis-inputs/SO2GameSvrD.decoder-verified.elf
python3 gs_pak.py ../../inputs/gs-packages/settings_s.pak --verify-all
python3 gs_pak.py ../../inputs/gs-packages/maps_s.pak --verify-all
python3 gs_pak.py ../../inputs/gs-packages/maps_s.pak --path '\maps\江南区\泉州.wor'
```

When copied into another repository location, point `GS_PAK_INPUTS` at the
original package directory for the three real-package tests. Without those
inputs, those tests explicitly skip; synthetic tests still run. `--output`
requires an explicit destination and preserves bytes unchanged. Extracted
members are data: this tool does not import, execute or run any member.
