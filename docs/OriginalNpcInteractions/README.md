# NPC response deadline and safe reopen

This candidate repairs the playable original-asset NPC controller: losing an open or choice reply previously left `_pendingStarterStory` set forever, blocking all future NPC/inventory requests.

## Original evidence

`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/NpcMainWindow.cs` (Git blob `c0d14db0ee9282406c7cef9c7cd6d17f992ce1d7`) has `RunFunc` calling `GameSession.Instance.AsyncRPCInvoke(..., 5f)`. `OnOpen` and `KeepInUse` increment `instSN`, while `CloseUnusedCb(instSN0)` closes only the matching instance. The exact retrieved CRLF source bytes are included as `source/NpcMainWindow.cs.txt`, with independently verified Git-blob and SHA-256 values in `source/manifest.json`. The root `.gitattributes` protects the source evidence with `-text`.

https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/NpcMainWindow.cs

## Bounded implementation and differences

- Every admitted StarterStory request records monotonic send time. Five seconds without an accepted matching reply retires the local request and its UI epoch, clears busy state, and permits reopening.
- Open/state timeout asks the player to reopen. A choice timeout explicitly says the result has not been received and to reopen to check server state. Timeout never means the action failed.
- No mutation is automatically resent. Reopening first requests authoritative state, then a fresh server NPC token. Reward, inventory, character ownership and receipts stay on the server.
- Existing old-epoch/request-ID guards prevent late replies closing or repopulating newer windows. Existing movement/Close invalidation and original retained `LegacyNpcMainWindow` assets are preserved.
- NEW adaptation: the original source proves the five-second RPC bound and serial ownership pattern, but does not prove this reconstruction's translated timeout notices or a five-second bound for every custom opcode. Applying the same bounded presentation recovery to custom NPC/inventory/teacher/team requests is an explicit temporary reconstruction rule. It changes no gameplay numbers or reward rules.
- No original packet241/242 compatibility claim, new task unlock, original GS execution, NPC16/Lua4 recovery, Route4/283/302 enablement, placeholder UI, or WASD.

## Verification

`client/QA/NpcDeadlineProbe.tscn`: real production controller in Godot headless; synthetic negative envelopes only for old ownership tests. Loopback TCP verifies timeout sends no replacement mutation and reopen starts with a state request.

`tests/StarterStoryHost`: real production host, normal account/character creation, scheduler movement to source NPC, actual task261 acceptance and finish. The new test delays consuming the real finish reply for 5.2 seconds, reopens and verifies the durable reward remains unchanged, then verifies exact-request replay and new duplicate completion cannot award again. This is compositional client-boundary plus host verification, not a single GUI run with an in-line network proxy.

Build/run logs and host report are in `validation/original-npc`. No GUI pixel/layout changes were made; this lane does not claim a new graphical pass.
