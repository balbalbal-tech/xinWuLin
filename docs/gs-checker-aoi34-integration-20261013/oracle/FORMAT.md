# Integration input / independent actual protocol v1

Read the pinned previous composition FORMAT for unchanged definitions. Four deterministic JSONL gzip streams are separate: source.inputs, source.expected, instrumentation.inputs, instrumentation.expected. Every gzip is <=1MiB. Harness consumes only inputs; oracle/verifier separately consumes expected. Do not persist large decompressed expected files.

Inputs retain composition {id,class,observe_relation,checkers,arenas,relation_state,memory,operations,boundaries?,read_tape?}. Added required aoi_owner is a 0x-prefixed unsigned64 constructor-table owner. It is attestation for the adapter constructor, not a precomputed AOI result. The same raw-memory reader supplies both composition and fanout. Every source Read8/16/32/64 is recorded with width in BYTES and global1-based read_index across all ticks/checkers in that case. Packet[0] is read from the actual span; never emit a fictitious raw-memory callback for it.

Optional boundaries.direct_throw_at is the1-based index across ALL actual DirectSender130b20 calls in the case (including88, self34 and AOI34). Record the call, then throw the explicit harness NEW_BOUNDARY_THROW at that index. direct_return applies to all normal sender calls. This is test instrumentation and never changes source production. Existing direct_throw is supported; no whole-AOI substitute/throw setting is used.

Operations are unchanged actual tick/full_reset/partial_reset, and explicit between-call input edits. Bind once per checker; do not rebuild per tick or replace canonical arena/cache. Fixture memory patches are applied only at their specified operation. No input contains expected packets, filtered recipient arrays, expected operations or snapshots to inject into production.

Output remains exactly {id,steps,after}; each step is {index,kind,checker,return,error,events,after}. Each event retains full State including ALL448-byte checker buffers, ALL arena-capacity bytes and full logical records/pool/overrides/clock. State is observed at the actual read/send, before read return/throw. No extra summary data is added to the exact output schema.

Three integration observation details:

1. aoi64844a is now an observer around the REAL New_Aoi34RoutingAdapter entry. Format unchanged: {event,command,npc,budget,packet_hex,length,state}. It must immediately call adapter.Aoi64844a with the SAME span/identities/length/budget. It may not call the final external whole-AOI method. This observer does not declare delivery or replace source logic.
2. direct130b20 remains the shared actual final sender event: {event,sender,link,packet_hex,length,state,return_int} or fault instead of return_int. During active AOI only, add same_aoi_backing:boolean, measured from the actual received span versus the active adapter-entry span. Expected is true, but harness must emit its measured value (or fail loudly); never hardcode it. Compare first-byte backing identity/address in one synchronous fixed/borrow scope (e.g. Unsafe.AreSame or an equivalent safe lifetime-aware pointer equality). No backing token is retained after return/fault. Outside AOI omit this field entirely. All normal34 sender bytes are the true encoder output.
3. aoi_return is emitted only AFTER true adapter normal return and BEFORE outer drain clears pending: {event:'aoi_return',packet_hex,length,state}. Snapshot the same borrowed span. It is omitted on any exception. Resetting test-observer active-borrow bookkeeping in finally is allowed; touching checker/packet/arena/logical source state there is not.

The terminal provider's Aoi64844a method must throw an unexpected test sentinel, not record successful whole-AOI work. It must never be called. The wrapper described above is the only AOI entry observer, and calls the real adapter, which calls real recovered fanout.

Specific new errors are New_Aoi34DomainException.Code values NEW_NON_NULL_MODIFIER34, NEW_CONSTRUCTOR_OWNER_CHANGED, NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET; injected read exceptions map to their supplied fault, sparse-memory misses to NEW_UNMAPPED_READ, and the explicitly configured sender exception to NEW_BOUNDARY_THROW. Do not catch arbitrary InvalidOperationException and relabel it with expected output. Unexpected faults fail the harness.

Verifier commands:
- python3 verify_oracle.py --root /path/to/source/workspace --integrity-only
- python3 verify_oracle.py --root /path/to/source/workspace
- python3 verify_oracle.py --root /path/to/source/workspace --actual-source /path/actual.source.jsonl.gz --actual-instrumentation /path/actual.instrumentation.jsonl.gz

Full source regeneration pins read-only independent dependencies. --fixtures-only checks local frozen identity and exact comparison without requiring source-tree dependencies; it cannot independently regenerate expected. Missing/empty/duplicate/extra/reordered/typed-different output must fail. Source expected and inputs may never be overwritten to accommodate a candidate.

## Self-contained portable source regeneration

source-root contains17 exact copied independent source/model/contract files, listed with hashes in PORTABLE_SOURCES.json. Original sources remain unchanged. Keeping this directory and all local frozen files together makes `python3 verify_oracle.py --portable` (or no --root) independently rederive all27 expected rows and run exact comparison without the old workspace. `crosscheck_source.py` also runs against this bundled source-root and the frozen old AOI source expected. `build_inputs.py` is the input generator, `generate_expected.py` the independent expected generator; neither may be run by a production harness.

Explicit `--root /path/to/full/workspace` verifies all287 inherited/original static/API identity dependencies before regeneration. Portable mode verifies the17 required source-model dependencies; it does not repeat the original ELF static-byte audit. That audit is separately frozen in SOURCE_IDENTITY.json. The source-only packet/formula models have no SDK or C# dependency. --fixtures-only remains a comparison/integrity route and does not regenerate expected. No absolute historical root is required for the portable route.
