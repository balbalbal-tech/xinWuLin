# Shared bounded task condition handlers

Base: `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`. GS source remains `5988037fa7f800370581c30c23d3b12a37655a9c`.

The production ordinary and mobile V2 task paths now consume one `StarterStoryConditionEvaluator` registry. Its inputs are the existing compiled configuration rules, not task IDs or arbitrary source scripts. Seven handlers read the compiled rule key/value/descriptor through explicit server-owned adapters. Unknown kinds fail closed; more than 32 conditions fail closed. Evaluation remains ordered short-circuit conjunction. No OR/group AST is admitted or executed.

The source design is visible in `script/task/global_task/gtask_head.lua`: lines 1489–1524 register source condition names and resolve a source condition ID to type plus columns 3–8. `gtask_data.lua` lines 90–99 load the same cells. This change implements only the already admitted C# vocabulary, not the complete original table of Lua handlers. Original Lua was read, not executed.

## Profile boundaries retained

- Ordinary task variables require an existing stored key; mobile V2 retains its prior absent-variable-zero lookup. Neither behavior substitutes zero for missing configuration cells.
- Ordinary no-route uses `!StarterStoryPolicy.ValidRoute`; mobile uses route equals zero.
- Ordinary previous-task completion retains its `taskId > 261` guard; mobile retains `Complete(id - 1)`.
- Ordinary specified-task and sex handlers remain disabled. Mobile retains explicit completion and canonical gender checks.
- Ordinary equipment remains the strict pinned first-weapon predicate; mobile retains `MobileTaskEquipmentPolicy.CurrentProof` plus non-null catalog. No descriptor-only fallback is introduced.
- No runtime allowlist, item grants, reward transaction, contact selection, stored state, listener or launch configuration changes.

These are deliberately distinct reconstruction profiles. Sharing handlers does not silently make the ordinary profile match the broader mobile one. Rebirth, arbitrary variable comparison modes, scripts, OR and other unsupported conditions remain blocked by the unchanged source compiler/admission logic. The 26 absent source expression cells remain absent.

## Validation boundary

The actual condition compiler and registry compilation passed with zero warnings/errors in an isolated .NET 8 project, using only a minimal `SourceItemKey` dependency shape. Both production call sites were source-reviewed against exact fetched preimages. The registry resides in the existing `StarterStoryConditionRules.cs` compilation unit, so existing explicit links to this unit receive it without project changes. This receipt is not a complete Host build and does not claim gameplay/functional regression, runtime execution or new task coverage.
