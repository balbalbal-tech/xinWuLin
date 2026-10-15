# Actual owned empty local queue consumer

The published Player owns a persistent dual-sentinel list atP+5f70 and an actual save/event node atP+5fa0. Their original constructors4d91a6→4b9cfa and4d91b8→4f3598→4f24a4→4b9cc6 are already represented by LocalQueueStorage. This change supplies those exact objects to the unchanged recovered4e72c0 consumer, not a replacement empty list.

Original4e72dc reads First before flag10/40. With an actually empty list and both flags clear, it returns without global+24, P+5fc8, payload or business callback access. The new finite entry preflights that supported domain, then runs the original consumer with its actual same-P list and fresh flag reads. Nonempty queues or timeout flags are explicitly unsupported and remain unchanged. All unavailable callbacks throw if reached. The zero iteration budget is a NEW finite guard, not an original cadence.

No queue producer, pop of actual pending work, global queue owner, persistence completion, timeout timestamp, logout or WorkA scheduler is added. P+5fc8 remains unknown on this empty branch. Existing retirement releases the actual objects and rejects stale handles; reused pool addresses receive new Player/list objects.

The preceding WorkA1080-frame branch still needs actual raw global+24 and native sender binding. It prepares raw value, Player link and GF identity, then64f77a builds native PC32 with subtype46 and signed32 raw value, checking sender then freshly reading it before invoking. Raw+24 is not accepted Core.Frame+1c and cannot be synthesized as zero. Successful isolated queue execution does not grant full WorkA or coordinator eligibility.

Validation: driver95046 exited0, Debug0 warnings/errors;14 actual owned-queue checks passed, including nonempty/timeout rejection without consumption, unknown completion timestamp, retirement and pool-address reuse. No native build, Host runner or visual test was performed.
