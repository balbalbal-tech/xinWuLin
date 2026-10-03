# Cold NPC pool initialization and single source +0x14 authority

## Delivered scope

`server/GS/NpcPoolInitialization` composes the **same actual owned NPC blocks and the same private registry/dense maps** with the finite original cold initializer's normal complete state. Its factory first creates an explicit cold state, initializes metadata, constructs block0 with actual fresh KNpc objects, and only then returns a usable owner. Subsequent reservation includes the original lazy-block branch. Raw lookup still returns held storage independently of local membership.

The original cold producer is closed by bytes, not a caller assertion or an assumption that native allocation was zeroed. No caller-provided prestate/word14/materialization boolean, report reconstruction, mutable registry, callback, native address or second index map is accepted. The separately published observation-only ActorPool API remains unchanged. The existing owned-block API also retains its public signatures and behavior.

This is the normal finite **cold** domain. It provides neither warm reinitialization nor original object destruction, higher-level actor cleanup, identity allocation, templates, region/world registration, heartbeat invocation or server readiness. The same borrowed root can be used for independently implemented source operations, with the lifetime and serialization rules below.

## Original source closure

Pinned static ELF: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original native code is executed.

1. The original caller requests **0x28 =40 bytes** at4b0849/4b084e, then calls **4bae52** at4b085c. The allocator need not zero the memory
2.4bae52 explicitly writes registry+0=null (4bae5e), total+8=0 (4bae69), stride+c=0 (4bae74), quotient+10=0 (4bae7f), word+14=0 (4bae8a), helper+18=null (4bae95), and word+20=0 (4baea1). These writes close exactly36 bytes. Allocation tail+24..27 remains unobserved, not assumed zero
3. The caller publishes the pool pointer at global+12a9e8 at4b0886, **before** calling4baeaa. The managed private factory deliberately delays external owner exposure until complete success; it does not emulate that global publication
4.4baeaa first calls4bc6b4 at4baec3. Under the actual cold-produced null pointers,4bc6cc and4bc73f skip both destructor arms. Cleanup explicitly resets +8/+c/+10/+14/+20, including word14 at4bc7af. No unsupported actor destructor is needed on this cold entry path
5.4baecf,4baed9 and4baeed store explicit total, stride and signed total/stride. Call4baef7→4bca36 allocates the pointer registry;4baf07→4bc954 creates helpers;4baf1c→4bc7c8 constructs the first block. All normal successes yield original initializer return1
6.4bca36 requests8*total registry bytes through malloc, publishes that result at4bca5e, checks it and zeroes its bytes with memset. A native null result returns0, then4baeaa follows its cleanup branch
7.4bc954 requests16*blockCount+8 cookie bytes, constructs **all16-byte helper shells** via4a27ac, then publishes the helper pointer at4bc9c5. Shell constructor4a27ac explicitly writes backing null/size0/used0. It next callsf60fc2 separately for each helper
8. The positive-stride coldf60fc2 path callsf60f78; its null backing skips delete. It requests8*stride backing bytes and writes both order and inverse DWORDs to each local index. Local0 remains reserved. The source uses interleaved DWORD pairs; the existing managed implementation uses separate arrays
9.4bc7c8 constructs exactly stride−1 actual NPC roots. Block-local zero receives no object. All constructors finish before slot publication. Successful publication increments word14 at4bc936, so the returned cold pool has authoritative word14=1

### Source failures and managed adaptation

The native helper initializer's individual result is **ignored**: the call at4bca00 is followed immediately by loop increment4bca05.4bc954's final success test checks only the helper-shell pointer. A failed native helper backing allocation can therefore leave a partially initialized helper while the caller continues. We do not turn that branch into an invented original initializer return0 or claim safe normal operation for it. Native allocation exceptions/unwind and non-null actor teardown remain unsupported.

The managed block-owner constructor creates its real pointer registry and all real dense maps together. Its metadata allocation order is **not** the source sequence “all shells, publish shells, each backing.” The composition preserves the proved normal complete metadata state and actual identities, while retaining this intermediate-order boundary. There is no fabricated managed event trace for source malloc, shell publication or backing calls.

Actual root construction and its publication/rollback receipts come from the existing actual block builder. Source facts, logical size formulas, complete current pool fields, actual root receipts and NEW managed cleanup are kept distinct. A NEW budget rejection or injected/managed allocation failure returns no pool, `OriginalInitializerReturn=null`, and an explicit NEW reason. Actual completed roots are released by the existing owner; this is not native4bc6b4/4bdd5c/5a91fc execution. A source registry-malloc null branch is documented statically, not claimed to have occurred merely because a managed guard rejected an input.

## API and authority

Namespace: `Jianxia2.Server.GS.Actors`. `Recovered_ColdNpcPool` has a private constructor.

- `Recovered_InitializeColdAt4baeaa(totalIndexLimit, blockStride, newLimits=null)` accepts the two explicit raw source operands. It never imports warm pointers or guesses native globals
- `Recovered_InitializeConfiguredAt4b08c7(configuredMaximum, newLimits=null)` applies the original signed maximum/10 arithmetic seen at4b0894, then the same NEW guards. There is no implicit configured maximum or package/environment lookup
- `ReadCurrentState()` returns current+8/+c/+10/+14/+20 and actual held/reserved counts. The only authoritative current word14 belongs to this owner. Cold-prefix knownness counts describe the source constructor's historical evidence, not current bytes or a native pool address
- `Recovered_MaterializeBlockAt4bc7c8(blockIndex)` explicitly creates a later block; successful actual publication updates the one word14 authority. Duplicate block calls preserve the objects and word14, returning the old existing-pointer source-return0 result. The builder's old per-call word14 observation stays an immutable receipt
- `Recovered_ReserveLocalIndexAt4d5f80()` reuses actual dense state, preferring a later materialized nonfull block over an earlier missing block. Only if none is available does it synchronously construct the first missing block and reserve from it. Missing-block budgets/failures leave prior objects, existing membership and word14 unchanged
- `Recovered_ReleaseLocalIndexAt4d5000(handle)` releases local dense membership with the unchanged NEW handle guard. It does not perform actor reset, identity removal, region cleanup or erase source index fields
- Raw storage observation, actual accounting, copied reserved indices and local-handle checks delegate to the same private owner. No public route exposes the mutable inner pool
- `New_DisposeOwnedRoots()`/`Dispose()` uses strict actual managed lifetime cleanup. Current field reads fail afterwards, rather than exposing a stale word14 as a current source value

### Word14 is an arithmetic field, not an “empty block count”

The supported state transitions use wrapping32-bit arithmetic:

- Cold ctor/cleanup: explicit0; first or later block publication: +1 (4bc936)
- Reservation from an **already constructed empty** block: −1 (4d600a)
- Reservation on the **just lazily constructed** branch: no decrement;4d60b3 goes directly to the dense helper
- Successful release making a block empty: +1 (4d50d8)
- Nonempty reservation/release, rejected/stale/foreign/duplicate release, full pool, budget refusal and duplicate materialization: no adjustment

For total6/stride3, initialization gives1; reserve1 gives0; reserve2 stays0; lazy reserve4 gives1; reserve5 stays1. Both blocks are now full while word14=1. This independently demonstrates why renaming the field to an empty-block count would be wrong.

Word14 and dense changes occur within one NEW outer serialization lock. The new internal bridge returns value tuples referencing the **same** registry/dense instance and performs no diagnostic result allocation after membership mutation. New mutation-result APIs return structs too. Used-count queries scan the actual dense membership; no shadow count or reconstructed report is an authority. ActorPool's sources are not modified. The sole existing production edit adds `partial` to `New_OwnedNpcBlockPool`, with a new internal friend-only bridge file.

### Lifetime and composition

The pool exclusively owns root lifetime. Borrowers must not independently Dispose roots. Borrowed reads and separately implemented source field operations must be externally serialized with pool disposal. The pool's internal locks do not guarantee the safety of borrowed references across calls. An independent source index operation can run on the same root; this module never automatically invokes it or heartbeat. A test mutates the actual held root's source index through the existing method, releases local membership, and proves both reference identity and retained source fields.

External erroneous root disposal is still detected by underlying owner guards. Cleanup separately counts roots this invocation actually disposed and roots already disposed externally. Normal owner disposal releases roots in reverse publication/element order. This is actual managed backing release, not a claim of native NPC destructors, CLR heap zeroization or reclaimed GC residency. Reinitialization/unload of warm source objects is unsupported.

## NEW bounded domain and accounting

The original unchecked invalid dimensions/tail behavior is not extended: total>=stride>=2, exact divisibility and the existing registry hard ceiling apply. Default root limit8, absolute hard limit32 and all original block-builder root/child/native-logical budgets remain enforced without shrinking source stride. A block-sized request is rejected before any root constructor if its full cost does not fit.

This owner adds a default64/helper hard1024 bound and default65,536-byte/hard2,097,152-byte source-metadata logical bound. Metadata logical size is:

`40 + 8*total + (16*blockCount + 8) + blockCount*(8*stride)`

This combines original pool allocation, registry, helper-array cookie and helper backing requests. It is separate from actual root instance count, block-array source logical bytes and each actual constructor's child-backing accounting. None is a CLR heap or production-performance estimate; per-byte root history/knownness storage is substantially larger. Combined managed metadata construction is all-or-nothing for this normal domain; its intermediate storage shape is not represented as source pointer identities.

The initial first-block gate also precedes actual root construction. Failed cold attempts never return an owner; failed lazy construction is retryable and leaves previously published roots live. Internal finite fault points test before/after metadata, real per-root child allocation failures, immediately before block publication and after first-block publication but before factory return. They are not public native-allocation simulators.

## Reproduce and acceptance

With the existing .NET8 SDK and Python3, no downloads or packages:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Staging only: point to the matching published source baseline
export GS_FOUNDATION_REPO=/path/to/baseline
export DOTNET=/path/to/dotnet
bash tests/GsFoundation.NpcPoolInitialization/run-tests.sh
```

The runner copies only referenced C#/project files and unchanged regression sources to its ignored runtime, then overlays this slice's explicit partial/friend bridge. It runs Debug and Release independently, the unchanged ActorPool/ActorSubobjects/NpcFreshConstruction/NpcBlockMaterialization/NpcEntityPrefixIntegration suites, and a separate default repo-relative project graph. A pinned static verifier checks cold writes, source branches, ignored-helper-return behavior and initialization calls. No source test assertions are removed or weakened.

See `evidence/acceptance-summary.json`, `evidence/dependencies.json` and `baseline-changes.json` for exact run counts and before/after hashes. `files.txt` is the only publication whitelist. Runtime directories, research helpers and generated binaries are not payload.
