# Optional real queued NPC stop → mobile217

Keep the existing `new-mobile-ordinary-creature-walk-demo-v1` launch and client settings. The server may additionally use `--mobile-npc-stop-after-steps 2`. This exact value is accepted only for that profile on map25. Without it, the original one-metre complete-route demo remains unchanged. No new authentication profile or client flag is needed.

The optional rule is NEW temporary gameplay: after two actual committed movement callbacks, enqueue one command1 into the same held NPC FIFO. Zero movement, blocked prefixes and idle callbacks do not count. The following accepted heartbeat executes the real command1; queue insertion never sends a packet.

GS source boundary: command1 dispatch table → `5ae4b8 → 5b6276`; ordinary nonPlayer skips companion handling, clears18b0/18c4 and installsaction0. After success, `5af4a6` copiesC→S; command1 does not packA99. `5afb01 → 64935a` requestsPC26, before the selected idle callback. This is not the separate immediatePC27 route. The mobile217 payload is an explicit NEW cross-version bridge containing the same committed metric position and direction. It uses the existing current-region budget100/receiver gates, with current Ready/known/creation/instance/lease checks. Natural arrival does not emit217.

The existing client217 consumer cancels its path and performs SmoothStop toward that position while retaining the Entry/creation. Unknown or reselected observers still receive normal truthful82 and do not replay the historical stop event. No new timer or client movement formula is introduced.

Validation: final Debug build0 warnings/errors and37 targeted checks passed (session10641, natural exit0), using actual TCP and controlled production Breathe. Checks include strict option admission, real queued-command ordering, sameEntry SmoothStop, truthful rediscovery82 and the unchanged full-route default. No engine test claimed.

The final server composition retains published Map8NPC and per-map sampler ownership (main42d3c509); only the non-crossmap map25 walk constructor receives the optional stop setting. The first old-base run also passed37. During the final rebase, a compile caught an omitted already-published turn84 client registry dependency; importing its exact published bytes resolved it without changing217 production code. Final test inputs use the published Map8/turn84 network sources.
