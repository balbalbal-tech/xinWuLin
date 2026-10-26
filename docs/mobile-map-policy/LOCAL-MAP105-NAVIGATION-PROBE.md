# NEW local105 navigation/ground diagnostic cursor

The existing explicit opt-in scene now offers a left-click diagnostic cursor. It is NOT a Hero, ActorView, protocol object, server-controlled entity or persisted position. No business connection/save/25/8 admission or offline9 policy changed. The existing117 asset pins and disabled-by-default configuration are unchanged. Main remains the default project scene.

## Interaction and exact boundary

Use the existing dedicated scene and `--new-local-map105-test` argument. The fixed top-down orthographic camera supplies a ray. The pure helper accepts only finite, bounded, near-vertical downward rays; it reflects Godot `(X,Y,Z)` to source `(X,Y,-Z)`. It does not treat an arbitrary plane intersection as source geometry.

A click first checks native-navigation membership, then the straight segment from the current diagnostic cursor, then a source-ground downward query from the camera ray origin with64m maximum distance and the existing SourceGroundSampler mask. If all succeed, only the yellow `DiagnosticCursor_NotPlayer` moves to the returned source point (rendered with a0.15m marker visibility offset). Rejected clicks do not change its position. Exact repeated accepted coordinates are idempotent. There is no route planning, sliding, obstacle avoidance, actor animation or movement packet.

Status text distinguishes `outside_native_navigation`, `disconnected_native_segment`, `no_source_ground`, `invalid_ray`, `repeat`, and `accepted_diagnostic_only`. This is a local diagnostic of the current native-nav projection plus source-ground queries—not complete Unity physics or original character collision semantics. A valid point whose straight segment is disconnected is rejected even if a multi-corner route might exist.

Esc closes the diagnostic and exits the isolated process. ExitTree and initialization failure also close the pure state and detach/dispose marker resources. Close is idempotent; closed state rejects clicks without invoking geometry callbacks. Scene-owned map resources retain their existing lifetime path.

## Validation

```
dotnet run --project tools/local-map-navigation-probe-integrity/LocalMapNavigationProbeIntegrity.csproj
dotnet build client/Jianxia2.Client.csproj --no-restore -m:1 -nr:false -p:BuildInParallel=false --nologo
```

The18 pure checks cover reflection, tilted/upward/zero/nonfinite rays, coordinate bounds, native-nav rejection, segment rejection, ground miss/nonfinite/out-of-ray hit, accepted cursor update, repeat and close. They execute the actual new helper with controlled geometry callbacks, not an engine mouse-input test. Final full-source client compilation uses an isolated source-linked project with the original Godot SDK/settings/embedded resources and exact already-built shared/protocol assemblies; independent obj/bin avoid the other lane. No fake APIs, extracted class bodies or older diagnostic client assembly are substituted. The earlier shared-project build predates the final initialization-failure cleanup line and is not final-candidate acceptance.

No second engine run or GUI/GPU run was made for this change. The previous successful105 headless load evidence predates the cursor and does NOT validate its input/UI/resource cleanup in an executing engine. Those remain a bounded future interactive/engine check, not a claimed pass. No new engine or assets were downloaded for this patch.
