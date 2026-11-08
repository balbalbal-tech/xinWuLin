# Tianlao existing-client static rendering subset

Depends on 079d43fa9 (source ground), 5bc9347e3 (client navigation), and their
original-source chain. No main merge or configured-world admission is changed.
This produces map.json and rendering.json.gz using the existing MapLoader
schema. Textures reuse the previously exported 71 unique PNG files through
73 source texture identities. No large binary duplication is introduced.

1731 active SpriteRenderer instances retain local mesh vertices, full source
world matrices, tint/flip, authored sorting order, sort point and original Z.
Geometry is not raised to simulate rendering order. Mesh buffers are little-
endian float32/int32 Base64, and UV V is flipped for the decoded top-down PNGs.
MapLoader performs its existing Unity-to-Godot Z reflection at consumption.
The 73 sprite meshes include unused animation frames, but no animation is
played: 55 active Animator controllers are explicitly omitted. This is the
serialized initial-state rendering subset, not full animation restoration.

The sole original scene Camera supplies orthographic size and transform; the
client size convention is twice Unity orthographic half-height, matching the
existing converter. The source Camera fields/hash are preserved in manifest.

Sorting layer IDs are mapped through the separately pinned original source
ProjectSettings/TagManager.asset (jianxia2 10997606...). The serialized numeric
m_SortingLayer is not that ordering index: modle ID1017873673 maps to index8,
not serialized value2. The exporter requires every used ID to exist. This
project-settings source remains distinct from Android scene revision80d85636.
Materials use the project's existing Sprites/Default conversion policy,
not a newly claimed original-shader pixel match. Unsupported active shaders,
PixelSnap or external-alpha configurations are rejected.

## Validation boundary

Python regressions compare every source mesh float/index/UV and every draw
matrix to the previously engine-validated glTF conversion, check texture
hashes/dimensions, material fields, camera conversion and layer mapping.
A tiny C# component compiles the production NewMapBundleIdentityContract
Validate method and helpers verbatim, excluding ParseSidecar rather than
stubbing dependencies. It validates all four actual decoded sidecars and
rejects changed source revision, resource name and resource ID. This is not a
full MapLoader compilation, engine execution, screenshot review, or visual
acceptance. Texture paths deliberately point into test resources, and ground/
navigation remain in their previous isolated test directories. A deployable
bundle layout, animated resources and formal admission remain separate work.

Reproduction: run tests/Map518ClientRendering/run.sh under the unchanged
run_bounded.py with the original shared runtime.lock, 60 seconds, 2048 MiB
group/1024 MiB process, coordinated exclusive slot and at least2 GiB disk free.
518 remains not installed and not open.

Verified: both full-resource Python regressions passed; actual identity methods
passed valid-bundle plus three negative mutation cases. Component build had
0 warnings and 0 errors. Original guard elapsed4.26 seconds, group peak298856
KiB, process peak148808 KiB, no protection trigger. No full Client or engine
was launched in this increment.

The pinned TagManager.asset is retained byte-for-byte. Its original empty-layer
YAML lines contain trailing spaces, so git diff --check reports those eight
source-witness lines; generated code and documentation have no whitespace errors.
