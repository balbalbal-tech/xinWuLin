# Bandage panel keyboard focus continuity

The native selector and buttons were already keyboard controls, but selecting an item or arming its explicit Use action rebuilt the panel and retired the focused control. This change makes focusability explicit and restores focus to the newly created selector only when the initiating selector/use button held focus. It never focuses the armed confirmation automatically; the user must navigate to it again. It adds no automatic Use, request, hotkey or permission.

Focus restoration occurs only after the current owner/panel/state, exact selector, validity and fresh/nonbusy/nonunknown conditions pass, with no writes after GrabFocus. Existing precise selected-item and two-step confirmation guards are unchanged.

Independent source review passed. Joint Client type compilation passed: graph 2f6ec6d2, 1685 C# / 1858 stable pins, 2026-11-15 10:34:35.158316 UTC, 62.335s, csc0, zero warnings/errors and twelve existing informational diagnostics, no remaining process-group members. Output ad15f4d7 was not executed. The graph also includes three independent UI source changes, excluded from this package. Native Tab, popup selection, held Enter/Space and layout have not been exercised, so source-level focus safety is not native input acceptance.
