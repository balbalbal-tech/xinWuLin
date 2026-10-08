# Authored effect transform delta: frozen acceptance

Base: candidate-original-effect-contracts-20261008; base delta manifest SHA256 02feeabc3f4b4e963d84b43a2d0117ef139ab1968574248868cf96fe4e46b81a.
Candidate: candidate-effect-transform-fields-20261008.

## Passed on final source
- 21 Python effect tests, including 1,000 independent matrix/quaternion/reflection cases and signed-scale parent-inverse properties.
- Serialized client build: 0 warnings / 0 errors (validation/effect-transform/headless/build.log).
- Actual Godot headless acceptance: 479 assertions, success, zero Godot ERROR lines.
- Native X11 rendering acceptance: 630 assertions, success, exit0, seven PNGs, zero Godot ERROR lines. The moving/rotating-target PNG was visually inspected: original actor meshes and existing authored white burst remain rendered with their source offset. No visual recentering or rescaling was applied.
- Independent read-only review identified four boundaries, now fixed and tested: signed prefab-default scale, delayed-frame overshoot lifetime, TopLevel roots, and Unity approximate-zero Euler comparison.
- Original 51 .txt files and manifest verified byte-identical; see original-byte-verification.json.

## Scope and limits
Supported bounded authored fields: root scalar replacement, world positional/directional offsets, source Euler rotation × unamended RotationReal, original Follow/noRotation order, and delayed pose/position behavior. Root-only scaling requires explicit registry proof; mixed-sign prefab defaults require source scale metadata. Unsupported component-multiplicative scaling and nonconformal ancestor world-rotation cases remain closed. No production asset registration or activation was added. No server/gameplay code, Hurt11069 authored offset, skill34 missing resource, 175/176, Route4/302, user computer, GitHub or Library writes changed.

Geometry-free transform fixtures verify adapter math and lifecycle; screenshots verify existing11069 renderer only. This is not complete skill34 or original Unity pixel parity.

## Attempt history and retained evidence
The first X11 run omitted LUOHAN_VISUAL_RENDER=1 and passed 479 non-render assertions; retained separately under native-no-render and not counted as rendering acceptance. Native clipboard Paste was unavailable, so the established per-key CUA terminal input launched the same cloud script. No new display or Xauthority access was used.
Historical inherited validation/verification copies were removed only after exact SHA256 match with retained candidate-storage-preview originals; EFFECT_TRANSFORM_DEDUP_RECEIPT.json records 798 paths and 1,251,679,681 bytes. Frozen ancestor evidence is unchanged. Inherited base reports are not this delta's acceptance.
