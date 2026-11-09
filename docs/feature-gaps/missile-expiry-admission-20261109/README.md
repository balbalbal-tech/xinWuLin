# Expiry-effect admission for the bounded missile helpers

This extends FEATURE-GAPS 220 with a **current-code admission checklist**, not another reconstruction of phase-one cadence. Baseline: `a880a81031e23b1f618b0a80f250d75735b762fd`. No gameplay implementation or runtime test is included.

## The exact mismatch to check before admitting another skill

`server-business/Online/ActiveSkills/BasicAttackMissileSource.cs:5–11` declares a NEW accepted-Core adapter and returns one fixed prototype 74 allocation with delay 5 and life 11. Its `InspectTick` at lines 14–25 returns a single timing action. At expiry, after the activation-frame guard, it returns Retire without accepting a template expiry-effect flag or an effect callback.

`server-business/Online/ActiveSkills/DaxumiMissileSource.cs:6–16` explicitly limits the profile to stationary, speed 100, life modifier 0, one stage and one missile, with no Next stage. Lines 22–34 delegate timing to `StationaryMissileLifecycle`. These source helpers do not offer a general native phase-one expiry API. That is an intentional finite domain, not evidence of a bug in the admitted attacks.

The native expiry branch differs structurally: `docs/reverse/gs-ai/phase2/payload/evidence/e2494c.asm:31–65` first reaches the lifespan/speed termination gate, re-reads the template, and, when field +0x50 is nonzero, calls `e27224` at `e249fc` before calling `e275c4(force=0,arg=0)` at `e24a12`. Even when the first call changes object state, the next call is still present in the caller's normal path. This cannot be represented as “choose phase 2 OR retire” or “queue phase 2 for the next accepted-Core frame”.

That first call is not just a display flag. The already-pinned `e27224.asm:19–52` writes phase 2, conditionally calls `e25d96` after its global-frame gate, then independently checks selector 0x47 and may call `6a3260(skill,1,arg)`. This audit does not prove e25d96 applied damage, that 6a3260 emitted a child, or that e275c4 physically freed a slot. Those remain separate proofs; section 221 covers the association-release boundary.

Therefore, when porting a new player or monster skill, first prove from its **actual template and skill values** whether the expiry-effect/child paths are excluded. The existing `no Next` comment alone is not a proof that arbitrary templates have +0x50 zero, nor does a successful Retire timing test supply that missing template fact. If the paths are reachable, add a separately reviewed source-backed owner path instead of silently widening these finite helpers or faking callbacks.

## Required evidence before widening admission

These are future acceptance cases, **not executed test results**:

1. At the actual lifespan boundary with template +0x50 zero, trace the native retire request separately from physical release and record the finite adapter's result. Also check the preceding visit.
2. At the same boundary with +0x50 nonzero, record ordered effect-entry then retire-request events. Assert the second event is not deferred just because the first writes phase 2.
3. Split the inner frame gate into below/equal threshold cases and selector 0x47 into nonpositive/positive cases. Keep effect-call, child-dispatch attempt, damage acceptance and final release as distinct observations.
4. Exercise a successful first callback that changes phase/other state, and prove the owner's second step observes the required live state. Do not invent rollback or success from the call itself.
5. For a finite “unsupported” template, reject admission before mutation; do not accept it merely because its delay/life numbers fit the helper. Preserve currently admitted fixed profiles.
6. Validate through the actual ordinary-player/monster owner with current authority and retirement rules. A copied timing function or a Python branch model is not this integration test.

## Validation scope

`verify.py` checks the existing byte-column sequences against stored source pins for e2494c and e27224 (2065 bytes), the ordered caller callsites, and the exact bounded-code anchors above. It does not read or execute the original ELF, re-prove FDE metadata, compile, or run Godot. Unverified tree-release drafts remain excluded.
