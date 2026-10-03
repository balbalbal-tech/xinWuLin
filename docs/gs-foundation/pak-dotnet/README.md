# GS KAPK reader: standalone .NET 8 slice

The C# module reads original GS package bytes directly, without Python, native
decoder libraries, original-GS execution, Lua execution, Unity runtime data or
`worlddb.bin`/derived inputs. It ports the already verified
[static Python reader](../pak/README.md). No server routing or gameplay is wired
in this slice. Code and tests are laid out at their final repository-relative
locations so integration can copy the frozen whitelist without relocating them.

## Verified result

- .NET 8 build: **0 warnings, 0 errors**, checked arithmetic enabled
- **26 guard/algorithm categories, 58,025 assertions passed**
- All **57,585** members across the two original archives decoded successfully,
  with **183,683,341** exact output bytes verified in memory
- Both complete aggregate output digests equal the independently run frozen
  Python reader's results, including both actual fragmented map members
- Input mutation after construction and mutation of a previously returned output
  do not alter later reads; the constructor copies before validation
- No generated `.cs` or test `Main` resides under `server/GS/Pak`

The full runner does not skip missing real packages: the external package
directory is required. These tests establish container/decoder equivalence and
bounded failure behavior. They do not establish original-GS runtime equivalence,
configuration getter semantics, server integration, NPC/gameplay correctness or
Unity/GS map-coordinate binding.

| Input | Members | Decoded bytes | Whole-output digest |
| --- | ---: | ---: | --- |
| settings_s.pak | 1,517 | 24,863,158 | `ae35a4e2b57fc017b92c223128ec014de0bc73deef5a166bcec3aa79e3bb5a8d` |
| maps_s.pak | 56,068 | 158,820,183 | `2c1bba6c99e8fbc68d616b0afc47df1be36743a2212f1f666e6202fd99d246f5` |

The digest appends `(LE32 member ID, LE32 decoded length, SHA256(decoded bytes))`
in original directory order. Archive input SHA256 and directory CRC32 are in
`evidence/validation.json`. No archive, ELF, member bulk export or binary build
artifact belongs to this slice's whitelist.

## Byte-oriented API

Production source: `server/GS/Pak/Recovered_KapkArchive.cs`, namespace
`Jianxia2.GS`. The `Recovered_` prefix identifies our descriptive names, rather
than pretending the original unnamed methods have been recovered.

```csharp
var pak = new Recovered_KapkArchive(originalPakBytes); // copies before validating
// Optional bounded FileStream adapter: Recovered_KapkArchive.Open(filename)

// Supply the original raw path bytes. ASCII literals do not require an encoding.
byte[] original = pak.Read("\\maps\\map_list.ini"u8);
bool found = pak.TryFind(originalGbkPathBytes, out Recovered_KapkEntry entry);
if (found) original = pak.Extract(entry);

uint id = Recovered_KapkArchive.FilenameHash(originalPathBytes);
```

Core inputs are `ReadOnlySpan<byte>`, but the implementation does **not** treat
that view as immutable. The archive owns a private copied buffer and immutable
entry values behind a read-only collection. Returned member arrays are fresh
outputs. The caller may discard or alter its input after construction. The
module shares no mutable decoding state; no lazy member cache is present.

`TryFind(uint, out entry)` performs unsigned-ID binary search. A path match is a
32-bit hash match, not proof of a unique original filename; directories contain
IDs rather than names. All member contents remain original bytes, including mixed
legacy text code pages. No implicit UTF-8/GBK conversion, Unicode case folding,
line ending normalization, comment parsing or text repair is performed.

Path lookup accepts explicit archive-absolute slash/backslash paths, rejecting
empty and dot components. Relative lookup depends on mutable original engine cwd
state and remains unsupported rather than guessed. `FilenameHash` directly
implements ASCII case/slash normalization, signed high bytes and uint32 wrapping
from `0xf5680b`.

## Bounds and intentional hardening

Bounds match the frozen Python reader:
- Archive: 512 MiB
- Directory: 1,000,000 entries
- Decoded member: 32 MiB
- Aggregate declared decoded data: 512 MiB
- Fragmented member: at most 65,536 fragments
- Path: 1–259 non-NUL bytes

Before indexing/converting uint offsets, ranges are checked by subtraction or
ulong arithmetic. The projects enable checked arithmetic; only the exact source
uint32 hash and bit-register operations explicitly use `unchecked`. Every bit
refill, literal, backreference and output write is bounded. Directory and fragment
overlaps, unresolved bit 27, unsupported methods, inconsistent raw lengths,
compressed trailing bytes, missing termination and output mismatch fail closed.
Fragments are validated completely before their output is assembled.

The header +16 directory CRC32 matches both original packages. We enforce it,
although original `0xf81bc4` does not. The original dispatcher's decompression
success logic only compares decoded length; this implementation also checks the
terminal marker and exact input consumption. These are intentional safety
differences already documented by the Python stage, not invented original checks.
Exact-tail directory/fragment layout and overlap restrictions describe the two
supported packages; other historical format revisions may be rejected.

The in-memory archive buffer and returned outputs are bounded but not streaming:
`Open` temporarily holds its input array plus the constructor's private copy.
Current original packages are approximately 3.5 and 27.2 MB. No claim of a 512 MB
process-wide peak-memory bound is made.

## File-source priority remains a separate layer

Static evidence now closes the normal-startup priority: `0x45225e` loads zero,
`0x452263` calls setter `0xf558fc`, which writes `0x1e9c9e0`. Thus ordinary
`0xf55a87(path, 0, 0)` tries **loose files before PAK** on the observed startup
path. The initial global value alone would be misleading. See
[ADDRESS_MAP.md](ADDRESS_MAP.md) and the byte witness for the exact instructions.

This module reads one explicitly selected package only. It neither overrides
loose files nor implements pack mounting, path cwd, hot reload or settings
precedence. The future filesystem/configuration layer must retain original
source provenance and choose that ordering explicitly.

## Reproduce at the repository root

Requires the existing .NET 8 SDK; no external NuGet packages are referenced.

```sh
dotnet build tests/GsFoundation.Pak/Recovered.GsPak.Tests.csproj \
  -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/pak/bin/tests/Debug/net8.0/Recovered.GsPak.Tests.dll \
  "$GS_PAK_INPUTS" docs/gs-foundation/pak-dotnet/evidence/validation.json
sha256sum -c docs/gs-foundation/pak-dotnet/SHA256SUMS
```

`GS_PAK_INPUTS` is a shell variable pointing to the original package directory;
the executable receives that explicit argument. Test output JSON is a report,
never a substitute gameplay/configuration input.

Both projects set `BaseIntermediateOutputPath` and `BaseOutputPath` **before**
importing SDK props. All build outputs go to repository-root
`runtime/gs-foundation/pak/{obj,bin}/{module,tests}`. The standalone tests are
outside the server tree. Only files listed in this stage's `SHA256SUMS` plus the
manifest itself are the frozen integration whitelist.
