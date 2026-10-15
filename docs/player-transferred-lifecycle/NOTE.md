# Transferred Player terminal lifecycle audit

Scope: finite NEW network-only opt-in same-P/NPC portal transfer, followed by normal TCP disconnect and same-account selection on the same Host. This batch adds an independent consumer test; no production ownership or Host code changes.

## Child/reference audit

Persistent PlayerData owns TaskStorage, LocalEvents, SaveEventNode, MissionCells, EventSwitches and definitions. These do not capture a Registry/world. Local event producer and bounded queue consumer create call-local bindings using the current wrapper; saved node addresses remain the same P address. Task callbacks and connection registration remain per-wrapper, and replacement clears the old task bridge. The enclosing task-storage owner is only the stable P address. Mission public views hold exact Registry/handle capabilities and reject after transfer. Team storage is byte-backed; nonempty external team lookup remains unavailable rather than fabricating a world binding. No stale-world defect was found in these consumers.

## Original cleanup boundary

The inspected original GS ELF SHA-256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. At 4ca7b0, cleanup4db5de is called before pool release4d5136 at4ca7cb. Release4d5136 updates membership and free-count bookkeeping; it does not itself establish child destruction or event execution.

The node P+5fa0 is not permanently local or global: original4e7024 takes this exact node, unlinks if necessary, writes tag0 at P+5fc4 (node+24), and appends it to local P+5f70. Save enqueue4cd16a independently resolves a Player and appends its P+5fa0 to global+130a38. The generic local consumer's dequeued N must not be assumed identical to the re-resolved Player+5fa0. This test only invokes4e7024, checks exact node/list addresses and tag0, and never hands the node to any global queue.

Within cleanup4db5de, 4dbb36 clears P+5fb8, 4dbb44..4dbb51 checks the actual P+5fa0 node via4d47dc, and4dbb5f..4dbb6c unlinks it via4f2344 when linked. This supports unlinking the saved node at terminal cleanup, without pretending to execute its pending event or DB callback. The complete original cleanup graph/pool reuse protocol is not claimed implemented.

## Independent actual TCP scenario

Two authenticated players; A equips weapon and armor, runs the actual4e7024 producer to link its saved event node, travels25→8, and retains that node/data. The nonempty bounded event consumer explicitly refuses unsupported event dispatch. Normal A disconnect must retire its transferred handle/NPC and unlink the pending node, while B remains live. Same-account reconnect selects the same durable character/map8 with equipment GUID/serial preserved but fresh NEW lifetime/children. Old inventory and old handle cannot mutate/retire the replacement. A real equipment request after reconnect verifies the current connection consumer.

NEW terminal allocation cleanup and reconnect reconstruction are intentionally distinguished from portal preservation and from full original pool reuse. Native gameplay callbacks, immediate13 and save-event dispatch remain deferred. The production opt-in flag remains unchanged by this test.

## Validation

Final driver65181 naturally exited0; Debug build0 warnings/0 errors; actual TCP56 checks. Host inputs are the diagnostics-preserving rebased manifest9b2b1f4f42a050eb314a745a68913694d02955731494b548c4607f821895656d. No production change was required. Setup41803 failed because rsync was unavailable; complete copying was then performed with Python. First complete build71746 exposed two test-only errors (missing TestClock source and inventory/item type mismatch). Driver74962 built cleanly but the stale-item test attempted to enumerate the already-cleared old inventory. Final test captures the actual old item before disconnect and verifies refusal with it. All earlier logs remain alongside final evidence; none establishes production regression.

Reproduce from repository root: build tests/MobileTransferredReconnect/MobileTransferredReconnect.csproj with net8 SDK, m1 and shared compilation disabled; execute its Jianxia2.BusinessHost.Tests.dll with arguments repository-root, maps_s.pak, fresh-output-directory and the existing native runtime library path.
