# Original address to C# responsibility

Pinned decoder-verified ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF is static read-only evidence. No original machine code is loaded or invoked.

Actual surviving symbols are `KPackList::~KPackList()` at `0xf5e758`,
`g_EnginePackList` at `0x48fe220`, `KPackFile::ms_Recycle` at `0x48fe1a0`,
`vtable for KPackFile` at `0x1c26840`, and the `XPackFile` globals
`ms_ReadCritical` (`0x4904380`), `ms_ElemFileCache` (`0x49041e0`),
`ms_HasInitialize` (`0x4904374`), `ms_nNumElemFileCache` (`0x4904370`).
See the preceding Python stage's `evidence/dynsym.txt`. Individual parser method
names and some ownership relationships are inferred; the C# names are prefixed
`Recovered_` rather than claimed as original symbols. Nearest-symbol labels from
objdump are not actual function names.

| Original address | Observed role | C# equivalent / scope |
| --- | --- | --- |
| `0xf81bc4..0xf81db3` | KAPK header/count/offset and 16-byte index load | `Recovered_KapkArchive` constructor |
| `0xf5680b..0xf568b6` | Signed-byte hash; ASCII case/slash; uint32 modulo/reduction | `FilenameHash` |
| `0xf5e850` → `0xf56292` | Prefix `/`, relative/absolute engine path normalization | `ValidateAbsolutePath` supports explicit absolute no-dot subset only |
| `0xf82890..0xf82937` | Sorted unsigned member-ID search | `TryFind(uint, out entry)` |
| `0xf82ad4..0xf82bdd` | Member raw size and flags extraction | `Recovered_KapkEntry`, `Extract` |
| `0xf82b4b`, `0xf8397d` | Stored-size mask `0x07ffffff` | `SizeMask`; bit 27 remains rejected |
| `0xf823c4..0xf824b3` | Raw/method-2 decode dispatch | `Decode` |
| `0xf83c78..0xf84062` | Byte-control bitstream decoder | `DecompressMethod2`, `BitReader` |
| `0xf82fca..0xf83111` | 8-byte fragment header and 12-byte descriptor array | Fragmented branch in `Extract` |
| `0xf838ca` | Read/decode fragments by relative offset and cumulative decoded lengths | Fragmented branch in `Extract` |
| `0xf5e7de` | Mounted package list lookup in order | Not implemented; one explicit package only |
| `0xf55a87` | Loose/package backend selection | Not implemented; configuration filesystem layer owns it |

The prior Python stage includes 12 exact instruction byte ranges with a verifier.
This C# stage's `evidence/source-witness.json` adds three independently reread
priority-related byte ranges:

- `0x45225e..0x452267`: `mov edi,0; call 0xf558fc`
- `0xf558fc..0xf5590d`: write the argument into global `0x1e9c9e0`
- `0xf55a87..0xf55c48`: priority array `[2,1]` if global nonzero, `[1,2]` if zero;
  backend 2 calls `0xf59772`, backend 1 calls `0xf80fce`

The normal startup path therefore establishes loose-file-first for
`path,0,0` calls. This does not assert that every unusual caller or a later setter
has the same selection. We preserve package origin rather than treating the PAK
as unconditional runtime authority.

Extra checks are deliberate: CRC32, overlap rejection, aggregate budget,
bit-refill safety, terminal marker, exact compressed consumption, and exact
output size. See the README for unsupported variants and ownership semantics.
