# Owned nonfragment package member cache

This component owns a real ten-slot package cache and performs delayed reads from immutable, already validated KAPK archives. Metadata selection does not call Extract. The first supported Read decodes into actual cache-owned backing; only the final copy writes the caller's destination. Later reads reuse that backing. Disposing a member descriptor leaves it cached, while replacement or cache shutdown actually scrubs and drops the owned byte array.

The original momentum member is ID `92f8b031`, directory ordinal842, decoded length10824, method2, stored length613. Tests obtain its length before any decoding, read its exact original bytes in two calls, preserve a poisoned destination tail and reuse the same backing for a hot read. This is a package-cache prerequisite. It does not implement whole VFS Open, KPackFile construction/release, the INI file wrapper, native globals or a Player-ready state. The earliest Player gap remains open.

## Source contract and owned state

The surviving symbols place `XPackFile::ms_ElemFileCache` at49041e0 (400B), its count at4904370, HasInitialize at4904374 and the native mutex at4904380. Each falls wholly in a PT_LOAD zero-fill extent. The initial cache fields, count and flag are consequently known zeros, including the initial package-index field0. The actual new owner allocates ten zero-initialized typed slots and count/flag0, creates its NEW managed monitor, then stores flag1. It imports no external ready token.

The complete f81a64 body initializes only the native mutex and then stores1 when its prior flag was zero; it does not clear slots again and ignores pthread's return value. Source shutdown f81aa2 walks the current count, calls f8217e for each item, stores count0, unlocks/destroys the native mutex, then stores flag0. The implementation executes the actual slot/count/flag state transitions using an instance-owned .NET monitor and explicit managed lifetime rules. It neither calls pthread nor claims its failure/concurrency semantics or native mutex storage layout. Supported mutation and diagnostic use is exclusive; native interleaved races are outside this slice.

Each slot's logical40B fields are: data pointer at0, ID at8, decoded length atc, package index at10, directory index at14, usage at18, fragment count at1c and fragment-table pointer at20. The implementation holds real typed references and integer fields. The fragment-table field is actual state and receives an actual null store on publication; supported nonfragment producers never create a fragment table. Logical source size is not CLR object size.

f82be2 checks a usable hint first, then scans ascending slots by ID alone. A hit writes usage FFFFFFFF before returning the slot. It does not key by `(archive, ID)`: an existing same-ID cache item can select another archive during f82938 metadata lookup. The returned descriptor is created only from actual owned directory/cache data; public callers cannot populate or forge its package/index/length fields.

On a miss f82ad4 allocates/decodes before f82cdc chooses a slot. For count<10, count advances before publication. When full, each nonzero usage is decremented once, the unsigned smallest value is chosen and ties retain the earliest slot. f8217e frees the victim before nulling the data pointer, then clears ID/length/usage, stores package=-1 and fragment count0. It deliberately retains directory index+14. Publication then executes data pointer, ID, length, package, directory, usage=max, fragment count0 and fragment-table=null in source order.

The owner tracks actual retained and pending backing. A failed allocation budget check occurs while all old buffers are still held, before decoding, decay or eviction. A newly decoded pending array is genuinely cleared/dropped if it cannot be published. Injected failures during count/decay/free/field publication retain the actual completed source prefix and mark the cache terminal; subsequent normal operations refuse. Observations and disposal remain possible. A NEW emergency cleanup drains remaining actual backing after partial source cleanup; this is not a successful native retry or rollback.

## Read and failure boundaries

f5ed22 validates the package index, then f831b0 performs ID/hint lookup, writes the hint, fills the cache if needed, and validates package, directory index and length. These comparisons happen before negative-cursor normalization. The supported branch then normalizes a negative cursor to0, handles EOF by setting cursor=length and returning0, clamps the copy count, copies the destination prefix and finally advances cursor by the number actually copied. The target tail is untouched.

A zero request before EOF still performs lookup/cache population and the zero-length copy/cursor step. Empty entries use an actual NEW zero-length array; no native malloc(0) behavior is claimed. Package EOF returns0. The separate KPackFile local-buffer branch that can return a request count without copying at EOF is not used here.

The unchanged strict Pak parser/decoder is reused at SHA `30dcb26ceda531dab4d1dccefe6becfbdc24255ef0b4e56403b81c402c6d7170`. It implements additional CRC, bounds, overlap, consumption and output checks. A malformed compressed entry can be selected as metadata and is rejected only when Read invokes Extract. Its NEW refusal propagates as an exception, never an invented source Read=0. Before that exception the hint may already have been updated; the target is untouched. Underlying failed decoder-local allocations retain the existing helper's GC boundary; the cache does not claim ownership or physical scrubbing of arrays that Extract never returned. Successfully returned decoded arrays are explicitly owned and scrubbed by this cache.

The nonfragment stored/method2 specialization rejects the fragmented f838ca path before entering its allocation/cache-table operations. Original malloc/delete, pthread, host seek/read and unwind providers are not executed or declared recovered. NEW bounds are32 owned archive references,8MiB per member and64MiB for currently owned plus pending decoded backing. The source cache remains exactly ten slots. These budgets exclude immutable archive storage, decoder-internal transient buffers, defensive caller copies and CLR metadata overhead. They do not silently shrink any source allocation.

`Recovered_FindMemberAtF82938(packageIndex, id)` is a per-package lookup, not whole f55a87 source selection or evidence of old-host Missing. `Recovered_ReadAtF831b0` requires a valid owned descriptor and a destination large enough for the bounded requested count. Descriptor Dispose ends this managed handle only; it does not pretend to execute KPackFile Release. Borrowed cache views hold only owner/index/generation, and are invalidated on eviction or shutdown. Their returned bytes are defensive copies.

## Validation and reproduction

No shared source changes are included. The original Pak source/project, its test source/project and the static ELF reader are pinned as five unchanged dependencies. The full old Pak suite verifies both original packages,57585 entries and183683341 decoded bytes. The new tests cover actual backing identity/lifetime, metadata-only corrupt entries, same-ID cross-archive selection, stale hints, metadata mismatch ordering, negative cursors, short-read cursor advancement before EOF, zero requests, poisoned tails, ten-slot ties and decay, full-cache pending budgets, source partial-publication prefixes and real teardown after failure.

Set `GAME_DEV_ENV` to the official SDK setup script, `ELF` to the authorized static ELF, `PACKAGES` to the original package directory and `PUBLISHED_ROOT` to the read-only repository. Run from this snapshot:

```sh
source "$GAME_DEV_ENV"
python3 -B tools/gs_package_member_cache/run_checks.py --elf "$ELF" --packages "$PACKAGES"
python3 -B tools/gs_package_member_cache/test_compiled_mutants.py --settings "$PACKAGES/settings_s.pak" --output runtime/mutants-new
python3 -B tools/gs_package_member_cache/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python3 -B tools/gs_package_member_cache/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/snapshot-new
```

Builds use default .NET8 project references with the accepted serial `-m:1`. This does not claim to resolve the separately recorded bare parallel Restore exit1 issue. Tests inject deterministic NEW operation-boundary failures and allocation-budget refusals; they do not claim real OOM, native malloc-null, native mutex failure or original code execution. Complete exits and counts are frozen in `evidence/validation.txt`.
