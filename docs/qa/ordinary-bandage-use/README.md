# NEW crafted bandage use

## Scope
A manually selected, already crafted recipe2 singleton in the player's bag restores `min(20, MaxHp - Hp)` only when positive. This instantaneous NEW rule is not a reconstruction of the original `per8f` timer. It requires no warehouse279 permission. A legitimate item crafted before faction admission remains usable by the same ordinary character after admission and travel. No item, injury, money or experience is manufactured.

The same private full-root transaction removes the exact live item/bag cell, changes HP, advances player/actor clocks and appends its own receipt. Completed recipe2 ownership remains live XOR discard XOR use. Common HP history replays damage and healing at exact historical cuts; existing snapshots and receipt families are retained. Sparse inventory evidence is not generalized: this feature does not make an arbitrary empty cell a valid move target. Actual root/actor capacity and remaining-action revision reservations remain enforced.

Unknown writes preserve the original nonce and command and retire the captured connection. Following manual login, Check can only resolve that original intent. A rejected Check does not establish that the original Use failed. There is no automatic repeat Use. The separate HUD entry uses the ordinary owner/session, not the crafting or Quanzhou warehouse gate.

## Verification
All 28 final production source hashes are present in the corresponding frozen Shared, Online and Client type graphs. Independent reviews covered item conservation, HP history/cuts, clock collisions, Host identity, UI/controller reentry and healing projection.

- Shared: `af99ce14`, 292 sources / 459 pins; 2026-11-15 09:16:59.976041 UTC, 9.760s; csc0, one existing informational diagnostic; output `0dceae01`.
- Online: `fe099795`, 987 sources / 1243 pins; 2026-11-15 09:26:26.058271 UTC, 33.136s; csc0, two existing informational diagnostics; output `e23c4157`. An earlier compile found a type/property name collision; the final source uses the fully qualified type name.
- Client: `7d595db1`, 1684 sources / 1857 pins; 2026-11-15 09:27:34.334431 UTC, 59.545s; csc0, twelve existing informational diagnostics, no warnings/errors; output `862030d3`.
- Health-only pure: `bad4c998`, 176 pins; 09:25:11.227020 UTC, 1.132s; compile/check0, 8 cases. Real helper and receipt models with explicit outer substitutes, not item ownership, idle-cut or full-root verification.
- Healing projection pure: `ac612`, 175 pins; 09:25:59.663721 UTC, 1.135s; compile/check0, 36 cases (28 retained + 8 healing). Actual DTO/WireJson and production envelope with explicit ObjectBoundary, not a Host transaction.

Completed stages had stable inputs and no remaining process-group members. Application DLLs were not executed. No actual Store/save, network session, native UI or gameplay acceptance was run; type compilation and pure checks do not prove those outcomes. The two small check source pairs are included without copied production sources, DLLs or full build logs.
