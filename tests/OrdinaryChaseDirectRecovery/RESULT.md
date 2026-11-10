# NEW ordinary chase: recover clear direct line

One production candidate changes cached-detour handling only: when the complete current monster-to-player segment is admitted by the existing geometry callback, discard the old detour and reuse the existing direct step. The original path-query deadline is retained. No new target selection, damage, teleport, navigation permission, protocol or save change.

- Original source Baseline: 59 checks passed, with an actual pinned map1 counterexample. It was not rerun or overwritten.
- First Candidate: 34 checks passed before a dynamic-geometry fixture assertion failed. Its initial 0.4 m step had not reached its obstacle, so no cache/query deadline had been established. All failure evidence is retained.
- fixed01: only the dedicated dynamic fixture obstacle/setup assertion changed; production stayed identical. Candidate-only run passed 62 checks, including the exact original map1 witness and no extra path query.
- fixed01: 3.01 s, exit0, no guard failure; group307192 KiB/process164052 KiB. Same cumulative16 MiB,60s,768/512MiB,heap384MiB,zero save runtime and original disk/lock.

The real-map witness starts at(-41.54071801512612,-17.82398729040264), with player(-40.242801666259766,-16.936598000340762). Old cached motion proposed(-41.840598988635534,-17.559277257107635); the tested candidate proposes the existing direct step(-41.23340462837819,-17.613876208643827), with one total path query.

Scope: actual production policy/route and fixed Shared303 NavigationMesh operating on the verified native map1 resource. No Session/Store/Host/TCP integration test; no claim of original GS AI restoration. No new full Shared build/API acceptance. Both phase PE/PDBs and all original snapshots remain locally retained.
