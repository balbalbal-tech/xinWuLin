# Starter261–263 host protocol

The optional host uses the already verified StarterStoryService and real CommitStarterStory durable transaction. No new actor, reward or item authority is accepted over the wire.

## Explicit enable

Use both --starter-story-data PATH_TO_StarterStory/Resources and --enable-starter-story, together with --adventure-navigation PATH_TO_VERIFIED_NAVIGATION. The constructor equivalents are StarterStoryRoot and StarterStoryEnabled. Source data without enable remains disabled, with SwitchPolicy=original-switch-unknown. Enable declares new-explicit-starter261-263-enable-v1; it does not infer the original IsNewTaskSystemOpen/IsSubSystemOpen runtime value. Old default business, Wanted and imported character behavior remains unchanged.

## Messages

All messages retain Version=1 and the existing bounded request ID/payload conflict cache. The NEW opcodes are2100 StateRequest,2101 Open,2102 Accept,2103 Finish,2104 Equip,2105 Unequip,2106 Close,2107 Reply and2108 Changed. A source scan found no existing opcode collisions.

- StateRequest: EmptyRequest. Returns truthful current journal/inventory and InventoryContext when the selected Adventure actor is alive, out of combat, stopped and globally saved
- Open: StarterStoryOpenRequest(NpcKey,ExpectedRevision). The only keys are yesou and weapons. Actual server fixed position, pinned NPC identity, radius1 and original-navigation line of sight are checked. Returns Menu with original task text and action availability at that NPC
- Accept/Finish: StarterStoryTaskRequest(Session,ExpectedRevision,TaskId), using Menu.Session
- Equip/Unequip: StarterStoryEquipmentRequest(Session,ExpectedRevision,InstanceId,ItemGeneration,EquipmentSlot), using InventoryContext.Session. These actual inventory operations do not require NPC contact. Only an actually owned current instance and source slot2 qualify
- Close: StarterStoryCloseRequest(Session), using the current Menu.Session. This closes only that conversation, preserving independent inventory access

Both opaque token purposes bind the authenticated connection owner, selected actor ID/generation, player revision, exact server fixed position and a60second monotonic lifetime. Quest tokens additionally bind the pinned NPC record. Tokens cannot be swapped between purposes, accounts, selections or generations. A successful mutation renews inventory context and any still-valid open menu. Movement intent acceptance, leave, logout, disconnect and selection replacement invalidate both. Source task effects recheck contact on every invocation; all effects recheck HP, combat, saved state, movement and owner admission immediately before durable commit.

Replies use shared/StarterStoryProtocol.cs. State.Tasks is the global journal; Menu.Tasks contains the NPC-local action flags. Full source dialogue arrays, including empty arrays and trailing spaces, are preserved; only the original NpcName placeholder projection is applied. Successful effect replies precede unsolicited Changed, Business state and Adventure world snapshots. Unsolicited frames are not captured as replay results. Exact request retries do not execute the service again: WasReplay=true, Effects=[] and current State/Menu/InventoryContext are returned, so historical replies cannot reintroduce an old menu or obsolete item location. Changed always has empty RequestId.

The state machine stays finite: no task264, autoaccept, automatic level-up, sect selection or source-global inference. Original fixed source files and navigation pins remain unchanged.
