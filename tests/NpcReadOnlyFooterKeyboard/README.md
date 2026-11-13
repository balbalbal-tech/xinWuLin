# NPC read-only footer keyboard access (NEW)

This adds the two existing read-only footer IDs, NewNpcTestInventoryRead and NewNpcTestCharacterRead, to the NPC menu's Tab choices. Training, claim, upgrade, unknown IDs and the generic NewTestShortcut remain excluded. No Main, protocol, transaction or permission change is included.

## Actual checks

Eight controlled groups passed using the whole production View, Keyboard and Model, real small protocol, one exact TalkFamily constant slice and an explicitly synthetic managed Godot/prefab facade. The fixtures test invalid/queued/hidden controls, pending/Disabled and Current guards, owner changes, generation replacement, close/reopen, focus rebuilding/fallback and duplicate callbacks. Hidden/queued cases explicitly invoke the real rebuild; this is not a claim that every external visibility change is detected each frame.

The final two production files also passed a fixed-4a58e6a3 known-Client compile with the real Godot API and generator: 1,535 known Client/component sources plus one compiler-support source, 167 references, 2,480 generated files, 12 existing CS9258 info diagnostics, zero warnings/errors. The compiler did not execute the resulting Client DLL. This is not a resource-complete MSBuild/native result.

The first API consumer failed because it incorrectly expected an inline bool return. Actual generated code uses callRet followed by CreateFrom<bool>(callRet) and return true. The old failure and its raw identity are preserved in evidence/consumer-reconciliation.json. A separate read-only reconciliation checked the exact block and metadata, including 10 bridge negatives and four configuration negatives. No compiler rerun occurred.

## Recheck this exact stage

From the repository root: python3 -B tests/NpcReadOnlyFooterKeyboard/verify_evidence.py

The reader verifies these exact two production files and nine fixture inputs, full log projections, original-before reverse transformations and three selected real generated bridges. It is a compact public evidence consumer, not a revalidation of the unshipped full generated inventory, PE/PDB embedded-source data or original execution tool. Future source edits should use a matched historical checkout for this identity-bound record rather than weaken the reader.

Prepare inputs only:
python3 -B tests/NpcReadOnlyFooterKeyboard/prepare.py --sdk /path/to/dotnet-8.0.428 --output /fresh/output

This verifies pinned SDK/compiler/BCL inputs and writes response file, runtime configuration, explicit environment, expected output and command text. It never starts a process. Preparing these files was checked; it is not another recorded C# run. Execute only under a separately chosen supervisor with compile30/run15/whole90, log cap and process-group cleanup. FooterChecks.csproj is an input convenience, not evidence of an executed MSBuild run. The portable recipe covers the controlled fixture, not reconstruction of the full API compile.

## Boundaries

Native Enter/Space dispatch, Godot input ordering/geometry, original prefab construction/GetImage, Main, live owner/network behavior, catalog and server authority were not executed. The fixture's direct Pressed invocation tests the real callback guards; sending Enter/Space to the custom method does not prove native button activation. Owner predicates and Open actions are controlled substitutes.

Recorded supervision confirms same-window process-group closure and wall-clock/log limits, not a global PID/start-identity sweep or RSS/cgroup quota. Historical fullClient session 89156 remains UNKNOWN_AFTER_ENVIRONMENT_LOSS.

The controlled source stage was fixed 3df8c26a; the known-Client graph and publication-before relationship are fixed 4a58e6a3. Only the two footer files differ from that graph. Overview31, Prepared timeout and pagination candidates are not included. The dependency libraries were reused from accepted individual compile stages; their donor's later Client failure is not relabeled a successful overall run.

## Existing test compatibility

A targeted audit used the complete tests index and 12 complete NPC-related subtrees. NpcReadKeyboard already compiles both partials and its generic NewTestShortcut focus exclusion remains valid. Frozen 1267 contracts bind NewDefault1267View, not either changed footer partial. Historical Main-identity readers are not newly changed by this footer feature. No legacy test file is modified or claimed rerun. The incomplete code-search response is explicitly not an all-repository absence proof. See evidence/legacy-reader-audit.json.
