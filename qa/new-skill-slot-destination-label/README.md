# Skill destination slot labels

One production source: client/UI/GameUi.CombatTestSlotManager.cs.
Base: 9da5a26a395a080b3d6835ad34693de78d163d32.

The destination dropdown now shows the same locally held binding name/level or unbound state as the source dropdown. Long labels are capped at 32 text elements, preserving combined characters; the item tooltip retains the full value. Refresh updates text/tooltip only: no Select, item-ID, transfer predicate, request, protocol or permission changes. Existing role/panel epoch and binding revision checks remain unchanged.

Source review: labels read each binding/skill once in the existing loop; no network query added. Old/unavailable owner handling remains the existing panel/skill gate. A local refresh does not claim server acceptance or original-game equipment persistence.

Validation: a complete actual Client type graph based on published 9be91900 plus this independent slot-label candidate and the independent post-install map-timeout candidate compiled successfully on 2026-11-14 at 23:23:28.957380 UTC (64.739814755 seconds). It contained 1,633 C# inputs, the actual official Godot generator and real project references. Exit 0; zero warnings/errors and 12 existing CS9258 informational diagnostics. All 1,807 pinned inputs were unchanged; compiler leader reaped, process group empty. Output was not executed.

Input-manifest SHA256: 21799c59ed46eb43208401117620566fbc1fdafcc8af11484c34dd61649b5898. Output DLL SHA256: dd3007703cb25bbaba18c00436b2829291560bcd2cbbaa91de708c704db1a316.

This two-file publication contains only the slot-label production source and this QA note, not the separate timeout source. Native dropdown width, hover tooltip, keyboard interaction and long-name layout have not been exercised.
