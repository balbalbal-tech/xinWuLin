# Ten-slot composition oracle freeze, 2026-10-13

Result: SOURCE-FIRST CONTRACT / ORACLE READY. This is not a composition implementation PASS.

The new independent corpus has102 scenarios,1235 true single-slot ticks,38778 raw reads,112 immediate direct88 boundaries,421 self34 boundaries and70 whole-AOI34 boundaries. Of the102 scenarios,73 are normal-stable,9 read-tape probes,14 NEW boundary probes and6 scheduler-only signed-count extensions. Every observable read/send includes all complete448-byte checker buffers, canonical arena bytes and full logical relation state. The four fixture gzip files together are about1.2MB; their large decompressed forms are not stored.

Component projection self-checks against already frozen SOURCE expectations:
-8810 six-inplace-caller cases,29457 operations,238945 source reads: all read identities/values/prefix448B/final448B match.
-1058 slot0 normal cases,54229 reads: all full bytes, read order, checked stages and refusal index match.35 old alias-writing probes are not imported into stable domain.
-234 binding cases,458 operations,242 direct88 sends: full relation trace, checker/arena state, overrides, packets and sender snapshots match.
-10 old normal routing tick8/tick9 histories: exact raw observations and full final448B match. Other routing cases are rederived through their existing independent model during this crosscheck.

Static evidence:245 pinned dependencies,159 asm files,10638 instruction-byte rows and41888 bytes rechecked against the original pinned ELF. Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. No ELF copy, execution or instruction emulation. No SDK/build/production actual execution by this oracle worker.

CONTRACT.md is the source behavior contract. MINIMAL_API.md supplies compatible API and exact assembly ownership. FORMAT.md defines raw input and actual-only recorder protocol. SOURCE_IDENTITY.json pins preexisting source contracts/models plus reviewed component source hashes and owners. FREEZE.json authenticates every local frozen file and both compressed/decompressed fixture hashes. COMPONENT_CROSSCHECK.json and RELATION_CROSSCHECK.json document source-model self-checks. CASE_INDEX.json indexes the actual planned coverage.

Pre-freeze provenance: existing component production/API sources were inspected to avoid incompatible integration. No new composition production or actual output was read. Another worker reported independently writing its candidate during oracle preparation; therefore this is a pre-review/pre-SDK source-first freeze, not a claim that no candidate file existed elsewhere. Expected values derive exclusively from source models and raw inputs, never that candidate. The source model explicitly imports only older independent Python source oracles and static source contracts; reviewed C# files supply API identity, not expected bytes.

Compatibility note: Binding source-links the old Slot7RelationCaller and CacheReset definitions and must be the sole assembly owner for those types in this composition. Inplace must be the sole owner of IRecovered_CheckerRawMemory. The latest byte-count Scalar/ThreePair overload sources must overlay older copies last. Local candidate hashes do not imply these sources already exist in Git main.

Scope ends at explicit synchronous DirectSender130b20/wholeAoi64844a boundaries. No AOI fanout/modifier, socket/client delivery, Host/NEW32/36, native process identity or GS-to-jian2Code translation claim. No publication/upload occurs here. Future actual implementation must pass frozen exact comparison, old component regressions, compiled mutants and real fail-closed artifact controls, then independent source/assembly/actual review.

Commands (source-only, no SDK):

python3 gs-checker-composition-oracle-20261013/verify_oracle.py
python3 gs-checker-composition-oracle-20261013/verify_components.py
python3 gs-checker-composition-oracle-20261013/verify_relation_projection.py

For final actual comparison, supply separate gzip actual files to verify_oracle.py --integrity-only --actual-source ... --actual-instrumentation ... . run_actual.py is optional orchestration for an authorized future SDK window; it was not invoked to prepare this oracle.
