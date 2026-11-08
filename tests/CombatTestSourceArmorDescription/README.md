# Original descriptions for the four admitted non-weapon items

The existing item-description entry now includes the pinned original GS column
20 text for 蓝鲸皮甲, 伏魔金刚之战意装, 伏魔金刚之战意头盔 and 墨玉玉佩. It requires an exact
name, tuple, source SHA, slot, quantity of one, equipment genre and non-weapon
marker. Unknown or mismatched items return no source text. This is a read-only
presentation addition, not a new grant, eligibility rule, stat bonus or inventory
operation. The original shoe-table line calls 战意装 a 法裤; that wording is kept
verbatim rather than rewritten, and the existing NEW slot mapping is unchanged.

Both modified/new production helpers are linked directly into the standalone
.NET 8 project, which references the real Shared project. All 122 assertions
passed, covering the four new items, every existing 20 admitted weapon texts,
bag/equipped equivalence, input immutability and source-identity mismatches.

    dotnet run --project tests/CombatTestSourceArmorDescription/CombatTestSourceArmorDescription.csproj -p:UseSharedCompilation=false -m:1
    python3 tests/CombatTestSourceArmorDescription/verify_source.py

On 2026-11-08 the compile/run completed under the unchanged existing guard in
7.78 seconds with exit 0 and no compiler warnings/errors. Limits were 180s,
2048 MiB group RSS, 1536 MiB process RSS and the guard's unchanged derived
1152 MiB GC heap ceiling. Peak group RSS was 679188 KiB, peak process RSS 525792
KiB. No guard failure occurred. The source check separately passed all four
exact source rows, slot mappings, original byte lengths, SHA256 and Git blob
identities. `git diff --check` passed.

No UI implementation changed. Full Client compilation, Godot/Main/pixel checks,
Windows launch, live item transactions and the broad scene suite were not run.
The successful linked-helper compile is not presented as full-client or live
UI acceptance. No protected operation was retried or limit relaxed.
