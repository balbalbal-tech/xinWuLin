# Local map 105 navigation probe: bounded source review

**No blocking issue found** in the seven explicit files of the final probe packet,
manifest SHA-256 `e2083cac72e3772e08d98ca9007fd4c0608bca7448cec8374c1fe7ee2f3975bc`.
This 26 October 2026 review read code, hashes and recorded evidence only. It did
not build, run tests or execute an engine.

## Behavior boundary

- The unchanged dedicated scene has an identity root and a fixed top-down
  orthographic camera. The helper accepts finite, bounded, near-vertical downward
  rays and reflects Godot `(X, Y, Z)` to source `(X, Y, -Z)`. It is not a general
  ray/plane picker.
- Native XZ membership precedes the straight-segment check from the current
  diagnostic position. Only then does the existing source-ground sampler receive
  a downward query with its existing GroundMask and maximum distance 64. A missing,
  nonfinite, above-origin or out-of-range hit is rejected. The sampler preserves
  queried XZ; the helper adopts only the returned ground Y.
- Rejections preserve position. An exact repeated point reports `repeat` without
  changing state; geometry may still be queried. Only the yellow diagnostic marker
  moves, with the documented visibility offset. No Hero, ActorView, owner state,
  network packet, save, route planner or animation is introduced.
- Escape, ExitTree and initialization failure close the helper. Close is
  idempotent; closed input returns before geometry callbacks. Marker mesh/material
  references are detached before their owned resources are disposed. The failure
  path also invokes the existing map unload; scene exit retains the existing map
  resource-lifetime path. These are source conclusions, not engine cleanup tests.

## Final build provenance

All seven output SHA-256/Git blobs and the carrier's retained preimage matched.
The two complete changed classes are:

| Path | SHA-256 |
|---|---|
| `client/QA/NewMapNavigationProbe.cs` | `bab65e819b2b0e6c4e7484e09a2b3421ed1d6e6524c5e36fafedab961ec57794` |
| `client/QA/NewMapTestCarrier.cs` | `f90c6279a38109909e620eadaff5701e68529a9c6f3d0cfc77ea205a9c9709a8` |

Both match the final isolated input receipt and recorded portable-PDB documents.
The 1,112 explicit source inputs have no duplicate Compile entries and map to the
recorded PDB hashes; its summary has 1,115 physical and 2,105 Godot-generated virtual
documents. The three prebuilt shared/protocol dependency hashes match their
retained bytes. There is no old client assembly reference or alternate carrier
source in that final project.

Final isolated client DLL SHA-256:
`ce6abdbda8949a48ebb77d348b0c550d7b87d132c0a655116a320164ebd63646`.
Input receipt SHA-256:
`95cbdf6ff160316ab98d75f75a0b535a6a155e2e0c6f73c51ff558c37cdbab98`.
Recorded PDB proof SHA-256:
`152b9de9714c6b9bdc2fe91985e2dd9fc1a9119d353dd0519d67685e3e93ec5e`.

Only the final isolated build is accepted as compile evidence: zero errors and
two NU1900 warnings (restore/build vulnerability-data availability), not a completed
dependency security audit. The earlier shared-project build predates the final
failure cleanup and is not final-candidate evidence. The original full-client
carrier was confirmed restored to its retained preimage, with the new helper
absent from that baseline.

## Remaining verification

The recorded 18 pure checks exercise the real helper with controlled callbacks,
not mouse input or Godot node lifetime. The previous map-105 headless load predates
this probe and does not validate its UI, repeated real input or exit cleanup.
No new engine run, GUI/GPU, character movement, complete source physics, original
GS pairing or broader gameplay acceptance is claimed. Default opt-in and the
existing 117 payload pins remain unchanged.
