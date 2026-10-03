# GS region-member loading: held-state prefix

This stage executes a finite, source-ordered prefix of 0x6cdf44 on an actual held RegionConstruction object. It stops at the first unresolved NPC/object record path, virtual file release, or unsupported I/O observation. Only the explicitly observed **whole-open-failure** branch is fully closed through the original outer return 1. No loaded-member/world-ready result is invented for a positively opened member.

Source ELF: `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Inspection is static. No original GS, native library, Lua, old client grid, or old world database runs or supplies authority. Exact original class evidence is limited to dynamic vtables for `KPackFile` and `KAloneFile`; entry names here are address-based `Recovered_` names. Nearby objdump labels are not method identities.

## Exact original path and caller

The world member loop at 0x6dac76 resets the existing path context, loads world+8 into ESI, X=`left+column` into EDX, and Y=`top+row` into ECX before 0x6dacdc calls 0x6cdf44. The raw world+8 argument is retained as `WorldField08Operand`; it is not renamed map ID.

0x6cdf72 constructs a one-pointer local holder at 0x6d869e, which writes null. 0x6cdf81 calls 0xf560be, a plain strcpy of the current prefix at 0x1e9cc40. It does not normalize or add separators. Source literals:

- 0x13ce147: `\\%sv_%03d` uses prefix and Y at 0x6cdfa9
- 0x13ce15e: `%s\\%03d_%s` uses that directory, X, and the literal `Region_S.dat` at 0x13ce151, formatted at 0x6cdfd8
- `%03d` is signed decimal with minimum total width three, including the sign: -1 becomes `-01`. The managed formatter deliberately does not use .NET `D3` for negative values

`Recovered_FormatFilenameAt6cdf81` implements these bytes and observes, without mutating, the real PathContext. Its NEW safe admission requires each CString result to fit the two adjacent 80-byte stack-buffer extents evident at rbp-0x100 and rbp-0xb0. It does not emulate unchecked strcpy/sprintf overflow or truncate paths. The prefix may be warm and need not have a trailing separator; the function does not repair it. Return bytes are data, not permission to open host paths.

A significant raw-byte distinction is retained: normal f55fa3 converted the prefix's backslashes to slashes. Thus the original requested path is shaped `\maps/…/v_085\090_Region_S.dat`, while the existing MapDescriptor supplies the canonical all-backslash query path. Tests compare all 540 candidates and prove that the only difference is separator representation; the original FilenameHash gives identical member IDs. The known loose backend later converts backslashes to slashes. Neither the canonical descriptor nor the raw source request is silently relabeled as the other's exact bytes. Both hex strings are retained in the compact member evidence. There is no automatic bridge from arbitrary raw path output into FileSource or System.IO. The fixture explicitly verifies this safe path relationship before using the existing in-memory FileSource.

## Open, directory, and ordered plane effects

0x6cdff1 invokes ordinary open(path,0,0), then 0x6ce003 assigns its pointer to the fresh holder. This module instead requires one explicit caller observation:

1. `Unobserved`: supplied sources did not establish a result. No region write or original return is produced
2. `WholeOpenFailed`: the complete original open was explicitly observed to fail. This is stronger than a PAK ID miss
3. `OpenedBytes`: caller supplies immutable copied bytes, their original FileOrigin metadata, and the explicit profile of stable contents/length plus successful reads and seeks inside those supplied bytes. This profile is a bounded observation contract, not an implementation of an arbitrary native stream

The opened observation owns at most 8 MiB and records SHA256. The source label is a label, not a verified disk path or digest. Loose versus PAK origin, raw requested/opened paths, case retry, mount/key and member ID remain separate. A requested-path mismatch is rejected before held state writes. Package decode/format errors are never converted to failure observations or used to select a later source. The upstream FileSource has its own larger entry limit; this module does not claim to cap that upstream allocation.

The positive branch reads virtual slot+0x28 length at 0x6ce036 and compares it **unsigned** with 51. Length 0..51 directly clears only Barrier at 0x6ce05c, retains MapTrap, and proceeds to virtual release. Neither plane helper was called, so their result fields remain null.

For length≥52, source order is:

- Read uint32 count at 0x6ce087, then six directory offset/size pairs. Count>6 reads 48 bytes then seeks relative by low32 `(count-6)*8`; count≤6 still reads 48 bytes. Payload base is low32 `4+count*8`
- Seek section0, call Barrier 0x6ce2e8 at 0x6ce166
- Seek section1, call MapTrap 0x6ce362 at 0x6ce1b6
- Seek section2, call fixed-NPC 0x6ce4aa at 0x6ce20d
- Seek section3, forward through 0x6ce670 to 0x7b2f70 at 0x6ce264
- Release the file at 0x6ce270

Only the first four directory pairs are consumed as loaders. Pairs4/5 are not validated as if source loaded them. Additional directory entries are skipped, not parsed as extra loaders. This adapter admits counts6..64, bounded header size, and in-range nonwrapping section seeks. Smaller-count aliasing, wrapped offsets, backend-specific failed/clamped seeks, and partial native reads are NEW unsupported boundaries. It does not validate the whole later NPC section before applying earlier grid writes. Overlap is not globally rejected: the source explicitly seeks each section, and each observed read is checked when reached.

There is no entity or script callback between Barrier and MapTrap, only the same stream's seek. Still, they are applied in source order, not atomically as one final projection:

- Barrier helper: null stream or declared size!=2048 clears +0x170 and returns0. Otherwise a full observed 2048-byte read replaces that field and returns1. An insufficient complete-read observation stops before this copy; it does not emulate the native partial-copy result
- MapTrap helper: **first** clear +0x970. Null stream or declared size≤11 returns0. Otherwise read12 bytes; compare unsigned64 `12+count*8` to declared size. Mismatch returns0. On a match, process runs in order using the unchanged RegionGrid run-bound predicate. A missing later complete run observation preserves the initial clear and all previously completed runs. The 65,536-run cap is NEW, inherited from RegionGrid; values beyond it stop after the source clear
- The additive short-file clear and two helper methods mutate the existing held object and mark only affected bytes with the new `MemberLoaderWrite` provenance. Other bytes, prior knowledge, six lists, sentinel identities and members remain unchanged. No concrete prior is fabricated for an unknown retained plane

Existing `RegionGrid.ObserveOpenFailure()` still reports plane-helper results0/0. The new outer result is a separate nullable property and never changes that existing contract.

## Entity and release boundaries

Fixed NPC helper 0x6ce4aa returns0 if null stream or unsigned size≤11. Otherwise it reads a12-byte header, then compares count as **signed32** at 0x6ce650..0x6ce65b. Count≤0 returns1 without record callbacks. Positive count stops this module at `PendingNpcRecordAt6ce51e`, before the first80-byte record read. The later unresolved calls are script handling 0x6f654c at 0x6ce5b0, name replacement 0x4ce256 at 0x6ce5fc, AddNpc 0x4ca85e at 0x6ce626, and the created NPC's 0x5a9398 call. No records or callback successes are synthesized.

The object forwarder 0x6ce670 calls 0x7b2f70. Its short branch returns0; the header count comparison at 0x7b331a..0x7b3325 is **unsigned**, so only zero skips the record loop and returns1. Nonzero, including high-bit counts, stops at `PendingObjectRecordAt7b2fe4`, before the first52-byte record read. A pending record result is not validation that its record payload exists or that an entity can be created.

The fresh holder's assignment first calls 0x6d8722 on its old null pointer, stores the new pointer, and returns it. The destructor 0x6d86b4 also calls 0x6d8722. That helper checks null; positive pointers call virtual slot+0x60 at 0x6d8755 before clearing the pointer. Exact vtable targets:

| Source class | Read +0 | Seek +0x18 | Length +0x28 | Release +0x60 |
|---|---|---|---|---|
| KPackFile | 0xf597e6 | 0xf59a6e | 0xf59b2c | 0xf59ba0 |
| KAloneFile | 0xf8129c | 0xf8145e | 0xf814f4 | 0xf815a2 |

This stage does not close those release implementations. Every positively opened path reaching that point stops at `PendingFileReleaseAt6ce270`, with `OriginalOuterReturn=null`. There is no no-op release, close-success callback, or automatic continuation.

For an explicitly failed whole open, the holder remains null. 0x6ce28b calls Barrier(null,0), then 0x6ce2a4 calls MapTrap(null,0), returning0/0. The source sets outer return1 at 0x6ce2a9; its destructor's null branch skips virtual release. This complete branch is `SourceReturned1AfterWholeOpenFailure`. It proves that branch's return and writes, not data existence or a live world.

## API, ownership, and preservation

Project `server/GS/RegionMemberLoading/GsFoundation.RegionMemberLoading.csproj`, namespace `Jianxia2.Server.GS.RegionMemberLoading`. Construct `Recovered_RegionMemberLoading` with an actual held region, explicit PathContext, raw world+8/X/Y operands and an explicit open observation. `Recovered_AdvanceObservedPrefix()` applies one phase; `Recovered_RunToFirstBoundary()` stops at the first terminal boundary. Source helper returns, original outer return, pending counts, last completed checkpoint, and a precise NEW unsupported source-read/seek address are separate fields.

The caller must own exclusive use of the supplied region during advancement. Source memory addresses are not impersonated by managed references. Input bytes/path outputs are copied, metadata strings are immutable, no global native state or warm cache is borrowed, and terminal calls do not repeat writes. Only the observation object holds up to8 MiB; the loader adds six offset/size pairs and bounded path/state metadata. It does not allocate an NPC/object array from an untrusted count.

The staged RegionConstruction source and README are additive revisions. `changed-file-baseline.json` records both complete before/after hashes. The independent verifier removes only the declared exception/three methods/enum member and exactly recovers the old source hash; the README is an append. Historical stage manifests are not rewritten. All five previous C# regression test sources remain unchanged. Historical neighbor/layout revision verifiers whose dependency hash specifically names the old held source are not falsely reported as rerun against this new revision; this stage verifies its new additive preservation itself.

## Validation and bounded remaining work

Run `tests/GsFoundation.RegionMemberLoading/run-tests.sh` with `GS_ELF`, `GS_PAK_INPUTS`, and, for isolated staging, `GS_FOUNDATION_REPO` pointing to the published target. All build/test/dependency copies go under runtime. The runner builds and tests the new module, the unchanged constructor/placement/neighbors/PathContext/RegionArrayLayout regressions, source-byte verifiers that remain applicable, and a separate ordinary default-ProjectReference tree with no path overrides. No target file is written by the runner.

Original Map100 is parsed from the actual maps_s.pak descriptor members and laid out through the frozen RegionArrayLayout implementation. Of its540 candidate requests,301 have supplied original bytes and239 remain unobserved. All301 grid results agree byte-for-byte with the existing independent RegionGrid projection and a separate Python original-PAK decoder. The source reaches pending NPC processing for36 members (38 fixed records), and pending release for265 empty-NPC/empty-object members. All301 object sections have zero byte length. These are first-boundary results, not original outer completion counts.

The test edits the first Barrier DWORD in an actual original member, supplies those bytes as an explicit loose observation, and proves the same held-state loader sees the changed value and separate loose origin/hash. Synthetic tests cover all short lengths, malformed later headers/seeks, clear-before-short-read, completed-run preservation, signed NPC versus unsigned object counts, empty sections, unused directory entries, raw warm-prefix formatting, source/helper return separation and copied ownership. See compact acceptance and member evidence for exact hashes/counts.

Remaining work is deliberately concrete: nonempty fixed NPC/object record effects, positive native-stream release, full native read/seek failure semantics, and caller/world lifecycle composition. No task here executes those callbacks or sets a full member/world-ready flag.
