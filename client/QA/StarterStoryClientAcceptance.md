# Source-pinned starter 261–263 client acceptance

Status at 2026-10-07 02:22 UTC: final `render-r6` passed **397 assertions, 10 inspected captures, 23 real ground-click movement requests and seven accepted Story mutations**. Host and client exited 0; normal wire42/controller10 and Story wire126 passed against the final build. Source and binary hashes stayed unchanged throughout the run. See `starter-story-results-20261007/final-manifest.json` for exact hashes and scope. Same-DLL original UI verification also passed: 875 assertions, 81 real pointer dispatches, nine cycles over three viewport sizes, and nine inspected captures; isolated Slice1/Slice2 passed 32/49. That presentation probe uses supplied synthetic UI values, separately from the actual production TCP Story run.

## Scope and authority

This slice uses the production `BusinessMain` controller, production `BusinessHost`, shared `StarterStoryProtocol` operations 2100–2108, retained original UI prefabs, and the pinned original task definitions/dialogue. The original `IsNewTaskSystemOpen` remains Unknown; the launcher deliberately passes the NEW `--enable-starter-story` option. Task 264, generalized task execution, original GS runtime parity, combat and school membership are outside this slice.

The harness registers a new temporary local account through the normal original login/registration controls, creates its first character through the original creator, and enters Quanzhou. It imports no player, changes no stored progress, injects no protocol replies, does not teleport, and never executes the original GS binary. Temporary credentials and the whole private save are removed by the launcher; reports contain no password, salt, password hash, auth token or opaque Story session.

## Source correction

`BusinessMain._Input` now calls `_starterNpcClick.Observe` for all input alongside the existing station and adventure gestures. Before this one-line wiring, a Story NPC press could call `Begin`, but its release never became an observed click. Observing only inside the NPC branch would also miss a held motion excursion outside its hitbox. The new harness covers:

- Actual engine mouse press/release on Yesou opens the correct production dialogue without submitting a ground Move
- Press, drag more than 16 screen pixels, return and release opens neither dialogue nor a movement route
- Press on the NPC, leave the scene, reenter and release cannot acquire a new scene's dialogue

This correction applies only to the Story candidate. It does not add keyboard movement or alter the separate click-only candidate.

## Actual host → Godot flow

`res://QA/StarterStoryLiveAcceptance.tscn` runs `StarterStoryControllerLiveAcceptance.cs`. The helper plans only visible ground-click intentions from the verified navigation mesh. Each actual mouse press/release goes through the normal controller and TCP movement path. Arrival, save status, increasing revisions and intermediate moving state are checked; no position is assigned by the harness.

After contact with the source-identified NPCs, it checks:

1. Fresh state has no quest progress, EXP, cash or inventory reward
2. Reading and dismissing an original task page is read-only; an old dismissed callback cannot accept the quest
3. Task 261 accepts and finishes at Yesou, granting exactly 10 EXP and the source metric
4. Task 262 accepts at Yesou and finishes at the weapons NPC, granting another 10 EXP and exactly one owned GDP 0/0/10015 bracer
5. Task 263 cannot finish until that actual owned item is equipped into source slot 2 through the retained bag and item-tip controls
6. Task 263 finishes at the weapons NPC; final state is exactly 30 EXP, 50 cash, level 1, three completed tasks and one equipped reward instance
7. Repeated final-dialogue and equipment callbacks retain one pending command and do not duplicate mutations
8. E, I, F3, F4 and Esc retain their legitimate UI roles; there is no WASD or directional-key movement in this harness
9. Leave, logout, login and reentry retain the exact Story state and item, with a new movement session
10. The launcher reads the real durable save after process shutdown, checking rewards, owned item, source equipment slot and all three completion bits before deleting the private save

Ground travel and NPC selection use engine-injected mouse events. Onboarding and dialogue use the retained original controls' button callbacks. Opening the bag item and clicking Equip use actual viewport mouse events and verify the resulting production mutation. This is a scripted rendered integration test, not a claim that a person manually clicked every UI control. Pixel captures still require a real graphics display and must be inspected after the run.

## Execution and evidence

Only the current coordinated owner may build or run. The launcher never builds binaries and rejects sources newer than the host/client binaries. After the combined build and lease handoff, run from the existing authorized graphical environment:

```sh
python3 client/QA/run_starter_story_live.py \
  --tools /absolute/path/to/verified/TOOLS.json \
  --output /absolute/path/to/new/story-result-directory
```

The verified tool profile provides `dotnet`, `godot`, `native`, `maps` and `environment`. The current profile is `analysis-inputs/player-onboarding-20261006/ADVENTURE_TOOLS.json`, outside this candidate root. Use the confirmed existing graphical launch route; do not start a new display server or change display/socket permissions.

The runner launches the real host with `--adventure-navigation`, `--starter-story-data`, `--enable-starter-story`, a new private data directory and an ephemeral loopback port. It rejects a headless engine and requires a successful detailed report, seven accepted Story mutations, actual movement observations and pixel captures. Source, production dependency, native runtime, engine and launcher hashes are retained. Any source/binary drift during the run fails evidence closure.

Evidence files are `runner-report.json`, `starter-story-live-report.json`, `story-events.json`, `production-host.log`, `client-engine.log`, `exit-code.txt` and named PNG captures. Failure reports retain the last stage and completed assertions; a partial run is never labeled a full pass. Existing result directories are rejected to preserve earlier failures.

## Retained prior evidence

- `starter-story-results-20261007/wire-report.json`: 126 pure production envelope assertions passed before the new gesture wiring; not UI/runtime proof
- `tests/StarterStory/VALIDATION.json`: 99 service/module assertions
- `tests/StarterStoryHost/VALIDATION.json`: 290 production TCP/persistence assertions, 154 production movement ticks, four scenarios
- The earlier `ui-headless.log` is an unrelated `OriginalPlayerUiProbe` failure, not a Story harness result

Final evidence: `build-r6.log`, `final-regressions-r6/`, `render-r6/` and `final-manifest.json`. The first two failed runs remain intact. The fifth run passed numeric checks but was rejected on pixel review because enabling the source-inactive `$bgCover` produced green cover columns. The final build retains those covers inactive, hides the unproven item icon, and displays the verified owned item name at a readable size with its real click target. No empty-slot frame, icon or equipment model is invented.
