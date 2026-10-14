# Independent acceptance evidence

This review covers an explicit mobile-packet static bootstrap. It does not claim recovered movement, original login/LZ4, dynamic player membership, a verified Unity prototype900 row, or original GS execution. Final human visual acceptance is local and separate; no video is required.

The companion `evidence/independent-review.json` binds each executed suite to the exact reviewed source and test hashes. It contains no account passwords, tokens, raw control payloads or private socket paths. Source-only verification is available with:

```text
python tests/MobileBootstrapOwnerGuards/verify_acceptance_bundle.py --source SOURCE_ROOT
```

## Verified managed gates

Both Debug and Release:

- Original production Host37 and facade21 retain the frozen names and order
- New projection78, typed/control/keepalive72 and CLI104 pass as separate suites
- Supplementary Godot-audience production Host37 pass; same original test with exactly one explicit audience substitution, documented in the JSON (no duplicated protocol snapshot)
- Original ConnectionKeepalive61 checks pass, including actual production TCP
- World codec53 fixtures /36,577 assertions pass

The new TCP control suite uses the real production GameConnection against an explicitly synthetic protocol peer. Its results are not counted as production Host or rendering evidence. The CLI suite only parses/validates and touches fresh private temporary save markers. The separate live-Host runner passed startup, local QA controls, retirement, stop and owned-save cleanup smoke; that smoke alone had no observing client.

All 15 direct legacy transport call sites have the immutable capability boundary. 17 additional entry guards cover direct writers, retry processors, travel reconnect and legacy keepalive. Source inspection also verifies one facade owner, typed controls, geometry-only45, complete callback identity, independent NPC readiness, full-GUID actor keys and failed lifecycle disconnect. The eight ordinary/default launch and scene files listed in the JSON remain byte-identical to the pinned baseline.

## Reproduction templates

Use the project's already approved .NET8/Godot4.6.3.NET toolchain and source/native/map dependency closure. Do not download or replace a toolchain simply to run these templates.

```text
dotnet build tests/MobileBootstrapPresentation/MobileBootstrapPresentation.csproj -c Debug -m:1
dotnet tests/MobileBootstrapPresentation/bin/Debug/net8.0/MobileBootstrapPresentation.dll
dotnet build tests/MobileBootstrapGodotControl/MobileBootstrapGodotControl.csproj -c Debug -m:1
dotnet tests/MobileBootstrapGodotControl/bin/Debug/net8.0/MobileBootstrapGodotControl.dll
dotnet build tests/MobileBootstrapCli/MobileBootstrapCli.csproj -c Debug -m:1
dotnet tests/MobileBootstrapCli/bin/Debug/net8.0/MobileBootstrapCli.dll docs/mobile-bootstrap-godot/godot-static-projection.json
```

Repeat with Release. Run the original37+21 and keepalive harnesses using their existing project documentation and fresh output directories; their expectations must remain separate and unchanged. The source-bound verifier also accepts `--core-results CORE_RESULT_DIRECTORY --keepalive-summary CLEAN_KEEPALIVE_RESULT_JSON --engine-report ACTUAL_ENGINE_REPORT_JSON` to check supplied actual result labels and the bounded world trace. These checks do not re-execute the tests or claim human visual acceptance.

For the actual BusinessMain engine flow, launch `tests/MobileBootstrapGodotLiveHost` with `SOURCE_ROOT MAPS_PACKAGE GODOT_PROJECTION_JSON FRESH_ABSOLUTE_HOST_QA_DIRECTORY`. It starts the real Host and publishes the actual loopback port. Then run:

```text
GODOT --path client res://QA/MobileBootstrapLiveAcceptance.tscn -- --mobile-qa-host-port ACTUAL_HOST_PORT --mobile-qa-output FRESH_ABSOLUTE_CLIENT_QA_DIRECTORY --mobile-qa-host-control HOST_QA_DIRECTORY
```

The scene fixes the profile before Ready and uses a transparent relay. Do not also pass `--business-port`; that ordinary flag would intentionally choose a port instead of the relay. The test's local control files advance an explicit QA TimeProvider and use the existing test-only retirement boundary, while the Host's sampling gate and production wire stay unchanged. Stop the Host using the runner's documented sequential stop command after the run. The harness creates normal disposable test accounts in its fresh owned save.

The client records bounded opcode/length, readiness, source-model/dependency and scene-count evidence. Graphical mode optionally saves local PNGs; headless engine evidence is not visual acceptance.

## Provenance and chronology

Hero CreateConfig1011/male/model0 selects the Godot model directly. Prototype900 is unused diagnostic metadata. The full source NPC label is 野叟（游戏指引）; the finite Host wire NameOverride is 野叟 and is retained rather than relabelled as exact source text.

The first new TCP fixture incorrectly encoded a statically typed Versioned value; its generic test helper was corrected. Production admission and test expectations were not weakened. The first full old keepalive attempt stopped at a missing fixed dependency; after restoring the pinned closure, its unchanged source passed61 checks in both configurations. Both incomplete attempts remain historical, not current failures.

## Engine status and limits

The actual Godot4.6.3.NET headless scene passed32 checks against the real production Host, using the latest BusinessMain and direct-writer guards. It loaded the original Hero with4source meshes, the NPC with2source meshes, and the spear dependency closure. The bounded report includes canceled geometry with no45, source-sample-independent Hero, explicit83, creation retry, direct legacy callback rejection and leave/logout. The JSON retains the exact source/test hashes, labels, readiness observations and opcode/length trace.

The final client Debug and Release builds both passed with zero warnings and errors, including the QA scene and all 17 direct guards. All 696 source inputs were independently rehashed with zero mismatches. Their canonical source-set SHA-256 is `5b1fdcc0bda0dd0f268e3c80bc434393cdadff690a21f34d28e3027f348802b5`; the JSON records the reproducible recipe, build assembly hashes and receipt hashes. The verifier checks this entire source set as well as the bounded source/test bindings without running the SDK or engine.

Official engine import passed with no warnings or errors. Unflagged Business and default Main each passed a five-frame startup smoke, limited to startup/login. The owned fresh Host save was removed after QA. The engine run used Debug; the matching final Release was compiled, not separately engine-tested.

Headless execution does not prove visible layout, correct rendered pixels or the feel of Windows controls. Windows PowerShell launcher execution, missing/corrupt resource and import-interruption tests, repeated reconnect/session replacement through the UI, full legacy world gameplay and human local screenshot review remain untested. No cloud GUI is required merely to deliver code.
