# Avatar locomotion correction (2026-10-09)

## Confirmed faults and bounded corrections

1. `AdventureView` called `UpdateState` and immediately overwrote the current path tangent with `FacePoint(final Destination)`, for both self and remote players. Final destinations are not the current direction around obstacles. This overwrite is removed. Buffered motion derives yaw from the actual rendered segment. Unity forward +Z is converted to Godot -Z, with the retained original -60-degree projection pose unchanged.
2. Old `Position.Lerp(target, min(1,14*dt))` followed a 10 Hz staircase. At nominal server speed4 the old 60fps simulation alternates about1.86–7.03 units/s. The camera copies this rendered position, so it also pulses. The new bounded presentation queue replays only already received points at the server-supplied speed; a100ms starting buffer absorbs nominal cadence and small jitter. It does not predict a destination, mutate authority, alter navigation, or change speed4.
3. Camera process priority100 follows actors (priority0) in the same frame. Stops drain the received tail before idle. Duplicate refreshes do not restart movement. A exhausted queue freezes. Explicit snaps, distances>10, queues whose remaining horizontal path length / declared speed exceeds500ms, and render stalls>500ms discard stale presentation history. These recovery snaps are explicit NEW presentation policy; ordinary buffered frames never extrapolate.
4. Original male `idle` and `run` were proven to match source `s_stand1_m1` and `s_move_m1` exactly:123 source channels each, re-exported accessor maximum error0. The raised-hand pose belongs to s_stand1; it was not an attack accidentally being played. A NEW unarmed adventure idle uses original `k_stand1_m1/w1`,123 fully bound tracks each. Existing combat/training aliases and resources remain intact. Equipped actors retain original idle. The male and female movement clips remain `s_move_m1/w1`; this patch DOES NOT claim to select a newly recovered original running-state table row or increase animation playback rate.

## Original evidence

- jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8 `AnimationComponent.cs:337–420`: original lookup is bodyType×10000 + actual weapon third-class×100 + STATE_ID; Normal_Stand, Battle_Stand, Walk and Run are distinct.
- Same source `LocatableController.cs:146–172,505–506`: source direction and projection quaternion.
- Same source `DBMgr.AsyncLoadDB`: auto_basic_actions comes from runtime worlddb.bin. The jianxia2 pinned repository explicitly excludes downloaded persistent worlddb; a complete verified action table was not available for this correction. No row is fabricated.
- jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72 `Assets/Resources/k_stand1_m1.anim` and `k_stand1_w1.anim`, retained under `client/LocomotionSource/Original`, exact Git blob/SHA256 recorded in its manifest.
- The finite female manifest was missing from the local recovery but EXISTS remotely at xinWuLin@49b7302 with blob c1109870f8df85cbf9a562711d3a5f955e095793. It is restored as baseline for validation, not invented or broadened by this patch.

## Verification entry points

- `dotnet run --project tests/AvatarLocomotionMotion`: pure production-helper tests, including30/60/144fps, nominal100ms snapshots, ±20ms jitter, duplicates, eight directions, turns, stops, starvation, reset and long-frame policy. See MOTION_TESTS.json.
- Godot .NET4.6.3: build client with default analyzers, then run `--headless --path client res://QA/AvatarLocomotionProbe.tscn`. The probe checks actual original-model load, imported clip selection/loops, real foot-bone changes, eight facing directions, corner replay, stable stop facing, snap, reaction/training release/revive and camera priority. Imported Godot track counts can be smaller than123 because constant curves are optimized; source channels and animated bone behavior are independently verified.
- `tools/avatar-locomotion/export_idle.py --base-assets ORIGINAL_CHARACTER_DIRECTORY --output OUTPUT_DIRECTORY` reproduces the appended original idle resources using the existing converter and retained original YAML. Supply pre-patch base glTF/bin, not an already appended output.

## Remaining limits

This is presentation-only state-speed replay, NOT timestamped network interpolation. The current protocol has no authoritative sample timestamp, and PositionRevision is not a clock. The500ms queue bound measures remaining replay duration, not packet age. The startup wait can add100ms, so the maximum stopped tail is approximately600ms plus a rendered frame, not an absolute500ms latency promise. Segments connect received positions directly; they do not recover untransmitted server navigation corners. Remote actors currently use the same declared speed as self only because the validated policy fixes every player at4. Tests at nominal cadence do not prove behavior on every live scheduler/network load. If the server persistently supplies movement more slowly than its declared speed, the queue can drain and freeze between late points. No nonexistent samples are extrapolated. Frame-time/render stalls and long outages cannot be promised smooth.

The user supplied a3.669s MP4; it was inspected via extracted frames, without recording new video. This validation is headless and source/skeleton based. No successful current rendered-pixel or live-network acceptance is claimed here. No unrelated GS/quest source is changed.
