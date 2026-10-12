# Equipment skin-space regression (2026-10-12)

A real report on `838cdcf5` showed the blue upper body and arms detached from the character. The earlier 83 weapon/14 clothing checks proved node and bind wiring, but did not prove deformed geometry alignment.

## Cause and production correction

Godot's imported clothing mesh already carries skeleton-space vertices and inverse bind poses. The old replacement code multiplied its source ancestors, including `Bip001`, into the mesh transform and then rebound it to the actor skeleton. This applied the source root pose a second time. The blue upper-body centroid was 0.725–0.809 m away from the original upper body in the measured idle/run sequence.

The single production change puts the original clothing mesh directly under the actual target `Skeleton3D` with identity local transform, matching the original body meshes. It preserves the mesh, all 36 inverse bind poses, vertex joint indices and weights. Clearing `Owner` before removing the imported node also removes the former ownership warning. Weapon mappings and attachment logic are unchanged.

## Measured regression

Godot 4.6.3 Mono, fixed 60 fps, male 1011, original Four Symbols sword and Blue Whale armor:

- Nine actual samples: basic idle; sword idle; three sword/armor idle samples; three sword/armor run samples; armor removed during run.
- The original actual capture fails 18 of 177 geometry checks. With 52 additional same-animation-time source-preservation checks, it still fails those same 18 checks.
- The new actual capture passes all 229 checks. All 328 clothing vertices remain within the original upper-body envelope plus 3 cm. Centroid distance is 0.00498–0.00579 m. All original body parts, clothing inverse binds and same-time local weighted vertices remain unchanged.
- The same newly compiled Client also passes the original ordered 83 weapon and 14 clothing checks. All three native logs contain no warnings or errors.
- Socket-to-right-hand distance remains 0.03459–0.05690 m within the measured original idle/run/crossfade envelope. No guessed hand reattachment was made.

This is actual Godot-imported, CPU-weighted geometry evidence. The headless renderer supplied no rendering palette, so the probe explicitly records `renderer_has_no_palette`; no GPU bake, screenshot, live UI or TCP success is claimed.

## Reproduce

Build the Client normally with its required .NET/Godot Mono dependencies. Use Godot 4.6.3 Mono for this fixed reference. From the repository root, supply a fresh output file and run:

```sh
JIANXIA_DEFORMATION_OUTPUT=/tmp/equipment-deformation-new.json \
  godot-mono --headless --fixed-fps 60 --path client --audio-driver Dummy \
  res://QA/EquipmentDeformationProbe.tscn
python3 tests/EquipmentDeformation/validate_geometry.py \
  /tmp/equipment-deformation-new.json \
  tests/EquipmentDeformation/before-original-godot-4.6.3.json
```

The C# probe's exit zero means capture completed, not that geometry is correct. The Python consumer performs the geometric verdict and checks the SHA of the original pre-fix reference. Actual animation/time must pair with the reference; a changed sampling phase fails explicitly rather than being treated as equivalent. The checked-in reference is a real pre-fix capture, not a synthesized failure.

Also run `res://QA/EquipmentAppearanceSceneProbe.tscn` and `res://QA/ClothingAppearanceSceneProbe.tscn` against the same newly built Client. Their expected ordered counts remain 83 and 14.

See `docs/equipment-deformation-fix-actual.json` for exact artifact and source hashes. No original model resources or gameplay values were replaced.
