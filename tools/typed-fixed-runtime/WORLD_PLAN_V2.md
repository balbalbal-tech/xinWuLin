# Explicit source world plan v2, phase B

Requires phase A fixed configuration consumer. Set planVersion=2 explicitly and supply
fixedPopulation with its independent pinned fixed visual catalog. Null/1 retains the old
source-world-plan-v1 compilation and byte-hash recipe. This patch does not supply real mappings.

V2 separates:
- DynamicPart: source-world-dynamic-part-v2 tag; original dynamic sorts/templates/attempts;
  zero fixed capacity inside this part only. Fixed rows never use monster mandatory fields.
- FixedPart: all original fixed records, including unresolved/blocked records, plus missing
  region evidence. SourceInventorySha256 must match DynamicPart exactly.
- CombinedBudget: dynamic attempts + ALL original fixed records (not just ready records) +
  retained ordinary roots and players. Checked budget construction must succeed before launch.

Startup.RuntimeBudgetRequirements is the only runtime budget view. SharedPlayerPool already
uses Startup.Budget(), which now uses that view. BusinessServer.SourceWorld InitialSnapshots
also uses it instead of the dynamic part's capacity. DynamicPart.Budget is intentionally only
its own compiler capacity, never the actual registry capacity in v2. No fixed root is allocated
by this phase, so actual created fixed count remains zero even if ReadyCount is nonzero.

Expected hashes must be regenerated from the actual input files. First compute the independently
pinned FixedPart identity, then the new combined source-world-plan-v2 identity for launch
expectedPlanSha256; never copy a v1 expected hash or bypass either check. The compiler's mismatch
errors report actual digests for deliberate inspection and configuration update. Export the new
public contract from that exact validated launch and deploy that contract with the unchanged
dynamic catalog. Its PlanSha256 is the combined identity. No old serialized packet is extended.

SourceWorldPlanV2.FixedWireEnabled is false in this phase. Old dynamic roster publication remains
unchanged. FixedOrigin requires independent negotiation and separate Begin/Chunk/Commit; once
implemented, both commits must arrive before any fixed/dynamic82 in the negotiated dual mode.
Without negotiation the old single-roster behavior must remain unchanged. The fixed catalog is
never merged into the legacy catalog, whose exact template-count closure is still enforced.

Current verified launch/map source pins and configured count limits remain in force; this is not
activation of unknown maps. This phase does not add fixed world members, combat or movement.
No C# compilation, native runtime execution or game acceptance has been run.

## Corrected diagnostics consumer
V2 diagnostics reads FixedPart.SourceRecordCount, ReadyCount, blocked entries and missing regions, not the intentionally empty dynamic fixed list. Fixed allocated/attached remain explicitly zero in this prerequisite. Legacy v1 diagnostic object is unchanged. Budget-consumer scan covers available Online sources and the exact Bootstrap SharedPlayerPool call (blob 490816644050ad40b2f0a097c0af98553c6a6c6b, line 261); it is not a claim of an exhaustive full checkout scan.
