# Ordinary task journal: focused-row arrow selection

Up/Down selects the adjacent row from the actual current search/phase-filtered list only while a row has focus. Ordinary and continuation-history rows show local details; the special283 business row receives focus only, never a synthetic action. No accepting, completing, server reading or world navigation is added. Click focus does not add rows to the existing Tab cycle. Search/filter input, original row counts and separate task/history selection remain unchanged.

Rebuild unsubscribes old row input handlers. Epoch and owner/generation/revision checks prevent old callbacks from restoring focus after a different render. The exact new row is focused only after the expected single rebuild; the existing SourceScrollRegion offset reveals it without issuing a game action.

Source review found no concrete blocker. Combined full Client type compilation passed at 2026-11-15 04:12:48.172720 UTC in 59.757 seconds: 1,661 source entries, 1,834 pinned inputs, csc0, no warnings/errors, 12 pre-existing CS9258 informational diagnostics, unchanged inputs and empty compiler process group. Both exact candidate sources were present in the input manifest SHA256 6c52f9f7e1a4524aef578f840db8903d43eba9ee5dad9ed2d8c7fdebdea60dc7. Output SHA256 d1655d648e70112a9bc95cac792573864cbdffed41cb35f89912ba291306bc9f was not executed. The combined graph also contained the independently packaged NPC minimap changes, not included in this package.

No native UI, engine or live-service test was run. Focus, scrolling, clipping and visual layout of the actual LegacyQuestListForm remain unverified.
