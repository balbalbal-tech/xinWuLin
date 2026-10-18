# Bounded Density/Field Wander source buffering

The existing server-only `--mobile-source-movement-buffer true` flag remains default-off and still requires SourceLoop. This batch extends the proved-Wander lane from the single28732 tier to the already implemented three-target DensityWander and29-target FieldWander tiers. No new client capability or packet layout is introduced.

## Exactly the existing tiers

The original map25 walk-demo profile remains accepted. The added EquipmentCrossMap mode still requires initial map25 or8, Practice, Wander and their existing growth/story/navigation/bounded-portal dependencies. Density must agree with DensityWander, and Field with FieldWander; Field still depends on Density. These select the original single, three, or29 target lists. Both Chase and DensityChase remain rejected in this buffered mode. Incomplete combinations remain rejected rather than implicitly enabling a movement capability.

The sender now uses the existing `MobileCombatWanderTarget` definition lookup rather than a hard-coded28732 check. That lookup selects the actual1183/4058 definitions, not an arbitrary numeric range. Existing recipient capability/ready/selection/known-entry/exact-creation/instance/sender checks still run first. Chase-owned notifications and every notification without matching `SourceDispatch` use the existing immediate-prefix barrier.

## Per-object proof, one clock, one writer

Every `ContinueWithWalkNotifications` invocation holds one actual root and accepts a frame only once. The PracticeWander bridge permits at most one successful command callback and one resulting public notification per root in that accepted frame. The canonical bridge independently matches its root, lifetime, creation, UID, frame and command kind. A source proof for one NPC never classifies its neighbors' notifications. Original callback and post-sync public snapshots remain separate; natural arrival217 and same-frame command2→arrival217 are unproved immediate notifications.

The existing map sampler visits its fixed subjects once at the existing core stage. The single Host drain owner observes only the normal accepted main tail and normal outer return. It is not invoked per NPC or reset by a portal, replacement NPC or late connection. In the initial toggle state, odd accepted frames have the main opportunity and even frames the outer opportunity. This says nothing about unimplemented full GS WorldSet or AOI production.

The same single writer owns all packets. Its64-frame/1MiB budget includes held, ready and in-flight work, as well as immediate/control and atomic skill batches. At most29 Wander notifications can be produced by these roots in one accepted visit; this is not a guarantee that the total queue cannot reach capacity. Slow network output can accumulate multiple rounds or combine with other traffic. Existing capacity failure closes the connection, without retrying a written prefix or rolling back source actions. No queue size, batching, coalescing or failure rule is changed here.

## Unchanged gameplay/source limits

The existing29 unique identities and original configured coordinates remain unchanged. There is no added duplicate28741. Birth/death/reconstruction, per-creation clocks, NEW per-target random streams, navigation, queue eligibility, source range and private occupancy remain unchanged. Private per-NPC occupancy does not supply mutual avoidance. Existing incomplete original Region_S coverage and same-region/navigation rejection remain visible; the feature does not promise all29 will move simultaneously or that every candidate movement is legal.

## Bounded validation

The first actual Host/Networking build succeeded with0 warnings and0 errors (1:59.05). The first `tests/MobileFieldSourceBuffer` TCP run completed63 checks with natural exit0. Production and fixture bytes did not change during validation. The build used the current69-project/1107-input closure; all inputs, the original map package and the three native bridges matched again after the run.

Both fresh SourceLoop runs navigated map25→8 through the real portal and retained all29 current object creations. Buffer off observed naturally completed28736 and28742; buffer on observed28736 and28785. Each checked root produced actual215 followed by natural unproved217, increased its source revision, changed actual position and kept the same source/client creation. The off run also observed starts from28785 and28817 without claiming those additional roots completed during its window.

The enabled run recorded global main/outer339/339, toggle1, source admitted/written2/2, opportunity releases2, barrier releases0 and peak reserved frames2 within the unchanged64-frame/1MiB budget. Natural217 used the immediate path; no held prefix remained at that live barrier. Prior pure barrier tests remain separate evidence. The disabled run kept the original immediate writer with zero source/drain counters. Actual accepted-frame totals at the ends were375 off and339 on, with zero CPU-forced acceptances observed. Both socket/writer/source-loop shutdowns joined normally.

No command was forced and RNG, time, HP and scheduling were not modified. This finite observation does not establish29 simultaneous movement, no backpressure under slow output or complete original automatic AI. It does not rerun combat, death or reconstruction.

Old walk-demo and single-tier configuration remain checked in the focused entry. Earlier single-Wander, pure-order and provenance results remain separate prerequisite evidence, not new results for this batch. No GUI, Chase, remote-combat combination or exhaustive backpressure matrix is claimed.
