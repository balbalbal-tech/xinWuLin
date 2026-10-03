# Owned region-member lifetime composition

This finite NEW managed adapter makes the held region prefix and the concrete owned package resource usable together. It does not execute the original GS, a native stream, Lua, NPC creation, or object creation. It does not mark a region or world ready. The existing RegionMemberLoading, PackFileRelease, RegionConstruction, PathContext, RegionGrid, Maps, FileSource and PAK implementations are unchanged.

## Results are deliberately independent

`New_OwnedRegionMemberOwner` uses an explicitly supplied concrete `Recovered_ExclusivePackFilePool`. `NewBeginPackage` accepts actual held region/path objects, a separately supplied raw `WorldField08Operand`, X/Y, and one explicit Package-origin `Recovered_FileRead`. The raw world+8 operand is never obtained from `MapDescriptor.MapId`. A Map100 test supplies 7 and checks that it remains 7.

`NewRunToSourceBoundary(owner)` advances the existing source prefix only. `NewCompleteManagedRelease(owner, pool)` is a separate operation admitted exclusively at `PendingFileReleaseAt6ce270`. It calls the concrete holder release, receives its real managed receipt, then ends the private loader/observation ownership. The session state becomes `ManagedAdaptedCompletion`; its source phase remains `PendingFileReleaseAt6ce270`, and `OriginalOuterReturn` remains null. The release receipt says `NativeCodeExecuted=false`.

| Source observation/boundary | Adapter result | Live input ownership | Original outer return |
| --- | --- | --- | --- |
| Supplied source did not observe member | `SuppliedSourceUnobserved` | None after the prefix stop | Unknown/null |
| Explicit whole-open failure | `SourceReturnedAfterObservedOpenFailure` after original null-release branch | None | 1, only as already returned by the existing prefix |
| Positive short member or empty NPC/object path | `PendingManagedRelease`, then optional explicit `ManagedAdaptedCompletion` | Two private copies until actual release | Unknown/null throughout |
| Nonempty NPC record | `PendingNpcRecord` | Both copies stay live | Unknown/null |
| Nonempty object record | `PendingObjectRecord` | Both copies stay live | Unknown/null |
| Unsupported read/seek/directory observation | `UnsupportedSourceInput` | Both copies stay live | Source-earlier fields preserved; no success invented |
| Explicit NEW cancellation | `Cancelled`, with last source phase/returns/checkpoint unchanged | Ends only after actual positive resource release succeeds | No new original return |

`Snapshot` is an immutable metadata record. It contains no raw loader, observation, lease, region, or byte-array reference. It remains inspectable after cancellation/completion. Source helper results, original outer result, pending record counts, source checkpoint, unsupported address, origin and content hash are separate fields.

## Concrete lifetime and ownership

There are **two steady byte-array owners**, not one:

1. Existing `Recovered_RegionOpenObservation.OpenedBytes` makes a private immutable observation snapshot.
2. Existing `Pool.NewOwnPackageBytes` makes its own private resource copy. The holder actually owns this lease.

The composition takes a temporary `observation.CopyBytes()` for pool adoption so the two retained arrays describe the exact same initial snapshot, even if the caller later changes its input array. This gives a payload allocation peak of three member-length arrays during admission; two remain in steady ownership. No `FileRead` or temporary byte-array reference is kept in the session after construction. SHA-256 describes those owned bytes, not a claim that a caller-created Package-origin observation has been authenticated by an archive.

On positive completion or cancellation the order is:

1. Call the concrete holder `Recovered_ReleaseAt6d8722` with the explicit pool.
2. Wait for the actual `Recovered_ManagedReleaseReceipt`.
3. Preserve immutable result metadata; set the adapter ownership counts to zero.
4. Drop private loader, lease, holder and held-region references; release the owner's active-region reservation and two-copy accounting.

Dropping the loader ends this session's ownership of its observation copy. It does not zero its array or promise immediate garbage collection. Upstream FileSource/archive state, the caller's original `FileRead`, diagnostic references and transient copies are outside this ownership count. The tests inspect private fields to prove distinct arrays, actual lease buffer nulling, and dropping all four session references; they explicitly demonstrate that a diagnostic reference can still retain the old observation bytes.

NPC/object/unsupported stops retain both layers until `NewCancel(owner,pool)` or `Dispose()`. Cancellation preserves all source-earlier writes in the actual held region; it is not a rollback or a native destructor-success claim. A wrong release pool exercises the concrete holder's failure path and retains the holder, loader, counts, and prior snapshot. There is no arbitrary release callback/delegate. `Dispose` is strict explicit cancellation: repeated disposal or any mutation of an ended session throws `ObjectDisposedException`; callers should not combine successful explicit completion with an automatic later `using` disposal. Snapshot reads remain repeatable.

The fixed pool's original acquisition/recycle identity is preserved. The adapter does not manufacture native addresses. Tests retain the private lease diagnostically to prove that a recycled underlying body is identical and the old generation cannot read the new session's bytes. Five initially active resources released in order fill four slots; the fifth follows the concrete known full-pool double-close/retirement path.

## Admission, errors and bounds are NEW

All predictable path/origin/member-length/owner-count/payload-budget checks precede lease acquisition and region writes. Admission requires Package origin, bounded source label, exact raw request hex, and a matching recovered filename-hash/member ID. A hash match is not proof of original file authenticity or a unique recovered filename. No raw path is opened on the host or automatically fed through FileSource. Loose-memory observations are rejected; this does not substitute KPackFile behavior for KAloneFile. An edited test supplies an explicitly labelled edited Package-origin observation and does not claim the unchanged archive contains those edited bytes.

The current prefix's safe raw-formatting subset is reused, including the original `\\%sv_%03d` Y-folder and `%s\\%03d_%s` X-filename order, original source prefix bytes, and the 80-byte formatting admission. No Unicode conversion, dirname, CWD change, extra normalization or path permission is introduced.

Owner limits default to 8 MiB per member, 64 MiB total steady input ownership, 72 MiB total admission input allocation, and 256 active sessions. Configurable hard maxima are respectively 8 MiB, 128 MiB, 136 MiB, and 1024 sessions. Admission uses `existingSteady + 2*N` and `existingSteady + 3*N` separately. These are payload-buffer budgets, not total CLR/process heap bounds: exclude owned region storage, caller/archive buffers, metadata objects/strings, SHA scratch, GC retention and allocator overhead. Each member count and multiplication is bounded; long subtraction checks precede allocation. The supplied pool additionally retains its own 8 MiB/member, 64 MiB active-resource and 1024-lease limits. Multiple owners have separate accounting; the shared concrete pool still enforces its pool-wide limit.

One owner refuses a second active session for the same held region. Operations use a NEW owner-instance monitor; the supplied pool retains its NEW serialized normal-domain locking. Callers must serialize mutations of shared region/path objects outside this owner, including use by different owners. This is not a recreation of native global stream races or global region registration.

On constructor failure after acquiring a resource, NEW cleanup calls its actual holder release (or unheld lease disposal) and propagates any release failure. This is managed cleanup, not evidence of original exception unwinding. Tests exercise predictable admission failures and a genuinely full 1024-active-lease pool; no session/region effects or extra active resources are published. Process OOM/CLR failures and native allocator exception behavior are not simulated or claimed.

## Reused original machine-code boundaries

All names beginning `New_` here are deliberately new composition APIs. No new native method/class name is inferred. The original function closures and byte witnesses remain in the independently published dependencies:

- Region caller `0x6cdf44`; positive stream release call `0x6ce270`; outer `1` is stored at `0x6ce2a9` only later. Existing helpers remain Barrier `0x6ce2e8`, MapTrap `0x6ce362`, with original failed-open helper returns `0/0` distinct from outer `1`.
- Source section order: Barrier call `0x6ce166`, MapTrap `0x6ce1b6`, NPC `0x6ce20d`, object `0x6ce264`. Positive NPC count stops before first record at `0x6ce51e`; positive unsigned object count stops before `0x7b2fe4`. These callbacks are not skipped.
- Holder `0x6d8722` tests null, calls virtual `+0x60` at `0x6d8755`, then clears held pointer at `0x6d875b` only after normal return. Assignment `0x6d86ce` and holder destruction `0x6d86b4` reuse that boundary.
- Exact symbol `_ZTV9KPackFile` resolves its virtual release to `0xf59ba0`; that calls concrete close `0xf59b3e` before four-slot recycle `0xf59e02`. Pool constructor `0xf59dc2`, acquisition `0xf59edc`, XCHG helper `0xbd393b` and the concrete full-pool destructor chain remain the existing PackFileRelease closure.

The verifier re-reads the fixed ELF's original byte ranges from both published witnesses, without executing code. It also hashes every dependency and both unchanged regression test sources. Existing source modules remain byte-identical to baseline `a85984728565479361167c40afc27259ca33941b`.

## Actual input and validation

Input is the original maps_s.pak, SHA-256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`. Tests extract the actual map list, worldset1 and Map100 `.wor`, construct the existing held 540-region layout, and use explicit PAK-only file observations. The 239 absent members remain `SuppliedSourceUnobserved`; missing PAK data does not create objects or imply whole-open failure. The prior layout created those objects explicitly, so only that constructor's proven knowledge exists.

Among 301 positively observed members, 265 reach the empty-callback release boundary and complete the NEW release adapter. The other 36 remain live at their nonempty NPC boundary until explicitly cancelled in the test. All actual grid writes, original source stop, member IDs/hashes and two-layer lifetime counts are checked. A separate Python parser re-extracts all 301 original members, reconstructs every Barrier/MapTrap plane, compares their digests with C# and the frozen source-prefix evidence, and independently reproduces a deliberate source-byte edit. A second edit appends a real object-count header and changes the source directory; the adapter then stops at the pending object callback while retaining resources.

Portable runner:

```sh
source /path/to/official-dotnet-env.sh
GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf \
GS_PAK_INPUTS=/path/to/original/gs-packages \
bash tests/GsFoundation.OwnedRegionMember/run-tests.sh
```

In isolated staging only, additionally set `GS_FOUNDATION_REPO` to the read-only integrated repository. Outputs, dependency copies and obj/bin all remain under root `runtime/gs-foundation/owned-region-member`. The runner also builds/runs unchanged RegionMemberLoading and PackFileRelease tests and verifies a second ordinary repository-relative build with identical deterministic results. This does not start an original or reconstructed world scheduler.

The exact final counts, dependency hashes, output digests and file whitelist are recorded beside this document. Runtime logs and the per-member report remain reproducible runtime evidence; complete original packages/ELF, native executables and large binary outputs are not included in this slice.
