# Finite ordinary post-action maintenance

This NEW managed module closes only the observed initialized-empty, living-resource profile of source `5afb1a..5b4482`, including the three-empty-collection `60cfde` call. It is not an action dispatcher, current-template initialization proof, heartbeat authority, or the outer tail `5aaaf9..5aaec4`.

## API and ownership

`FiniteMaintenance.Prepare(canonicalRoot, observations, intFrame)` performs allocation-only whole-plan preflight then records proposed source writes. No owner mutation, external callback, owner ticket or maintenance-completed token is issued. Unknown scalars and missing attributes fail closed. A supplied zero is known only if its owner actually observed it or retained unmodified source construction provenance; merely instantiating these records does not establish production readiness.

`canonicalRoot.Attributes`, `Flags138` and `Flags1448` refer to the existing WalkState.Data snapshot. The additional root fields, counter18D4 and WORD18B4 are immutable observations of the single held-root backing. They must never become a parallel mutable store. Collection snapshots require exact root-lifetime object identity, matching revision and nonempty provenance plus actual initialized header shape. Raw pointers are source observation identifiers, never dereferenced by this implementation. Ring self-links, both two-sentinel lists, all three vectors and tree root/left/right/count/color are checked separately. All-zero lists and null-as-tree-end are rejected. The header validation admits retained allocation vectors whose begin=end and capacity>=end; their allocated lifetime must be part of the authoritative observation provenance. The pure planner does not authenticate caller-supplied objects or provenance strings.

`MaintenanceCommitPreparation.Prepare` regenerates and validates the immutable ordered effects against current observations and preallocates each immutable canonical RootAfter snapshot. It returns no authority ticket and executes no writes. A future single-owner composition must hold the existing root/FIFO gate, fence actual root lifetime/reference, root and world revisions and frame, validate all prepared operations before the first commit, then apply each logical operation in order to canonical Data or held backing. No callbacks, delegate appliers or caller-selected raw root offsets are accepted. Whole-plan rejection is explicitly NEW host safety behavior, not native rollback. Owner integration and outer-tail completion are not implemented here.

## Semantics and trace granularity

Source frame is a signed 32-bit stable observation. Every due 8/9/18/36/54/108/180 cadence executes. There are no frame exclusions, fake skip flags, clock substitutions or no-effects Boolean. The trace records branch-relevant calls/getters and logical scalar writer invocations, not every machine load or raw store. Preflight reads are host checks and are not mislabeled native getter trace. Repeated getters use the same serialized stable-state observation: NEW adaptation requiring no concurrent mutation.

A logical `60abe0` operation includes native low32 addition and same-sign saturation. Native overflow first writes wrapped bits (`60ac38` / `60ac99`) and may correct them (`60ac5a` / `60acb7`); mode0 assignment is `60acee`. These internal writes are intentionally summarized as one logical writer effect because no callback or external observer intervenes on the admitted branch. All zero-delta writer invocations remain separate effects, as do subsequent caps. Evidence preserves the raw sequence. HP writers retain gate reads188,189,117,118 in order; no side-effectful off-profile HP behavior is admitted.

Every180 frames: counter18D4 is unconditionally decremented using low32 signed wrap; source fresh reset initial2 is NOT reapplied. When its previous value equals0, flags1448 clear80000 is a mandatory store, then decrement. WORD18B4 always stores0. Source globalR has startup18 but runtime setter allows0; no fallback18 is supplied. The divisor is low32(600*R), rejected if zero only when reached. Multiples of600 cannot yield -1, so signed INT_MIN/-1 division is impossible. Negative/wrapped divisors otherwise retain signed remainder.

Slot11 gets real +1 regeneration each108th frame under the admitted clear mask8, followed by the source upper-cap/else-negative path each36th frame. Zero-coefficient HP/MP/third resource nine-frame writes,180-frame HP/MP writes and decay3/4 assignments are retained.

## Verification status

Source pins and original static contracts are included under maintenance/ and effects/. The ELF was only read as data by upstream static extractors, never executed, loaded or emulated. This implementation pass performed no SDK command, Git or Library action. Independent behavioral tests belong to the integration gate; no build/test success is claimed here.
