# NEW ordinary rabbit minimap

This read-only overlay shows living targets from the most recently admitted ordinary rabbit/practice snapshot, only in Quanzhou GS100/client10025. It reuses the existing self-position normalization and crop, shows a “recently received, not real-time” legend, and adds no pointer input, movement, targeting authority, persistence or service request. It is NEW presentation, not an original-game equivalent claim.

The three production sources wire admitted snapshots, temporary invalidation and full retirement separately. Temporary invalidation hides marks and clears the snapshot while retaining the valid HUD frame. Mismatched valid snapshot/frame streams remain hidden and retain their latest observations until matching. Invalid HUD owner/map/control or full retirement clears both. Epoch/object guards protect synchronous UI callbacks; the packet handler also stops after observation if its epoch or accepted state changed. Original self-marker semantics and native assets remain unchanged.

Fresh source bases were read against main 14c81ec44d5d7b87f2d73aa24bd2bd888cc79aa9. Independent source review covered the observer placement, null/reset contract, reentrant layer construction and post-observer guard.

RabbitMinimapReasonJoint-A completed 2026-11-15T03:51:11.465620Z + 60.139 seconds: full Client API compilation, 1,658 C# sources and 1,831 pinned inputs, csc exit 0, zero warnings/errors, 12 pre-existing CS9258 informational diagnostics, empty stderr, stable inputs and no remaining process-group members. This joint compilation includes the separately packaged practice-reason text change; that change is not included in this package. INPUTS SHA256 f732a9e3d79950556fb3d86eea3bb6292d3261988058f1be0b4b0c8a97b9a4dd; output SHA256 a7b2dcc36b8d74c2ea461a05b6e0945d10c3536eff3ec1260ffe6a20f5087b7c. The compiled output was not executed.

Native positioning, clipping, overlapping targets, actual UI callback timing, session transitions and live gameplay remain unverified. Compilation and source review are not visual or network acceptance.
