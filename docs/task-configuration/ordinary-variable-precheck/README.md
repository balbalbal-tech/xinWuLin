# Ordinary source-variable phase precheck

One production file, `StarterStoryService.cs`. Depends on the frozen cash-precheck packet, required preimage SHA256 `9a666deecfd1f32085d735b55560ee550b8a7cd6083a11e7f79a5919e6807d78`; this preserves the earlier Item, chain and cash gates. No shared source is written by this component.

## Real consumer mismatch
A legal NEW task261 override clearing main cell7 compiles non-null empty Accept actions. The actual fixed Host410d06d1… AcceptCode permits it; Accept's existing source-actions branch skips the null fallback counter increment, while its active-slot transition requires Tasks3359 to increase under ValidatePlayer's completed+active invariant. Stage validation would fail with generic starter_admission_failed. Only the read-only private precheck was invoked to establish this mismatch.

## Unified bounded projection
The helper projects only admitted Tv3359 and Tv3378 into two local Int64 values, using exactly the action consumer's ordered checked-add/set arithmetic. It never repairs counters, resets input, applies other rewards, changes admission, or claims native GS word semantics. Final domain is signed Int32 (not MobileV2 nonnegative); temporary values follow existing Int64 arithmetic.

Only ordinary task261–263 source-action phases are checked. Existing MobileV2 early returns and later dedicated handlers are untouched. Null actions retain their existing path. Accept increases active count by one, so projected3359 must equal input+1; Finish replaces active with completed, so it must remain unchanged. For3378, the production validator requires zero only without StarterTown and with263 completed/active. The projection includes the current263 transition, checks existing263 progress, and otherwise preserves any valid signed Int32 value. It never unconditionally zeroes3378. These are existing reconstructed storage constraints, not new original rules.

The helper runs only after all existing Accept/Finish errors, including Item capacity. Diagnostics are starter_task_variable_domain for arithmetic/final Int32 domain, and validator-aligned starter_task_progress_order / starter_task3378_partial.

## Focused evidence
Source-linked component build0 warnings/0 errors. Default original action lists for all six261–263 accept/finish phases pass, including pre263 negative3378 preservation and task263 source reset. Actual old/new private AcceptCode reproduces empty-actions difference; FinishCode reproduces a NEW Tv3359 increment on finish rejected only by the candidate. Counter add0/1/2 positive/negative cases, ordered add-then-set, pre263flag9 preservation, missing263 reset, changed263 finish flag, and signed Int32 flag limits pass. Earlier wrong-NPC/reserve errors stay unchanged. MobileV2 remains independent;264+ projection is explicitly bypassed. Input snapshots remain unchanged. No Accept, Execute, reward/grant, service constructor, user save or deployment was executed.

## Rerun
```sh
dotnet build tools/ordinary-task-variable-precheck/OrdinaryTaskVariablePrecheck.csproj -c Release \
  -p:BaselineHostDirectory=/absolute/frozen-host-dependencies \
  -p:HostResourceDirectory=/absolute/host-resources \
  -p:TaskServiceSourceDirectory=/absolute/source/server-business/Online/StarterStory \
  -p:EditedServiceFile=/absolute/candidate/StarterStoryService.cs
dotnet tools/ordinary-task-variable-precheck/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source /absolute/private-fixtures
```
Baseline old behavior comes from actual fixed Host SHA256410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b, not a handwritten old model. The checker shadows only service partials, not catalogs. Integrated Host proof remains parent-owned. Explicit six-file manifest excludes build/fixture/dependency outputs.
