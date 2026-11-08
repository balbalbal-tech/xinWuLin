# NEW inventory weight summary

The existing read-only capacity panel now shows authoritative snapshot weight,
its maximum and remaining allowance, or an explicit full-weight message. Slot
capacity remains separate: 63 free cells can coexist with maximum weight.
Unknown/nonpositive limits, negative weight and inconsistent over-limit values
show `尚未核验`; no kilograms, automatic capacity changes or grant permission
are inferred.

The source of the displayed values is the existing CombatTestState. The server
projection copies Inventory.CurrentWeight and MaximumWeight, and
AdventurePlayerState.CurrentWeight includes both BagSlots and Equipment.Values.
Accordingly this UI labels total weight as including equipped items and never
adds equipment or stack weight a second time. The view remains tied to its
accepted snapshot and normal inventory redraw/reopen lifecycle, not a new live
server subscription. No protocol, inventory gate, item use or save behavior
changes.

## Verification

    dotnet run --project tests/CombatTestInventoryWeightSummary/CombatTestInventoryWeightSummary.csproj -p:UseSharedCompilation=false -m:1

On 2026-11-08, all **37 assertions passed**. They cover slot/page boundaries,
stack versus cell counts, equipped weight, invalid or missing weight, exact
limits and int.MaxValue boundaries, immutable snapshots, and no invented units
or permissions.

The Godot SDK component project compiled the entire modified capacity UI class,
the new production summary helper, the actual item gate, real Shared project,
and real Ui/SourceFonts/SourceIcons/AssetFile sources. There are no mock UI
classes or copied substitutes. The console test executes only the pure summary
logic; it neither constructs Godot nodes nor starts the engine.

The unchanged guard completed with exit 0 and no bounded failure in 8.53s.
Limits: 180 seconds, 2048 MiB group RSS, 1536 MiB process RSS and the unchanged
1152 MiB GC heap limit. Peak group RSS 699312 KiB; peak process RSS 536044 KiB.
No compiler warnings/errors were emitted. `git diff --check` passed.

The existing panel's automatic label sizing and viewport guard are retained,
but actual rendered layout, hover/input, full Client build, Main, Windows launch
and broad scene tests are **not verified** by this component result. The earlier
full-Client memory failure and frozen bulk-unequip candidate were not retried.
This branch follows the armor-description and refusal-explanation branches.

## Follow-up: bag versus equipped weight

The snapshot summary now separates bag and equipped weight after verifying all
per-item contributions exactly match the authoritative total. The explanatory
note says that unequipping into the bag does not reduce total weight, matching
the server's unchanged CurrentWeight calculation. No action is recommended or
automatically taken, and no item permission or capacity rule changes.

The calculation rejects negative weights and inconsistent totals. Each int × int
contribution fits long; contributions are compared against the remaining
server-total budget before accumulation, preventing aggregate overflow even
with extreme malformed values. A failed reconciliation shows only an unverified
distribution, retaining the separately labeled authoritative snapshot total.

The expanded **174 assertions passed** on 2026-11-08, including every 0–64 bag
occupancy with three equipped items, move-to-bag total preservation, stacks,
zeroes, contradictory totals, negative weights and maximum integer values.
The same full component source set compiled under the unchanged guard in 7.78s:
exit 0, no bounded failure, peak group RSS 680820 KiB and process RSS 529288 KiB.
The original limits and all full-Client/scene/rendering limitations above remain.

## Follow-up: compact/expanded interaction

The capacity panel now opens compactly with bag-cell and total-weight facts.
The player can click `展开` to inspect page occupancy and verified weight
breakdown, then `收起` to return. This is a mouse-only local disclosure control;
it does not take keyboard focus away from item navigation or issue any network,
sort, use, equip or unequip command. A recreated panel starts compactly rather
than inheriting a retired panel's state.

The actual Button callback rechecks current view identity, tree visibility and
whether item details cover the panel. A retired or covered callback cannot
change disclosure state. The button consumes mouse input. The existing viewport
and bottom-toolbar placement remain in use; expanded content that cannot fit
falls back to compact mode so its collapse button is not permanently hidden.
An extremely small viewport still hides the panel instead of overflowing.

The final full-component compile and **289 pure assertions passed** under the
unchanged guard: exit 0, no bounded failure, 3.76 seconds, peak group RSS 363148
KiB and process RSS 205780 KiB. New checks cover compact content, invalid input,
100 repeated toggles, covered/retired callback rejection, fresh-panel state,
overflow collapse and re-expansion. The earlier 285-check iteration also passed;
additional resize handling was then compiled and tested before this final result.

The test executes the production disclosure state and text projection, not
native mouse clicks or Godot layout. The entire actual UI class and its real
dependencies compile, but button hit-testing, displayed pixels, viewport resize
and click propagation have **not** been exercised in a running scene. No frozen
full-scene operation or full-Client memory-failing build was retried.
