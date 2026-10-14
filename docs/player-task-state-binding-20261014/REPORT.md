# Isolated Player task state and configuration binding

## Result and finite boundary

This component gives the existing recovered Player task setter one real, writable, owned task region and one explicitly shared configuration region. It recovers task construction/reset, the later explicit enclosing-Player owner store, configuration construction/reset, and the complete finite configuration-loader body over mandatory table acquisition/reader/release boundaries. It does not extend Player construction into a complete live Player, implement persisted task input, load a database, register a Host, fabricate empty mission slots, send network packets, or map native opcodes to mobile protocols.

The runtime module references the unchanged real PlayerTaskSetter project, which references unchanged PlayerPreCheckerCallbacks and IntrusiveLists. The test harness additionally references the unchanged real Configuration project to verify fixed-source table bytes through its existing strict plaintext KTabFile implementation. No parser implementation or permissive integer compatibility route was added to runtime.

All eleven existing source/project dependency files were independently fetched and byte/Git-blob matched at fixed main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4` after final tests. This includes the already-published setter from `48b0558e107ff5dc37b63e76cad5bd821e56f7ce`; no dependency source changed. See `FIXED_MAIN_DEPENDENCIES.json`.

## Source identities

- Static ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Twenty-two pinned contiguous ASM ranges, 3,632 bytes, were compared directly with ELF load segments. The original GS executable was never run.
- Original state/binding study report SHA256: `9887a6bef7a9f9d93fbc1c84910398140e8f541b593df113d47bfe53feebd542`; study pins SHA256: `447e6ac4079ea09d06ef70670492d5ca9af5c427b442f91e55daa0d2a5a9f274`. All 38 original study files and five pinned inputs were checked. Its complete file pin set is archived under `evidence/study/`.
- The later independent Git-table supplement is preserved separately. Its pin file SHA256 is `a86efa5982e94a88b6c9d5d3235a0023298a0e19ae935e7e4cfd0f963adfae3c`. The original study's limited local-search result remains historically intact; it is superseded for table availability by the verified original repository lookup.

## Exact task state and binding

The member identity is `M = P + 0x68f8`. `Recovered_ConstructAt7e6104(M)` performs `7e612a`, which performs reset `7e6154`, then stores owner `M+0x40808 = 0`; the constructor then repeats the byte-zero store at `M+0x40800`.

Reset performs the source prefix in order:

1. Fill `[M, M+0x40000)` with zero: 65,536 DWORD task values.
2. Separately fill `[M+0x40000, M+0x40800)` with zero: 0x800 auxiliary bytes.
3. Store byte `+0x40800 = 0`, byte `+0x40801 = 1`, DWORD `+0x40804 = 0`.

Reset does not load or clear the owner. Bytes `+0x40802..+0x40803` remain unknown unless an actual later write establishes them. The separate `7e61b8` operation clears only the auxiliary region. Managed allocation's initial zero bytes do not establish source-knownness.

`Recovered_BindOwnerAt4d9512(P)` is explicit and separate. It stores `P` at `P+0x47100`, the same as `M+0x40808`. The task constructor never eagerly installs this owner. A NEW identity guard requires the supplied P to correspond exactly to the owned member M. The save-queue owner `P+0x87130` remains unrelated. The pre-existing Player construction prefix stopping before `4d93c0` is not promoted into a completed/bound Player by this component.

`Recovered_PlayerTaskStorage` owns actual mutable backing. It is a separate composition, not a copy or borrowed internal-test backdoor into PlayerCohort6838's observation-only public state. `New_PlayerTaskSharedMemory` borrows the exact task/config object references; writes, setter reads and reset operations see the same bytes. Different adapters may explicitly share one configuration object. Overlapping task/config mappings are rejected. Unowned Player/global/mission addresses are delegated to a mandatory external memory provider; unknown addresses must throw.

## Configuration construction and loader

The native singleton identity `0x2aed0e0` is retained as a fact. The class accepts an explicit opaque mapped identity; it does not implement the native C++ lazy-construction guard, its synchronization, or a process-wide static singleton. The native constructor `7e6d76` fills 0x80000 bytes with zero. Source getter `7e6cd4` does not itself load the file and can expose those construction-only zeros.

Loader `7e6da4` first invokes `7e70b4` to fill the entire region with FF. Only afterward does it request the exact path `\settings\player\taskid_status.txt` with options `(0,0)`. A provider returning null must represent an observed source open failure. Unavailable input or an unimplemented acquisition path must throw, never masquerade as observed null.

A nonnull table supplies height once. The loader visits rows 3 through that captured signed height inclusively. It reads TaskId with default 0 and name flag 1. Negative or greater-than-65535 keys skip the remaining reads for that row. Each accepted key uses eight-byte stride and performs:

1. RecycleVersion: default 0; write its low 27 bits to the low 27 bits of the second DWORD, preserving the other bits.
2. AccessCode: default 0; write the full DWORD at entry+0.
3. ClientModify: default 0; preserve this observable read and its failure point even though its output is overwritten.
4. ClearFlag: default 0; write low four bits into metadata bits 27..30, then separately set bit 31 from nonzero, retaining both fresh byte reads/stores.

Return statuses are ignored; required output values are not. The table boundary must implement the evidenced named lookup/default/conversion behavior, not silently leave a previous temporary untouched. Missing/empty TaskId can select key 0; missing/empty AccessCode writes 0. Duplicate accepted TaskId rows overwrite earlier rows. Unlisted keys retain signed -1 from FF. A second load clears old rows before opening or processing replacement input. There is no rollback after a partial row, a reader failure, or cleanup failure.

The normal loader return is always 0 because the source accumulator is never changed. It must not be reinterpreted as a success boolean. `Recovered_GetAccessAt7ed03c` separately supplies the checked invalid-key -1 behavior; it does not replace the existing setter's unchecked leaf after that setter's own key validation.

## Cleanup and explicit NEW policies

The source proves normal cleanup at `7e7014` and an exception landing pad at `7e7029..7e7030`, both through `4bab14 -> 4bba54`. A nonnull table invokes vtable+8 Release; the holder is cleared only after Release returns normally. The component releases the captured table once on each of those paths, performs no release for an observed null holder, and propagates failures.

NEW managed double-fault policy: if the body and Release both throw, an AggregateException preserves the body exception first and the Release exception second. If only one throws, that failure propagates. This is deliberately not a claim about native C++ double-exception behavior, termination or unwinder equivalence. Already-written state is retained in all cases.

NEW configured-provider gate: the interface used by the setter accepts this configuration only after a normally completed explicit load attempt, including a genuinely observed null-open path that leaves FF. ConstructedOnly, Entered and Faulted are refused. A failed later reload revokes previously established readiness. Raw shared storage still exposes the exact source-written zero, FF or partial prefixes. This safety policy differs from the native singleton getter, which can expose constructor-only or partially changed state; the component does not claim otherwise. A normal0 result alone does not distinguish populated-table and observed-null paths; the separate NEW phase records which path completed. It does not prove a live server loaded this data.

Other NEW limits are checked opaque-address/range and row-counter arithmetic; nonzero/injective owned mappings; strict per-byte knownness; lifetime invalidation; and managed disposal that clears/drops backing. Disposal is not a recovered native task destructor. The finite represented extents do not establish native allocation sizes. Callers serialize use; no general concurrency or production initialization protocol is supplied.

## Exact original source-table fixture

Original source: https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/player/taskid_status.txt

- Exact bytes: 139,423; Git blob `c9d93bd498498e5870c5fec3647bc56a99939987`; SHA256 `703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd`.
- The connector's UTF-8-transcoded representation was not accepted as original bytes. The original source's GBK byte form was recovered only after it matched both the official full Git blob and size. The test fixture carries these exact bytes as ASCII base64 so publication cannot accidentally transcode them.
- The existing KTabFile strict defined integer domain is used only in a test adapter over explicitly supplied confirmed-plaintext bytes. All first-five numeric columns are within that domain. Original VFS/pre-transformation/live-loading behavior remains external.
- There are 5,902 rows and 5,900 listed keys, 0..5899. Of their AccessCode values, 5,652 are zero and 248 are nonzero. Prefix keys 0x339/0x33a/0xa25/0xa26 have access 0 in this fixed file. Unlisted keys 5900..65535 retain -1 under the recovered loader.
- All 65,536 resulting eight-byte records match an independently derived complete expected image: SHA256 `19fc447799cbffa749d8541642e0567619af36e4473a857cfd9aabce524f55ec`. Key 3097 has access 7 and metadata 0 despite ClientModify=1; its empty ClearFlag controls the metadata outcome.

This fixture establishes exact fixed-source table behavior. It does not establish current runtime task values, a loaded Player, live mission state, a successful native file-open, or that any real server is using this revision.

## Verification

Final Debug and Release each pass 62 assertions with zero warnings/errors. Sixteen semantic mutations each build successfully and fail their intended behavioral assertion. Restored final inputs were rebuilt and re-executed after the mutations. Twelve retained DLL/PDB pairs and all 45 unique compiler source documents were verified; all 17 source/project/configuration/fixture inputs are unchanged from the pre-final-build snapshot. Build servers were shut down, and no compiler processes remained when the SDK slot was released.

See `TEST_EVIDENCE.md`, `BUILD_INPUTS.json`, `PDB_CLOSURE.json`, retained logs and the static verifier. No full repository build or live Host/game-server validation is claimed. Independent review and publication approval are separate from these author-side results.
