# Same-owner finite heartbeat: independent static review

Date: 2026-10-14. This review reads managed source and previously extracted assembly as data only. No original GS execution, loading, emulation, SDK/build/test, Git, or Library action was performed. All reviewer writes are confined to this review directory. Behavioral results belong to the independent tester.

## Scope and status

Reviewed the actual finite-heartbeat overlay composed after the command-prefix, pure idle and pure maintenance overlays, using the neutral command-prefix validation tree as the underlying authority implementation. Portable content hashes are recorded separately; paths in that manifest are relative to their named logical roots.

Status: PASS, conditional finite static review. Final candidate manifest SHA256 is4f469e8c4c31364faaae71a2a80162f128361750b2e9d41adaf0d60f855274cf. No unresolved semantic defect found in the current nine-file full-heartbeat overlay after its typed-stage correction and narrow movement-bit profile expansion. This is a conditional finite managed closure, not production admission, selected template initialization, native allocation, network readiness, or all gameplay behavior.

## Findings and dispositions

1. The first candidate incorrectly used the walking-only ApplyPreparedRootEffects hook for changed attribute dictionaries. That hook requires the exact prior dictionary reference. The independent tester observed frame1 c1 failure; this review independently confirmed the source cause. Fixed by private whole-stage validators and direct same-owner commits. The original walking hook is unchanged.
2. The first replacement checked and allocated per-operation inside the commit loop. Reviewer requested validation before any stage mutation and explicit target bounds. Fixed: ValidateIdlePreparedStage and ValidateMaintenancePreparedStage validate the sequential intermediate roots and scalar chains first. Idle attribute targets are2/3/4/f plus18c4; maintenance targets2/3/4/f/11,80000-clear and held18d4/18b4; outer target is c1 bit4000 only. No public arbitrary setter was added.
3. Logical writer saturation intentionally summarizes native temporary wrapped store and saturation correction into one60abe0 operation effect. Source60ac38→60ac5a contains only internal scalar loads/tests/branches, no intervening external observer or callback. Root explicitly approved this consistent logical-writer granularity; maintenance README accurately discloses it. This is an explicit abstraction, not raw-store-by-store fidelity. Separate zero-delta calls and later caps remain separate effects.
4. FullHeartbeatCompleted means this invocation reached a genuine source return, including native early/dedup returns. It does not mean a previous unsupported stage resumed. Documentation now states this; Prefix and BoundaryPc distinguish the paths. Native stamped same-frame behavior must not be changed into replay.
5. Real successful walking sets1448 bit1000000; original pure maintenance flags==0 profile then conservatively refuses. Static maintenance evidence shows this bit is inert under the admitted profile: the direct flag store only clears80000, and reached mask getters test4000 and8. Fixed in the integration overlay only: the exact admitted set is0 or1000000, preserving the flag. The pure maintenance overlay is unchanged. Independent diff and assembly comparison confirmed the one-condition expansion; broad arbitrary-flag admission is not justified by this review.

## Positive checks

- Entry genuinely invokes the held root's5aa094 stamp/dedup routine once, then the existing positive-alive prefix and dispatcher. There is no caller-supplied completion token and no second prefix entry.
- Prefix public API retains its old TailPending behavior; its diff is limited to private core factoring and retaining the outer busy guard for full invocations.
- One nonreentrant gate spans the real held root, original FIFO, canonical WalkState.Data, walk application, idle continuation, maintenance, and outer tail. Prefix/action commits remain visible on later unsupported stages.
- Pre-invocation observations check exact held object identity, expected revision and nonempty provenance before mutations. Post-action maintenance captures attributes/flags from canonical Data, other fields from actual held backing, and uses the same accepted uint32 frame reinterpreted signed for native remainder. External player/global/address observations remain explicit stable host attestations, not authenticated native admission.
- Idle regeneration occurs only at the actual unsupported5bc880 boundary for the selected action0 callback. Ordinary idle increments and successful walking callbacks are not invoked again. Frozen idle supports the182-call cycle, gated HP/MP, source arithmetic, decay ordering, and reset only after both decays.
- Header topology is read from actual held bytes: ring+a50/+a58, vector triples+a78/+a90/+aa8, lists+c58/+c88 with links at+8/+10/+20/+28, and tree color/root/left/right/count at+ac8/+ad0/+ad8/+ae0/+ae8. Unknowns never become fabricated empty collections.
- Attribute arrays are canonical.18d4 and WORD18b4 remain only in held backing. Maintenance revision/identity and intermediate before/after chains are validated, avoiding a second mutable live counter store.
- Source maintenance8/9/18/36/54/108/180 cadences are present. Resource upper bounds use signed comparisons, slot11 regeneration/cap uses the source else-negative ordering, and HP writer gate reads188/189/117/118 remain in order. Global divisor is low32(600*R), rejected when reached and zero, with no default18 substitution.
-18d4 is unconditionally decremented using low32 wrap, including0→-1 and INT_MIN→INT_MAX; previous zero causes mandatory80000-clear first. WORD18b4 stores0 even unchanged. No clamp or fresh-counter reseeding is introduced.
- Outer maintenance cannot be bypassed with fabricated flag80. Tail reads current post-maintenance flags and c1. Nonplayers avoid player/skill/map reads. Genuine player40000 early return skips all later gates, as source does.
- Player skill closure uses actual14d8 child index→same-root pool slot, nonzero active+c (including negative), and known empty17b0. Player observations require canonical13c equality, bounds and matching lifetime references.
- Trigger lookup uses the owned current world and X-major32*x+y indexing; the six source IDs set4000, all others clear it, out-of-range cells return trigger0 after genuine region validation. Other c1 bits remain intact.
- Normal outer tail always writes c1 mode0 even unchanged, requires actual same-root attribute owner, and follows the player bit8→flag2 equality path without invented transport. Missing owner, unknowns, unsynchronized flags, positive1920, kind7 and off-profile flags do not fake ordinary full return.
- NEW observation import writes only observed14d0 and same-root owner link, advances revision and requires live ownership. Its documentation explicitly distinguishes this from native606d74 and fresh construction/admission.
- Disposal/invalidation and ordinary bound authority restrictions remain enforced. Full finally releases busy; no external callback or caller-selected effect applier was introduced.

## Deliberate differences and residual limits

Whole-stage preflight is NEW safety policy: a later unsupported condition is refused before writes in that stage, rather than reproducing native partial writes. Earlier stages are retained. Stable external observations and stricter valid lifetime/pool/region checks are also NEW. Logical writer effects are not raw machine-access traces. Ordinary allocation/runtime failures are not claimed to be transactionally rollback-safe; diagnostic record allocation still exists.

Read-only static review is not a build or behavioral pass. The independent tester must rerun the final exact composition, including10800 genuine frames, walking, mandatory unchanged c1, trigger/player gates, late unsupported cases, disposal/reentry, current observation import, counter wrapping and resource saturation.
