# Ordinary dialogue pending acknowledgement feedback

One production expression in `client/UI/NewDefaultGenericDialogueView.cs` now uses the coordinator's existing Waiting value to show “等待服务器确认本页”. Actionable pages retain “确认本页（不直接发奖）”. The existing coordinator, ACK nonce, waiting/disabled/owner/frame checks, Close behavior and original dialogue text are unchanged. This is NEW feedback on existing original widgets, not a new task or reward operation.

## First-run result

normal-01 passed 64 checks: 24 current-type/runtime-PE/PDB/source identity checks and 40 actual View business checks. The current retained fixture executes 37 business checks, including the later original acceptance-prelude cases, plus the three added label checks. Historical 26/30 logs are regression provenance, not the count of this current source run.

The three new checks verify an admitted actionable page still has its explicit confirmation label; an actually issued pending ACK displays waiting feedback with a disabled button and no duplicate send; and a confirmed Ready reply removes waiting feedback without automatically submitting or rewarding. The retained tests exercise original TaskForm/DialogueForm, exact canonical prelude and page text, visible-frame fencing, physical keyboard input, safe close focus, duplicate callbacks, uncertain mutation, owner rejection, resource failure/recovery and explicit reinspection after expiry.

Build reported zero warnings/errors. Only CS0436 is intentionally suppressed for the known source-widget overlay; all other warnings remain errors. Exit 0, 18.05 seconds, group peak 591676 KiB and process peak 589744 KiB, no resource stop. Final cumulative allocation 39067648 B was below the unchanged 48 MiB cap. The 120-second, 1024 MiB group/768 MiB process, 2.25 GiB preflight/2.125 GiB disk-stop guard and existing serial runtime lock were retained. The lock was reacquired and released afterward. All 221 post-run input/resource checks matched.

This is actual current View/coordinator/state code with synthetic admitted replies and canonical source definitions. No live server, TCP, ordinary Main login, full task gameplay, Windows or GPU/pixel acceptance is claimed.

## Exact source and dependency boundary

Twelve explicit inputs were compiled: eleven current production files and the Probe. Runtime checks confirm the changed Dialogue, coordinator, state, generic client View and SourcePrefab types come from this fixture. Loaded FullName/MVID is matched to manifest-listed PE files, complete PDB GUID/Stamp/Age and normalized checksum; all twelve source document hashes match. This is identity correspondence to fixed files, not hashing loaded memory bytes.

The fixed 87 DLLs and 85 PDBs come from the retained successful Actor-Publisher93 stage, not 87 freshly compiled sources or a new full Client build. Shared is pinned to 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf. Its TalkFamilyProtocol portable-PDB source document matches current source d1f15cccb76d1d4ca47ba33421324b5a0dee30742ea43cf151b6d4f777e379e8. The post-run HEAD comparison records that only this waiting-label file differs among the eleven compiled production inputs; the other ten match HEAD 0dfbfbe94704185a1368ce869f3fa63912dee920.

## Complete resources and deliberate failure tests

All eleven original resources were pinned: 29731014 logical bytes. The two JSON files, LegacyTaskForm and LegacyDialogueForm, are independent regular copies with different inodes from main. The unchanged regression deliberately removes/restores these fixture copies. Both restored fixture hashes and both untouched main hashes were checked afterward. No failure injection occurred through a main-repository link.

The remaining nine resources use the already verified Godot UI read chain, not filesystem AssetFile.Read. The resource list includes JSON references and direct code inputs from NewSourceTaskFormView.Assets, NewQuest1201ConditionAssets.Ensure, Ui and SourceFonts: UTM CAFETA_115, UTM CAFETA_63 and both original CJK font paths are included. No resource is omitted, cropped or substituted.

The manifest, raw log, guard/disk result, exact project and runner text, all executed source snapshots, PE/PDB hashes and post-run resource verification are retained here. Binary/resource/save payloads remain local and are excluded from this text delivery. Reproduction needs the corresponding fixed dependencies and a fresh permitted runtime window; no old frozen target was run.
