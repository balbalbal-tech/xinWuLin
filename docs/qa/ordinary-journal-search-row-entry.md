# Journal search-to-row keyboard focus

Plain, non-echo Down in the existing search field, outside IME composition, focuses the first visible enabled journal row and scrolls it into view. It does not select a task, press a row, trigger the special 283 action, change filters or send requests. Existing Tab order remains unchanged. Input handlers retire with their render; owner/generation/revision, current controls and row membership are checked around focus transfer. Source review included the corrected pre-retirement entry guard.

The two exact production hashes in this package were verified against joint Client input manifest `ab2c71b3ea1eab2a0dc047320ba4031ef89fda05f4061f932de092b67ca73257`. Compilation started 2026-11-15 08:28:23.575536 UTC, elapsed 61.483 seconds, csc exit 0, no warnings/errors, 12 existing CS9258 informational diagnostics, empty stderr, unchanged inputs and no remaining process-group members. Output `e081dcd7e07fbf6baffac2f2f72603604aa1c4f9a0fb38eef0efe176df69bccc` was not executed. The independently bundled map candidate is not included here.

Native keyboard/IME behavior, clipping and actual template visibility remain unverified. No new fixture, application run or separate compilation was performed.
