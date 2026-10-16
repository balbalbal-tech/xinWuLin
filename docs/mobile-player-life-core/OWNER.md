# NEW practice Player death and same-position revival

Baseline: formal `415bd48de7316603442350bdd584f23e3fe54d10`; before bytes are the verified retaliation runtime source. Validated with the unified actual Host/TCP owner-death batch.

## Explicit domain and source boundary

This is an authorized NEW practice rule: actual Player HP reaches 0 and stays dead; revival gives HP 50 of max 100, at the same actual metric position/facing, retaining MP/AP and every resource counter. It does not implement original mobile159→GScommand9, return-town selection, death penalties or original Player death scripts. It never invokes ordinary-NPC HP1/corpse/171 machinery.

Original source distinctions are recorded in `docs/mobile-player-death-gs` study (workspace source report `mobile-player-death-gs-study/RESULT.md`): flags138 bit0x200 selects Player; native 5AA992 Player death and 5BF215 revival require missing Player/item/map business. Original target destinations P87140/P87150/P8716C have proved producers and must not be replaced with an invented spawn point. This candidate has no such destination mapping.

## Actual owner and transaction contract

`NewMobileRuntimeRegistry.PrepareMetricDeath(handle, expectedRootRevision, expectedHp, expectedMaxHp)` and `PrepareMetricRevive(handle, expectedRootRevision)` return an opaque `MetricLifePreparation`. Only repeated metric, actual published/current Player connection, exact held NPC, actual live typed loaded-world owner, maxHP100 and positive pre-death HP are admitted. Revive requires this typed dead marker, actual HP0 and empty route/FIFO. Player companion flag8721C bit2 is not synthesized; unsupported values reject.

Preparation allocates replacement state and a real `MetricAction.TryStop` plan without mutation. Validation rechecks registry/handle/connection, root, spatial binding, loaded-world identity, metric-state/data reference, root revision, world revision, FIFO version, execution sequence and dead marker. Host must hold its existing between-visits/global gate and durably commit the matching whole proposal before Apply. Any failure after durable mutation is handled by Host global recovery, not rolled back with invented state.

Apply clears the actual raw FIFO and matching metric metadata/current/completed/route/events, installs the plan's same-position/same-facing idle state, and advances monotonic root/world/execution revisions. The raw C/D/S records are reset, so no prior route restarts. HP becomes 0 or 50. Actual flags138 becomes 0x202 or 0x200. The NEW stop projection installs idle action/callback, clears movement bit1448/0x1000000 and C2 bit1, but preserves all other attributes, MP/AP and resource counters. It does not claim the source companion stop callbacks executed, and does not modify unrelated target script/AI business.

## Cold initialization and heartbeat

`PrepareMetric(..., practiceDead:false)` retains all old positive-HP admission behavior. Explicit true accepts only HP0/max100/repeated with the actual typed world. The existing positive fresh-root writer builds an unpublished HP1 base, and the typed transition installs HP0/dead before publication. No external caller observes the temporary base; constructor exceptions retain existing exact-token cleanup.

Snapshot exposes `IsPracticeDead`. Registered dead roots remain live owners. `ContinueMetric` returns the distinct `NewPracticeDeadHold`, not `SourceReturned`: no native 5AA992, idle/maintenance, regeneration or command execution runs. Registry still enforces increasing accepted frames. Dead walk/stop and turn requests reject without freezing the owner; dead portal transfer readiness is false. Normal alive source gates are unchanged.

Sampling needs no broadening: original Player branch already admits this subject, and original HP-percent arithmetic encodes 0/100 as zero. Host owns actual death/revive171/172 and HP85 publication and its exact known/selection gates. This core does not publish packets.

## Validation

Unified driver62728 ended naturally with exit0, Debug0 warnings/errors and147 actual TCP checks. All8 production files match the actual source and BUILD_INPUTS_FIRST.json byte-for-byte (986 total batch inputs; no drift). The real flow earned level2, learned35, used real supply, and naturally reached HP0 after13 casts (HP4 before the lethal hit). It verified actual HP0/dead marker/NEW hold, blocked dead mutations, cold dead reload, original159(type2) request with NEW same-positionHP50 outcome, and resumed real movement/casting. MP/AP and resource owner mirrors remain part of the matched batch.

Earlier34800 stopped on the missing AcceptedCoreFrame namespace import. Only the required using was added; production9926 then completed Debug0/0. Final core leaf SHA25633093d37133481b7f1e0929ea0054adf11f3ef25cc048f6c10279f67d7e41965 is the actual147-check input.

The natural death occurred while Moving=False. This run does not claim an actual nonempty-FIFO/moving-at-death test or every stale-capability negative. The stop implementation clears those real owners, but that broader runtime coverage remains distinct. No independent SDK process was started by this source candidate. No remote Player life broadcast or original GS native death/return-town behavior is claimed.
