# NEW read-only recipe and product explanation

Baseline `b3305c77`, UI blob `e0c49a8e02de8482988092315673cbfb05118b3b`.
This adds one complete description to existing `OrdinaryCraftingText`, used by
the make-button and energy-bar tooltips. It does not enable the product preview
button, add a request, change crafting eligibility, or alter batch processing.

The description is available only when the controller supplies `fresh`, no
crafting request is busy, and the existing **complete** `OrdinaryCraftingQueue.Known`
policy/recipe comparison passes. Null, pending/stale/unconfirmed or unknown
contracts receive a no-old-values placeholder. Shown numeric fields come from
that runtime recipe, not a new source-table read: required/known level, stamina,
experience, current duration, source MakeTime, output weight and source maximum
stack. The current 3000 milliseconds are NEW policy, source MakeTime 54 has an
unknown unit, source stack 999 is not current stacking support. The current NEW
policy produces separate single items. The contract contains no material list;
no list is invented. This supplements, not replaces, existing queue/receipt text.

## Source evidence

At the fixed baseline:
- `shared/OrdinaryCraftingProtocol.cs`: `87df9dbcaa6aad99a120392b930bc4ad42edfd82`.
- `client/Business/OrdinaryCraftingQueue.cs`: `cf8cc291c282cf12bede1d2f1025ec28245ed10c`.
- `server-business/Online/OrdinaryCrafting/OrdinaryCraftingCatalog.cs`:
  `646b8dee113957fd7c9cffd74cd1e07c5713d9d2`.
- Catalog checks recipe.txt line 2, source SHA256
  `fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812`:
  MakeTime=54, Stuff1..4Num/ToolNum empty and NeedMore=0. It also checks usable.txt
  line 40 (weight=0, source maximum stack=999, level=1). These source checks
  explain the bounded adapter; they do not imply all original production,
  materials, food effects or stacking systems have been restored.

## Validation, 2026-11-14 UTC

174 frozen inputs; full changed UI partial plus exact protocol/queue sources
compiled against official GodotSharp 4.6.3 and .NET 8 reference assemblies with
explicit outer facades. Exit 0. Four warnings: three CS0649 unassigned facade
fields and the existing CS0067 open-request event unused by this narrow graph.

A separate controlled executable used the exact production formatter (only
private-to-internal access changed in its minimal shell), exact protocol and
actual Queue.Known, with only the Versioned base supplied as a seam. Six cases
passed: admitted recipe; busy; not fresh; null; changed recipe field; unknown
policy. Controlled compile/run both 0, no diagnostics. `Program.cs` is the small
harness, not a duplicate formatter or identity gate.

Direct csc `/noconfig`; 20/15/10-second stage limits, 45-second total, 512 MiB
heap. Completed in 1.661 seconds; leaders reaped and process groups empty.
No Godot API artifact was run. This is not a full client build, native tooltip
layout/hover acceptance, or a live server test. Those remain for integrated QA.
