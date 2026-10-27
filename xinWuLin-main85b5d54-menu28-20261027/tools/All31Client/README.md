# Isolated All31 combat client candidate

No engine/Git run by this lane. Does not modify accepted Guide1203 or source-motion r1/r2 packages.

## Mode and provenance
New flags: `--configured-world-all31-combat NEW-all31-source-gated-combat-quest1201-1203-v1 --configured-world-all31-registry /absolute/project/config/new-configured-world/all31-monster-registry.v1.json`, plus existing explicit1201/policy/NPC-source and world configuration/population/token settings. All31 internally enables the same NEW Guide1203 UI; do not also supply old combat/guide/source-motion flags. Those historical modes remain separate. 168/170 require existing explicit point-road navigation opt-in and retain NEW point actor/no original NavMesh wording.

Registry SHA a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990. Copied pure Registry/Contracts retain strict bounded parser/exact hash/source definitions; no server authority/store DLL is referenced by client.31 subset pins from independently tested core evidence, not recomputed with wrong JSON hash domain. Candidates are exactly SourceJoinCombat && !SourceUndead:6088.9 source-readonly monsters remain visible/pickable for an explicit reason, never receive fabricated HP/attack/kill.11 candidate Respawn=false cannot advance generation locally; only accepted server lifecycle drives state.

## Snapshot and intent boundaries
63028/29/30 typed Shared.0..930 candidates per current map;32 rows/page;1..30 pages.12 maps have zero candidates (11 no monster plus67 one readonly): exactly one empty full page is a published ready state, not an uninitialized state. Same epoch/runtime/entry-world fence/instance/registry/subset/checkpoint/hash across every page, globally unique ascending source candidate IDs. Publish only after the complete ordered snapshot hash matches. No partial HP appears.

Old connection/map/epoch pages are dropped without poisoning the current round. Current-scope malformed/mixed/duplicate/forged rows fail closed and retire display through normal Main failure handling. Same combat revision can refresh after normal movement with changed WorldRevision, but checkpoint and every HP/life/revision row must remain identical; full envelope hash is always verified. First snapshot generation/alive must agree with authenticated roster. Later lives follow server snapshots; backwards life/HP, contradictory same target revision and source-forbidden respawn reject. Request sequence survives resets; request-only/result-only never predicts HP.

NPC/portal/ground and modal priority retained. readonly-monster selection displays its source reason without attack. World map uses server playable31 membership, not the old combat map1 restriction. Travel accepted new epoch/roster retires old combat scope; rejected travel leaves current authoritative map usable. Server persists cross-map HP; client never resets target HP to heal.

## Source quests
1201/1202/1203 execution only on source map1. Other maps display source readonly NPC wording; no automatic Guide read. Return to map1 rebinds the already authenticated local/server session with a new map fence, without resetting UI consumed capability history. New authenticated Join alone resets that UI session.1202 requires the genuine All31 mode+a679 pair (not falsely relabeling as old9cce); source quest/NPC/capability/receipt fields remain strict. Old mode+old registry still works in the old profile. Only current server durable submit shows200/270; outside kills never infer quest credit/XP.

## Build and checks
Physical baseline: `new-world-source-motion-host-r2-20261026/build/client`; new Shared from `new-world-all31-combat-host-20261026/build/shared/bin/Release/net8.0/Jianxia2.Shared.dll`. Physical independent copies:1166 Compile C# plus7 EmbeddedResource inputs (1173 total, not1173 C#). Sources and actual reference/resource inputs recorded under build. No new model/image/animation resource is introduced. Runtime registry is the new explicit external input; existing31-map configuration, models, original health atlas/font and UI closure must be staged by integration owner.

Pure tests cover all31 maps, maximum930/30page, empty/readonly-only map, foreign/mixed/partial pages, real Host TCP four-map fixtures, quest1202 proof isolation/real Progress+InspectNoCap+Submit200 total270, old-mode options, readonly reasons, and no-respawn policy. Fixture notes disclose secret-redacted no-cap fields; no active token stored. Fixture initial-life inputs are expected fresh generation1/alive, not an independently captured runtime roster proof.

Static checks cover modal/input order, worldmap restrictions, source-matching health path, map1 quest guards, authenticated map rebind without session reset, and exact unchanged overlay bytes of all three older frozen packages. These are not runtime/Windows/render evidence. Root and integration owner provide actual all-map engine acceptance and final asset/PDB closure.

Physical asset baseline has two staged model kinds: male1011 (6 consumed files:GLTF/BIN/4PNG) and Wulai (3 consumed files). Five other existing NPC model bindings are code/source joins, not promised staged resources; their existing missing-stage fallback remains Wulai. Missing staging is not evidence of missing original source assets. New All31 introduces no additional body model.
