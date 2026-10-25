# NPC template → skill master references

`configuration.ReadTemplateSkills(sourceRowId)` uses the strict imported NPC configuration and existing behavior/raw-field reader. Four ordered slots retain the exact ID, level and 几率 cells and source keys. Each slot has separate declared-integer and native-stored-ID joins through the existing `SourceSkillConfiguration.Current`, never the cast/admission catalog. Candidate provenance includes full 61-column master cells, row line/hash, headers and the authenticated coverage's source repository/revision/path/hash. The source revision must match the NPC view.

No skill is enabled. Master presence is not ownership, a callable stage, target validation, level support or AI eligibility. Raw 几率 is not converted to probability or assigned a denominator/unit. Repeated slots remain separate. Missing IDs remain explicit. The existing master loader rejects duplicate master IDs rather than silently choosing a row; no alternative winner policy is introduced.

## Native producer and format

The pinned 54-column NPC header explicitly declares one-based columns 26–37 as four triples: 技能N编号, 技能N等级, 技能N几率. Loader [0x5f6eec,0x5f7db2) calls KTabFile open with mode0; loop [0x5f76a8,0x5f77cf) iterates N=0..3 and reads columns 26+3N,27+3N,28+3N with integer default0. It stores IDs as WORDs at template+0x80+2N, levels as WORDs at +0x88+2N, and raw 几率 as BYTEs at +0x90+N. These are storage widths, not signedness claims about later AI consumers.

KTabFile vtable address point0x1c269b0, slot+0x50 resolves to getter0xf5afd8. It requests32 bytes from cell-copy helper0xf5b6f0. Empty cells return−1 and the getter writes the supplied default0; nonempty successful copies feed imported atoi. At most31 source bytes survive the NUL terminator. The NPC loader ignores return status and consumes the written integer. Attached static spans cover open/allocation/vptr/getter/copy and the four-slot producer; original binaries were not executed.

The reusable integer projection implements this bounded ASCII/no-NUL/int32 atoi subset, preserving whitespace/sign/prefix and zero for no digits. New projection fence: full raw text≤4096 bytes and parsed prefix representable in int32. Unsupported text retains its field and has no integer/stored value. This is a safety boundary, not an original GS rejection rule. Full raw cells remain unchanged; copied text is separate. Native-width joins are explicitly separate, never silently substituted for declared-integer joins: synthetic66237 is missing as declared but narrows to701.

## Actual source findings

Pinned 无赖 physical NPC line48 has ID701, level2, raw 几率100; skill master701 is line663, NPC近外功攻击, raw row SHA256066755f52e03d328c9d2c387f9c74b2381b4715e79350eea465e7867e8a5a733. Its master MaxLevel20 does not authorize execution.

All4,952 imported-width source rows (including the descriptive second line) produce19,808 slots:6,085 unique master matches,13,704 zero/nonpositive IDs,19 missing positive IDs. None of the pinned IDs changes under WORD narrowing. Missing rows/IDs are attached, not repaired or guessed.

The boss/behavior inspection is separate: the current authenticated referenced-content index contains59 boss INIs and no behavior-script files. 武松.ini explicitly declares Spring SkillId711/623/624/622 with levels1/4/2/4. Its source hash/path and full NPC headers are in source-inspection.json. Those boss fields are NOT wired by this module: native boss producer/defaults/eligibility remain untraced. Column53 behavior references are retained in the original behavior view, but their contents are unavailable in this index; no invented behavior columns or joins were added.

## Verification

Actual bounded Host compilation against existing built dependencies, no stubs: zero warnings/errors. Checker reads the exact pinned npcs.original.txt, constructs lexical source views, queries the authenticated embedded skill master and checks all slots plus parser/narrowing/header boundaries. It does not call imported-bundle Load or run gameplay/native binaries. Run tools/source-monster-skill-reference-check after building Host, passing npcs.original.txt. Configuration-check-result.json records counts and unresolved IDs.
