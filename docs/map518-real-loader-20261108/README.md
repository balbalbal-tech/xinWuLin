# Isolated actual MapLoader load/unload probe

Depends on e64dee052 (static rendering), 079d43fa9 (ground), 5bc9347e3
(navigation) and their source evidence. Formal configured-world admission is
unchanged. This test constructs the real client MapLoader in a fresh isolated
Godot project, not a substitute implementation and not the online client.

Preparation copies the four generated sidecars and their existing PNGs to an
owned assets/maps directory, rewriting only test texture paths. No runtime
repository asset or configured map row is installed. A fresh-stage requirement
and 2 GiB disk reserve prevent overwriting existing work. Workspace-local XDG
paths avoid changes to the restricted home directory.

The existing successfully built client/shared DLLs are copied, not rebuilt.
Before loading, the probe reads their portable PDB source checksums and compares
all MapLoader partial files, SourceMaterials, SourceRenderOrder,
SourceGroundSampler, NavigationMesh and relevant identity/input/budget files
against this checkout. Any missing, ambiguous or mismatched checksum fails.
Copied DLL hashes must match the receipt; actual runtime module MVIDs must match
the verified PE metadata, and PE CodeView GUIDs must match the portable PDB IDs. No dependency
stub or patched loader source is used. The harness alone is built with the
installed Godot.NET SDK.

The test calls actual LoadConfiguredWorldMap with the computed navigation
identity, inspects 1731 ArrayMesh instances and their shader textures, source
camera and entrance, source ground sampling and coordinate reflection, rejects
a mismatching navigation identity without retiring the prior map, unloads,
loads again, and unloads. It does not call a formal catalog/admission override,
start a Host, or establish online travel eligibility. Headless resource tests
are not screenshot/pixel correctness. The 55 active original Animator
controllers are still not played by this static resource subset.

Run prepare.py with a fresh owned --stage and previously validated --assemblies
directory. Run run.sh STAGE only after exclusive-window coordination and under
the unchanged original run_bounded.py and runtime.lock, timeout60 seconds,
group2048 MiB/process1024 MiB. No full Client build or previously blocked QA is
retried. Binary assemblies, build products and duplicated PNGs are not committed.

## Probe correction

The first run built successfully and passed all15 source-file PDB checks but
stopped before map loading because Assembly.Location was not a physical DLL
path in Godot's byte-loading context. The failure is retained. The corrected
probe uses runtime assembly names and module MVIDs, hash-verified PE bytes and
PE-to-PDB GUID binding. It does not skip source or module identity validation.
The first run exited normally with failure; no resource guard was triggered.

## Verified result

The corrected probe passed10520 checks. Actual MapLoader loaded the four
sidecars twice:1731 instances,49 instantiated mesh/material variants,73 source
texture identities and301 native polygons each time. It rejected a mismatched
navigation identity while preserving the already-loaded scene, then completed
unload/reload/unload. All15 PDB source checksums, both runtime module MVIDs and
PE-to-PDB bindings matched. Actual DLL/PDB and75 resource-file hashes are in
receipt.json. No stubs or production source changes were used.

Harness build:0 warnings,0 errors. Guard:4.26 seconds,354340 KiB peak group,
274780 KiB peak process, no protection trigger. This is genuine headless
resource loading through the existing client code, not graphical/pixel
acceptance, online travel, animation closure or formal map opening.
