# Source-backed missile expiry dispatch boundary

## Gap and implemented slice

FEATURE-GAPS §222 identifies an actual missing prerequisite for admitting additional player/monster missiles: the finite ordinary/Daxumi timing helpers cannot represent the original ordered expiry-effect and retirement-request path. This new component does not widen those helpers or enable a skill. It makes that source path executable with explicit required dependencies and reuses the existing actual `MissileSuccessorDispatch.Run6a3260` component.

`VisitPhaseOne` covers only original e2494c entry through e24a17. Negative signed slot90 requests forced retirement immediately. Otherwise it observes template20, compares signed slot88/life08 and speed0C, preserving template kinds1/2's speed exception. Nontermination returns an explicit continuation boundary, not a simulated movement result. Termination re-queries current template28 and field50, optionally enters e27224, then requests e275c4(force0,arg0) after any normally returning effect, even if it changed phase. The result says retirement was requested, never that the slot was freed.

`EnterEffect` covers e27224. Zero argument falls back to signed byte38 without clamping; phase8C becomes2. Global frame is read before current CC, with signed inclusive comparison before the mandatory e25d96 dependency. The current skill30 is read after that callback for selector47. A positive result re-reads skill30 before invoking actual successor stage1. A negative successor return is not interpreted as damage, successful emission or a reason to skip retirement. Exceptions preserve earlier writes and do not fabricate the next call using finally.

## Original evidence and NEW boundary

Evidence is the already-retained full assembly in `docs/reverse/gs-ai/phase2/payload/evidence/e2494c.asm` and `e27224.asm`, with existing §222 byte pins:1902bytes SHA256 `5c1a45f3b02825c54ddd1afbff87246c66cc4a4c70773fe742b31f435662677e` and163bytes SHA256 `4eed40883dcfe64d9383bd4ba80af2b49e0b27774d1602db205f7591bac48b6e`. The existing verifier checks those byte columns, source pins and ordered calls. This is not a fresh ELF/FDE derivation and does not execute GS.

NEW decisions are the managed interfaces, explicit return boundary, argument-null failures, and finite dependency composition. No NEW combat timing, damage formula, default enablement, networking, authorization or save change is added. This reached-body slice has no per-intent deduplication or current-owner admission; its caller must establish the phase and lifetime, rather than treating repeated calls as idempotent capabilities. e25d96 remains a required observed leaf, not a fake success implementation. e275c4 remains a required request dependency, not physical freeing. Existing finite BasicAttack/Daxumi helpers are unchanged.

## Validation status

One exclusive first run passed the existing retained-assembly byte-pin verifier and a Release build with zero warnings/errors. The source-linked fixture passed451 assertions. It links the new component plus the actual existing successor component; memory/template/effect/emission/retirement adapters are explicit fakes. Coverage includes signed gate extremes, inclusive frame equality, fresh template observation, effect mutation, post-selector skill re-read, signed-byte fallback, current-CC read after the global-frame dependency, actual successor admission rejection, and partial effects retained after effect/successor/retirement exceptions. This does not establish damage, a real runtime owner, live navigation, TCP or Main acceptance.

The unchanged shared lock and bounded-run guard enforced120s,1024MiB group/768MiB process,2415919104B preflight and2281701376B disk-stop. Original32MiB output/tmp limits remain, with this target additionally capped at2MiB. Actual run3.01s, peak group297484KiB/process153516KiB, exit0/no bounded failure, target348160B, free10561753088B. `first.disk.json` and `first.log.result.json` retain the guard results; raw log and build outputs stay local. No prior failure/evidence was deleted or relabeled, and no original GS executable/ELF or frozen scene target was run.

## Next implementation priorities and blockers

1. Complete this ordered dispatch slice with source-pin verification and bounded execution. This closes a prerequisite, not §222's actual owner-admission requirement.
2. Restore e275c4's phase3/selector48 successor and forced world-message request using its already-retained full assembly. Forced retirement enqueues world message0xFA1; ordinary retirement changes phase and can dispatch stage2. Neither means immediate physical release.
3. Obtain the actual candidate skill/template+50 and selectors47/48, then prove excluded paths or bind supported effect/retirement owners. Existing finite release rejects nonempty skill/association state, so it cannot safely be reused as a no-op cleanup. Exact current world, pool slot, NPC creation, association cleanup and disposal order remain concrete integration requirements.
4. Only after those prerequisites, admit one explicitly scoped skill through its actual ordinary-player or monster owner and verify real lifecycle/damage/release separately. Do not substitute a pure timing pass for this integration.

The separately attempted directional-windup/Godot resource target remains frozen; this work neither retries nor bypasses it. No large Host closure or entire Client build is part of this change.
