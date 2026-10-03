# GS mounted-file lookup: static evidence and a bounded memory adapter

This slice recovers the observed original package ordering and ordinary read-only
open rules, then exposes a small **in-memory** C# source-selection adapter. It
does not execute GS or Lua, access a host filesystem from production code, parse
INI/TAB contents, or use `worlddb.bin` or its derivatives. The committed KAPK
reader from `4751bc3` is reused unchanged. Its source SHA256 remains
`30dcb26ceda531dab4d1dccefe6becfbdc24255ef0b4e56403b81c402c6d7170`.

## Original mount facts

The byte witnesses refer to decoder-verified ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
The original dynamic symbols prove `KPackList`, `KPackFile`, `XPackFile` class
names and selected globals; individual method names are not recovered. Addresses
below identify inferred roles, not invented original names. In disassembly,
nearest-symbol-plus-offset labels can name unrelated destructors.

1. Startup `0x45224a..0x452259` passes mode 1, section `Package`, and
   `\server_package.ini` to `0xf5590e`, which calls `0xf5e8e8` on
   `g_EnginePackList` (`0x48fe220`)
2. `0xf5e8e8` first clears the old list via `0xf5e772`; list count is zeroed and
   the global cache is cleaned up
3. It obtains `Path` with a 64-byte getter buffer, then queries numeric keys
   `0`, `1`, ..., `31` in order (`0xf5ea6e`, `0xf5ea81`, `0xf5ecca`)
4. A missing key/getter failure or empty value stops enumeration immediately
   (`0xf5ead1..0xf5eae2`). This is different from an existing nonempty key whose
   named package cannot be opened
5. Mode 0 calls `0xf81bc4`; normal startup mode 1 calls `0xf81db4`, which reads
   the package into owned memory. Successful packages are appended to the list
   and increment its count (`0xf5ec77..0xf5ec8e`). A failed package is destroyed
   and the loop continues to the next configured key (`0xf5ec96..0xf5ecd3`)
6. A subsequent ID lookup `0xf5e7de` iterates successful list indices from 0
   upward. On the first successful `0xf82938` result it returns immediately
   (`0xf5e827..0xf5e830`). **Cold-cache same-ID precedence is first-mounted wins**,
   not last-file override and not alphabetic filename order

The source `server_package.ini` is exactly 105 bytes, Git blob
`20fc8de0b302164bf2761324cf6e0f92e3d65319`, SHA256
`7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01`.
It lists `Path=\data`, then:

| Config key | Filename | Fixed repository input observation | Successful mount index |
| ---: | --- | --- | ---: |
| 0 | serverlist.pak | Present, original **PACK** signature rejected by traced loader | none |
| 1 | update_s.pak | Missing from pinned repository data directory | none |
| 2 | settings_s.pak | Present KAPK, verified readable | 0 |
| 3 | maps_s.pak | Present KAPK, verified readable | 1 |
| 4 | script_s.pak | Missing from pinned repository data directory | none |

Thus the fixed input inventory is **3 present → 1 signature-rejected + 2 mounted;
2 configured names missing**. Missing inputs are not synthesized as empty
archives. These observations do not prove what exists in another deployment.
The sanitized directory metadata contains only source pin/name/path/blob/size/type
facts; no temporary download URLs or original server-address file contents are
retained in this package.

## PACK is a witnessed rejection, not guessed compatibility

The original `serverlist.pak` has 4,673 bytes, Git blob
`c51b3b7c8752449ccce96001720ff4adf8198770`, SHA256
`a71eee3d221b7213da36b4755352789d3c7f0fe960b0cd790299e64faa8f760d`.
Its first four bytes are `50 41 43 4b` (`PACK`). Both traced original open
branches demand `4b 41 50 4b` (`KAPK`): compare at `0xf81c8b` for mode 0, and
`0xf81ee4` for normal startup mode 1. A mismatch reaches failure and then the
mount loop's skip-and-continue branch. There is no alternate PACK decoder on
this fully traced startup path. A raw scan of the current ELF `.text` found no
`PACK` literal and exactly the two `KAPK` literals, but that scan alone is not
offered as proof about every conceivable decoder or other executable.

The KAPK module remains unchanged and rejects the file. We do not swap its
magic, disable CRC or assume the similar-looking header proves compatibility.
Tests verify the original input fingerprint and this rejection; they neither
extract nor publish serverlist contents or server addresses.

## Ordinary open and the exact fallback boundary

Normal startup `0x45225e..0x452263` calls `0xf558fc(0)`, setting global
`0x1e9c9e0` to zero. For `0xf55a87(path, 0, 0)` this selects backend order
`[1,2]`: loose `KAloneFile`, then package `KPackFile`. A nonzero priority flag
selects `[2,1]`; nonzero mode arguments select loose-only. The adapter implements
only ordinary zero-mode reads after the observed zero-priority startup.

The loose open at `0xf80fce` resolves the game-root path via `0xf560df`, changes
backslashes to slashes, tries the exact path at `0xf810b1`, and only on failure
lowercases ASCII A–Z and retries `fopen` at `0xf81129`. A single leading `/` or
`\` is a game-virtual root path here, **not permission to read a host-absolute
path**. Game cwd/drive/UNC resolution is outside this small adapter.

Open success is decided before subsequent content decoding or INI/TAB parsing.
Empty or malformed text in a successfully opened loose file does not justify
trying PAK. Likewise a matching earlier PAK wins the open; a later member decode
failure is not evidence to choose the same ID from a later PAK. The adapter
returns loose bytes unchanged and propagates selected-package decode failures.
It does not catch parse errors or silently substitute another source.

## Original global cache caveat

`0xf82938` checks `XPackFile::ms_ElemFileCache` before its directory. Helper
`0xf82be2` compares only the member ID, not the current package identity. On a
hit, `0xf8299c..0xf82a39` copies the cached package index and related state to the
lookup result. Therefore a pre-existing cache record can determine the selected
package even when the currently visited package is different. Normal list-first
cold reads seed the selected package, but cross-package direct calls or other
warm-cache histories must not be assumed equivalent to a pure directory scan.

The new adapter uses fixed mounts and no mutable cross-package cache. It models
the proven cold-directory source selection deterministically. Test 22 explicitly
documents this limitation; it is not a claim of complete original cache/runtime
emulation. Rebuilding the old ten-item cache and every stateful access route is
outside this slice.

## C# API and ownership

Code: `server/GS/Files/Recovered_GsFileSource.cs`, namespace
`Jianxia2.Server.GS.Files`.

```csharp
// Mounts are explicitly supplied successful opens, in ascending original keys.
var files = new Recovered_GsFileSource(
    new[] { new Recovered_PakMount(2, "settings_s.pak", settings),
            new Recovered_PakMount(3, "maps_s.pak", maps) },
    suppliedLooseMemoryObservations);

Recovered_FileRead read = files.Read(originalGameAbsolutePathBytes);
// read.Bytes is original content. read.Origin identifies the chosen source.
```

The constructor accepts an immutable snapshot of already mounted archive objects
and supplied `Recovered_LooseMemoryFile` observations. It does not parse
`server_package.ini` or perform package opening; the configuration layer must
enumerate keys and supply only successful mounts using the rules above. This
keeps KIni/KTab parser work separate. Config keys may skip failed opens, so they
are recorded separately from contiguous successful mount indices.

Loose observations own copied path/content bytes. `CanOpen=false` represents an
explicit failed open observation and requires no supplied contents. Absence is
also a miss. Exact-case keys and lowercase retry are distinct; uppercase-only
files are not found by a lowercase query. On stable memory observations, an
identical failed lowercase retry is not repeated; host race/retry behavior is
not simulated. The source snapshots input collections and returns fresh output
arrays. It invokes no filesystem APIs, arbitrary callbacks or parser code.

Origin contains kind, caller-supplied source identifier, original query byte hex,
successful lookup byte hex, lowercase-retry flag, successful mount index,
configuration key and member ID. For PAK, `OpenedPathHex` is the normalized query
bytes, **not a recovered stored filename**. Source identifiers are labels, not
cryptographic verification or authorized disk paths.

Boundaries: max 32 mounts, ascending unique keys 0..31, max 100,000 loose
observations, max 32 MiB per loose content, max 512 MiB aggregate loose bytes,
and the frozen reader's 1..259-byte explicit absolute no-dot path subset. Source
labels are bounded to 256 characters. Duplicate slash-normalized loose keys,
relative/dot/empty path components, NUL and ambiguous caller metadata fail
closed. No symlink, traversal-to-host, root-directory permission or disk-read
implementation exists in this slice.

## Verification and source scope

Build/tests are isolated and dependency-free beyond .NET 8 and the committed
KAPK module. Evidence records all named categories and assertion counts.
The real fixture checks all **three present** pinned package inputs by SHA256,
asserts serverlist rejection, and constructs the two successful mounts at keys
2/3. It verifies original Quanzhou `.wor` and map_list bytes plus their origin
metadata. No loose-file observations are supplied for that original-data case;
the result must not be called the effective runtime value if a loose file exists.

Two synthetic packages prove same-ID first-match ordering. Other fixtures cover
missing earlier entries, exact/lowercase loose attempts, unavailable/empty/
malformed loose data, selected-package decode failure, input/output ownership,
mount/virtual-path guards, GBK high bytes, and the documented cache boundary.
The full 57,585-member decoder regression remains the preceding KAPK slice;
this slice does not relabel a small source-selection test as a new full decoder
or gameplay acceptance run.

From repository root after copying the whitelist:

```sh
dotnet build tests/GsFoundation.Files/Recovered.GsFiles.Tests.csproj \
  -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/files/bin/tests/Debug/net8.0/Recovered.GsFiles.Tests.dll \
  "$GS_PAK_INPUTS" docs/gs-foundation/filesystem/evidence/validation.json
python3 docs/gs-foundation/filesystem/verify_evidence.py "$GS_DECODER_VERIFIED_ELF"
sha256sum -c docs/gs-foundation/filesystem/SHA256SUMS
```

Staging validation uses `-p:GsPakProjectPath=<unchanged prior staging project>`;
the dependency source was separately confirmed byte-identical to committed
`4751bc3`. Final default dependency is `server/GS/Pak/Recovered.GsPak.csproj`.
Both projects set output/intermediate paths before SDK props import, writing
only to repository-root `runtime/gs-foundation/files/{obj,bin}/{module,tests}`.
Tests stay outside the server's recursive source tree. Only `SHA256SUMS` and its
listed repo-relative files belong to the frozen integration package.
