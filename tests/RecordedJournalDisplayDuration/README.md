# NEW local journal-display duration

The existing details gain one line: `本次显示已持续 N 秒/分钟；非实时状态。` This measures only how long this local View has presented the same snapshot. It is **not** the server's confirmation or last-sync time, current record freshness, an expiry deadline or task eligibility.

A new nonnull snapshot starts a monotonic timestamp. Same-snapshot selection/filter/redraw does not reset it. Null/pending display, Retire, Close/reopen and ExitTree clear it; confirmed empty snapshots may still show a duration. The existing Present/RenderDetail cadence updates the line. No Timer, background work, automatic refresh, request, permission, State or protocol changes.

## Check

From the matching repository root:

```sh
python3 -B tests/RecordedJournalDisplayDuration/check_source.py
```

This lightweight check verifies the exact candidate and reverses only its additions to official View blob `fc55c53cc9a3b99277a05896d5834a84c37b896e` at fixed main `26014e45bbe856b76bd253d3913765fdb12c9cea`. Six arithmetic examples are reference calculations, not C# or UI lifecycle runs. The exact View candidate (`dbc4672b0b7b6009a01b900bbb026a372db7b54db5881cce88306380e18574f2`) was subsequently included in the second joint known-Client API compile: exit 0, 35.008679s terminal elapsed (35.007301s in its receipt), 12 informational CS9258 diagnostics and no warnings/errors; inputs unchanged and child group closed. Receipt SHA-256: `89dfc431bebd39742c603da093c6487c264befc930f05b6a64dfd683aeb6279a`; plan SHA-256: `8e3d77777b0ddb9f8207784a81e7d174b57df1ed372271d44808e0626ecab80f`. This fixed26014-plus-candidates API-only graph is not current published-main equivalence, full MSBuild/embedded-resource inclusion, script-registration completeness or native/runtime behavior. No standalone new SDK/native run is claimed.

One production View only. Published filter/overview/Ctrl+Backspace remains intact. This does not include denied Adjacent26 shortcuts or alter the independent Open11/journal9 payloads.
