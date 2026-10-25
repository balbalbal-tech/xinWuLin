# Generic source Tv comparisons1–6

Pinned GS `5988037fa7f800370581c30c23d3b12a37655a9c`, `script/task/global_task/gtask_head.lua:1209–1223`, explicitly defines the six `check_tv` operators: equal, greater, greater-or-equal, less, less-or-equal, unequal. `GsTaskVariableComparison` now owns this one numeric dispatcher; compiler/evaluator/capability/cold-replay linkage no longer needs a separate implementation for each operator.

## Preserved authority and compatibility

- The same hash-pinned admission policy permits only variables3359/3378. No arbitrary variable ID, TaskID negative predicate, bitmap word, reward/action, route, faction, item or trigger capability is added.
- Parameter tails, canonical source IDs/mode text, nonnegative Int32 threshold and all existing lexical restrictions remain. Source native numeric representation is not widened or claimed equivalent to arbitrary host Int64 values; the adapter keeps its existing host variable representation and compares without arithmetic overflow.
- Existing mode1/2 enum values and record bytes are unchanged. New modes3–6 use one appended `TaskVariableComparison` kind and explicit `Comparison` field. That field is omitted when zero, so old compiled conditions have no added JSON field. Independently compiled old Host output and candidate output for modes1/2 match exactly.
- Ordinary missing variables remain false for **every** comparison, including unequal/less-or-equal. Mobile and mandatory cold replay retain existing missing-as-zero behavior. These are deliberate existing reconstruction profile differences, not a new source-domain claim.
- All actual service adapters and replay invoke the shared numeric dispatcher. Older internal two-callback contexts still support their original modes1/2, and fail closed for modes3–6 when no generic adapter is supplied. Unknown comparison modes/kinds fail closed.
- The pure AST recognizes the new compiled leaf kind; grouped OR still requires the separate default-false server binding. Legacy-mobile shape checks remain unchanged and reject the new kind. No client/save can select a condition compiler policy.

## Actual source coverage and task admission

The only newly covered original row under the existing variable/threshold/tail restrictions is condition304, physical line255: `Tv /3359 /20 /5` (less-or-equal). It is referenced by tasks283–292, which retain independent grouped-expression, initialized-bitmap, NPC and faction/action restrictions. No whole task was activated.

Bounded default configuration compilation with actual baseline/candidate Host assemblies produced byte-identical mobile catalog identity, source identity, admitted definition IDs and denial map. SHA256 of both results: `fef1898f5c9218efc80b11edd1e036e9747f7776ff3a9cf1ddc71576a7ea877c`. Shipping source bindings and admission-policy resource bytes are unchanged.

## Verification boundary

Actual isolated Release Host compilation: zero warnings/errors. Focused pure checks cover all six numeric operators at below/equal/above boundaries, extreme host values, invalid modes, exact old serialization, new serialized modes, both missing-variable profiles, legacy callbacks, rejected source lexemes/IDs and original row304 shape. Configuration compilation reads source data only. No server startup, gameplay, original GS, task mutation or receipt replay is executed. Cold-replay linkage is compiled and statically reviewed, not behaviorally replayed.
