# Current R-coordinate native UI regression

Fresh stage: map-coordinate-boundary-thin-stage-20261109. This run compiled the
current 21 source files after the two-line initial-coordinate R-format fix.
PE/MVID, PE/PDB pairing and all 21 document hashes were verified at runtime.
All prior 60 input/lifetime checks were retained. Two additional real source-map
cases (map 2 minimum X and map 14 minimum Z) verify full initial field text,
32-character limits, enabled buttons, native pointer clicks and exact synchronous
request ownership: 84 checks passed. This is actual View component coverage,
not Main, server movement, rendered-pixel or four-leg travel acceptance.

Only the installed official MSBuild CopyLocal property
CreateSymbolicLinksForCopyLocalIfPossible=true changes build output placement.
The original csproj, selected sources, deps generation and compiler options are
unchanged. No CopyFilesToOutputDirectory property was set. The four referenced
Client/Shared/protocol DLLs were verified as symlinks to the original targets
before Godot ran. Copy fallback is a failure, not a claimed space saving.

The original completed base was hashed before preparation and matched after
preparation, build and runtime. Old successful/failed stages were not overwritten.
Symlinks are not filesystem-enforced read-only: hash checks detect unexpected
modification; they are not a write-isolation claim. No target permissions changed.

The unchanged external guard used 60 seconds, 2048 MiB group and 1024 MiB process
limits under the shared runtime.lock. Single run: exit 0, 14.29 seconds, sampled
peak group RSS 464636 KiB and process RSS 281580 KiB, no guard trigger.
Original 150 MiB preparation reserve, 2.25 GiB startup precheck and 2 GiB retained
reserve remained enabled. Local actual-allocation ceiling is 3 MiB and logical
output ceiling 26 MiB. Integrity files count file blocks; final-budget.json also
includes directory allocation and archived evidence. No failure files are deleted
to make budgets pass. Re-running requires a new stage and coordinated slot.
