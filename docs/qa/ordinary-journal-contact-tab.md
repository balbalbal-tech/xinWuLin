# Ordinary journal contact-action Tab entry

Only the existing ordinary-task detail action becomes Tab-focusable when enabled. Disabled status keeps FocusMode None. The same Pressed callback and its existing owner/generation/selection/epoch guards remain unchanged; no automatic focus, navigation, dialogue or new request is introduced. Retirement unbinds the old action before disabling and clearing focus. Guards after Disabled/FocusMode setters prevent continuation if a synchronous callback replaces the render.

No FocusNext/FocusPrevious links are overwritten. Existing filter/search controls and the separate recorded-journal footer are unchanged. History-copy remains a mouse-only action.

Source review passed. The exact source SHA256 e1029980bb97ec3dddbfe7af791a81d98e1f234182fa5763d22b22d6fea70b93 was included in a complete combined Client type compile at 2026-11-15T04:57:02.876017+00:00, elapsed 62.182 seconds: 1,668 sources, 1,840 pinned inputs, csc0, no warnings/errors, 12 existing CS9258 informational diagnostics, unchanged inputs and empty compiler group. Input manifest SHA256 890743905ee1f24717c399eeb3d95836380b883cf99e5582920c97995abcdf3c; output SHA256 88bdacb5b2ba31308ef8441327098eae03f62816676701735e0fe60cc2192e23 was not executed. The graph also included separately packaged ordinary-gas and selected-target highlight changes, neither included here.

Native Tab order, focus visibility, Enter/Space operation and actual layout have not been tested. No engine or live-service execution was performed.
