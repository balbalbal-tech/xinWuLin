# NPC-definition inspection: independent implementation review

Reviewed 2026-10-03, starting at 10:58 UTC. This is a read-only code review, not an independent test run. Scope: `Recovered_NpcInspection.cs`, `Recovered_ConfigBootstrap.cs`, the CLI adapter, and the new C#/CLI regression sources. Existing selector, table, FileSource and NPC APIs were read to check their contracts. No original GS/Lua was executed; no original selector body, connection configuration, worlddb or its derivatives were read.

## Finding requiring resolution

**P2: incomplete-report resource-key count can include a discarded candidate group.** In the initially reviewed `Recovered_NpcInspection.cs`, `resourceKeys.Add(resourceHex)` occurs before resource-cell serialization and before the candidate group is appended. An oversized cell or exhausted aggregate budget then returns an incomplete report containing a resource-key count with no corresponding retained candidate. The existing 4097-byte resource-cell fixture reaches this path: `ProcessedRecordCount == 0` and `CandidateGroups.Count == 0` can coexist with `UniqueResourceKeys == 1`. Derive this count from retained groups, or merge a group's keys only after that entire group has been accepted. Preserve the successful prefix when a later group fails.

## Verified boundaries

- Default selector SHA is the documented fixed original identity. A caller-supplied expected SHA is explicitly distinguished from original-source authority; the implementation does not manufacture trust by hashing the selected bytes and using that as its expectation.
- Missing or rejected selector bytes return an unsupported/unknown result before table parsing. Hash mismatch and parse failure do not become `KnownOpenFailure`. One new, isolated, explicitly cold-state selector instance is shared by the four table loads.
- Selector classification receives the fixed original query bytes. FileSource's separator normalization and ASCII-lower retry do not modify the query passed to the selector. A transform-required route never reaches the plaintext table constructors; empty table success does not become valid definitions.
- Selector report data comprises source identity, allowed scalar projection, decisions and state counts. No retained selector path list, raw body, comments or unrelated INI values are exported. Inspected parser error messages do not embed source content.
- All four table observations retain actual selected origins, hashes and byte lengths. Profile labels describe all-package, all-explicit-loose, or mixed/incomplete selected origins rather than asserting a particular deployment or pinned table version.
- NPC input comes only from this call's successfully completed, assigned map inspection and the same immutable FileSource. No evidence-report JSON is accepted. The report identifies fixed records and does not claim to enumerate all NPCs.
- Paired replacement and hash lookups use the existing byte-oriented APIs. All candidates of an accepted hash group are retained; no exact-name post-filter or guessed collision winner is introduced. Resource lookup is cached by exact key bytes. Source row numbers remain provenance, and all ten resource columns remain references rather than evidence of model loading or script registration.
- The separate NPC catalog is enumerated with `Take(6)` and permits at most five allowlisted bindings. Selector/table loose-input caps and the combined 512 MiB catalog cap are checked. The CLI validates its complete option set before host reads and checks the remaining aggregate budget before file allocation. INI/PAK virtual names never become host filesystem paths.
- Candidate counts are limited per hash and cumulatively. Serialized cell bytes are bounded individually and cumulatively, including record-name copies; repeated resource output is charged again even though lookup is cached. A rejected group is not truncated into a purported unique result. Completion, lookup success and entity creation are separate fields.

## Resource-limit interpretation and useful regression gaps

- The 64 KiB selector and 2 MiB table checks for package members occur **after one bounded FileSource extraction and SHA computation**. They are parse/acceptance limits, not pre-decode allocation limits. The five fixed query paths bound this exposure; document that distinction in both the README and machine-readable limitations.
- The 10,000-row check occurs after the existing KTab parser's bounded parse. The dependency's 1,000,000 dense-cell limit still governs that initial parse. The 4,096 limit is **bytes per serialized cell**, not a count of cells.
- Add a 512 KiB aggregate-output rejection after at least one successfully processed record, checking that retained groups/records and counters agree. The initial tests cover a 4,097-byte individual cell and 65 candidates of one hash, but not the distinct 1,024-candidate aggregate limit.
- Both initial selector-redaction assertions search only for the synthetic marker in plaintext. Also reject its upper/lowercase hex representation: an accidental future `RawBodyHex` field would otherwise escape these checks. The present implementation has no such field.

## Initial source snapshot

- `Recovered_NpcInspection.cs`: `f504230083879bc29ae0f381687e8b75601605352b6b9bb697e48833a38ad0e8`
- `Recovered_ConfigBootstrap.cs`: `369d07c6f3827a3528fccaef25e7c7bd2244b1749a9954613654c14b6efc5592`
- CLI `Program.cs`: `67705c7fb32aa939be4bde5593015c25c95d0af1c3458baab7cc4221f376889e`
- NPC test `Program.cs`: `1d75783843ca3fc9721deb03f9a73c54eed811b656fe16fae126788716e5c04d`

No test-pass claim is made by this review. Pending item: reconcile resource-key counts with retained output, then reread the change and its regression assertions.

## Resolution and independent final confirmation — 2026-10-03 11:06 UTC

The P2 finding is resolved. `UniqueResourceKeys` is now derived directly from the distinct `NpcResTypeHex` values in retained candidate groups; a partially built group cannot inflate that count. Read-only reinspection also confirmed the new assertions for aggregate-output rejection with zero completed records and with one completed record/group, and for rejection of the seventeenth 64-candidate hash while retaining all 1,024 earlier candidates and consistent prefix counters.

Both C# and CLI selector-redaction checks now reject the synthetic marker in plaintext and case-insensitive hex. The machine-readable limitations and README accurately state that package-byte limits are post-bounded-decode and row limits are post-bounded-KTab-parse, rather than total heap/work caps. No further blocking finding remains within this review's scope.

Final reread hashes:

- `Recovered_NpcInspection.cs`: `1f2c4d162ab3223b1e3587616cd224efbbf9602ad206623cace918cba9245be5`
- NPC test `Program.cs`: `0eb6101415721e02f0328f83bff027f41066c1807d694826265f8beea283b15c`
- NPC `test-cli.py`: `2c323e1173580b1b754d933340a87f60f20b06dff1e9d2ad14c89d15eb345d9f`

This final confirmation reviewed source and regression assertions only. It does not claim an independent build or test execution; producer-reported test results remain separate evidence.
