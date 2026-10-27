# Independent actual NEW quest1203 client integration

Five production overlays under `overlay/client`, layered on frozen combat client manifest `23d5134d3a9a36623d2e4f0b3cb648d286c67008d11ad1cbccd8c33b6eb7baff`. Four UI classes are imported from frozen `new-world-quest1203-ui-20261026` manifest `c25f00a281ba469e7aae16f55b429ae3c51b2b42dc98ffc657a1a497ba3c5a97`. No prior1201/1202 frozen package modified.

## Runtime dependencies

- `new-world-quest1203-host-20261026/overlay/shared`: pure Shared guide DTO/46-byte codec and Join fields. Client never references server authority/aggregate DLLs.
- Host-owned client LaunchOptions/Inputs: explicit `--configured-world-guide NEW-worlddb-quest1203-explicit-guide2-test-v1`, requiring existing quest1201 and combat modes. Ordinary31-map and frozen1202 mode remain off by default.
- Frozen1203 UI4 classes and its six original TaskForm resources, exact hashes in its `evidence/asset-dependencies.json`. No fabricated artwork.
- Existing combat Wulai/HP atlas closure and remaining baseline resource dependencies remain unchanged; see combat manifest/resource pins. This compile-only build does not stage runtime graphics.
- Guide profile requires server's separate schema2 fresh save; launch/save ownership is Host's responsibility.

## Actual client flow

1. Join validates GuideMode, PolicyId and positive server ConnectionGeneration. Prompt/reply server generation must match that Join; only then mapped to local UI generation. New authenticated Join resets UI token history; connect attempt merely invalidates old UI.
2. Final complete roster ACK is socket-written before one explicit Read. Read updates server-backed state and the independent Active1203 HUD entry; it never opens TaskForm or grants a capability.
3. Source NPC13420 publisher menu sends Open/Accept; source NPC13548 verifier sends Open/Submit. Menu prefixes/notice change only in explicit guide mode. Authenticated source NPC reply must equal the actual current roster row, generation, identity, binary hash, epoch and source table.
4. Active1203 gameplay HUD entry works without returning to publisher. It sends only Open/Explore with targetEntity0; Guide2 is the original landmark, not a NEW travel-guide NPC. Out-of-range rejection displays server feedback for manual retry. There is no arrival/auto-confirm path.
5. Prompt validates opaque token, actual target, source hash domain, current world/session scope, at-most10-second TTL and source-policy notice/button text. Original TaskForm displays its fixed first-screen NEW replacement notice plus explicit confirmation button. Only a separate user click emits Confirm.
6. Confirm carries only the46-byte request fields. `GameConnection.SendPacketAsync(Packet(63022, Encode(request)))` is used, never JSON-wrapping binary payload. JSON63023 replies are correlated to one current request; Cancel/late/foreign replies cannot reopen UI.
7. Current successful commit requires same source scope, monotonic exact store revision, changed aggregate hash, expected transition and true stored EventId. Accept/Explore delta0; Submit650. Progress comes from server ExplorationEvent, never from phase/arrival/button. Receipt and total920 are displayed only from validated server values.
8. Historical Read never maps a current reward receipt. Public status can show current total920 as `服务器存档；非本次发奖凭证`. Completed task does not receive a new Submit capability.

Movement, another NPC, M/world-map, close/back, focus loss and disconnect cancel/invalidate guide UI. Focus loss stops refresh until focus returns. A safe Read may refresh authoritative state afterward; it is not a completion retry. Unknown commit/mapping/world/session outcomes reset and fail the connection path, with no automatic confirmation retry.

## QA node contract

Independent entry `NewQuest1203OpenExplore` (HUD16,86). TaskForm panel `NewQuest1203SourcePanel`; buttons `NewQuest1203Accept`, `NewQuest1203Explore`, `NewQuest1203Submit`, `NewQuest1203Close`, `NewQuest1203Back`. Fixed warning `NewQuest1203ReplacementNotice`: `NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点`. Exploration caption `NewQuest1203ExploreCaption` repeats replacement limitations. Source name/trace remain shown as source, not claims of recovered escort/combat.

Panel metadata: target_kind, policy_id, map_epoch, quest_revision, source_trace, explicit_explore_notice with `new_quest1203_` prefix. Button metadata `new_explicit_button_text` holds the explicit replacement wording.

## Evidence boundaries

-127 pure client wire/correlation tests, including seven actual Host-generated63023 replies through920. `evidence/actual-host-guide-replies.json` retains original source/events/scopes; producer explicitly replaces only live capabilities with inert deterministic tokens. Missing exported request IDs4/5 are retired locally in the fixture runner; no server replies are fabricated.
-23 static integration boundaries.
-Actual GodotSharp full client1151 physical source files plus Shared189 compile, zero warnings/errors. `build/source-snapshot.json` records exact source pins; own overlay bytes match physical compile sources.

No actual engine/pointer/Windows acceptance is claimed. Root alone owns engine/9007 and Git. Host/root physical staging may begin from this overlay once the manifest is frozen; runtime assets must still be verified and engine evidence produced.
