# Source-locked wanted-killer population catalog

GS source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

This managed component loads **configuration and explicit source spawn arguments**, not effective combat actors. It does not execute the original GS or Lua scripts, parse NPC column16, consult worlddb, create world entities, or set missing HP/attack/defense to zero.

## Accepted files

All bundled `Sources/` files retain verified original GBK/CRLF bytes. `Load` checks Git blob identity before strict decoding/parsing. It also checks `killer_head.lua` as the provenance of derived selection and spawn-argument rules; it never executes that file.

| Original path | Git blob |
|---|---|
| settings/task/killer/killer_mode.txt | e75ce797eb2c4661eb28d4399b249fa1185c6a7f |
| settings/task/killer/killer_pos.txt | 9209288c1d3691be6eb1de6fce4ba900ff6f331d |
| settings/task/killer/pos_trigger_id.txt | 30a62d912c5973bedfefac05d428eaa75fc264c2 |
| script/task/killer/killer_head.lua | 73c78e45d109f23fcbf3ab2aefc93d07f7d77e9e |

Browse the pinned source at https://github.com/balbalbal-tech/gs/tree/5988037fa7f800370581c30c23d3b12a37655a9c .

## Meaning and boundaries

- Source rows:36 template configurations,329 positions,44 map-trigger mappings. Records preserve physical source line and order
- `selectLevelArea` (head118–130) maps values below10 to10 and values above70 to70. This is selection logic, not quest admission. The capture-officer script separately checks level>=70
- Template candidates match the selected bucket (head134–150). At70 the four IDs1036–1039 map to杀手70–73. A name suffix is not proven actor level
- Position candidates include **all lower/equal buckets** (head168–195), not just the current bucket. Bucket10 has no position; the loader preserves that fact
- `pos_trigger_id.txt` column `PosID` joins position **MapID**, not killer position ID
- `ResolveSelection` requires caller-selected IDs. It never invents a random draw, chooses first candidates by default, generates names, or creates an actor
- `WorldX/Y` and `MapX/Y` remain source columns. No Godot/world-unit transformation, navigation, attack range, or passability is implied
- Raw CreateNpc trailing arguments `-1,1,1,450` follow head250; they are not relabelled as level/camp/AI without evidence
- Head252–266 separately orders lifetime, script binding, trigger removal and owner task assignment. This catalog does not replace that ordered business chain
- `Parse` is an internal negative-test seam. Production callers must use `Load` for source identity checking

## Required unknowns

Effective current/max HP, attacks, defenses, hit/dodge, Series, actor kind/level/camp and special states are not supplied by these tables. Attack admission, coordinate/impact semantics, native death ownership/lifecycle and display/model binding are also incomplete. `CanCreateCombatActor` therefore remains false and `RequireCombatEvidence` throws. This explicitly blocks turning a valid template name into an invented playable combat actor.

The accepted module is a population **catalog**, not an attributes initializer, runtime spawning implementation, or completed formal-monster combat loop. Its API should only be extended when additional source evidence supplies the missing behavior.

## Verification

`MonsterConfigurationChecks.Run(repositoryRoot)` loads the actual source bytes and checks counts, bucket boundaries, candidate order, lower-level positions, exact source coordinates, source row numbers, trigger join, immutable output, missing combat evidence and malformed/duplicate/tampered input rejection. Negative fixtures are NEW parser tests, not original GS executions. The integration lead registers and runs this in the serialized aggregate test workflow.

## Reused prefix evidence does not fill the attribute gap

The already-published `docs/gs-foundation/template-twelve-integers/README.md` was reviewed read-only. It establishes twelve source-column/template-offset/store-width observations, leaving275 of364 represented template bytes unknown, and explicitly does not close final template application or actor readiness. It does not provide this candidate's effective combat attributes. No new NPC-table or column16/parser analysis was performed to fill that gap.
