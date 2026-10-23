# Explicit NEW source join exclusions: core candidate

This is a NEW temporary source selection policy, not recovery of original GS behavior. It does not activate a map, create an NPC, grant combat or harvesting, or change original source bytes. No map configuration enables it in this batch.

## Core boundary

SourceJoinExclusionPolicy.Compile validates the actual map inventory and INI/DAT source hashes. Each unresolved INI exclusion names the original IniIndex, IniNameLine and Name. Each DAT exclusion names its original record index and raw-record hash. The actual complete INI file hash pins the INI row; no nonexistent section hash is invented. Lists are canonically index-sorted, duplicate-free, bounded to 256 total entries and carry nonempty reasons. Resolved INI sorts cannot be excluded. A DAT record referenced by any retained INI cannot be excluded. Excluding an unresolved INI never implicitly excludes its DAT record. Unknown entries, mismatched pins and unused declarations are rejected.

CompileDynamicPartV2 filters only these explicitly validated records. Original source inventory remains complete. Overrides targeting excluded INI indices are rejected. All remaining unjoined DAT or unresolved INI failures remain strict. V1 rejects nonnull exclusions. Default null retains the original data selection, budgets and identity write sequence.

The dynamic shared plan carries JoinExclusionPolicyIdentitySha256, permitted only on dynamic-v2. SourceWorldPlanV2 requires exact equality in both directions between this marker and the actual compiled policy. Omitting the policy, substituting another policy, or supplying a policy without its matching marker is rejected. Both nonnull hash paths append the explicit NEW domain and digest. This does not accept an arbitrary digest in lieu of validated catalog data.

Startup does not yet expose this configuration. A separate consumer batch must require PlanVersion 2 and explicit-source-v2, compile from the same verified catalog snapshot, pass the same policy to both constructors, and include it in preparation receipts, diagnostics and Revalidate. Until that integration, ordinary Startup remains strict/null. Configuration DTO members are JsonRequired, including numeric indices, so a future strict JSON loader cannot mistake an omitted index for explicit zero.

## Callers and dependency scope

Known production construction chain: SourceWorldStartup.LoadCore calls SourceWorldPlanner.CompileDynamicPartV2 and constructs SourceWorldPlanV2; SourceWorldPlanning.CompileCore constructs shared SourceWorldPlan. New trailing optional arguments preserve existing null calls. Host default source compilation includes the new Online file. The preparation CLI uses a Host project reference.

An independent exact project-metadata scan of the main 2cc56b6b tests tree (1159 csproj/props/targets items) found no explicit Compile link naming SourceWorldPlan.cs, SourceWorldPlanning.cs or SourceWorldPlanV2.cs. Three single-level shared/*.cs globs do not include shared/SourceWorld. This is an XML source/dependency audit, not evaluated MSBuild and not a complete repository C# callsite proof. Publisher independently verifies current baseline/dependencies before publication.

## Verification and limitations

Six Python model tests cover real-source-derived mismatch fixtures for GS106, GS207, GS328 and GS600 plus synthetic negative cases, exclusion sorting, override/reference guards, marker mismatch, and null-branch behavior. The fixture is copied unchanged from the already published source-join-diagnostics test fixture. These tests DO NOT execute C# Compile, RequireCatalog, SourceWorldPlanV2 or JSON deserialization. The marker test is a Python equality model, not proof that a C# constructor ran. No production policy file or derived C# identity was generated.

Separately, static comparison of the actual shared and wrapper identity writer bodies, after removing only their new nonnull conditional append, found the original write-body token sequences identical. This supports unchanged null-path source serialization; it is not an executed C# hash comparison. No C#, native GS, server, client or game was run.
