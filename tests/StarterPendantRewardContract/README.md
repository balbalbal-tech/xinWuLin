# Original starter pendant reward preconditions

Depends on `eb039c5c` source binding and NPC source evidence `56c77cb8`.
This pure component reads pinned original GS tasks 266/267, their exact 264/265 prerequisite conditions, acceptance action 241 (add Tv3359 by one), and the indivisible finish reward 254 + 246 (one original ring61 tuple 0/102/45 plus 20 XP). Native item parameters 5–11 remain preserved, not interpreted.

`ValidateCandidateDelta` checks only candidate equipment and experience portions: same owner/capacity, exactly one root revision, one new generation-1 slot4 item in a free bag cell, exactly +20 XP without overflow, and every existing instance/location unchanged. It has no mutation or grant result. The source contract has a task-specific identity hash; this is evidence, not instance authority.

Not integrated into Store, protocol or UI. A supplied instance ID or matching slot does NOT prove origin. NPC audit `e615fa45` still has no verified engine invocation/fallback for the global task hook. Real admission must validate authenticated live NPC selection, prerequisite completion bitmap, accepted task, original item-tail policy, replay, current lease/CAS and completion state. Acceptance's Tv3359 increment belongs to the acceptance transaction, not an extra increment when awarding. Actual task state, owned source instance and XP must publish atomically in one authoritative root. None of those permissions is synthesized here; no reward is issued.

Run with existing shared lock and unchanged 120s / 1024 MiB group / 768 MiB process guard:
`dotnet run --project tests/StarterPendantRewardContract/Test.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$PWD"`

This compiles actual source, reads original tables and exercises negative candidate deltas. No full Host, Client, Godot or live save is used. Full acceptance remains untested.
