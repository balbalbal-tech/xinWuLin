# Ordinary skill child-stage hit notice

The client currently displays a confirmed ordinary active-skill hit using only the root skill name, even when the admitted damage event came from a dispatched child stage. The live `Damage` event is already admitted by `ActiveSkillEventReceipts` before this notice is constructed; this change does not alter admission, damage, stage dispatch, or effect playback.

The pinned original GS table is `docs/active-skill/gs35-source/original/settings/skill/skills.txt` at GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Its rows name GS35 `罗汉拳`, 177 `罗汉拳(子)`, and 178 `罗汉拳(招)`; GS36 `迦叶腿`, 179 `迦叶腿(子)`, and 180 `迦叶腿(招)`. The same rows establish the child relationships: 35 points to 177 and 177 lists 178 as `SubSkill1ID`; 36 points to 179 and 179 lists 180 as `SubSkill1ID`.

The notification now uses the verified GS child name for those four stage IDs. An unrecognized stage stays visible as `GS技能<ID>`; the client does not guess a localized name. This is a UI label over the existing NEW host receipt contract, not a claim that the original client displayed these exact notices or that all original GS skill behavior has been restored. The independent notice-rule test covers root labels, all four sourced children, and the unknown-ID fallback. Godot in-game appearance remains for user acceptance.
