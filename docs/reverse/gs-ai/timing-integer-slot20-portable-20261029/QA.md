# Independent verification — 2026-10-29

**Subsequent independent fresh-copy execution: PASS.** See `independent-evidence/result.json` and the five complete result JSON files. The immutable upstream README/manifest still say independent runtime pending; those are historical frozen statements, not current test status.

All five package-relative projects built with .NET SDK 8.0.415 in an isolated directory, with 0 warnings/errors. Full JSON objects (and their SHA256) match the author expected results, not merely counts. Scenario/check counts: integer 16/66146; field predicate 15/132625; related map 15/64; dual-pool fragment 17/91; Slot20 20/250. Large check counts chiefly represent integer sweeps, not distinct gameplay features.

Poisoned ancestor MSBuild files did not affect guarded projects. A separate fresh copy missing an explicitly required source failed with CS2001. Frozen payloads were rehashed unchanged. Runtime: 17.210 seconds; private output 1,462,341 bytes; both locks released and owned child ended without cleanup errors.

This verifies bounded C# reconstructions/fixtures, not production AI integration or gameplay. Original GS was never executed or emulated. Dual-pool is a partial internal fragment, not a complete function; unknown dependencies and state outcomes remain explicit. Historical native verification scripts require the original ELF/upstream layout described in the frozen README; they are not self-contained portable-test prerequisites and were not rerun by this build pass. CurrentRange composition is outside this publication.
