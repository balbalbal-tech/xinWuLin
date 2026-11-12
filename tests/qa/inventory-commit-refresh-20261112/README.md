# Equipment commit receipt refresh seam

The two production changes preserve the existing two-argument Receive visibility return. A new out acceptedCommit is true only after a known Confirm flight has passed full reply validation and was consumed as committed. Main schedules Manual refresh from that flag, not raw Accepted/code or view visibility. RequestRefresh coalesces a flag; these tests do not count network requests.

## Actual result and its limits

Both baseline and candidate completed 10 cases and 88 assertions with exit 0. The baseline intentionally requires replay/unknown/state-rejected-character scheduling counts 2/1/1; candidate requires 1/0/0. Arbitrary baseline failure is not accepted. Both builds use the same candidate real state; only their exact Main receive method differs. This is a controlled call-site comparison, not execution of a complete historical client binary.

Real state, protocol codec, Packet and exact Main receive method are used. Transport lease, presentation and refresh scheduling sinks are doubles. No complete Main, actual GameConnection/dispatcher, Host, Store, TCP, Godot or GPU execution is claimed. Existing UI7 coverage is a separate suite.

The original compile window remains failed: prepare and both compilations exited 0, then the generic library ref validator rejected console refout characteristics; no CASE ran there. A separate read-only posthoc validated both exact PE/PDB/ref/private-input artifacts and Shared, retaining all strict identity checks and a narrowly scoped console-reference rule. Only afterward did the independent two-console window produce the recorded behavior results. No recompilation or rewriting of the failed result occurred. The pre-run expected count was corrected from 87 to 88 after helper expansion; case 3 contains four assertions.

## Source and dependency recipe

Compile each target from the nine listed sources in dependencies.json, choosing only its baseline-MainMethod.cs or candidate-MainMethod.cs. Harness, Program and the three small assembly/global-usings support files are the actual compiled bytes. Use candidate NewTrainingEquipmentClientState with unchanged appearance state and rejection guidance from client/Business. The baseline method is extracted from commit 1198e24f6fba6cad5d6b5448adafb9cb81b346ba; candidate method matches the accompanying production method. Never compile the full Main class together with these narrow partial fixtures.

The actual build used SDK 8.0.428 / runtime 8.0.34 and 164 references: 163 .NET 8 reference assemblies plus the pinned Jianxia2.Shared assembly built from shared/. It used direct Roslyn compilation, not ordinary project MSBuild: target exe, C#12, nullable enabled, deterministic, portable PDB, embedded sources, SHA256 checksums, optimize disabled, explicit references and no standard-library/config defaults. BASELINE plus TRACE is defined only for the baseline; candidate uses TRACE. Each private InputIdentity resource records its actual source/reference inputs. Separate output, PDB and reference PE are generated per target; run with dotnet exec --fx-version 8.0.34 --roll-forward Disable. This is a source/dependency recipe, not a claimed portable one-command build or a bundled toolchain.

No internal execution guards, SDK binaries, asset copies or private workspace paths are included. dependencies.json retains exact identities for reproduction. result.json and case-output.txt record the completed narrow proof.

## Boundaries exercised

Known current Confirm, replay, unknown request, character/session/reader lease changes, closed view, timed-out late commit, noncommit/rejection, five invalid Confirm variants, blocked reopening and the original visibility return are covered. Same-session world/life changes may legitimately consume the outstanding commit and schedule a current read-only refresh while leaving Last unpromoted and current appearance unavailable. This is not a write of the old owner into a new entry. Different authenticated sessions are rejected.

The sink records refresh scheduling calls, not immediate network sends. Current-lease malformed JSON, every reordered multi-flight permutation and a full runtime Main integration are not claimed by this suite.
