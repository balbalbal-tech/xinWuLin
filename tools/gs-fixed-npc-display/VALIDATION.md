# Validation boundaries

The recovered original source-only stage actually passed 387 managed checks, including both 23 expected exception rejections and 39 blocker assertions. These subsets are not additional checks. It also passed 98 static checks and both small builds with zero warnings/errors. That result is not the lost pre-recovery 333-check result.

Five executed inputs are byte-identical here: both planner files, the managed test Program, NuGet.Config and the static verifier. The project now references the parent's real source projects instead of a recovered DLL directory. The new runner restores already-committed fixtures and writes new path-resolved verification receipts. These are deliberate reproduction adapters, not claims that historical receipts used a different layout.

Each run must produce its own RESULT.json, exit files and logs. A publication receipt or commit message may record the new run after it completes. Static verification still checks all 16 seed-checkpoint files, 42 original witnesses and the eight dependency sources. The dependency-copy checks use temporary byte-identical copies solely for the original static verifier; compilation uses the pinned parent project sources.

Real results must remain 38 blocked / zero real-ready. Synthetic-complete results do not enable rendering, assign runtime UIDs, select client entries, run scripts or grant gameplay capabilities. This is neither a full Shared/Host/Client build nor a real model, map, GUI or original-GS run. New real-body JSON candidates are separate work.
