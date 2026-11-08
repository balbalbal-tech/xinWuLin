# Original Guide1267–1269: independent server Core admission

Parent: `task-guide1267-source-review-20261108` at `b9137a4b86d72dc08c6ab09298e144396c3e2d40`.
This change is a source-authoritative server configuration subfunction, not a playable Host task release.

## Implemented

`Deployment.Load` recognizes a new, explicit admission-only policy. The candidate lives outside the normal server configuration directory, at `config/reviewed-task-candidates/guide1267-1269-admission.v1.json`.

The new `ReviewedGuide1267Admission` rejects anything other than the exact three original tasks. It pins every raw task field through the previously audited source hash, and separately validates the parsed level3/public-career gate, prerequisite chain,650 XP, exact publisher/verifier identities, and landmark8/7/6 coordinates plus decoded-row identities. Rehashing changed task JSON or the whole deployment does not permit a modified reward, removed prerequisite or moved target. The first task has no prerequisite in the source; no invented1206/1209 gate is added. Acceptance dialogue group references remain inside the pinned raw fields, but delivery/ACK handling is not enabled by this change.

The registry identity is the unchanged reviewed six-task registry. There are no Kill targets in this candidate. NPC identities and original landmark rows come from the preceding source review, which includes the original worlddb and binary-row hashes. `tools/task_sources/build_guide1267_admission.py --check` reproduces the entire candidate byte-for-byte from that exact pinned review packet. No source data is loaded from a player request.

## Validation

- Compiled the actual `GenericQuestCore.csproj`, including all Core production sources and their dependencies, plus `Guide1267AdmissionReview`:0 warnings,0 errors.
-39 assertions passed, including three original definitions, reward/level/career/prerequisite/source/role/location/registry mutations, unchanged legacy six-task admission, and refusal to treat this candidate as a legacy recovery deployment.
- Candidate regeneration matched exactly. `git diff --check` passed.
- Existing120s/1024MiB group/768MiB per-process guard was unchanged. Build5.02s; test0.25s. No protection event. Runtime RSS sample was too brief to measure meaningfully; do not interpret the216KiB guard sample as actual .NET peak memory.

Commands, from the repository root after sourcing the existing cloud toolchain:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-core-admission/build.log -- dotnet build tests/Guide1267AdmissionReview -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-core-admission/run.log -- dotnet tests/Guide1267AdmissionReview/bin/Release/net8.0/Guide1267AdmissionReview.dll "$PWD"
python3 tools/task_sources/build_guide1267_admission.py --check
```

## Remaining boundary

The six-task `ReviewedGuideDeployment` contract, Host startup/bindings, fresh creation, save schemas, root recovery, and NPC/client protocol remain unchanged and do not accept the new chain. This is deliberate separation, not a compatibility migration. No root, receipt, player position or prior-task completion was synthesized; no Store, Host, TCP or Godot was started. The previously timed-out career3 TCP test was not rerun. A follow-up needs an explicit fresh profile/binding and real aggregate authority integration before gameplay validation. Original server completion semantics are still unrecovered; any reuse of the NEW authoritative3D guide rule must be recorded as a reconstruction choice, not claimed as original behavior.
