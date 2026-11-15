# NEW local crafting stamina budget

The crafting count display shows the selected quantity's total stamina cost and the available stamina from the same confirmed crafting snapshot. This is a local preview, not a reservation or a promise that the entire batch will complete. It does not alter eligibility, requests, quantity limits, queues, or consumption.

The preview requires a confirmed, known recipe snapshot (the existing fresh path is established from the reply’s Saved flag), positive cost, a selection of 1–10 within the existing limit, and an unlocked non-queued view. Multiplication uses `long`. Other states explicitly show the total as unconfirmed, not the running queue's remaining cost. Existing +/- and Home/End count updates use the same refresh method without additional requests.

After replacing either the total or the unconfirmed text, the existing row-centering helper is called again. This does not resize the label or prove that longer text is unclipped. Panel, render generation, view epoch, snapshot identity, and selected count are rechecked before subsequent display updates.

Validation: the final source revision 9defb493 passed a narrow independent source review. The first joint compilation (619e8590, source a0a2fd11) failed because Saved belongs to the reply, not the state DTO. Its inputs and failure records were retained. The corrected version uses the existing fresh-snapshot path; no DTO or request changes were made.

The corrected four-source joint Client compilation passed at 2026-11-15T10:52:22.070459Z in 61.411118 seconds: compiler exit 0, 0 warnings/errors, 12 existing informational diagnostics. INPUTS bebcae27 covered 1,685 C# files / 1,858 pins, all unchanged; no remaining process group. Output SHA256 0cda81fb41265b93f05ebc2c32e9479bfefaab2d6647d11691738aa2bcde069d was not executed. This package contains only this feature, not the other joint UI candidates.

Native text clipping, tooltip visibility and keyboard interaction remain unverified. No Store or application was run.
