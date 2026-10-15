# Metric subject admission at actual Ready

Status: static implementation and test plan only. No SDK/Git execution. Frozen133 remains unchanged. BASELINE.json identifies its133 manifest and446 exact hashed build inputs. baseline-source retains the untouched production preimage plus the exact same new test program/project. This is not a full main checkout. JSON GameConnection is the same approved stable input already used by133; adapter49 is not required by this Host-only scope.

## Observable behavior being changed

Current BeginMobileSelection prepares, binds the real lease, publishes, and adds the runtime subject before45. StableCurrentRegionSampler.TryDetachReceiver leaves activation19->18; Visit at nonzero activation updates every subject. Therefore a subsequent actual selection can receive18 NPC heartbeat/save opportunities before Ready, despite having no receiver. The first fresh Host with activation0 does not exercise this window. The planned baseline proof uses real TCP leave/select plus the production Breathe seam and asserts18 heartbeats,18 saves and increased root revision. Until executed this is a static causal prediction, not a reproduced result.

Only MobileBootstrap.cs changes. Metric Prepare/root/lease/Publish are unchanged, and the same prepared StableSourceSubject remains on MobileSelection. Only TryAddSubject moves into actual45. Idle/static profile behavior remains unchanged.

Ready under the existing Host gate: existing authority/current-lease check -> TryAddSubject(exact prepared subject) -> default-null internal test hook -> revalidate the SAME captured lease and Stop -> TryAttachReceiver -> record ReceiverIndex/Ready. Local addedHere is set only after successful TryAdd. Before this commit, finally removes only that exact subject on failure or ordinary closing return. It does not restore activation, reset cursor, remove a competing receiver, clear the prepared identity, or claim rollback of source side effects. Post-commit sends/closing use normal retirement. Existing RetireMobileSelection removes by exact subject identity; a pending never-admitted subject returnsfalse and cannot remove another subject.

The test hook is internal, defaultnull, no wire/config switch. It exists at the real45 boundary for deterministic receiver conflict, exception and off-gate Stop injection. Source identity failures retain their existing exception outcome; only the already-supported exact-current closing outcome returns normally.

## Source boundary

Retained GS Ready6745d6: pool lookup67460c, NPC+178 lookup67463d, NPC+10c qualification67464a; object attach6746c8->6ceffc, occupancy67473e->6cfab6 (mode2 iff kind4, else0), receiver attach67477c->6dd9c4. Receiver6d0e58 uses real Player nodeP+5f48 with countP+5f64 and poolindex1..1799. Attach activates current/neighbors but does not enumerate all objects or reset shared cursor. Special relocation and all later mandatory Ready services are outside this change.

This NEW current-region Metric admission preserves object-before-receiver order but DOES NOT implement native occupancy, receiver intrusive backing, or full6745d6. Metric native location/context/world/occupancy remain unknown. Its current metricMembers are an existing private motion-authority reservation, not a native Region byte-plane. No source-derived ordinary82 producer, task/checker schedule, full-map transition, neighbor AOI or combat is added.

## Tests prepared, not yet executed

1. Same test program baseline mode --baseline-proof against untouched133: both Metric audiences, trueReady/oneBreathe/leave -> residual18 -> reselect without45 ->18 actualBreathe visits. Require exact heartbeat/save increments and source revision change; preserve full logs.
2. Fixed source same flow: prepared root/Player/link stilllive but no sampler subject or receiver.18 visits drain activation naturally, only staticsubject updates; current resources/rootrevision/save revision stay unchanged. Ready adds exact subject then receiver with unchanged cursor, next actualvisit ticks/saves once. Duplicate45 (FIFO Ping fence) cannot readmit/republish/reset.
3. Pending selection replacement and actualdisconnect retire exact root/lease without changing staticmember.
4. Ready subjectcapacity refusal preserves every preexisting subject and cursor/activation, grants no receiver, and keeps Host alive. Synthetic fill is test-owned only and never ticked. Unexpected admission fault remains observable at Dispose join.
5. After-subject receiverconflict preserves test-owned competitor and removes only newly addedsubject; later cleanup uses normaldetach19->18. Injected precommitIOException and precise-currentStop likewise remove subject/noactoroutput. Cancellation task is observed outsideHostgate. Host token remainslive.
6. Existing133 MobilePlayerBacking actualperiodic closing-window cases, MobileRuntimeAdmission, MobileMetricTransaction, MobileRepeatedProfile and owner-HP server fixture remain regression targets. Initial run order and SDK allocation are coordinator-owned.

Negative-control plan after positive confirmation: restore old eager-add/don't defer; omit precommit exactsubject removal; remove posthook Stop validation; bypass duplicateReady guard. Every mutation must compile and fail a designated assertion, then restore exact reviewed bytes and rerun final configurations. No mutation has run.

## Complete82 source checklist (not this implementation)

Known existing current input: one canonical Player/NPC, exact lease, Metric position/facing, HP/MaxHP and MP/MaxMP; name/level/EXP and narrowly validated initial inventory fromBusinessStore. Mobile I64[3,4,5,6] maps HP/MaxHP/MP/MaxMP; Third->AP is not proved.

Existing fixed assets: spawn24849->prototype1116->model4075; prototype race1/camp0/element0/leftweapon0/rightweapon3035 and four baseline speeds0. Source export lookup byentry is proved; prototypelevel80 differs fromspawnlevel0. These are template facts, not a live NPC instance.22 prototypebools are not a proved runtimeflag packing. respawn/deadDisappear60000 are not Locatable lifetime.

Creature fullbody needs25I32/24I64 andalltails; ordinaryPlayer38I32/80I64 andPlayer tails. Current partialbuilders don't establish allflags/resources/potential/relations/lifetime/movement/buff/cooldown/guild/title fields. CreateConfig1011 has noCharPrototype key;900 remains handwrittenFakeServer diagnostic. Locatable lifetime0 has a meaning; only-1 means indefinite. No mandatoryunknown may be filled0.

The separate ordinaryGodot adapter supports controlledmale1011 andCreature1116/4075/24849 assets via dedicatedQA; default network bootstrap/twoobjectcap remains. Realordinary82 needs explicit profile/ingress and source-qualified fullbody. Multiplayer additionally needs realmultiplePlayerpoolentries andsharedworld/region ownership; current registry isoneconcurrentruntime. This plan does not request user-supplied data or create a placeholder provider.
