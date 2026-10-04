# Three independent members at Player+91048

This slice implements exactly the contiguous constructors 4d9344→982888 / +91048, 4d9356→ab66de / +91060, and 4d9368→79d8e4 / +910b8. Each member owns its actual managed representation. The optional independent cohort holds those three returned members in source order; it is not a Player root or pool slot. Existing fixed43 remains unchanged. The next excluded call is 4d937a→bcd1fc / +910d0.

The baseline is remote-verified708c16dc2664c2473b5027e377be2c67d1c1142b. Independent unresolved members remain18 until this leaf slice is accepted, and then become15. Composition itself reduces that count by zero. No full Player, ServerReady, general populated cleanup or native EH reconstruction is claimed.

## Original normal paths

At+91048, constructor982888 calls988a88→988d0a→989300→9895ac→98971c. The last function is a complete empty leaf. The initializer actually writes three null qwords, yielding a24-byte vector-shaped header. This does not establish an original enclosing class name or native size. Cleanup4f2c18 performs five actual field reads in order: end+8 at4f39b8, begin+0 at4f39c0, capacity+10 at4f5bd3, begin+0 at4f5bde, and begin+0 at4f5c06. The fresh empty range skips element destruction and null begin skips native deallocation. Complete allocator teardown has no object effects.

At+91060, ab66de first callsabeb8a,abe99a,abecda. Each complete10-byte FDE proves an empty initializer, so the managed code records their actual source identities and completion order without inventing callbacks. It then writes qword00=0, constructs the actual tree at+08 through4f3ebe, writes dwords38 and3c=0, constructs circular header+40 throughabf088, and writes dword50=0. There are17 source writes: four scalar writes, nine tree writes, and four circular writes. The circular header follows actual null/null/self/self initialization through the fully closed helper chain.

Cleanupab67d0 first reads the held circular header's actual next atmember+40/siteabf803, taking the empty branch only when it is that same header. It then reads the held tree's actual root atmember+18/site4f62b8, taking the empty branch only when null. Complete allocator and base teardown leaves follow. No source object writes or native release calls occur on this admitted path. The represented extent is84 bytes; the tree's first8 and internal4 unwritten bytes, plus the trailing4-byte placement gap, remain Unknown.

At+910b8,79d8e4→79d958 writes only qword00=0. The entire cleanup79d8fe is a10-byte empty function. The represented extent is8 bytes; the following16 bytes before the next placement remain Unknown. NEW inline-value discard is separate from the source cleanup's zero effects.

The complete normal parent path was independently replayed from the pinned ELF:264 instructions,52 calls, no conditional branches, return4dacd5. Its exact receivers are4da561→79d8fe / +910b8,4da594→ab67d0 / +91060, and4da5c7→4f2c18 / +91048. Normal fresh cleanup therefore performs five/two/zero actual object reads, with zero source object writes and zero native allocation/deallocation calls. Constructor EH evidence is retained separately and does not establish every native exception boundary.

The three enclosing business class names remain unproved. No nearby objdump label is used as a name. The exact symbol at4f33a6 establishes only the tree subobject'sstd::map<int,int,...>::~map identity.

## Representation and lifetime

The sole shared production edit adds two fixed factories toRecovered_FreshAttributeParts.cs: vector entry988a88 and circular entryabf088. The before SHA256 is88034d855893caa815e094fbc8aafa6e19fe1db5bef15df859748834464ee2ee. Exact before bytes and a reversible patch are preserved. The member wrapper SourceEntry982888 remains distinct from its actual inner header entry988a88. The second member genuinely calls the already accepted4f3ebe tree constructor. All previous factory implementations, fields and getters are unchanged.

Scalar knownness changes only when its actual assignment executes. Tree/vector/circular observations route to the same held header objects. Unknown holes are not materialized as native-known zeroes. Source-write/read journals are bounded and preallocated; they record executed effects, and copies cannot mutate live evidence.

Fresh guards occur after the corresponding actual field read and journal append. Vector cleanup first reads end/begin, and, if fresh, reads capacity/begin/begin. List cleanup reads next; tree cleanup reads root. Additional checks of other managed fresh-header fields are explicitly NEW scope guards, not extra invented source reads. Nonfresh state retains the actual owner and executed read prefix for retry. Cohort cleanup continues draining all other cleanable members in reverse return order. Tests restore only their deliberately poisoned fresh preconditions; production does not repair them.

Nonfresh first boundaries remain explicit: vector deallocation can reach_ZdaPv at13543c0; the list leaves the fresh closure atabf835→abfd86, and the tree at4f625b→4f9a1a. No Lua/external-host hook is invoked on the admitted normal fresh paths. NEW managed reference drops and inline-value resets are not labelled native frees. Applying the proved fresh cleanup steps to headers retained by a constructor that never returned is a NEW rollback policy; unconstructed headers are not synthesized or read.

## Finite validation and source delivery

Validation covers the new members/cohort, their actual held headers and source read/write sequences, partial knownness, guarded observations, finite failure boundaries, nonfresh refusals, retained-owner retries, ordered errors, and continued reverse drain. Only the necessary unchanged Attribute suite is compared before/current for the two additive factory methods. The unrelated17-component matrix and fixed43 suites are not rerun.

Static verification has passed66 complete function/FDE/symbol spans, exact constructor/cleanup helper order and byte-derived fresh effects, plus327 bounded corruption negatives. This is finite symbolic analysis of pinned bytes; it never executes native code or invokes real external calls. The first new managed Debug/Release runs pass all seven checks with5,236 assertions and90 failure/refusal cases per configuration. Both builds report zero warnings and errors; result JSON is byte-identical across configurations. The suite covers17 member construction,10 member cleanup,7 cohort construction and3 cohort release boundaries, plus12 actual-header poison cases. The eight necessary Attribute current/before Debug/Release checks also pass:14/14 groups and713,693 assertions each, zero build warnings/errors, and byte-identical complete stdout/stderr for both configurations. The separate clean Release source baseline matches the golden result byte-for-byte. All14 bounded production mutants compile successfully and are rejected by explicit behavioral assertions, with no build or environment failure counted as a rejection. All30 source/tool/project files remain unchanged from the pre-test hashes; all copied managed evidence inputs match the source files in both configurations. Final delivery pins21 unchanged dependencies, the single reversible shared change, all30 source/tool/project hashes, nine behavior-input hashes, and a source-only snapshot. The final frozen snapshot's independent managed Debug/Release acceptance and clean server build belong to the parent; this worker will not claim them before they occur. A separate Release source copy may be used for the bounded mutant baseline and mutant builds.

Only the pinned original ELF is read as data and our own managed tests may execute. Original GS/native/Lua execution, worlddb and the paused column16 branch remain excluded.

## Reproduction

Use the approved SDK environment and set DOTNET_GCHeapHardLimit=0x20000000, DOTNET_PROCESSOR_COUNT=2, UseSharedCompilation=false, DOTNET_CLI_USE_MSBUILD_SERVER=0 and MSBUILDDISABLENODEREUSE=1. All managed builds run serially in the coordinated window. Each runner output directory must be new.

```sh
python -B tools/gs_player_cohort_91048/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_cohort_91048/check_shared_delta.py
python -B tools/gs_player_cohort_91048/run_checks.py --elf "$ELF" --new-only --output runtime/review-new
python -B tools/gs_player_cohort_91048/run_checks.py --attribute-only --output runtime/review-attribute
python -B tools/gs_player_cohort_91048/test_compiled_mutants.py --published-root "$PUBLISHED_ROOT" --output runtime/review-mutants
python -B tools/gs_player_cohort_91048/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/review-source-only
python -B runtime/review-source-only/tools/gs_player_cohort_91048/run_checks.py --elf "$ELF" --new-only --output runtime/review-source-only/runtime/parent-new
```
