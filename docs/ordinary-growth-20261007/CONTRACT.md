# Ordinary manual level growth, 1–12

This slice operates on authenticated ordinary onboarding characters. Current level/potential stay in `Gameplay.Actors`; current EXP, HP and inventory stay in the same `AdventurePlayers` object. It never creates a legacy `PlayerGrowth`, Wanted, combat-QA or mature active-skill profile. Full original skills implemented by this slice: **0**.

Enable explicitly with `--ordinary-growth-data server-business/ModernLua/data/player-growth --ordinary-growth-experience-data server-business/Online/WantedCombat/ExperienceSources`, together with the existing adventure navigation. A persisted ordinary-growth receipt requires these sources on cold startup. Ordinary growth does not require or enable legacy Wanted lifecycle/combat.

## Source boundary

Source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- Exact ordinary `settings/uplevel.txt`: SHA256 `48253d936e687e54cc4c52d7e2f0ece05809a68f249178680cab5e43f8eb8511`. Target2–12 EXP costs: 10,20,40,80,140,245,429,643,965,1302,1758. Potential gains:3 through target9,4 through target12. Every row is checked against the pinned source at service construction.
- Seven original Lua/source inputs are admitted by their pinned SHA256 and Git-blob identities through the existing `VerifiedPlayerGrowthEntry`. The finite module derives to SHA256 `dc04adfbce5b756fa4b98eb692720890d24b947406f09433e22984f07113e6a5`.
- The existing documented `SendScript2VM`→same-player local dispatch transformation is retained. Official protected Lua5.5.1 executes `OnLevelUp(previousLevel)`→`levelTianMing`, observes the staged new level, calls `CreateTrigger(1,2024,2024)` then `ContinueTimer(handle)`, and takes the source `<70` return. Unexpected host calls or ordering abort the private proposal.
- The additive `growth_lua_run_ordinary_level_up` entry passes the previous level correctly. The legacy `growth_lua_run_level_up` ABI and86→87 argument behavior are unchanged. Original GS and its Lua VM are never started.

## Explicit NEW rules

One accepted request buys one level, capped at12. Current earned content through task278 provides1110EXP: seven manual purchases reach8, leave146EXP and grant21unallocated potential. Level9 still costs643. There is no EXP injection, auto-level, derived-stat refresh, allocation, autoheal or skill unlock. HP/MaxHp and cash remain unchanged.

An absent growth section can be adopted only by an otherwise valid ordinary level1/potential0 profile. A profile with unknown potential or an unexplained higher level is not reconstructed. Existing isolated QA ownership cannot use this service.

Each accepted purchase creates exactly one logical timer, indexed by character ID/generation plus handle1–11. The timer is due1000ms after trusted UTC acceptance. At most one is pending; a new level purchase waits for its durable completion. A due timer runs only for an authenticated selected owner, after source/save/movement/combat/interaction gates allow it. Offline elapsed time never creates catch-up firings. Cold loading alone does not execute a timer. The next eligible authenticated scheduler pass executes the overdue timer once.

The timer executes source `OnTimer`→`onreadingbookapp`. The own inventory must have no item in slot11. The explicit NEW binding returns equipment index0, then Lua **nil** for appendix65537 of that empty slot. Numeric0 is not used as a substitute for nil. NPC identity uses an explicit own character-ID binding, behavior0 is the declared no-reading state, and timer-context task2499=0 is its sole authority. Task2499 is not inserted into the player's quest map. UTC seconds come from the server clock. Consequently source reading-speed/task writes do not run. An equipped book or unsupported callback context produces a visible failure and leaves the obligation pending.

Original timing cadence, repeat/duplicate-trigger semantics, NPC index mapping, empty-slot defaults, offline scheduling, native HP refresh and rollback semantics remain unproved. The choices above are NEW finite policies.

## Transactions, replay and ownership

The wire accepts only a request ID, generation, expected actor revision and expected player revision. Selected authenticated ownership supplies the character. Strict JSON rejects injected player ID, EXP, level, potential, HP and cost fields.

Each operation clones the full canonical snapshot, stages arithmetic/source callback/timer/receipt, validates all domains and reserved capacity, rechecks owner and revisions, then asks the owning store to replace that exact snapshot durably. Only then does a preallocated synchronous publication replace the relevant fields while preserving live state/player/actor/economy/inventory identity. Failures before replacement publish no partial arithmetic, callback, adoption or timer. This atomic handoff/rollback is a NEW policy, not original source exception semantics.

All11 purchase receipts are retained. A repeated request with the same generation/revision intent returns the existing result against current authority; a changed payload under the same ID is rejected. Cold restart and a lost network reply cannot buy another level. The response is sent before subsequent changed/story/actor/world projections. Old NPC/story/training contexts are retired after success. Actor and player revision fences remain separate in the client.

Every pending timer protects2048bytes in the global snapshot and Adventure section budgets, plus128bytes in the actor budget. Other producers cannot spend that reservation. A purchase also reserves one later actor/player revision for timer completion; when only that revision remains, same-actor mutation and movement ticks defer until the timer commits. A failed timer save retains the pending canonical obligation and blocks new mutation while its authenticated selected owner remains active. Logout, disconnection, character switching or silent authentication expiry retires only the discarded proposal’s volatile retry marker; the durable pending receipt and capacity reservation remain unchanged, with no offline Lua execution. Another live owner can continue. On authenticated reselection the pending timer is retried and committed once. Cleanup checks the actual selected-owner set, so a retiring old peer cannot erase a live replacement peer’s barrier. A deferred read-only recovery notification refreshes equal-revision Saved=true views after the global barrier clears, including static skill menus. An ambiguous durable-publication contract fails closed: a shared-store write guard and shutdown path preserve the durable proposal instead of replacing it with stale live state. Cold restart admits the already durable receipt and resolves replay.

## UI and remaining work

The recovered `MainWindow/$Manuallevelup` arrow and existing bag upgrade button submit the new intent. The bag displays authoritative level, EXP, potential and next cost. The original inactive fighting/charm rows are temporarily enabled only for an admitted ordinary growth view and labelled 等级/潜能 under an explicit NEW display mapping. Their original 战力/魅力 functions remain pending; this is not a recovered attribute-allocation feature. Original geometry and assets are unchanged. Pending requests disable repeated clicks and retry identical IDs; character/authentication changes retire pending state. Delayed story/world replies cannot replace a newer level/EXP projection.

The next sect chain is still separate work. Source task302 grants33/34 free; this implementation does not substitute paid teacher purchases, implement those quests/skills/worlds, resolve task279's missing prize7003, or claim full original-client/server parity. Task274's existing documented Unknown actions7001/7002 remain explicit omissions under their town policy.

Verification status is recorded separately in `VALIDATION.json`. Domain arithmetic fixtures are explicitly labelled; only the TCP suite can establish the real normal261–278 earned journey. A build or protocol test is not rendered UI acceptance.
