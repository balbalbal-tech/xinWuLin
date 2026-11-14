# NEW confirmed position samples (default off)

An optional scene overlay displays only already-confirmed player position samples. It is not a complete travelled path, a remaining route, or a prediction. It does not issue requests, change permissions, run local pathfinding, or join sparse samples with lines.

The current mounted world owns a small program-generated dot node and an explicit `显示已确认位置采样` toggle, initially off. Samples require the current ordinary-life world/receive owner and the actual actor's admitted motion owner, world revision and command. A Position arriving before its corresponding motion frame is not guessed or sampled. New command clears points; new world, actor, owner or life recreates the overlay with its toggle off. Death, travel-in-flight and motion retirement remove the node. Exiting the tree disposes its instance mesh, sphere mesh and material. Samples are separate from the actor's rendered/predicted pose.

The bounded buffer holds at most 128 points. Consecutive samples less than 0.25 source-coordinate units apart are omitted; this is a spatial distance threshold, not a time sampling rate. Oldest points are discarded at capacity. No line is inferred between dots. The marker is a small cyan sphere, unshaded, translucent and without a shadow; actual visual placement, UI overlap and rendering quality have not been accepted in a native scene.

Verification uses the real pure buffer and a complete recovered client type-graph overlay, preserving all QA and official Godot generator/API. It does not run Godot, Main, Auth, Store, any compiled application, or a network session. Resource packaging, asset-subtree C# inventory and engine/native acceptance remain outside this check. No missing or restricted resource was retrieved.

Final type check: 2026-11-14T09:02:19.022758Z, 58.84 seconds, exit 0, 1599 C# inputs (1597 real client sources and two auxiliary sources). Published Travel and confirmed-record-map changes are included. Input hashes unchanged; process group empty. Informational compiler diagnostics are preserved. Pure buffer checks compiled and ran in 0.84 seconds; scene resources and lifecycle were source-reviewed, not executed.
