# NEW guide parent lifecycle correction

Root's actual population run found that constructing a guide actor in the world and then reparenting it to its portal carrier triggered `ActorView._ExitTree`. That correctly performed cleanup, but the guide remained alive afterward with its source-mesh registry, shader overrides and render-order registration cleared.

The fix initializes the guide directly under its final carrier. Ordinary actors keep their existing parent. No global `ActorView` cleanup rule was relaxed. This is the only changed production source file relative to cbfb4bf.

The physical client compiles all 1,126 inputs with zero warnings/errors. PDB verification covers 3,257 physical documents with zero mismatches. Runtime client SHA256 is `43f46587a582ee7076e8133849cc04d1ecea774595f7157a43382722cc3a152e`.

Six actual cloud Godot headless batches then passed all 31 admitted maps: 6,923 source entities (748 NPC, 6,097 monsters, 78 source portal carriers), plus 31 separately identified NEW guides. All 6,876 actor bodies retain source geometry, mesh registration and source shader overrides. The 430-vertex/1,641-index Wulai geometry is verified, not inferred merely from a nonempty node or requested model filename. Unverified/missing models follow the requested Wulai placeholder policy; this is not recovery of all original NPC models.

Run the adjacent portable evidence check:

`python docs/verification/new-world-population-20261026/validate.py`

It replays 758 captured wire frames, 325 roster pages/ACKs and verifies the recorded node identities and geometry. The original product failure and subsequent QA root-node naming failure are preserved. `runtime-build.json` retains its historical compile-only status because its bytes were pinned as input to the successful runs; the adjacent runtime packet is the later acceptance evidence.

This is not GPU pixel, AI/combat or NPC quest interaction acceptance, and does not open the eight maps whose actual source art remains unavailable.
