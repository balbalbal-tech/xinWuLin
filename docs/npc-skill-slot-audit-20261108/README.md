# NPC skill slots: source anomalies versus executable behavior

Read-only audit of baseline `b40e2c87871573553ad2340f415fc12a3b67d7a2`.
This change adds only an offline Python audit, its tests and this evidence. No
configuration, C# source, skill admission, AI rules or game saves are changed.

## Findings and current implementation

The six overflowing source weights are **not a newly discovered truncation bug**.
The existing [selection recovery](../source-monster-skill-selection/README.md)
already models the original storage and signed actor assignment correctly:

- NPC loader stores ID/level as WORD and chance as BYTE, defaulting blank cells to
  zero. See `template-slot-producer.asm` in that evidence directory.
- Actor assignment checks stored ID or level for zero at `5adc0a` / `5adc22` and
  clears all three actor fields when either is zero. Otherwise it calls skill
  registration and then sign-extends ID/level WORDs and chance BYTE at
  `5adcd5`, `5add00`, `5add29`. See `actor-slot-copy.asm`.
- Lines 3633–3635 slot 2: raw 2108 -> BYTE 60 -> signed actor weight 60.
- Lines 3942, 3943 and 3950 slot 3: raw 500 -> BYTE 244 -> signed actor weight -12.
- `SourceMonsterSkillSelectionProjection` preserves these separate views. It
  does not clamp, reinterpret the field as a percentage, or enable live AI.

The original selector `58b442` sums all four signed weights. A nonpositive sum
returns -1 with zero ID/level and no random call. Otherwise each attempted slot
gets a fresh `rand` call, signed remainder against the unchanged total, and a
strict weight > remainder comparison. It does not skip zero/negative slots.
All failures select the earliest largest weight. This is not ordinary weighted
roulette. Current `SourceMonsterSkillSelectionPolicy` implements this conditional
leaf and defaults to `ActorStateUnavailable`; all results are `RuntimeEnabled=false`.
This audit does not create a random generator or infer original probabilities.

### Level mismatch is not permission to clamp or cast

108 source slots request a level above the skill master `MaxLevel`:

- 103 slots: 1366 冲锋, requested 12 versus master 1.
- One each: 2063 Npc用残云剑罡 7/1; 70 暴雨梨花针 10/7;
  73 满天花雨 10/7; 136 炙阳剑气 17/7; 140 太乙三清剑 17/7.

Four further positive-ID slots have blank levels and therefore clear at actor
assignment. The zero-level and overflowing-weight observations were already
covered by earlier selection work; this audit reproduces rather than supersedes
that evidence. The 108 cross-master level mismatches are a concrete checklist for
future registration/cache tracing, not 108 proven runtime bugs.

The assignment and selection leaves do **not** compare master `MaxLevel`. The
later mode-0 skill-manager lookup does check a level boundary:

- `6c0493` requires a positive resolved manager index.
- `6c04a3` requires a positive requested level.
- `6c04d2..6c04d8` reads manager-record **+0x30** and requires it >= requested level.
  This is followed by cache/object initialization and can still return null.

See [selected-skill-lookup.asm](../source-monster-skill-caller/selected-skill-lookup.asm)
and [caller analysis](../source-monster-skill-caller/README.md). The native current
pair and selected pair are also distinct: a failed setter is not automatically
successful, and range queries use the current pair.

`server/GS/NativeSkill701/Recovered_Skill701ManagerInputs.cs` separately restores
the table's MaxLevel read with default 20 into +0x2c, then MaxExpandLevel with the
previous value as default into **+0x30** (`6bf259`, `6bf2a8`). The audited master
header has no MaxExpandLevel column. Under that recovered loader and unchanged
row assumptions, +0x30 takes MaxLevel's value. This is **conditional evidence**:
we did not observe a live native manager or prove all six IDs' registration,
cache, script initialization and later mutation paths. Replacing the mode-0 gate
with unconditional master existence or silently reducing 12 to 1 is unsupported.

### Concrete remaining execution gap

`server/GS/NpcFreshConstruction/Recovered_HeldOriginalSkill701.cs` explicitly
admits only the canonical first slot `(701,2,100)` and three empty slots. Its
actual owned cache/registration and effective-level handling are a separate
bounded path, not generic support for the anomalous templates. The method also
keeps AI level 2 separate from effective slot byte FF; broadening by copying one
value over the other would lose original semantics.

Thus the data projection is already present, while general original-template
installation, live selector ownership and per-skill level/cache execution are
not demonstrated by this audit. NEW gameplay implementations elsewhere are not
evidence that these original paths have been recovered. No runtime expansion is
made here.

## Recomputed evidence

`report.json` includes exact input hashes, all anomalous source lines and raw
cells. 4,952 rows / 19,808 slots reproduce the prior 6,085 matching, 13,704
nonpositive and 19 missing-ID reference counts and exact missing-record ordering.
All 2,895 master IDs are unique.

The conditional full actor projection reproduces the previously published hash
`7aa8b19882aa98046214e6112b16f18a77144e98573505fcba20c33c4080bcb3`:
6,100 copied / 13,708 cleared slots; three negative weights; 3,126 positive and
1,826 nonpositive row totals. This does not claim those rows were loaded as live
actors. The earlier independent Python selector audit was also rerun against its
committed C# result and passed; the C# suite itself was not rerun.

419 matched slots have raw weight zero, and physical line 1608 repeats skill 918
in slots 1 and 4. Keep slot order and multiplicity. Neither fact alone establishes
whether a live AI eventually casts a skill.

## Reproduce and verification boundary

From repository root:

```sh
PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s tools/npc-skill-slot-audit -v
python3 tools/npc-skill-slot-audit/audit.py . /tmp/npc-skill-slot-report.json
python3 tools/source-monster-skill-selection-check/audit_source.py \
  server-business/Online/CombatTestMap/Resources/npcs.original.txt \
  docs/source-monster-skill-selection/configuration-check-result.json
```

13 focused Python tests and eight corpus cross-checks passed. The new script
refuses an output path inside the audited repository. Source evidence was read,
not re-disassembled from a newly retrieved ELF. No original binary, production
C# importer, Host, client, Windows, gameplay or GitHub CI test was executed for
this documentation-only addition. No runtime defect is claimed fixed.
