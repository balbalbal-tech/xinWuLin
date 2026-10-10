# Combat-test inventory controls

This change adds the original RoleBagForm and ItemTips controls to the explicitly enabled combat-test mode. It builds on production commit `36afc86aabf24d750adaaa84e98f37a585cd7362` and the already published item gate. The server protocol, storage, item catalog, revisions and mutation timeout rules are unchanged.

## Behavior

The original inventory button, I, F3 or F4 opens the test inventory. Esc closes its item tip and bag. Text inputs retain their keyboard input. Equipment, item quantities and player resources are rendered from validated server state after a matching Saved reply. A click sends the current item instance and generation; it does not predict an inventory change. An action rejected before transmission can release its local busy state. Once transmitted, an unresolved action is not automatically retried with either its original nonce or a new nonce.

The original bag has 64 cells, presented with its authored primary and secondary pages. Item names use the actual authored button rectangle, rather than the zero-sized legacy parent node. Labels are clipped to the original 90-by-90 bag and 78-by-78 equipment rectangles. Busy state disables both original action aliases while preserving the server's item gate. Closed, replaced, queued or freed panels cannot turn retained callbacks into new actions.

There are two explicit reconstruction differences. Server equipment slot 3 (shoes) is displayed in the original trousers control. This change does not establish an original Unity item-icon or equipped-appearance mapping; names and quantities are shown without claiming such a mapping. Skill 35/36 visual adapters are a separate change.

## Boundary fixture

The four `CombatTestItemsBoundaryProbe` files use synthetic owners and incoming terminal replies, real Shared decoders, the production controller, real GameConnection outbound frames, original UI controls and the five original native monster models. The first bag-row and tip-action checks use pointer down, a held frame and pointer up. Retained signals are used only for explicit stale-callback negative tests.

The fixture covers full-bag replacement versus unequip, last-dose removal, item-generation replacement, Saved=false recovery, stale and duplicate replies, close/reopen behavior, unknown timeout and retired connections, known-unsent refusal, weapon-dependent skill gates, conflicting actions, native UI lifetime, and both authored page geometries. A separate report records actual execution and its limits.

From the repository root, with the original assets present and Godot 4.6.3 .NET plus .NET 8 available:

```sh
dotnet build client/Jianxia2.Client.csproj
export COMBAT_TEST_ITEMS_BOUNDARY_OUTPUT="$(mktemp -d)"
export COMBAT_TEST_ITEMS_CATALOG="$PWD/server-business/Online/CombatTestItems/Resources/catalog.json"
"$GODOT_BIN" --headless --audio-driver Dummy --path client res://QA/CombatTestItemsBoundaryProbe.tscn
```

The catalog is checked against its original SHA-256 `206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649`. If checkout settings converted its line endings, restore the original Git blob into a separate fixture file and point the catalog variable there. Do not remove the identity check.

The terminal marker is `COMBAT_TEST_ITEMS_BOUNDARY_PASS`. Require a zero process exit, no engine errors or leak diagnostics, the complete twelve-case result, and completed native cleanup. A marker alone is insufficient. Result files can contain synthetic operation identifiers and raw test frames; they are diagnostic output, not part of the public report.

By default this fixture is headless with zero captures. `COMBAT_TEST_ITEMS_RENDERED=1` requests two original-bag captures in a graphical run, but does not certify that anyone reviewed their pixels. Such a run requires a real display and a separate visual review.

## Real-controller live entry

The four `CombatTestC2LiveProbe` files are a separate entry that retains the normal BusinessMain Ready, Process, Input and network loop. It creates a fresh test account and character, performs the five original NPC actions, enters map 105, equips gloves and then the sword through the original inventory controls, casts through the original skill HUD, uses a pure-mana potion, returns, leaves and logs out. Credentials remain inside the test process. The flow does not inject character or inventory state.

The entry is `res://QA/CombatTestC2LiveProbe.tscn`. Supply the real server port after Godot's argument separator as `-- --business-port PORT`, and separate output directories through `COMBAT_TEST_C2_LIVE_OUTPUT` and `COMBAT_TEST_LIVE_HOST_OUTPUT`. The Host output directory follows the existing live fixture's `ready.json` / `stop.request` contract. Running this entry requires an explicitly enabled isolated test Host and save. Never use a production account or save.

The final R6 live entry completed a separate real Host run with 278 checks: both equipment changes, one GS78 cast dealing 50 damage, one pure-mana potion, native return to town, leaving and logout all passed. Each of the three bag-row and three item-action gestures performed exactly one physical down. One gesture reacquired its target before any down, within the original eight-second deadline; no submitted operation was retried. The normally stopped Host save was then inspected, including the unique potion-use receipt, stack 99 to 98 and MP 69 to 70. This was not a cold reconnect. See [the complete live evidence and reproduction contract](live/README.md) for exact source and producer identities, and [the inventory-specific review](CombatTestItemsLiveAcceptance.md) for the item checks. Do not publish credentials, character identities, operation identities, nonces, raw live saves or raw live logs.

## Separate producer results

`COMPONENT_ACCEPTANCE.json` records the R4 producer's 2,910 component assertions. The final published inventory production and Boundary QA bytes remain identical to that producer. The final R6 Live QA differs from R4 in its original-control locator, bounded diagnostics and pre-down acquisition handling. R6 received a new full Client build and its own 278-check real Host run; the component suite was not rerun under R6. These counts must not be combined into a single test run. The prior component failure and the two earlier live failures remain retained and are described separately.

## Resources

`RESOURCE_DEPENDENCIES.json` lists the existing original bag, tip and font dependencies. The full boundary and live entries also use the already published C1 native/UI resources. No asset is replaced by this change. Headless results do not establish readable pixels, audible sound or the original effects for every skill.
