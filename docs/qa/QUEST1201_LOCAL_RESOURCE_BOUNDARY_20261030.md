# Quest 1201 local presentation failure boundary

## Verified problem, not a claim about every NPC report

The current 1201 coordinator admits a correlated server reply, then builds the original TaskForm or DialogueForm. Missing presentation assets, invalid local JSON, or absent authored controls formerly escaped `Receive`. Main's packet rejection callback calls `Fail`, which disconnects and `ClearWorld`s the healthy world. This is one verified route to the reported black screen, not proof that it caused the user's exact historical screenshot.

The unchanged candidate failed the native positive control when an original TaskForm PNG was temporarily absent in the private harness. It raised `ui_resource_missing` out of the coordinator. The original asset was restored in a `finally` block.

## Narrow change

Only failures in authored local asset loading/render construction receive a distinct `NewQuest1201PresentationException`. The coordinator catches only that type, retires the interaction/capability, removes panels and invisible input blockers, sends best-effort cancellation, and displays a local resource repair hint. It does not retry Execute/Acknowledge, grant progress/rewards, disconnect the connection, clear the map, or synthesize missing original UI.

Server profile, owner, entity, revision, capability, response correlation, and source dialogue validation remain outside the local construction wrapper. Invalid packets still propagate to the existing fail-closed path. Fatal runtime exceptions are not reclassified. Existing pending-dialogue input behavior is retained.

Three production files change. Main, combat, map, and server source are untouched. This is a NEW client resilience boundary, not recovered original GS behavior.

## Reproduction

From repository root with .NET 8 and Godot 4.6.3 Mono, build `tests/NewQuest1201UiReview/local-resource-engine/QuestResourceHarness.csproj` and run Godot headless with that directory as the project. SourceRoot and AssetRoot can select an independent complete source tree and original UI assets. Run serially with other engine tests. The harness modifies only copied assets under its own project and restores them before returning.

The fixture uses actual product coordinator/views and original widgets but synthetic admitted server DTOs. This is not a live TCP, full Main, Windows, GPU, or all-NPC acceptance test. Main's error propagation was inspected in actual source; the harness checks the coordinator no longer emits a local rendering error to that path.

Checks include missing texture, malformed local JSON, missing authored control, missing dialogue, cleanup, reconnect pointer reachability, explicit reopen after resource restoration, late reply retirement, no ACK/Execute, and retained fail-closed profile/entity/capability/source-text rejection.

## Independent boundary review

Review found a simultaneous-failure gap in the first candidate: local asset Ensure preceded ViewModel snapshot validation, so missing PNG could hide a non-hex checkpoint or mismatched persistence receipt. The final candidate validates the complete snapshot first, outside the resource catch, then attempts local rendering. Two dual-fault tests require the invalid server data to escape even while the PNG is absent. The initial candidate is not the final publication.

The initial multi-case fixture reused a one-shot capability, causing its second BeginTalk not to send. The final fixture issues distinct tokens and asserts the actual BeginTalk opcode before page-failure tests. No product token guard was relaxed.

## Final validation

- Final complete Client/Shared/harness Rebuild: 103.17 seconds, zero warnings and errors, group peak RSS 3,521,256 KiB.
- Final resource boundary: 31 native checks, 2.01 seconds, exit 0.
- Existing TaskForm lifecycle: 32 native checks, 4.26 seconds, exit 0.
- Existing waiting DialogueForm/recovery: 28 native checks, 1.25 seconds, exit 0.
- All three fixtures loaded byte-identical final Client DLLs. Only the three declared production files differ from the complete Character19 build stage.
- Every test run used the shared runtime lock and bounded process-group runner. Earlier failed attempts are recorded rather than counted as passes.
