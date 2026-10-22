# Current configuration integration evidence

Status: PASS on final candidate `262-current-r2-entrypoint-physics`. Six successful fresh deployments, 1323 assertions, all exit0. This is cross-profile TCP and trusted-Store evidence, not release approval or a GUI/normal-launch claim. Earlier candidates and failed runs remain preserved.

## Final candidate and results

- Production source: the final production source snapshot, 177 merged paths, manifest SHA256 `e1c22b6cf6867b06295d0597226a2ccf20299deda67c023e34306625a709897b`. All merged source hashes were rechecked during evidence collection.
- Host DLL SHA256 `253f4d4e271117897f45cc3c4001fbf799316244e3732c46d356baff8e030294`.
- Client DLL SHA256 `a60199d6b50ed4a550c8a21f94c471973b0f875fc8730706dd540f069018c23b`.
- Shared DLL SHA256 `de121a20e69042bda68a44f8d7d1f393cd96da2a560f87ee2f76e3296c6425b8`.
- Matching PDB SHA256, CodeView identity, actual loaded assembly paths and on-disk source checksums are retained per deployment. Godot virtual generated documents are explicitly marked, not presented as on-disk source matches.
- Root A `entry-root-a-r1`: 92 parent + 8 separate-process TCP assertions. Raw source physical cell `40;80`, actual GS3 damage62.
- Root B `entry-root-b-r1`: 92 parent + 8 separate-process TCP assertions. Raw source physical cell `200;400`, actual GS3 damage347. A/B use identical production DLL/PDB and identical test DLL/PDB, independent fresh worlds and deployment resources. Exact source/row/definition offers are checked; raw source changes are not C# pin changes.
- Task positive `entry-task-positive-r1`: 89 assertions; production source `entry-task-production-r1`: 74. The +37 fixture remains explicitly synthetic and in-memory.
- NPC default `entry-npc-default-r2`: 686 assertions, HP288 and deadline540. NPC third `entry-npc-third-r2`: 274 assertions, HP432 and deadline180. Counts include per-frame boundary assertions, not 1323 unique scenarios.
- The three final small-test builds `entry-root-r1`, `entry-task-r1`, `entry-npc-r2` each exit0 with 0 warnings/0 errors, using `BuildProjectReferences=false`. Full production builds were completed separately.
- All run commands, exit codes, deployment identities and source bindings are in the sanitized evidence directory. `SUMMARY.json` is the machine-readable result.

## Coverage and intentional boundaries

Root tests create a new role through real 2002 and assert world56/catalog46 without schema rewriting or imported gameplay history. The only initial resource fixture is explicitly HP1/MP110 on that just-created role. Real supplier contact obtains the original two weapon IDs8/9. A trusted, allowlisted Store approval grants NEW configured weapon10, actual TCP98 equips it, actual TCP187 executes GS3, and receipts are checked against live target HP. Original glove1005 and source107/110 remain usable for costs4/5 with owner5 intact. Configured medicine11 uses original full-row66%, is consumed, and later weapon12 proves the consumed medicine ID is never reused. Claim quota exhaustion and duplicate grants/packets do not add effects.

Each A/B process loads an independently deployed full GBK source table and registry; only raw physical cell9 of exact identity0/3/10005 differs. All production DLLs and PDBs are byte-identical between deployments. Runtime source offers must match the chosen source, row and definition. No C# source pin is recompiled to produce the runtime difference.

Cold coverage includes a separate dotnet process, actual Host initialization and fresh TCP authentication/selection/map load, exact saved HP/MP at the native registry and client, owned source inventory, and persistent medicine lifetime exhaustion. The parent then reopens the child process's final disk state and tests old-session tails against the new session. Source checksums and actual loaded DLL/PDB identities are checked inside both processes.

Task source261 and a separately labeled synthetic source-catalog task262 (+37 EXP) are tested in the supported TaskFlow2/rules2 profile. The +37 fixture is an in-memory supported catalog, not a runtime rewrite of the original pinned source file. Storage-fault atomicity, duplicate rewards, prerequisites, source-derived GCD/budget, actual level-up cost, and cold balance are covered. Root/basic/practice combinations remain rejected rather than unlocked.

NPC tests use separate supported ordinary basic/practice/manual/starter profiles. Health multiplier2/default540-frame and multiplier3/180-frame lifecycle deployments test exact native deadline equality, replacement on the next frame, captured rather than mutable lifecycle, configured full HP on a cold new creation, retained receipt identity, and no replay into another current domain. These tests do not claim a root-profile monster pool or task-item reward support.

No old-save or old-client compatibility goal is included. No graphical interaction is claimed. Integer-space allocator saturation is not claimed; consumed-ID reservation and bounded grant quota are covered. Normal application entry wiring must be validated separately from this constructor-level TCP harness.

## Retained test-harness failures

All original build/run logs and private forensic state snapshots remain in the private test workspace. No original failed log was deleted or overwritten. The final source bundle contains an explicit failure index and sanitized result evidence only, not accounts, saves, authentication, admission files, or source fixtures.

- Initial test build: an init-only property setter, descriptor nesting and nullable dereference were corrected in test code.
- Initial binary/source binding: portable PDB Godot virtual generated documents are not on disk. The binder now explicitly lists those generator documents and their PDB checksums; every real source document still must match its PDB checksum. Actual DLL/PDB identity remains mandatory.
- Supplier contact: client-side movement idle alone did not prove native stop/FIFO drain. The test now retains native stop-token progression, empty pending queue, cleared route token, nonmoving native state and transfer-ready checks.
- Long routes: 5ms test-clock advancement could not complete the real long route within a 90-second wall deadline. Walk only now uses the same56ms progression as the ordinary/task tests, with unchanged native idle conditions and position/queue diagnostics. Combat and item phases retain5ms progression.
- Medicine replay: complete live server bytes can change as native idle counters and player/metric revisions advance. Verified differences were Counter18B0, Idle18C4 and their revisions, not inventory, medicine/weapon receipts or HP/MP. Replay assertions now lock those exact effect domains and their saved disk counterparts while reporting complete-state differences.
- Task2+root startup was refused by the earlier root/manual capability guard. The negative test accepts that exact observed guard, in addition to the task-profile combination guard; it never removes either.
- After adding actual TCP to the independent cold process, comparing the parent's pre-login complete state with the child post-login state was invalid. The test instead verifies unchanged combat/medicine/inventory/resource effects, then requires a new Host to read exactly the child's final complete disk state.

- The first final-candidate NPC-third run (`entry-npc-third-r1`, exit134) read HP only after cast retirement: source damage62−58=4 had already become native5. The corrected test captures exact HP at the impact frame under the Host gate, then audits every later native idle/maintenance HP write, without tolerance. The successful default rerun directly exercised this boundary: impact frame822 HP14, native idle frame833 PC0x5bc94f writes14→15, retirement frame837 HP15. Death still requires the exact original HP1 sentinel. No production source was changed.
