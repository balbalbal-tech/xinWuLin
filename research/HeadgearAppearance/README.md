# Original headgear: detached opaque-RGB research

This optional experiment reproduces the four original headgear mesh parts on the
existing male 1011 and female 10212 rigs. It is not registered with the game,
RoleBag, inventory, equipment service, stats, protocol or saves.

## What was accepted

- Original models 1151 + 1152 and 1287 + 1288 replace Hair and Face together.
- Exact positions, UVs, indices, bone order and source inverse binds are preserved.
  Female hair retains 84 head-weighted and 22 spine-weighted vertices.
- Original idle/run clips work on both rigs; male attack and synthetic head turns
  are tested. Canonical female 10212 contains no attack clip, so none was invented.
- The isolated Godot 4.6.3 Compatibility run passed 409 checks with exit 0 and no
  engine/script errors. Both complete role lifecycles, source-bound imports,
  repeated apply/remove, cancellation, host destruction and resource release pass.
- Numeric probes cover alpha clip and RGB blend, depth write, clipped depth,
  equal-depth acceptance, draw order, back faces and actual semiopaque PNG texels.

The component and scene scripts in client/ are byte-identical to that accepted
runtime. Portable preparation only resolves and verifies paths; it does not
change runtime behavior. acceptance/runtime-inputs.json pins every assembled file.

## Strict material limit

The source shader uses alpha cutoff 0.5 and SrcAlpha / OneMinusSrcAlpha blending,
including for the destination alpha channel. Godot's blend_mix alpha equation is
different: a half-alpha fragment over transparent black produces alpha 0.5 rather
than the original 0.25. This mismatch is demonstrated and retained.

Only an opaque final-RGB target is accepted here. The resulting alpha is always 1
and is not used for later transparent composition. Transparent SubViewport and
RoleBag use are rejected; changing a live target to transparent removes the
appearance. This is not approval for transparent UI or production activation.

Original UICharacter3DModel draws actual skinned meshes on GUILayer and integrates
with UIWidget draw ordering. It does not make a character RenderTexture. Its
source is included. The reconstructed production RoleBag's transparent viewport
is a different path and remains outside this experiment.

Original MergeMeshAndTexture builds an atlas. This experiment uses separate
original PNGs. Atlas packing/filtering, platform import compression and color
pipeline equivalence are not established. No full or bitwise Unity image parity
is claimed. Male item candidates remain [14026, 15619]; no item was arbitrarily
chosen, and no server equipment authority is inferred.

## Reproduce from this repository

Requirements: Python 3 with NumPy, PyYAML and Pillow; Godot 4.6.3 with Compatibility
rendering; Git for the byte-roundtrip check. Dependencies are read from the local
checkout, never downloaded or installed by these scripts.

Set REPO to the checkout root and RUNTIME to a new directory outside it:

    python research/HeadgearAppearance/tests/check_reproducibility.py --repo-root "$REPO"
    python research/HeadgearAppearance/tests/git_byte_roundtrip.py --repo-root "$REPO"
    python research/HeadgearAppearance/tools/prepare_runtime.py --repo-root "$REPO" --output "$RUNTIME"

The preparation verifies all existing repository dependencies, copies them into
that isolated directory, then reproducibly converts the bundled original source.
Every resulting runtime file must match acceptance/runtime-inputs.json. It will
refuse an existing output directory or changed dependency. No analysis workspace
or privately retained file is required. DEPENDENCIES.json lists exact hashes for
the existing canonical rigs, clips, textures and unchanged Unity decoder.

The repository's canonical .gltf/.bin/texture files are deliberately not duplicated
in this research subtree. Do not open this subtree's incomplete client folder as
a standalone project; run the prepared RUNTIME instead.

On an available native display, with no competing engine work:

    HEADGEAR_APPEARANCE_OUTPUT="$EVIDENCE" "$GODOT" --audio-driver Dummy --path "$RUNTIME"

Choose a fresh EVIDENCE directory. A successful check requires exit 0, no ERROR or
SCRIPT ERROR, the complete-role marker and HEADGEAR_APPEARANCE_PASS. A passed flag
alone is insufficient. The source-only reproducibility test does not rerun Godot.

## Source and byte protection

Original assets are pinned to balbalbal-tech/jianxia2 commit
10997606fbcb870f23762487239e6a5fa9f7db72. Original consumer code is pinned to
balbalbal-tech/jian2Code commit 28a9d045635b830e32b03ef55364de13c1c4f6d8.
source-contract/ contains exact paths, Git blob IDs and SHA-256 hashes. source/
retains the literal original bytes, including CRLF where present.

The local .gitattributes applies -text only inside research/HeadgearAppearance.
The disposable Git test checks real index blobs and a fresh checkout with
core.autocrlf=true against every payload file. It performs no remote operation or
write to the source repository. Root README and attributes are unaffected.

The acceptance folder is a sanitized summary and hash-bound runtime record.
Screenshots are selected, reviewed captures from the accepted opaque-only run.
Failed development logs, local paths, executable binaries and caches are excluded.
