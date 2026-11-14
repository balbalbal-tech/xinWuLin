# NEW selected-target confirmed motion display

Shows a separate read-only label beneath the existing target panel: 最近确认：移动中 / 未移动 / 固定位置. V4 MotionKind `NEW-Chase` is only a capability classification: it does NOT prove pursuit, return-to-spawn, aggression, attack target or permission to cast. No inference from positions and no new server message/authority.

Assembler TryMotion delegates to the existing TryPose scope, local generation, life, target revision, complete-published-frame and 500ms freshness gate. Main reads only the currently selected, current complete health owner in its current V4 scope with PlayerHealthAllowsAction. It never issues a command. Existing per-frame RefreshSourceHud replaces/clears the display: >500ms, owner/map/life changes, unavailable scope and hidden HUD omit the label. Existing health/selection authority is unchanged. UI text uses a new mouse-ignoring Label below the target panel; original art is retained.

## Fresh verification
Actual production assembler, wire codec and projection compile and pass seven focused checks (text classification, complete frame, foreign generation/map/life/revision, exact 500/501ms boundary, clear). Actual Main partial and Godot UI compile against official GodotSharp 4.6.3 with explicit outer facades. Only unassigned facade CS0649 warnings; no production diagnostics. First runtime failure was a reversed synthetic attack-reference fixture, retained in VERIFICATION; fixture alone was corrected, then all checks passed.

Neither full Client nor native Godot/layout was run. Main selection/real connection and full policy loader are facades in narrow checks; the shared wire validation and complete assembler are real. Native clipping, placement and visibility still need scene acceptance; do not call this end-to-end UI verification.

Reproduction: `python3 qa/target-motion-v1/run.py --dotnet-root /path/to/dotnet --godotsharp /path/to/GodotSharp.dll`. SDK 8.0.428, refs/runtime 8.0.34, direct csc /noconfig, 512MiB GC limit, bounded steps, no NuGet/network. Only core executes; API library does not. This portable runner was prepared after the recorded run, syntax checked but not itself executed. Tests and source are copies of the passing window.
