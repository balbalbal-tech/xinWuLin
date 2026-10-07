# City tutorial client integration

At 2026-10-07 05:10 UTC, final `render-r3` passed **2028 assertions, 130 real ground-click requests, 774 observed movement updates and21 accepted Story mutations**. All29 saved PNGs were visually inspected. A real cold host restart and normal relogin retained the exact ten-task progress,310EXP,200cash, level1 and four original owned reward instances. Client and both host processes exited0; source and binary hashes stayed stable. The final client DLL is `90dd7f8682a1e4dc9bd6e393fa3148c3c653aaf87dfbe6531f923fc351c2958e`. See `city-tour-results-20261007/final-manifest.json` for exact scope and hashes. The final build has zero warnings/errors; pure Story/city wire213 and Adventure wire42 are also retained as separate validation.

The client accepts the explicit ten-task city catalog, eleven exact NPC visual entries, city inventory-v2 and source MainTask_New6B. It preserves the existing authenticated GameConnection, owner/generation/revision/token binding, source click gesture cancellation and retained original UI. Only GDP 0/0/10015 exposes equipment actions. Bag, jade and medicine retain original names/counts; unavailable actions are explained in the original item tip. No substitute item icon, Body, automatic level-up, 273 or274 is supplied.

`CityTourLiveAcceptance.tscn` runs a new full live harness against the normal production host. It registers a fresh account and character through retained controls, completes261–263, then264→266→268→269→270→271→272. Ground movement and NPC selection are actual engine mouse press/release inputs. No WASD or arrow movement, imported completed save, teleport, mocked reply or direct item/state mutation is used. Original dialogue/onboarding buttons use callbacks; bag/item actions use viewport pointer events. It checks at least23 ground route requests, intermediate saved movement revisions, exactly21 accepted Story mutations, original310EXP/200cash/level1 and four exact owned reward instances.

All seven city finish conditions are empty. The harness deliberately completes all seven before opening the city reward bag UI, proving that it need not open the garment bag, equip the jade or use the medicine. It then inspects each item in the original tip and checks that unsupported actions send no request.

The launcher starts an ephemeral host/private save. At the client's post-completion marker while still connected it stops the host, reads the durable task/item/adoption/receipt result, cold-starts a different process against that same private save and same port, and signals the still-rendered client. The client observes actual connection retirement, logs in again normally, and compares the exact Story state and movement position/session. The launcher checks the durable summary again and removes private credentials/save. Reports omit passwords, password hashes and opaque sessions.

`CityTourVisualEvidence` observes each added rendered actor and checks the proof attached to the bytes actually loaded by SourceModelLoader, model identity, native meshes, heading and current idle clip. For the guard it also checks the exact loaded3069 spear under `$youshou` with an identity attachment root. Screenshots cover all six actors, the source dialogue, owned inventory and cold relogin.

The guard's converted idle is stand_133; the original Unity export default is walk_21. Runtime idle/prop verification does not establish default-animation equivalence, and the three unmatched left-hand run tracks remain a stated conversion limitation. GS semantic association and contact positions are NEW; original Unity visual IDs are not GS spawn/template authority.

Run only after the coordinated build/run lease is granted:

```sh
python3 client/QA/run_city_tour_live.py --tools /absolute/verified/ADVENTURE_TOOLS.json --output /absolute/new/result-directory
```

The launcher requires an existing graphical display and fresh compiled binaries. It does not build, start a display, change security settings or run original GS/Lua. Source/binary/resource hashes must remain stable through the run. Final runtime, pixel review and hash closure are complete for this finite city scope. No external publication was performed.


## Final evidence and history

- `city-tour-results-20261007/build-r3.json` / `.log`: final UI corrections compiled;258 production/client source files unchanged during the build
- `city-tour-results-20261007/render-r3/runner-report.json`: full production host/client run, source/binary closure, private save readback and two different host PIDs
- `city-tour-results-20261007/render-r3/city-tour-live-report.json`:2028 assertions,130 requests,774 observed movement updates,21 mutations and29 captures
- `city-tour-results-20261007/render-r3/visual-review.json`: all29 PNGs inspected; readable×20 and single-line unavailable notices confirmed
- `tests/CityTourHost/results/20261007-r3/`:995 server/TCP assertions with857 scheduler ticks/16 routes;213 Story/city and42 movement-envelope assertions
- `tests/CityTour/results/20261007-r1/`:88 city module and99 original starter module assertions

The two earlier runs remain intact. r1 stopped on a harness assertion that read context-free State.CanFinish instead of the NPC-specific Menu task. r2 passed2014 numeric assertions but was rejected by pixel review because the long unavailable-action note overlapped the count row and the medicine stack count was unclear in its bag cell. r3 fixes those two display issues and repeats the entire fresh-account path and cold restart against the final DLL.

All eight original client patch base/proposed hashes matched at initial application; later finite-envelope, quantity presentation and QA changes are listed in `city-tour-client-checkpoint.json`. The frozen first-three-r2 candidate was not modified. The previous875-assertion UI probe belongs to that earlier frozen DLL and is not relabeled as a run on the city DLL.
