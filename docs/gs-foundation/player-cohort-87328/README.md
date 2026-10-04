# Independent Player+87328, +874f8 and +87558 members

This slice constructs exactly the three consecutive initial members called at4d92a2,4d92b4 and4d92c6. Each has its actual owned managed state, guarded observations and independently closed normal/fresh cleanup behavior. `New_OwnedPlayer87328Members.New_ConstructSourceOrder()` holds their actual returned objects and drains them in reverse order. It is an independent prerequisite set, not a Player root, active slot or readiness facade. The accepted33/34 prefix entries are untouched.

Inventory accounting is27 unresolved independent initial members before this slice's acceptance and24 only after independent acceptance of these three. The next member, `4d92d8 -> 4f367a / Player+875a8`, remains outside this implementation and count: its clearing constructor is known, but its original cleanup is not proved. `4f36c0` belongs to Player+90be8 in the original EH caller; it must not be misassigned to+875a8.

## Original evidence and names

The original ELF is pinned to SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The contract includes complete bytes and FDE boundaries for19 original functions, exact caller placements, real vtable/function relocations, the RTTI type-name bytes and six explicit circular-header reuse comparisons. Static validation reads those bytes; no original GS/native/Lua code runs.

Only KAntiPlugin has a proved original class identity here. GOT1e8a1f8 resolves `_ZTV11KAntiPlugin`, whose address point is1c20d70; the RTTI name bytes also identify KAntiPlugin. The RTTI objects have no asserted exact dynamic symbol. Nearby objdump labels for the other two constructors do not identify their containing classes. Creator function names are separately proved relocation targets and do not name the container.

## KAntiPlugin initialization at Player+87328

`Recovered_ConstructAt4f2a98()` records the actual symbolic vptr store at4f2aaf. It does not initialize+08. The bounded lifetime representation covers16 bytes so the later cleanup write can be represented; initially only the first8 symbolic bytes are known. The remaining member area up to the next placement stays unknown and is not allocated from a guessed sizeof.

The original non-deleting cleanup4f2ab4, called at4d9f33, rewrites the vptr and then writes+08=null. Its literal-zero branch skips delete[]. The managed method performs those two state writes before discarding its local symbolic metadata. Tests perturb the held fields and observe each actual write boundary. No check method, anti-plugin runtime operation, bypass, disabled-check behavior or success placeholder is implemented.

## Circular-header member at Player+874f8

`Recovered_ConstructAtA2491c()` first calls the real fixed a2c1ca header producer at relative+48, then explicitly clears its72-byte owned body and writes DWORD+58=0. The final represented extent is92 bytes. The4 bytes before the next placement are unknown.

The six-function header chain is byte-identical to the approved b1e950 chain after normalizing only relative-call displacements at specified call opcodes. It performs null/null/self/self on the same16-byte circular header. This is not the48-byte tree header or the48-byte dual-sentinel list.

The only shared change adds `Recovered_FreshCircularHeader.Recovered_ConstructAtA2c1ca()` to the existing representation. It sets the truthful source-entry metadata and reuses the unchanged four-write constructor. The original native chain does not call b1e950. Exact before bytes, SHA256 and a forward/reverse patch are included; the before SHA256 is `01e3a7e73e0fa6ab6643de53eb6e7a338f528b0eaf06ae2efb06c75b8f2c9829`.

Fresh cleanup4f2b36 follows the proved chain to4f5aee, reads the actual held LinkAt00, compares it with that same header's sentinel and skips nonempty node disposal. It then reaches an empty allocator leaf. This is one source object read, zero source object writes and no node release. Checking the second link is an additional NEW shape guard. Nonfresh state is refused while retaining that same header and byte backing. Successful managed cleanup drops the immutable header reference and physically clears/drops the NEW72-byte backing; those are not original source writes or frees.

## Creator-identity member at Player+87558

`Recovered_ConstructAtA3cfa4()` writes+20=null, clears the four actual instance slots at+28..+47, then stores four real function identities at+00,+08,+10,+18. They are KPlayerXclData::CreateIns, KPlayerTitleData::CreateIns, KPlayerLsData::CreateIns and KPlayerSqData::CreateIns, with exact addresses and mangled symbols from original relocations.

These identities are explicitly non-callable metadata. The constructor never invokes them. There are no null-returning or successful callback implementations. All72 represented bytes are known as scalar nulls or symbolic function identities; the next8-byte placement gap stays unknown.

Fresh cleanupa3cfe4 reads each of the same four actual instance slots. Null skips both the virtual call and its subsequent null store, so the fresh path performs four reads and zero writes/calls. A nonnull slot is an unclosed virtual destruction boundary: cleanup refuses it and retains all actual arrays and references. It never guesses a destructor or substitutes a successful callback. Successful cleanup separately clears and drops the NEW instance/function reference arrays.

## Failure and ownership policy

Public views retain the actual member and, for cohort views, the actual cohort owner. Reads are rejected after completed or failed cleanup. Cleanup refusal never silently discards the affected owner. The cohort continues draining the other returned members, retains failed members, and exposes an explicit NEW cleanup exception solely for retrying that owner. Operation-plus-cleanup errors preserve operation-first order. Tests explicitly restore deliberately poisoned test preconditions before successful retry; production does not repair unknown state.

NEW backing clears, reference drops and symbolic metadata discard are distinct from original cleanup effects. NewDroppedReferences counts the owned backing/header/array root references released by the member, not every internal GC edge. KAntiPlugin's scalar symbolic metadata discard is not counted as an owned-reference drop. Complete native EH/LSDA callsite selection, nonempty list erasure, allocator/node destruction and nonfresh virtual instance destruction remain unclosed. Internal managed fault seams do not claim native instruction throw points or real process OOM equivalence.

## Validation and reproduction

Validation runs the new three-member suite and the necessary unchanged Attribute suite only, with before/current comparison for the shared additive factory. No17-component or recursive historical matrix is rerun. The source verifier checks19 complete functions and six approved-header reuse pairs. Debug/Release each pass7,560 new assertions and35 failure/refusal cases. The original Attribute test passes713,693 assertions per configuration on exact-before and current source, with identical PASS output. All10 compiled behavioral mutants are rejected after a passing baseline. A fresh source-only tree also passes all7 new-slice checks in Debug/Release, with all32 selected source/tool/project files unchanged. Detailed results are in evidence.

Set GAME_DEV_ENV to the approved SDK environment, ELF to the original pinned file and PUBLISHED_ROOT to the reviewed checkout:

```sh
source "$GAME_DEV_ENV"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export UseSharedCompilation=false DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
python -B tools/gs_player_cohort_87328/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_87328/check_shared_delta.py
python -B tools/gs_player_cohort_87328/run_checks.py --elf "$ELF"
python -B tools/gs_player_cohort_87328/test_compiled_mutants.py --output runtime/mutants-review
python -B tools/gs_player_cohort_87328/prepare_history.py --published-root "$PUBLISHED_ROOT" --output runtime/before-review
python -B tools/gs_player_cohort_87328/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
```

Build and run the unchanged Attribute test from the restored before tree in both configurations. Run the current run_checks.py with --new-only from the source-only tree as well. Snapshot preparation copies no bin/obj/cache. All builds are serial `-m:1` with default references. Complete-server build and later37-call prefix integration remain separate acceptance work.
