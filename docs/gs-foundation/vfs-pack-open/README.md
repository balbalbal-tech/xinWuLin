# Normal-stream VFS open, delayed reads, and actual release

This component implements ordinary `f55a87(path,0,0)` source selection over an explicitly **NEW closed game-virtual namespace**, then an actual normal-stream KPackFile or KAloneFile body. A successful result has completed metadata selection, temporary-to-recycled-body transfer, source clearing, and temporary destruction. Length, Read, and Release operate on the resulting held object. This is a file prerequisite only: INI same-arena reading, momentum attempt/global publication, Player construction, and gameplay remain outside this component.

Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The static contract pins 38 complete spans, exact calls/stores, symbolic vtables and GOT bindings. No original native code, GS, Lua, or database executes.

## Namespace and source selection

`New_ClosedGsVfs.New_Construct(successfulMounts, looseFiles, limits, cacheLimits)` snapshots ordered actual immutable PAK objects and defensively copies actual loose content. It constructs its own ten-slot decoded cache and two mode1 four-slot body recyclers. Their mode values and null cells are actual state initialized by the constructor, not supplied ready flags. Mount keys must ascend within0..31; successful list indices are contiguous.

The ordinary profile corresponds to the observed zero-priority startup: loose exact path, then ASCII-lowercase retry, then ascending mounted PAK lookup. Both loose attempts really run even when lowercasing leaves the bytes unchanged. An empty or malformed loose file is a successful open and prevents package fallback. A selected compressed member is opened from directory/cache metadata; it is not decoded until Read. Later corruption/refusal never selects another archive.

The namespace accepts only the already proved1..259-byte, explicit game-root, no-empty/dot-component raw-byte path subset. Backslashes normalize to slashes for loose keys; package IDs reuse the unchanged signed-byte hash. It has no host paths, cwd, symlink, drive, UNC, write mode, or priority mutation. Its virtual root is an explicitly NEW namespace boundary in place of the original host-root prefix. Source identifiers are labels, not host provenance.

A null Open result means that this concrete closed namespace has no selected entry. It is not evidence of native fopen failure on the former host. The old observation-based Files API and its absence/Unobserved interpretation remain unchanged. No Ready/Missing token or callback can manufacture a public file lease.

The cache still matches IDs alone. A warm cache result may identify a different package from the currently visited mount. The VFS chooses origin from the actual resulting descriptor package index, preserving configuration key and successful mount index. Tests warm the real second archive through the same cache's actual metadata/Read API as another consumer, then prove the first VFS iteration selects that cached origin. This test does not import a synthetic cache-ready state.

## KPackFile source order and state

The fresh temporary at `f55b2c→f5964c` executes the IFile→KPackFile symbolic type transition and the known field initialization. The recovered normal descriptor is:

- Root+08:uint32 ID; +0c:int16 cache hint; +0e:int16 package index
- +10:int32 directory index; +14:int32 cursor; +18:uint32 decoded length
- +1c:four unwritten bytes, represented as unknown/prior observation
- +20:actual null materialized-buffer field for this normal-stream producer

These logical fields are not a CLR sizeof claim. The body holds one actual cache descriptor. Numeric observations and Length read it directly; cache Read writes that same descriptor. There is no second activity/cursor mirror. Public lease validity comes from actual successful publication, owner/generation, and lifetime; +20 null does not invalidate a normal package file.

Open `f59772` first calls Close, then `f5e850→f5e7de→f82938`. Common f82987 writes hint even on a later directory miss. Warm success writes ID→package→directory→length→cursor; cold success writes directory→ID→package→length→cursor. ID0 returns before the hint store. With zero mounted packages no lookup writes occur. All misses with at least one searched package retain hint-1 through failed Close and destruction.

Successful `f59bdc` first acquires a target through `f59edc`. `f59d6a` copies QWORD+8, QWORD+10, DWORD+18, QWORD+20 in order. In the exclusive managed profile each QWORD group has no callback/allocation between its primitive assignments. No native atomicity/race equivalence is claimed. Target+1c is retained. The temporary source then executes +8=0, +c=0, +10=0, +e=-1, +14=0, +18=0, +20=null, in that exact order. `f55b91` then calls the temporary destructor, which closes again and changes its symbolic type to IFile. Source and destination descriptors are distinct held state, so clearing the temporary cannot erase the destination.

`f59b2c` returns the actual +18 metadata before any Extract. Normal Read follows the +20-null branch at `f597e6→f5ed22→f831b0`, directly invoking the completed cache on the caller's destination Span. Cache backing belongs to the cache. Fragmented members retain the existing explicit Read refusal; this slice does not implement their table/fragment path. Its ID/hint/usage/decode/insertion/metadata/cursor behavior remains unchanged. Package EOF returns0; the materialized +20-nonnull branch's different EOF behavior is outside this profile. A zero-byte request may still populate a cold cache as proved by that implementation.

Release `f59ba0` runs Close before recycler insertion. Close writes ID0, package-1, cursor0, length0, retaining hint, directory and +1c. It does not clear decoded cache backing. Four-slot acquisition scans0..3 and exchanges a selected occupied slot with null. Put scans observed empty slots and exchanges the candidate, carrying any displaced value onward. NEW serialization restricts the implementation to the exclusive domain. Full mode1 destruction restores the derived symbolic type, closes again, changes to IFile and retires the managed body. Native allocation, virtual dispatch, global atexit, races and freed-object memory are not reproduced.

The previously published PackFileRelease component remains byte-identical. Its `NewOwnPackageBytes` is a separate materialized-byte ownership profile. This normal-stream body pool does not replace that public API or claim its copy-based reads are native stream reads.

## Real loose-stream adaptation

KAloneFile constructor/temporary/move/recycle are independently pinned at f80ee0, f815de/f816fa, f81752/f81792/f8186c. A fresh body has null handle, null materialized buffer and length0; +1c remains unwritten. A successful move copies handle, buffer and length, then clears only the temporary handle before its destructor. Its +10 materialized branch stays null under this producer.

The FILE* provider boundary is explicitly NEW: a real owned-memory handle references one namespace entry and holds an actual position. Read copies only available bytes, advances by actual copied count, returns EOF0, and leaves the target tail unchanged. Length executes saved tell→seek-end→end tell→seek-restore on that same handle, matching the normal f814f4 call order. The immutable profile does not simulate host truncation, errno, short non-EOF I/O, buffering or libc internals.

Close f81230 first clears the body length, then closes the actual handle and nulls the body pointer. Closing unbinds the handle; namespace data deliberately remains available for a later Open. Namespace Dispose clears each actual private byte array and drops each entry's array reference. It does not erase supplied inputs or caller copies and makes no promise of immediate GC reclamation. Retained views hold only body/generation identities. Tests retain entry, handle, view and array references and check the actual lifetime effects.

## NEW bounds, exceptions and cleanup

Default maximums are1,024 loose namespace files,8MiB per loose file,64MiB aggregate copied namespace content, and1,024 active file leases. The cache separately keeps its proved ten slots and previously approved NEW8MiB member/64MiB owned-plus-pending limit. Recyclers retain exactly four cached bodies each. These are bounded managed profile limits, not native capacities. Limits exclude immutable archive storage, supplied input/caller copies, CLR overhead and GC residency. No Player/pool capacity changes occur.

Domain/byte-budget/active-count guards refuse explicitly; they never return Missing or native Read0. Constructor-allocation failure coverage is structural, not a claimed deterministic real OOM experiment. Deterministic tests inject exceptions only at actual operation boundaries and use real owned state/resources.

Open exceptions after source work and Release exceptions mark the VFS terminal. Unpublished temporary/acquired objects are physically retired by an explicitly NEW emergency cleanup; this does not certify that interrupted source stores completed. In a partial loose move both bodies can reference the same handle. Emergency cleanup checks the handle's actual bound entry so that it unbinds and decrements ownership once.

Length/Read exceptions have a different NEW policy: they preserve actual target/cursor/seek prefixes and permit later valid operations. Tests execute another read after copy-prefix exceptions and another Length/Read after seek-prefix exceptions. If the underlying cache becomes terminal during insertion, later VFS reads receive that actual refusal; pure Length remains observable and File Release remains able to close/recycle the body. Namespace Dispose finally drains cache-owned resources.

Dispose attempts normal releases and cached-body destruction until the first exception, then drains all remaining real handles/bodies and namespace arrays through the distinct NEW lifetime cleanup. It also disposes the actual cache, even after a file failure. It reports the first exception, with any later cleanup exception suppressed after the cleanup attempt. Skipped source operations are not labeled executed. A failed/terminal namespace cannot publish further normal files. Cached bodies and active leases are tracked by current ownership only; history is bounded to two diagnostic body references. Retained caller leases/views account for their own references.

## Exact shared delta and verification

Only `server/GS/PackageMemberCache/Recovered_PackageMemberCache.cs` changes. Before SHA256 is `6b2be3e32f8569abab763fc0c590b0021c53b8817defd65416592c5436f7538d`. The approved delta adds partial/friend declarations and replaces the old metadata selection block with one shared core call. A new same-assembly bridge contains that single actual Find/directory algorithm and the same-descriptor entry. Existing lock, guards, Find/usage/observation order and legacy allocation-after-lookup timing are preserved. `check_shared_delta.py` reconstructs the entire original file byte-for-byte, checks one actual directory lookup, and pins the exact after hash. Read/Insert/Clear/Dispose bodies are unchanged.

Current behavior tests cover the new function and unchanged cache602, Files, materialized PackFileRelease and full Pak suites in Debug/Release. Strict historical cache validation uses a fresh21-file old-manifest snapshot with the exact saved before source; the old strict manifest/checker itself is unchanged. The historical checker is not relabeled as accepting new bridge files in its old directory scope.

Static tests reject altered calls, full spans, stores, virtual slots, GOT bindings and symbols. Compiled mutants alter metadata prefix order, origin, temporary clearing, retained padding, Read/EOF/cursor, real backing release, shared-handle lifetime, modes and generations. Tests include four simultaneous distinct cached bodies before teardown, terminal cache insertion, foreign internal owner/descriptor refusal, actual partial-failure recovery policy and untouched destination tails.

The original settings archive opens momentum at directory index842 with length10824 before decode. Reads13+10811 produce SHA256 `9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e`; Release retains10824 decoded cache bytes, and the next Open reuses the same file body with a new generation and zero cursor. Both configuration result JSONs must match the frozen file exactly.

Reproduce with the official SDK environment explicitly selected:

```sh
source "$GAME_DEV_ENV"
python3 -B tools/gs_vfs_pack_open/run_checks.py --elf "$GS_ELF" --packages "$GS_PAK_INPUTS"
python3 -B tools/gs_vfs_pack_open/test_compiled_mutants.py --settings "$GS_PAK_INPUTS/settings_s.pak" --output runtime/recheck-mutants
python3 -B tools/gs_vfs_pack_open/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python3 -B tools/gs_vfs_pack_open/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/recheck-snapshot
python3 -B tools/gs_vfs_pack_open/prepare_historical_cache.py --published-root "$PUBLISHED_ROOT" --output runtime/recheck-historical
```

Builds use .NET8 default ProjectReferences and the accepted serial `-m:1` path. This does not claim the previously unexplained bare parallel Restore failure has been fixed. Whole-server integration and publication are independently performed by the parent; this staging never edits target or runs Git.
