# GS skill facts in the combat skill panel

The mobile combat skill detail view now shows static GS table fields for the six practice skills already present in its shortcut book. This closes an information gap in the panel; it does not add a cast, change learned-skill ownership, or tune gameplay.

## Pinned source and displayed fields

The source is `config/runtime-skill-sources/native/skills.txt`, the full original GS server table (not the Unity client export). The table is pinned to GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`, blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`, SHA-256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`.

| GS skill ID | Name | MaxLevel | `cost_gas_point` | `skill_cast_effect_time` | `skill_interrupt_rate` |
| --- | --- | ---: | ---: | ---: | ---: |
| 35 | 罗汉拳 | 7 | 1 | 3 | -55 |
| 36 | 迦叶腿 | 7 | 1 | 3 | -55 |
| 38 | 韦陀拳 | 9 | 2 | 2 | -55 |
| 39 | 文殊出云腿 | 9 | 2 | 2 | -55 |
| 41 | 大须弥掌 | 7 | 2 | 2 | -55 |
| 46 | 伏虎气功 | 7 | absent | absent | 25 |

The panel labels these as raw GS fields. An absent default attribute stays absent and is not displayed as zero. In particular, this feature does not infer time units or turn `skill_cast_effect_time` into an execution duration, cooldown, or damage rule. Current cast eligibility and results remain server-owned. Any practice-host tuning remains in its existing configuration and is visibly separate from this reference.

## Verification

`tests/MobileCombatGsSkillReference` compares all six compiled reference records against the current pinned TSV header, `MaxLevel`, and raw `DefaultAttrib1..4` fields. Client build checks the panel wiring. Godot layout and in-game visibility still require UI acceptance; this change is static reference display only.
