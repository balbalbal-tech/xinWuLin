# NEW managed owned byte-string

## Implemented scope

`NEW_MANAGED_EMPTY_BYTE_STRING_V1` is an explicitly NEW, bounded standard-value-semantics adapter. It provides concrete default construction and a separately executed empty C-string assignment on the same managed object. It is usable by a future managed Player composition that chooses this profile. This slice does not construct Player or claim native layout equivalence.

Original imports and bodies remain recorded as external/unimplemented in the unchanged [static boundary](../player-string-boundary/README.md). The adapter does not invoke them or return an artificial “native success.”

- Default: Player+0x350, call `0x4d90aa`, PLT `0x44af68`, GOT `0x1e8e658`, `_ZNSsC1Ev@GLIBCXX_3.4`
- Later assignment: same placement, call `0x4d9b7e`, PLT `0x44b848`, GOT `0x1e8eac8`, `_ZNSsaSEPKc@GLIBCXX_3.4`
- Assignment argument: ELF address `0x136351c`, first byte exactly 0
- Required version provider name: `libstdc++.so.6`; exact original provider remains missing

`verify_contract.py` re-runs the original ELF verifier and requires the complete original boundary JSON to remain equal before generating/verifying the NEW contract. No copied dependency is modified.

## Actual state and API

`New_OwnedByteString.New_DefaultAt4d90aa()` allocates a private one-byte managed buffer, explicitly writes its zero terminator, then publishes the managed object. Logical value length derives from the owned buffer and is zero.

`state.New_AssignEmptyAt4d9b7e(sourceCString)` accepts a bounded span with at least one byte and requires the first byte to be zero. Bytes after that terminator are ignored and never copied or changed. An empty span is rejected; a nonzero first byte is outside this deliberately narrow profile and is rejected. This does not silently truncate a nonempty string or provide an unimplemented general string API.

Every accepted assignment, even when the value already is empty:

1. Checks the existing managed lifetime and bounded input
2. Checks the NEW commit counter for overflow before allocating
3. Allocates and initializes a new one-byte buffer
4. Commits the replacement and advances the NEW managed commit counter
5. Clears the retired buffer and returns the same object

There is no “already empty” early return. Public APIs accept no callback, external buffer allocator or forged construction token. The commit counter is diagnostic state; it does not establish Player/native readiness.

`CopyValueBytes` and `CopyZeroTerminatedBytes` return detached arrays. No text encoding, UTF-16 conversion or native pointer is introduced. The public API never exposes owned storage. Internal identity access is limited to the friend test assembly and is used to verify actual replacement and ownership. Tests only mutate retired storage through that accessor.

## Explicit NEW lifetime/failure policy

Callers must serialize operations and disposal on an object; concurrent access is not supported by this profile. “Atomic failure” means a failed serial operation preserves the previously committed object, not lock-free/thread-safe publication.

Default-construction allocation/fault failures propagate before any object is returned. Assignment does all potentially failing preparation before changing the target. On a preparation failure, the prior buffer identity, bytes, commit count and live state remain intact. A prepared but uncommitted buffer is cleared and discarded. Managed allocation exceptions propagate without a catch-and-return-empty fallback.

Tests use two internal deterministic checkpoints: before backing allocation and after allocation/initialization but before commit. The sealed fault plan has no arbitrary callbacks and is inaccessible to ordinary composition callers. These synthetic failures test the NEW transaction policy; they do not simulate all CLR failures or establish the original allocator/exception behavior. Counter overflow and invalid-input/lifetime guards are tested separately.

`Dispose` ends this managed object's lifetime, clears its owned array and is idempotent. Value reads, snapshots, diagnostic observations and assignment subsequently throw `ObjectDisposedException`. Disposal performs no native destructor, refcount operation or GS unwind action. Detached snapshots keep their own lifetimes. Managed array clearing is an explicit NEW policy, not a secure-memory erasure guarantee.

## Semantic authority and retained unknowns

The historical WG21 draft describes a zero-length default value (§21.3.1 Table 40). For C-string assignment, §21.3.1 paragraphs 17–21 relate the operation to constructing/copying the input sequence and returning the destination. Here the proved first zero byte makes the sequence empty. [WG21 N1905](https://www.open-std.org/jtc1/sc22/wg21/docs/papers/2005/n1905.pdf)

This reference establishes the adapted value contract, not the original binary's exact dialect/provider. Native object size, object bytes, capacity, allocator identity, allocation and exception behavior, global effects and unwind routing remain unknown. `NewManagedBackingByteCount == 1` describes only the NEW managed buffer. `NativeCapacity` and `NativeObjectSize` stay null; equivalence flags stay false.

Native `_ZNSsD1Ev` cleanup remains separate. Future composition must retain source-order separation of default construction, intervening operations, assignment and cleanup. This adapter is not permission to replace other imports with successful no-ops or to skip the assignment.

## Verification

.NET 8 Release, default project references, explicitly serialized `-m:1` builds. No dependency-root override, library install or original GS/native/Lua execution. Bare parallel build is not claimed; earlier foundation slices have an independently reproduced unexplained parallel Restore exit 1, and this delivery uses the agreed serial mode.

Tests cover actual backing identity/replacement, repeated empty assignment, return-self, detached snapshots, all nonzero first-byte values, missing terminators, bounds, lifetime, two failure checkpoints, retries and overflow. Seven separately compiled C# mutants must be rejected: skipped assignment allocation, early counter commit, wrong return object, snapshot aliasing, disposed-object revival, fabricated native capacity and shared default storage. Mutant tests intentionally exit with an unhandled assertion (observed subprocess code -6); each mutant's build must first succeed.

```sh
source "$GAME_DEV_ENV"
"$DOTNET" build tests/GsFoundation.OwnedByteString/GsFoundation.OwnedByteString.Tests.csproj -c Release -m:1
"$DOTNET" run --project tests/GsFoundation.OwnedByteString/GsFoundation.OwnedByteString.Tests.csproj -c Release --no-build
python -B tools/gs_owned_byte_string/verify_contract.py --elf "$GS_ELF"
python -B tools/gs_player_string_boundary/test_static_contract.py --elf "$GS_ELF" --reader tools/gs_network/verify_elf.py
python -B tools/gs_owned_byte_string/test_behavior_mutations.py --dotnet "$DOTNET" --output runtime/a-new-empty-mutation-directory
python -B tools/gs_owned_byte_string/check_whitelist.py --published-root "$TARGET"
python -B tools/gs_owned_byte_string/prepare_isolated_validation.py --published-root "$TARGET" --output runtime/a-new-empty-validation-directory
```

The tools reject an existing validation output directory instead of deleting it. Run builds/tests/verifiers in the fresh snapshot to reproduce with only whitelisted files and pinned published dependencies. Strict delivery scopes exclude `runtime`; integration verification documents should be placed outside the owned-byte-string subtree.
