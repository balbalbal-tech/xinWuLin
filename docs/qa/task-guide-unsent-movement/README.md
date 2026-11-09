# Preserve the unified task session after unsent movement errors

The NEW unified task/movement client now rejects malformed local movement intents before consuming a request sequence or serializing a packet. Undefined operation values, non-finite destination coordinates, and coordinates supplied to Advance/Stop/Read raise the same definitely-unsent InvalidIntentException already used by task actions. The current observation, dialogue pages, authenticated receiver and committed root stay intact. Stale observation checks still precede argument validation. Transport failures and uncertain outcomes still retire the connection.

This is NEW client error handling, not a recovered original gameplay rule. No original task values, movement authority, protocol format, rewards, equipment code, default entry, or protected source scripts are changed.

The real encrypted-loopback fixture passed 192 checks. Eight malformed requests were rejected while preserving the exact observation; committed bytes were unchanged and the next valid read consumed exactly one shared sequence. The same connection then restored the prepared Active1267 character, displayed tasks, navigated through server-authoritative movement, completed original1267/1268/1269 pages/visits/submissions, rejected duplicate rewards, and verified the cold root/history. Preparation remains real1207 earning70XP and manual upgrades spending30 before cold selection, not a new wire earning endpoint.

Reproduction: use the shared recovery-2350/runtime.lock around tests/qa/active-click-current/run_bounded.py with the existing fixture limits --timeout 120 --total-mib 1024 --process-mib 768, then bash docs/qa/task-guide-unified-ui-exchange/run.sh <fresh-root>. Do not run competing fixtures under another lock. All86 dependency DLLs from the existing pinned manifest were rehashed successfully. This test compiles the changed business-layer closure, not full Host/Client, and does not render Godot or test native mouse input.

Runtime: exit0; 54.67 seconds; peak group 754724 KiB/process 573860 KiB; no guard trigger. Historical QA artifacts remain unchanged.
