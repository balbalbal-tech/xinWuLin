# Ordinary261–278 rendered acceptance

The town host input passed a fresh build and 3,712 real TCP assertions for
both ordinary character branches, including post-compaction team-history
integrity checks. The UI input adds corrected inventory cash text, timed
reward notices, and white text/depth checks. Its separate R4 client build
passed; final male/female rendered acceptance was still pending at assembly.
This cumulative source candidate has not been built or run. Input checkpoint
results do not establish combined-candidate acceptance.

These files were newly reconstructed after the prior workspace was replaced.
The original source/resource hashes were verified again. Lost private accounts,
logs and screenshots were not recreated or counted as fresh evidence.

## Build and run

Build host and client using .NET8 and Godot4.6.3. Configure the executable, native
bridge and maps paths in reconstructed-tools.json for your machine. Use a fresh
output directory and an existing graphical terminal from the project root:

```sh
python3 tests/StarterTownClient/run_live.py \
  --tools tests/StarterTownClient/reconstructed-tools.json \
  --output validation/town-render-male-fresh \
  --lease-granted
```

The required --lease-granted flag acknowledges a standalone live run. Ensure no
other game or build process is using the same project/display. Add --female and
a different output directory for the female265/267 branch. The runner uses the
existing display and prebuilt binaries; it never compiles, provisions a display
or records video. Supplied launch scripts use this recovered Linux workspace's
paths; adjust them or use the explicit command above elsewhere.

## Scenario and stopping condition

1. Register and create an ordinary new player through the retained original
   UI. Follow actual261–272, equip the owned source bracer, complete273 with nine
   server-admitted hits and three deaths, and confirm390EXP/700cash/four items.
2. At 武师 accept274, record explicit Unknown7001/7002 omissions, and require
   finish to stay unavailable. Close and reopen the menu and reject the retired
   teacher callback in both contexts. Click `StarterTeacherOther` and observe3378=1
   with no tuition/skill grant; finish the original page for80EXP and reset3378.
3. Walk with real engine ground clicks to the original restaurant/escort
   actors. Check source identities and exact original275/276 dialogue pages,
   including11 restaurant and6 escort finish pages. Commit with real pointer
   and source-panel wheel input; verify160EXP/50cash per task.
4. Accept277 and walk to 野叟. Verify no finish permission without membership;
   create a server-owned one-person team. Open the original finish dialogue,
   use 返回, retain the team controls, and reject the retired Continue callback.
5. Close via the retained 离开 control and reject its retired team callback.
   Walk to the city guard and back, verify unchanged team identity in fresh
   contact, disband and remove277 finish permission, then recreate with a new
   team identity and finish277 for160EXP without cash.
6. Accept278, observe its source statistic, walk to the actual 物品保管人,
   compare source identity/dialogue, and finish. Require1110EXP/850cash, level1,
   16 completed tasks, and unchanged four-item ownership/slot2 equipment.
7. Cold-restart the real production host on its private save and log in again.
   Compare exact story/team/inventory state and saved position with a fresh
   movement session. Open the storage menu again and reject the pre-disconnect
   team callback against the new authentication/context.

All32 town acceptance/finish pages are compared to the SHA-pinned source
contract in original order, with source placeholders substituted. Every town
page is captured as a PNG. Every page advance invokes the retired prior-page
callback and requires no extra advance or commit. Final accounting requires37
story mutations:16 accepts,16 finishes,1 equip,1 teacher event,2 creates and
1 disband. The saved277 receipt must carry the actual solo-team snapshot.

Complete only when rendered and runner reports both say `success: true`, cold
reload matches, and final source/binary/resource hashes match the opening
snapshots. Inspect the actual NPC/dialogue/team/cold-relogin PNGs before claiming
visual acceptance. The client deadline is40 minutes, and ephemeral save files
are removed on every exit. Fresh account secrets are not included in reports.

## Files and boundaries

- Scene: `client/QA/StarterTownLiveAcceptance.tscn`
- Controller scenario: `client/QA/StarterTownControllerLiveAcceptance.cs`
- Read-only model observer: `client/QA/StarterTownViewAcceptance.cs`
- Runner: `tests/StarterTownClient/run_live.py`
- Evidence: `starter-town-live-report.json`, `town-events.json`,
  `training-server-replies.json`, `runner-report.json` and PNGs
- Town contract SHA256:
  `86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a`

The host must expose TeacherOther/TeamCreate/TeamDisband and the retained UI
controls. The render-epoch guard rejects retired Continue/Back callbacks; the
scenario verifies that boundary and checks actual visible 铜钱 reward labels.

No player fixture import, mature skill QA profile, synthetic packet, direct
position/reward mutation, directional-key travel, or original GS execution is
used. Teacher AntiEnthrallment=0, Unknown7001/7002 omissions, owned solo team and
GS-role-to-Unity-actor mapping are explicit NEW choices. Original spawn/template
equivalence, tuition/skill20, general teams,279+ and human mouse acceptance are
not established by this scenario.

## Narrow UI follow-up in this candidate

The prior male gameplay pass and its copper-occlusion pixel finding remain
frozen in `candidate-starter-town-274-278-rebuilt-20261007`. This candidate needs
a new build and new runtime evidence. No previous result directory is reused.
`launch-both.sh` dispatches only the male run; the female launcher must be run
separately, after the male process exits.

The actual reward check now requires `AdventureTransientNoticeText` inside the
original `Assets/Resources/PromptBubblingBox.prefab` view, full text fit, original
Bg padding20/4, viewport containment, mouse-ignore controls and no intersection
with active NPC choices. It captures the unobscured source notice instead of
accepting mere `IsVisibleInTree` as sufficient evidence. The original notice and
bag JSON assets are hashed before and after the run.

At task263 it waits for real eight-second expiry and checks that the same NPC
menu/token/revision remains owned. At273 it leaves through the actual existing
controller intent while the committed500-copper notice is active, reselects the
same actor, and compares exact persisted story/position and a fresh movement
session. After278 the active reward notice must clear on cold host disconnect
and stay absent after relogin; final logout is checked as well.

Every ordinary inventory opening verifies the original dollar row's named
`StarterCashUnit` reads `铜钱：`, the adjacent original `$dollarTxt` equals actual
server Cash, and that row has no `金币` prefix. Final and cold bags require850.

Status: QA preparation only. Compilation, geometry, expiry, rendering and full
male/female runtime results are pending the serial leases.
