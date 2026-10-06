# Wanted-killer scripted rewards

Source commit: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.
This module is a pure, source-derived reward-suffix projection. It does not run GS,
create a combat target, dispatch deaths, settle inventory, or prove native behavior.
It is separate from the NEW training path and the existing fish task149 replay.

## Accepted source control flow

- `script/task/killer/killer_fight.lua:28–35`: task1100 must equal1 and task1105
  must equal the passed NPC index. In this supplied player context, set1100=2,
  call `ModifyExp(level*level*12)`, send the exact experience message and TaskTip,
  then remove timer custom ID500. Source runtime attribution of that context is
  unknown; matching the stored NPC index does not establish who killed the NPC.
- Lines37–55: a1..100 draw<=30 takes the special branch. The next1..100 draw
  tests<=100 and therefore always creates companions. The commented80% is not
  executable authority. The alternative AddItem(2,1,195,1,1) is unreachable.
- The companion count was already drawn3..5 before the guarded suffix. Helper
  selection and other preceding random calls are outside this projection. A host
  needs the real companion template, map/position, CreateNpc returned count and
  indices, then must bind `killer_par_fight.lua` and lifetime600 to returned NPCs.
  `RequiresCompanionSpawn` is an unresolved application requirement, not success.
- Lines56–75: GetLevel is read again AFTER ModifyExp; the post-experience level
  can differ from the level used to calculate experience. The Context explicitly
  carries both values; the host cannot assume no level-up. An independent1..100 draw<=10 selects a spirit-stone level:
  player<=30:1; <=40:1..2; <=50:1..3; <=60:1..4; <=80:1..5;
  <=100:2..5. Above100 the source leaves the local level0.
- `script/lib/lingshi_head.lua:7,25–27`: `lspf_AddLingShiInBottle(level,1)`
  performs `SetTask(2321+level-1,GetTask(2321+level-1)+1)`. This is a task counter,
  not an inventory item. The source still writes task2320 at stone level0 and
  suppresses the success message. The projection preserves this edge explicitly.

## Host contract and remaining limits

`PlanGuardedRewardSuffix` receives trusted pre/post-experience values, an explicitly bounded random
source, and explicit task-state reads. It never defaults missing task counters.
The source experience expression calls GetLevel twice before ModifyExp; this pure
projection assumes both return PlayerLevel. A live adapter must preserve both
reads and their possible errors, then make the later post-experience read. The
projection eagerly obtains its supplied draws/state while creating descriptions;
it must never be used to pre-read or pre-consume a live script's later inputs.
Level1..10000, name length1..256, checked integer arithmetic and invalid-draw
rejection are NEW projection-domain validation, not inferred GS limits.

Effects are descriptions of calls, not proof of their successful application.
Native ModifyExp caps/level-ups, death ownership/party rules, lifecycle, RNG engine,
SetTask widths, companion creation outcomes, error handling and persistence remain
unproved. The host must supply owner/generation/death receipt checks and durable
replay protection before mutation. No network command may trust a client-supplied
death or grant. No full OnDeath success, atomic transaction or original loot parity
is claimed. A planner exception applies nothing because the planner never mutates.
This does not assert rollback semantics of the original script's observable prefix.

## Turn-in reward investigation (not implemented)

`killer_head.lua:397–410` checks `gf_Judge_Room_Weight(1,100,"")`. Failure returns0;
success grants Money20000 and reputation10 before `tAllAward[17]:giveClause()`.
The calculated level-squared-times80 experience call is commented out.
The caller `捕头.lua:195–217` does not check the return0 before resetting/completing
the task, incrementing daily completion/points and deleting its quest item.

`globalfunctions.lua:300–308` checks free item room and max-minus-current weight,
with a Talk on failure. Its Money branch calls Earn. `server_allaward.lua` table17
contains weights4400/4000/1000/100/500 for GDP2,2,8;2,2,7;1,0,32;2,1,1009;2,1,195.
`clause2.lua` ClauseRandom sums weights rather than consulting table.maxRand.
`clause3.lua` aliases Clause2 then overrides giveItem; after gf_AddItemEx it reads
missing Item[5] and tests `nil ~= ""`, calling `SetTask(tonumber(nil),0)` for these
rows. Native handling is unknown and must not be silently skipped. Inventory
native returns/side effects and complete Include loading also remain unresolved.
Thus this investigation does not unlock a falsely successful full turn-in award.

## Provenance

Fixed Git blob identities (original bytes reconstructed from connector text and verified):

- killer_fight.lua reported blob `ce6fb2c4e7acdd699e18394f4765fe70c68ebb47`
- lingshi_head.lua reported blob `132d8fd3609336d68d2b97a3a5dd31e34c0f6f34`
- globalfunctions.lua reported blob `ad7881bad03bc7b8a2d4af627899b694ca70f7f6`
- clause3.lua reported blob `5fe39e3c9f22edf328b21359485a59ec722bb522`
- clause2.lua reported blob `43d839e2f6562a2a6c8954633c6a4f5bf1632a36`
- server_allaward.lua reported blob `1d2efa4432b4b227cab9c58aeaeeff048a137daa`

The initial UTF8 lingshi representation did not match the original blob. Re-encoding
as GBK with original CRLF restored the exact reported Git blob. All seven extension
files, including mem.lua and hash_callback.lua, now have verified originals and
SHA256 values in the analysis evidence manifest. globalfunctions.lua required
GB18030 mappings for two private-use characters and exact trailing whitespace;
its reconstructed123837-byte original matches the reported Git blob.
The C# messages remain an explicit decoded-text projection, not a claim that a
UTF8 client transport reproduces the original GS message byte encoding.

The inspected object path is direct: table17 is a plain literal with a giveClause
function reference; ClauseRandom.giveClause passes its chosen raw row to
Clause2.giveClause, which resolves the current Clause2:giveItem. Clause3=Clause2
aliases that table and overwrites giveItem. No preprocess/new/defaulting occurs
on this direct path. mem.lua's inherit only copies class members; hash_callback.lua
only defines callback helpers and installs no table defaults. This establishes the
missing Item[5] on that bounded load/call path, not a repo-wide claim that no later
Include can redefine the global Clause2 object or mutate the reward table.

`ScriptedRewardChecks.Run()` exercises order, task-context rejection, exact suffix
draw consumption, all100 inner special draws, stone chance/level bucket boundaries,
level0 helper behavior, a30→31 post-experience level change, missing state, overflow and invalid draw rejection. These
pure checks cannot certify combat, native API outcomes or durable reward delivery.
