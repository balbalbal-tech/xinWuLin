# Tianlao original root-sprite animations

Depends on the actual MapLoader probe204652919 and its four-sidecar source
chain. This increment creates a separate animated rendering sidecar; it does
not overwrite the earlier static resource or change formal map admission.

All55 active scene Animators resolve to five single-state controllers with
one clip each, no parameters or state transitions, speed1, cycle offset0 and
root sprite bindings. Clips are 火焰(9 frames),10041(8),基地门1(3),基地门2(3),
短烟(6), total29 source keyframes. Runtime durations and loop flags come from
the original Android AnimationClip muscle data, not guessed frame counts.

The Android build strips editor m_PPtrCurves. The retained streamed curve has
one object-reference track: first time sentinel -FLT_MAX supplies the initial
value at clip start, then strictly increasing time keys, and a final +infinity
sentinel with zero keys. Each key's curve index is0 and cubic coefficients are
zero; its integer value selects the original pptrCurveMapping sprite. The
converter supports only this exact verified subset and rejects other storage,
bindings, parameters, transitions, root motion, event or numeric-curve cases.
All sprite PPtrs are dereferenced through their actual serialized files.

The five byte-pinned original jianxia2 AnimationClip YAML files independently
witness the root m_Sprite binding (type212/customType23), key times, durations
and looping. They are pinned to source revision10997606, separately from the
actual Android source revision80d85636; no GUID/PPtr identity is fabricated or
relabelled across revisions. The scene bundle itself supplies runtime sprite
references. Source frame float32 values are compared exactly with YAML values.

The generated animations use the current MapLoader's existing source sprite
playback format.55 renderer-to-controller bindings and all source hashes,
stream words, resolved frame references and controller structures are recorded.
No new runtime animation system or production loader modification is needed.

## Validation

run_source.sh runs the pinned conversion and streamed-track regressions,
including10 malformed sentinel/key/index/time cases. prepare_engine.py first
uses the established real-loader isolation recipe, then replaces only the
owned stage's rendering sidecar and test status metadata. The probe retains
PDB/PE/MVID identity and resource-hash checks. It calls the actual MapLoader
_Process with controlled elapsed times, checks every animated instance's
selected source mesh and decoded texture pixels across each clip's frame
intervals and repeated loops, then unloads/reloads. This is not a Unity
Animator VM, gameplay script execution, screenshot acceptance or map opening.

Source validation:1.25 seconds, original60/2048/1024 guard, no trigger.5 clips,
55 animated instances,29 frames. No complete Client build is attempted.

Engine validation passed33306 checks. Actual MapLoader instantiated55 animated
renderers with73 cached frame meshes/materials;38 controlled timeline samples
covered2090 instance/frame checks, comparing source geometry and decoded RGBA
texture pixels, including repeated loops. Both actual scene loads retained
1731 draws and301 native polygons. Harness build:0 warnings,0 errors.
Original guard elapsed4.52 seconds, peak group351000 KiB/process284640 KiB,
no protection trigger. Static and animated probes use the same previously
validated client DLL with all15 production-source checksums and module bindings.
The map remains isolated, not installed and not open.
