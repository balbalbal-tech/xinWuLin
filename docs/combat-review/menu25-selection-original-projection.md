# Restore the original selection-effect attachment

## User-visible defect and provenance

The supplied 2026-10-20 screenshot visibly shows a near-circular, screen-facing white marker around the selected 无赖. The marker uses recovered library art, not generated replacement art: original `sfx_ty1003`, the 72-vertex `xuanzhong_0` four-wedge mesh, and `white_01.png` / `aureole_01.png`.

The prior reconstruction introduced an explicitly NEW extra -60-degree X root rotation. That was the error: the original prefab's child rotation and particle rotation already compose to an oblique -30-degree X after coordinate reflection. The extra rotation made the total -90-degree X and the current orthographic projection almost circular. Removing it restores the original authored oblique footprint without changing the camera, model pose, source layer transforms, art, scale, pulse, depth testing or selection/cast authority.

Verified original source:
- Original prefab blob: https://api.github.com/repos/balbalbal-tech/jianxia2/git/blobs/9b60acac7a775abee20494f24da56d01a15eec2b
- Prefab SHA256: 0edb9a52f12ba170a2797312162a3c2c7e51352cc3324df92dab0c2e02c18aec.
- `PlayerController.RealShowChoosedEffect` attaches at controller root, localPosition zero and localRotation identity. The prefab root and intermediate transform are identity; active particle children use +90 X and startRotationX=-1.0471976, with Local alignment.
- Source profile SHA256: 8f718941d708478d16af937bf5d6919927f33c674b682f81766ce3199a46d790.
- aureole SHA256: 31b1d04266a9b52ae61d80b7dd0170b4c1501e5d71b00fcc8829d8e28327932f.
- white SHA256: 0365e22b7f84c8c2704b0e85bf09fb8149f2a51579700dbe59fc2492188486f0.

## Minimal patch

Both `Bind` and `BindLocal`, and each `_Process` update, now use `target.GlobalTransform` directly. The extra helper is removed. Nothing is reparented onto the model-facing child; actor heading/model scale therefore cannot introduce a substitute amendment.

The existing native probe now asserts root-only attachment and projects the actual engine mesh/halo vertices through the actual camera. It checks the expected oblique ratios at two pulse ages. These additions are not described as rendered-pixel acceptance.

## Evidence and limits

`tests/OriginalTargetSelectionProjection/run.py --assets <verified source directory> --output <fresh directory>` verifies pinned original bytes, all72 actual mesh vertices, both Bind routes and Process source wiring, unchanged depth/material contract and pulse-invariant projected geometry. The source-math probe passes 13 checks. Mesh projected height/width returns from 0.9999999130 to 0.5667804239; halo returns from1 to0.5. The generated comparison is labeled a CPU projection diagnostic, not a game screenshot; actor and terrain occlusion are not simulated.

Native rendering was attempted but could not start an isolated local-only Xorg display: local sockets were unavailable in the sandbox, and the reviewed launch failed in environment bootstrap before display creation. No denied path was read or modified. Full client build and updated Godot/native-pixel probe are left to the parent integration lane; this lane did not run them. The original Unity camera pitch is not established, so this fix claims restored source attachment and the verified current-camera projection, not complete original Unity camera/render parity.

This is separate from the missing menu25 selected-HP-panel route. Neither fix changes damage, respawn or other gameplay rules. The existing bounded NEW particle scheduler remains unchanged.
