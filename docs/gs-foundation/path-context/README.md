# Original byte path context

This module closes the original prefix setter at `0xf55fa3` and its two string-reduction helpers, then exposes the directly related loose-file and package-path builders as owned byte operations. It uses explicit observations of the game root and prefix storage. Updating a prefix does not open a file, change the host working directory, prove a file exists, or initialize a world.

Original input is the statically decoded `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. [Exact bytes](evidence/elf-witness.json) and [selected instructions](evidence/selected-instructions.asm) cover every implemented source body and the caller boundaries. The original executable, native libraries, scripts and allocator were not run. No package contents, credentials, worlddb or client-derived data are read by this slice.

## Source entries and closure

| Address | Proved operation |
| --- | --- |
| `0xf55fa3..0xf560bd` | Replace global prefix, optionally append slash, reduce parent then dot patterns, finally replace backslashes |
| `0xf55e84..0xf55eb5` | Call parent reducer, then dot reducer with the returned length parameter |
| `0xf55cd4..0xf55dc6` | Recursively remove literal `/../` patterns and their preceding segment |
| `0xf55dc7..0xf55e83` | Recursively remove literal `/./` patterns |
| `0xf560df..0xf56216` | Build the loose-file path using observed game root/prefix |
| `0xf56292..0xf56327` | Build the package-relative path, reduce patterns, then lowercase ASCII |
| `0xf64d1c..0xf64d77` | Bytewise ASCII A–Z lowercase |

These finite bodies call only the other listed helpers and the verified original `strcpy`, `strcat`, `strlen`, `strstr` and `memmove` imports. No unresolved normal callee is replaced by a stub. The methods have no exact exported names; `Recovered` plus their addresses is used instead of nearest unrelated symbol-offset labels.

The prefix is referenced at `0x1e9cc40`; the game root is referenced at `0x1e9cb20`. A separate original root setter at `0xf55eb6` involves `getcwd` and is outside this module. Its startup/warm state is not assumed. `Recovered_PathContext` requires both root and prefix observations explicitly and owns copies. It does not mirror original process-global mutability across instances.

## Prefix setter in exact byte order

For `0xf55fa3`:

1. Dereference the first input byte. If it is `/` or `\`, skip exactly one byte before `strcpy`; otherwise copy from the first byte
2. Compute `strlen` of the copied prefix, retaining its low 32-bit result as the source local length
3. If length is positive and the last byte is neither separator, append `/` and a NUL
4. Pass **the original local length + 1** to `0xf55e84`; the local length is not recomputed after appending
5. Complete all literal `/../` reductions, then all literal `/./` reductions
6. Only afterward scan to NUL and replace every `\` byte with `/`

It does not lowercase, decode a code page, collapse arbitrary repeated separators, or use host path rules. A single input `/` or `\` becomes the empty prefix. Two leading separators lose only one. Relative/drive-like prefix input is still treated as raw text by this setter.

The source's order produces deliberately preserved differences:

| Setter input | Resulting visible prefix |
| --- | --- |
| `A/B` | `A/B/` |
| `a/../b` | `/b/` |
| `a/./../b` | `a/b/` |
| `a\..\b` | `a/../b/` |
| `../x` | `../x/` |

The helpers search forward-slash patterns before backslash replacement, so they do not re-run on patterns introduced by the final replacement. A generic path-normalization function would change this behavior.

### Exact reduction and bytes beyond NUL

For `/../`, the source finds the first matching pattern, sets the memmove source to its trailing slash (`match + 3`), and walks its destination backward until a slash, backslash or the beginning of this particular buffer. It memmoves `lengthParameter - sourceOffset + 1` bytes, subtracts the removed distance from the parameter, and recurses. `/./` similarly copies from `match + 2` onto the match, reduces the parameter by two, and recurses. The managed implementation uses bounded iteration with the same search order, movement footprint and intermediate length values.

The setter passes its pre-append length+1. When it did append `/`, that parameter equals the new visible length and a reduction moves the NUL normally. When it already had a trailing separator, a reduction can move **one additional byte after NUL**. The package helper always passes its freshly computed visible length+1, so its reductions can also copy that extra byte.

This extra byte can contain an old prefix character or another observed tail value. The module retains complete explicitly observed buffers and performs overlap-safe moves on them. For example, setting `A/./` on a buffer whose byte5 is observed as `0xa5` produces visible `A/` and copies `0xa5` to byte3, just beyond the new NUL. If byte5 was not supplied, the managed projection is unsupported rather than supplied from CLR-zero storage. Entire-buffer tests distinguish visible equality from exact tail-byte behavior.

## Loose-file builder and input lookahead

The pure byte operation at `0xf560df` uses this branch order:

1. Read `input[1]` **before any C-string emptiness guard**. If it is `:`, copy the input unchanged
2. Otherwise, if the first two bytes are both backslashes, copy the input unchanged
3. Otherwise, a leading single slash/backslash produces `gameRoot + input`
4. For relative input, copy gameRoot; add `/` unless the observed prefix already begins with a separator; append the observed prefix; then append input, stripping exactly its leading `./` or `.\` when present

It does not remove parent segments, normalize separators, lowercase, infer Windows drive semantics, or check existence. The colon test does not require an alphabetic drive letter. Forward-slash `//` is not the special double-backslash branch. A root or warm prefix with unexpected trailing/leading separators is used exactly as observed.

An empty C-string represented by observed bytes `[0,0]` takes the relative branch. Observed `[0,':']` takes the colon-copy branch and yields an empty output. A one-byte observation `[0]` cannot establish the unconditionally read second byte, so this adapter reports NEW unsupported. A null helper input is rejected without claiming native success; the original helper has no null guard here.

The original loose open calls this builder at `0xf8101e`, then separately replaces backslashes at `0xf81030..0xf81055`. The previously recovered open path subsequently calls `fopen`, with an ASCII-lowercase retry only after open failure. This module stops at the builder output and does not perform those opens or infer their result.

## Package builder, guarded lookup prefix and hash boundary

`0xf56292` strips exactly one initial slash/backslash if present. Otherwise it concatenates the observed prefix and input. It then calls the same parent/dot reducer and `0xf64d1c`, which lowercases only ASCII A–Z. There is no game-root, colon or UNC special case in this helper, and no final backslash replacement.

`0xf5e850` first guards a null or empty source path, returning zero before constructing a path or looking up a member. For a nonempty path, it writes `/` at the start of a local buffer, invokes `0xf56292` at buffer+1, hashes the resulting full string through `0xf5680b`, then continues into member lookup at `0xf5e7de`.

`Recovered_PreparePackageLookupAtF5e850` implements only that guarded path-preparation prefix. Its result is `OriginalNoLookupForNullOrEmpty` or `PreparedHashInputOnly`; it never claims a package open succeeded. The downstream hash/lookup/cache/decode operations are not silently stubbed. Prepared bytes can intentionally contain double separators: input `/A/../B` produces hash-input bytes `//b`, because the helper's parent reduction stops at its buffer+1 boundary and the caller's separate leading slash remains.

All string processing is bytewise. No Unicode/GBK/UTF-8 decoding or transcoding is assumed. A separator-valued byte is processed even if a caller interprets it as part of a multibyte character. ASCII lowercase is likewise selected by individual byte value; high bytes are otherwise preserved.

## Managed observation and bounds contract

`Recovered_ObservedPath` owns 1..4,096 explicitly supplied bytes containing a NUL. The first NUL bounds the logical C string, while following bytes remain available only as explicitly supplied observations. `CopyStorage` and `CopyCStringBytes` return owned copies. A null reference is distinct from a valid empty C string. The original package outer guard accepts null/empty as no-lookup; the unguarded setter/builders receive a NEW argument refusal for null.

The 4,096-byte limit is **NEW**. The original setter/builders use unbounded `strcpy`/`strcat` and do not truncate or check output capacity in these bodies. No native global-buffer capacity is inferred from the spacing of nearby globals. The adapter's capacity is the size of the supplied owned storage, not a claim about the original allocation. Native signed32 length wrap, arbitrary pointers, aliasing `strcpy` arguments, overflow into adjacent objects and invalid-memory faults are outside the supported domain.

Prefix updates run on an owned temporary copy and commit only after all required reads/writes fit observed storage. Rejection therefore leaves this managed instance unchanged. This is an explicit NEW admission guarantee, not a claim that the original unbounded function would roll back earlier writes or return a clean failure. Resolver destination-prior bytes are also explicitly supplied and copied; outputs own their storage. No unobserved byte beyond NUL is synthesized.

Each context has independent root/prefix observations. The root remains unchanged by prefix updates. The context is single-threaded or caller-synchronized. No process CWD, filesystem setting, root permission, host file or network resource is accessed. Path bytes are data and never grant permission to open outside supplied roots.

## Existing FileSource/Pak consistency

The production PathContext project is BCL-only and does not alter `Recovered_GsFileSource` or `Recovered_KapkArchive`. The existing FileSource accepts an explicit canonical game-virtual absolute path subset, rejecting relative and empty/dot components. That scope stays unchanged.

Tests verify that a canonical absolute `\Settings\ASCII.TXT` produces the same filename hash through the recovered preparation path and the frozen PAK byte hash, and still resolves through an explicitly supplied in-memory FileSource observation. They also verify FileSource continues rejecting relative/dot paths. The new raw builders have broader source behavior, including drive-like bytes and double-separator results; those outputs must not be routed blindly into the old canonical-path adapter or treated as host paths. Future integration needs explicit separate loose/package requests and preserved origins.

## Validation and reproduction

Project: `server/GS/PathContext/GsFoundation.PathContext.csproj`  
Namespace: `Jianxia2.Server.GS.PathContext`

Set `GS_ELF` to the fixed read-only ELF. In isolated staging, also set `GS_FOUNDATION_REPO` to the repository containing the four frozen FileSource/Pak dependency files. Run `bash tests/GsFoundation.PathContext/run-tests.sh`. The test-only dependencies are verified and copied into local runtime before building. SDK obj/bin and all generated reports stay under `runtime/gs-foundation/path-context`; frozen evidence and the source repository are not modified.

Final acceptance: Release zero warnings/errors; **24 scenarios / 202 assertions**; **326 independent checks** comprising 78 original-byte/call/import checks, four unchanged dependency hashes and **244 entire-buffer vectors** checked by a separate Python recursive implementation. The vectors compare every supplied byte after the operation, including NUL-following tail bytes. They cover warm state, slash order, recursive reductions, relative/rooted/colon/double-backslash paths, high bytes, null/empty differences, capacity and missing-lookahead rejection, and instance isolation. See [acceptance-summary.json](evidence/acceptance-summary.json).

Original GS execution, actual file opening, directory changes, symlink/traversal enforcement for a host filesystem, warm original cache behavior, region-array setup and game-world readiness were not performed or claimed.
