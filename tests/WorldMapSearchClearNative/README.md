# NEW map-directory search clear affordance

The only production change enables Godot's built-in clear button on WorldMapSearch.
This is a NEW convenience interaction, not a claim of original-game parity. It
uses the existing TextChanged filtering and does not change coordinate Enter,
Escape, movement, route admission or owner-lifetime rules.

A fresh stage compiled the actual 21 current source files. Runtime verified PE,
PDB and source hashes. Native pointer events hit the LineEdit clear icon after an
unmatched query. The directory returned, the active route-only filter survived,
new typing still worked, and an owner change retired the old callback. All 43
checks passed; point, portal and NPC movement-request counts were zero. This is
View component input coverage, not Main/server movement or rendered acceptance.

The original csproj and dependencies were retained. Only official MSBuild
CreateSymbolicLinksForCopyLocalIfPossible=true was supplied; the four referenced
DLL outputs had to be symlinks to the original targets before Godot could run.
Copy fallback is failure. Prepared/built/ran integrity checks show the original
base files unchanged. Symlinks do not enforce read-only access; hashes detect
unexpected modification, not isolate it. No target permissions or deps were edited.

The unchanged shared-lock guard used 60 seconds / 2048 MiB group / 1024 MiB
process. One run passed in 6.27 seconds, sampled group peak 446288 KiB and process
peak 282364 KiB. No limit triggered. The 2.25 GiB startup and original 150 MiB
preparation checks remained enabled. Actual new allocation limit is 3 MiB;
logical output limit is 26 MiB, with at least 2 GiB free. final-budget.json
includes stage plus archived evidence and directories. Old stages/failures are
not overwritten or deleted; another run requires a fresh stage and test slot.
