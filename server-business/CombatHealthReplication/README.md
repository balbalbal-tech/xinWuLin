# NEW committed combat health replication

Production-only health rows/pages and bounded receiver, extracted from the earlier pure adapter study. No attack reducer, damage computation, killer claim, death producer or persistence authority is included. `CombatHealthProjection` accepts only a core snapshot matching its committed checkpoint, then emits seven ordered pages for the 210 pinned source monsters.

Global Genesis revision is 0; target revisions start at 1. The default PascalCase .NET JSON row array determines the full snapshot SHA; wire JSON uses the configured Web serializer. A client must assemble all pages and compare the full digest before replacing its prior view.

Current integration evidence: `new-world-combat-host-20261026/results/pure-tests.json` (49 real combined aggregate/Host component checks), exact genesis fixtures alongside. Actual Godot acceptance remains separate.
