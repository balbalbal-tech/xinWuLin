# NEW recipe row arrow navigation — type compilation passed

Two client UI sources only. The existing two recipe buttons retain Tab/Enter and mouse selection. When a recipe button itself has focus, unmodified non-echo Up/Down selects the adjacent existing recipe and transfers focus. At the ends, the arrow is consumed without wrapping. No shortcut when focus is elsewhere.

The shared selection helper preserves existing mouse selection behavior: change recipe, increment view epoch, reset unsent quantity to one, lock quantity until the existing controller refreshes admitted offers. It does not start, cancel, refund, send or change eligibility. Existing behavior may stop a locally queued subsequent recipe intent; the current submitted item remains server-owned.

Each operation validates current retained panel/source panel, live visible button and exact recipe dictionary identity. Render setters use a captured view epoch to avoid continuing into a replacement panel or newer selection; focus is the last operation. No server, combat shared field, NPC or map source changed.

Base was read from the latest available Client compile inputs (crafting-render-lifetime source SHA 79a233fe); parent must verify current main before publication. Native keyboard/focus/layout remain pending. No runtime or SDK executed by this worker.

Independent source review identified same-panel render reentry without a view-epoch change. SelectCraftingRecipe now captures _craftingRenderGeneration and checks it after every quantity setter and before focus, so a synchronous newer ShowOrdinaryCrafting owns its refreshed controls. This corrected source is included in the joint compilation below.

Joint Client compilation: 2026-11-15T04:44:34.932324+00:00, 67.461 seconds, exit 0, 1665 sources / 1836 pinned inputs, INPUTS SHA256 295da76458eecd910211dd80fd224dbc69d30d348fb0120d3497e736186418dd, output SHA256 7d42e12299bf67d6d18fe1dcd2ebef6288e68aae180372633fe3d48fe0512400. Inputs unchanged, no remaining process group members. The union also contains independently packaged dummy renewal, NPC copy, and map reorder; none of those sources is included here. Output not executed; compilation does not establish native keyboard/focus or gameplay acceptance.
