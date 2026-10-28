# Related-object target-validation dependency — source-local recovery

This phase recovers GS `5FFB94` and `4D4F3C` (137 bytes), plus independently
transcribes its previously recovered 25-byte `4B9EEE` flag accessor against the
same verified original ELF. Three complete FDEs / 162 bytes, two native call sites;
no remaining native-function callback inside this bounded component. There are
**two required storage methods**, not a functioning production object bridge.

## Why this matters

`gs-ai-command-validation-companion-20261028/src/ValidationCore.cs` uses its
required `IValidationNative.Resolve5FFB94` at three sites. Resolving the related
object participates in command/target legality and type-50 effect dispatch.
The new component narrows that callback's algorithm; it is NOT wired into that
frozen companion or the production NEW monster AI. Returning an original-domain
address token is deliberately not converted into an `IPredicateActorImage`.
That conversion still requires the same actual backing and identity, not a new
snapshot, numeric-ID guess, or Unity↔GS name join.

## Exact behavior and ordering

1. Read actor DWORD+138 and AND 200 (return mask, not normalized bool).
2. If zero, return null token without index/root/pool reads.
3. Read actor signed DWORD+13C, THEN fresh global GOT1E8E4C8 pointer, THEN root
   QWORD+12A9E0. This is **not NPC pool +12A9E8**.
4. Pool helper rejects signed negative index before reading pool memory. The
   caller's two pointer reads have already happened even for negative index.
5. Read signed capacity+08; reject count<=index. Index zero is accepted if count>0.
6. Fresh QWORD array base+00; sign-extend index to64 before *8; read exact slot.
   Preserve null/arbitrary returned pointer bits. No extra base/pool null guards.

Address arithmetic wraps64. Missing/invalid mapped storage must not silently
return success/zero. Native fault equivalence and undefined-memory behavior are
outside the supported domain; the C# code only defines valid supplied reads.
Tests use strict ordered expected reads, not original execution/emulation.

## Validation

- `verify_source.py --elf ../cloudlane-task-native-inventory/derived.data` checks
  whole ELF SHA256, architecture, PT_LOAD offsets, full FDE bounds, exact bytes,
  complete instruction transcripts, both calls and correct root/pool offsets.
- `tests/RelatedCheck.csproj`:32 scenarios /33 checks /72 successful strict reads.
  Includes flag clear/set, negative index with already-read root, signed capacity,
  exact boundary, null slot, large index, changing roots, wrap64 and missing-read
  fail rather than defaulting. No original GS/Lua execution.
- Normal and poisoned-ancestor isolated copied project execute identically.
  `evidence/isolated-build.log`:0 warnings/errors; `isolated-result.json` equals
  `tests/result.json`. This is author validation, not independent root review.

No Store/Host/Controller edits, production enablement, original scheduling,
source identity join, or frozen previous-companion modifications.

For future perception work retain previous audit limits: original distance is
wrap32 abs+sum with best initial65535, not infinite mathematical Manhattan;
no-target Tick search is gated by ActorVirtual/timeout/f08 early-return paths.
