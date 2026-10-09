# Reproduction contract

These are instructions for a separately authorized runner, not an execution claim. No SDK, Host, Godot or publisher was run while preparing this release candidate. Source/QA bytes are the measured client04/Host02 inputs, except the exact Python verifier already imported by that run.

## Prerequisites

- Apply only the reviewed candidate allowlist to base9ac. Preserve original resources. Do not enable feature flags or use live user saves.
- Linux .NET8 and Godot4.6.3 Mono, original map package and complete original client resources. The three native NPC closures and11 small runtime configuration/profile/audio inputs must match recorded hashes. The historical run also used a separately retained user map texture; it is excluded here and its equivalence to the missing original image is unverified. A checkout alone cannot reproduce that absent texture input.
- Genuine isolated earned282 L1/L9/L10 checkpoints plus existing completed-away, live-skill and basic-skill fixtures. Retain them privately; do not synthesize gameplay flags or copy their bodies into reports. This release does not recreate or publish those external private prerequisites. The unchanged upstream fixture producers have a separate provenance chain.
- A runner must enforce total owned-session sampled RSS stop3GiB, diskfloor1GiB and bounded timeouts, with no build servers/shared compiler or parallel project builds. These are not a proved cgroup hard cap. Preserve all failed rounds separately.

## Build and portable gates

From repository root, with valid SDK and resource paths:

```sh
export DOTNET_PROCESSOR_COUNT=1 DOTNET_gcServer=0 DOTNET_GCHeapHardLimit=0x10000000
# Each build uses DOTNET_GCHeapHardLimit=0x08000000:
env DOTNET_GCHeapHardLimit=0x08000000 dotnet build client/Jianxia2.Client.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false -nodeReuse:false -p:CscEnvironment=DOTNET_GCHeapHardLimit=0x80000000 -p:NuGetAudit=false
# Build the following portable projects with the same build flags, then run under256MiB:
# tests/{FactionTravelClient,Quest283Client,XuanmingPresenceClient}/*.Tests.csproj
dotnet tests/FactionTravelClient/bin/Debug/net8.0/FactionTravelClient.Tests.dll "$PWD/client"
dotnet tests/Quest283Client/bin/Debug/net8.0/Quest283Client.Tests.dll
dotnet tests/XuanmingPresenceClient/bin/Debug/net8.0/XuanmingPresenceClient.Tests.dll "$PWD/client"
```

Expected final counts118/239/34. The last probe makes an isolated temporary copy of only nine native NPC resource files, tests source-reader omissions, and restores them. It does not mutate repository originals.

## Native gates

Run each scene in its own Godot process, managedheap `0x60000000`, bounded240s, headless/Dummy audio/max-fps60, isolated HOME/XDG paths. Scenes under `res://QA/`: `Quest283GateProbe`, `OrdinaryCombatFeedbackProbe`, `NpcFacingProbe`, `NpcInteractionAudioComponentProbe`, `NpcInteractionAudioProbe`. Expected565/141/142/40/84. Provide dedicated `NPC_AUDIO_OUTPUT` and `NPC_FACING_OUTPUT` witness directories.

The presence matrix uses `XuanmingPresenceProbe` in nine fresh processes with unique32-hex run IDs, baseline plus missing/restored gltf, bin, PNG, manifest. Use a disposable resource staging view; remove local hardlinks only, and replace a local manifest inode before omitting the model. Never modify shared originals or leave an omission after exit. Set `XUANMING_RUN_ID`; for missing files set `XUANMING_MISSING_ASSET` to exactly the relative dependency listed by the source, or `XUANMING_MISSING_NATIVE_MANIFEST=1`. Clear omission flags for each restored process. The exact source is authoritative for environment names/values. Verify original hashes before and after the whole matrix. Expected9 processes/82 checks.

The included verifier can recheck this release's recorded matrix without SDK or assets, from repository root:

```sh
python3 tests/XuanmingPresenceValidation/verify_native_matrix.py docs/xuanming-presence-validation-20261009/native-runs.json /tmp/fresh-xuanming-native-log-verification.json
```

Output must be a fresh path. The verification proves recorded log identity, ordering, exact failure reasons and recovery, not a new runtime execution.

## Full affected Host gates

Build each `tests/FactionTravelHost/FactionTravelHost.Tests.csproj`, `tests/Quest283HostRegistration/Quest283HostRegistration.Tests.csproj`, and `tests/Quest283TravelCompatibility/Quest283TravelCompatibility.Tests.csproj` with the build flags above. Run under256MiB in sequence; all use assembly `Jianxia2.BusinessHost.Tests.dll`. Arguments:

1. FactionTravelHost: repository root, original maps package, private checkpoint directory, fresh resultJSON.
2. Quest283HostRegistration: those four plus genuine old completed-away fixture directory.
3. Quest283TravelCompatibility: those four plus private live-skill and basic-skill fixture directories.

Clear focused-case environment variables; expected full counts883/799/721 and L1/L9/L10 histories. Bind actual Host DLL/PDB before and after; all three Host DLL hashes must agree. Preserve capacity rejection, return, ownership, stale-frame and feature-off cases; do not substitute focused cases. Private fixture identity must match the consumed manifests.

Do not silently substitute the historical earned280-only generator extension for these existing inputs. That stage-only extension was not built/executed in the final gates. Regenerating genuine histories is a separate operation with newly bound sources and results, not a byte-identical replay of the old run.

## Scope

Old renderedGUI Host1GiB/Godot1.5GiB was separate. This reproduction plan does not convert prior splitGUI evidence into a whole current-client GUI pass. The ordinary production camera/positions remain unchanged; QA overview is only a marked test view. No293 task/reward capability is introduced.
