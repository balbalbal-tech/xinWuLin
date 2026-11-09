# Original 518 scene with real ActorView fixture

Depends on `c0a6a09b2` (real ActorView jailer resource validation). This isolated executable fixture adds the existing original 518 static glTF to the same Godot tree as the actual ActorView. It joins original spawn 46875 / prototype 4379, places the actor at reflected source XYZ (25.419200897216797, 0, -35.49769973754883), and checks the original 1,731 static meshes survive actor teardown. The real idle animation and right-hand source socket/weapon continue to be checked in that scene.

This is a source-position preview, not MapLoader's ground-adjusted gameplay pose. Heading is deliberately untouched, including the Facing node. No server entity ownership, configured-NPC binding, click authority, menu, travel, combat, catalog availability or map admission is granted. No pixel acceptance or display configuration is attempted. Map 518 remains disabled.

The parent ActorView test verifies 253 current-source portable PDB checksums and module pairing. Its two known older Main/source-contract files remain excluded and uninvoked. This does not validate a new full Client or Main build. Original scene and textures are checked against existing evidence during staging; those QA pins add no production runtime hash gates.

Run `bash tests/Map518JailerActorScene/execute.sh <fresh isolated stage>` only in the existing exclusive runtime lock and unchanged guard. Preparation reuses the ActorView candidate texture naming and source stand-to-idle role conversion, then stages the scene without changing production assets. The tiny project still compiles only the probe and invokes the verified real ActorView module.

## Validation

Original 60s / 2048 MiB aggregate / 1024 MiB process guard, SHA256 `30bdf1313d7f0460100a000e0bde6880e315e80e3573aa6a571aa0684f614139`, under `/workspace/scratch/82170c2f696a/recovery-2350/runtime.lock`: 4.27 seconds, exit 0, no guard trigger. Build has zero warnings/errors; real Godot reports 297 checks, including 253 source/PDB checks. Peak aggregate RSS 351,564 KiB. The scene contains 1,733 meshes with the body/weapon and returns to 1,731 when the actor is freed; final scene and loader cache cleanup passes. See PASS.json, engine-output.txt and bounded-result.json. No full Client, live server or visual screenshot was tested.
