# Attribute construction followed by its proved fresh reset

This module closes a complete, finite operation: the normal attribute constructor at `0x60633c`, followed immediately by the **fresh-state path** of reset at `0x606ee2`, including prerequisite `0x60df58(this, 1)`. It creates and holds real managed child state by referencing the previously published constructor module. It does not accept an existing attribute or a caller's assertion of freshness.

The independent static proof follows all **76 reachable function entries**, **203 expanded calls**, **29 conditional decisions**, **37 object reads** and **93 ordered object writes** in the reset closure. The sole external import on that path is `memset`. The complete preceding constructor's 80 normal paths are reverified as the source of the initial facts. No original code, native library, Lua, network operation, player data, credentials, or worlddb-derived data is executed or consumed.

## API and publication boundary

Namespace: `Jianxia2.Server.GS.Actors`

Project: `server/GS/AttributeFreshReset/GsFoundation.AttributeFreshReset.csproj`

Entry: `Recovered_FreshAttributeReset.Recovered_ConstructAt60633cThenResetAt606ee2()`

The entry takes no arguments. Its private constructor calls the actual recovered constructor, captures the scalar observations and holds the **same 26 typed child objects**, then completes the finite fresh reset before exposing the result. There is no external mutation window, callback, freshness token, `Apply` method or reusable cleanup operation. A failure leaves the new object unpublished. GC allocation and this publication policy are NEW managed choices; native exception/unwind equivalence is not asserted.

The preceding constructor API and its historical documentation remain unchanged. Its DWORD at attribute `+0x2f8` is still zero; the combined operation's value becomes ten. The constructor object retained privately supplies the actual typed child graph; the combined object's scalar accessors are the authoritative post-reset scalar observations. The internal constructor-only scalar snapshot is never exposed as the combined state.

The mapping dictionaries are read-only, while the three list values are the existing concrete intrusive-list objects. Their separately approved operations remain usable after publication. Doing so does not grant a general reset operation: this module cannot reset or import that now-modified state.

## Actual caller ordering, and what remains open

Compact checked source spans show:

1. NPC constructor calls NPC reset at `0x5a9081 → 0x5a998c`
2. NPC reset's **first** call is `0x5a99a6 → 0x606ee2`, with `NPC + 0x1c0`
3. Only afterward does `0x5a99b2 → 0x5ffada` perform Character reset

This resolves the attribute reset's own fresh path. The complete NPC constructor still has other child constructors between attribute construction and NPC reset. Their effects and preservation requirements must be closed before composing a full NPC constructor or materializing a pool block. This factory provides a safely closed immediate construct/reset operation; it does not silently assume that all still-unclosed neighboring NPC work preserves freshness.

## Why the otherwise opaque branches are not reached

Every decision is supported by actual constructor writes and the absence of intervening writes to its input. The contract records each field read, its byte range and the source stores that establish it. Repeated tree clears read the earlier reset's root-null store, not an invented repeated constructor.

### Three dual-sentinel lists

`0x60df58` queries attribute `+0xa98`; the reset root queries `+0xac8` and `+0xb58`, each through `0x4f23a8 → 0x4f230c`.

The already proved constructor set `head.next = tail`, `tail.next = null`. The real query reads both: the first test is nonzero, the second is zero, so it returns null. Each enclosing loop condition is false on its first query. Thus the node body does not run: no `0x710bfe` effect removal, `0x4f2344` unlink or virtual-destructor slot `+8` is called. In particular, **flag 1 alone does not skip node destruction** in `0x60df58`; the actual empty-list result excludes the entire loop.

The exact same list instances and all six KNode sentinels remain held. No empty replacement lists are created by reset.

### Seven tree erase variants

The fresh root pointer at each relevant header `+0x10` is null. Actual getter and erase-call chains are followed, including:

- `617172 → 618700 → 4bb55e / 4bb4f4`
- `4f3a26 → 4f5c86 → 4f62ac / 4f6242`
- `616e64 → 617ed8 → 6179f8 / 61798e`
- `616e7e → 617f66 → 5d9b70 / 617a3e`
- `616e26 → 617e06 → 5d948e / 617adc`
- `616e98 → 617ff4 → 617be4 / 617b7a`
- `61718c → 61878e → 617d44 / 617cda`

Each erase receives null, jumps to its loop test, and exits without entering a node body. The wrapper then writes, in original order, left=self, root=null, right=self, count=0. These values already equal the held fresh state. The managed representation preserves the same immutable header and sentinel instead of manufacturing replacement objects. Original header prefix/padding and raw DWORD `+8` are not rewritten by these clears.

There are 18 such calls across 15 distinct tree instances, including repeated calls on `+0xb88`, `+0xbb8` and `+0x900`. The two tree instances at `+0xaf8` and `+0xd08` are not cleared by this path and remain unchanged. The evidence does not equate these containers' element types or general destruction behavior merely because their fresh shapes match.

### Standalone circular header

`4f4ace → 4c0194` reads the first pointer of attribute `+0x890`. It is exactly that same header's address, so the first loop condition is false. The subsequent `4c0d8c` writes the same two self links. Node destruction, allocator and unwind bodies are unreachable under this fresh fact. The header is not replaced or merged with the event child's distinct circular header.

### Four vector-shaped headers

The three variants at `+0x8a0/+0x8b8/+0x8d0` follow:

`4f5034 → 4f7dd6 → 4bd2e0`, then `4bd2ee → 4be166 → 4be634`

The variant at `+0x8e8` follows:

`616e40 → 617e94 → 617922`, then `617930 → 619402 → 61b6ba`

Both final leaves are actual decoded no-op bodies. There is no opaque element destructor replaced with an assumed no-op. Each wrapper writes end=begin; both are already null. The capacity pointer at `+0x10` is untouched. This module nevertheless exposes no arbitrary-range cleanup API or inferred element type.

### Event child and both owners

The final call is `0x607310 → 0xb1727a` on child `+0xa70`. It reads event owner `+0x10`, which is attribute `+0xa80`. Constructor store `0xb171df` made it null; none of the preceding reset writes touches it. The branch at `0xb17292` goes directly to the return sequence.

Therefore this path does not zero the event counter again, change its owner, traverse its circular header, call value factory `0xb185a0`, or clear through `0xb1ea7c`. These other paths remain unsupported, rather than successful no-ops.

The event owner at attribute `+0xa80` and the root owner at `+0xa90` remain separate known-null fields. Their preservation is proved separately; no shared-owner invariant is inferred for later preparation or reuse.

## Exact scalar writes and unknowns

The reset root has 15 scalar operations, in source order:

- Zero `[0, 0x7cc)`, then write DWORD `+0x2f8 = 10`
- Write DWORDs `+0x9c0/+0x9c4 = 0`
- Zero `+0x9c8` for 4 bytes, `+0xc18` for 0x40, `+0xc58` for 0x50, `+0xca8` for 0x2c, `+0xb28` for 0x28
- Write DWORD `+0xb50 = 0`, `+0xb54 = -10`
- Write BYTE `+0xcd4 = 1`
- Write DWORD `+0xa60 = -1`, `+0xa64/+0xa68 = 0`

Within the represented **prefix `[0, 0xd38)` only**, 223 bytes remain unknown. This is not a native `sizeof` claim:

- 15 uncontained bytes: `7cc..7cf`, `9cc..9cf`, `a6c..a6f`, `cd5..cd7`
- 204 tree prefix/padding bytes across 17 headers
- Four event padding bytes

All 26 typed child regions finish with exactly the same source facts and symbolic pointer identities as construction. Root scalar writes are disjoint from those regions. Unknown bytes are preserved as unknown, not filled with managed allocation zeros. Static tests also supply distinct synthetic observations for every previously unwritten byte and prove the final unwritten subset survives unchanged without any decision depending on those observations.

## Verification and reproduction

The source ELF SHA256 is pinned to `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. GNU objdump independently decodes every supplied instruction; bytes, operands, direct-call targets, path continuity and callee-saved-register balance are checked. A bounded abstract address/constant analysis derives conditional choices from constructor and intervening store facts. This operates only on symbolic local addresses, integer constants and recorded instruction descriptions; it never executes the ELF, loads a native library or runs a CPU emulator.

The proof stops on unknown field reads, partial pointers, an unproved branch, an unclosed callee, an indirect call or a nonlocal access. Mutation tests change each tree-root family, each list's tail-next, the ring self link and the event owner, demonstrating that their omitted nonempty paths cannot silently succeed.

From the integrated repository root, with .NET 8 and Python 3/GNU binutils available:

```sh
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
export DOTNET_GCHeapHardLimit=0x20000000
export DOTNET_PROCESSOR_COUNT=2
python3 tools/gs_attribute_fresh_reset/verify_elf.py --elf "$GS_ELF"
python3 tests/GsFoundation.AttributeFreshReset/test_elf_verifier.py
dotnet build tests/GsFoundation.AttributeFreshReset/GsFoundation.AttributeFreshReset.Tests.csproj -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/attribute-fresh-reset/bin/tests/Release/net8.0/GsFoundation.AttributeFreshReset.Tests.dll
```

An isolated staging check can set `GS_NETWORK_VERIFIER` and `GS_ATTRIBUTE_CONSTRUCTOR_VERIFIER` to read-only published verifier paths and `GsFoundationDependenciesRoot` to byte-identical dependency copies under staging `runtime/dependencies/server/GS`. All generated test/build files remain below `runtime`. The module has one source file and no top-level Main under `server`.

Verification: Debug and Release **14/14 scenarios, 697,234 assertions each**; static **22/22 tests**. The constructor dependency was published at `bcdcfd4be1c55211c1a1cedd68c1b12cbc9d3624`; the later read-only target was `fda3dafcbf225ef947d335751227bd5cca9187cf`, whose region addition did not alter any dependency bytes. Exact dependency and integration hashes appear in [source-manifest.json](evidence/source-manifest.json).

This closes only fresh attribute construction/reset. Reused or nonempty reset, full NPC construction, pool materialization, identity assignment, login, scheduler and world/heartbeat binding remain separate work.
