# Bounded source Tv mode2 linkage

This expands executable condition vocabulary, not task-wide admission. The original GS `5988037fa7f800370581c30c23d3b12a37655a9c` `script/task/global_task/gtask_head.lua` lines1209–1223 explicitly defines Tv comparison mode2 as `GetTask(variable) > value`. The pinned condition table's physical line1776, source ID5497, is `Tv / 3378 / 0 / 2`. Its main-table references are zero: no newly runnable task is claimed.

The initial condition compiler extension accepted canonical modes1 and2; the subsequent generic dispatcher additionally covers canonical modes3–6, for the same pinned variables3359/3378, nonnegative Int32 threshold, unchanged parameter tails and exact source provenance. Mode1 keeps its original enum value and serialized record. The new kind is appended; no new serialized field or save format is introduced. Existing catalog identities remain unchanged when compiled definitions are unchanged; any future configuration using the new kind is already covered by the existing catalog identity and fresh-world requirement.

This is actual execution linkage: ordinary and mobile read-only condition adapters implement strict greater-than, MobileV2 capability compilation recognizes it, and mandatory cold receipt replay applies the same comparison to its reconstructed historical task-variable state. Ordinary absent variables remain false; mobile retains its existing absent-variable-as-zero policy. Missing comparator adapter returns false. No mutating task operation, reward path, item receipt or trigger attribution was added. Legacy mobile profile remains unchanged and rejects the new kind.

Modes3–6 were initially unsupported; the subsequent generic dispatcher now covers all six original comparisons, without widening the admitted variable set. See `TV_COMPARATORS.md`. Mode5 source row304 (3359 <=20) is referenced by tasks283–292, whose grouped OR expressions, bitmap word, NPC/faction actions remain unsupported. Source condition coverage must not be confused with whole-task eligibility.

## Rejected alternative: TaskID negative predicates

Original `check_taskid` modes0/2 include active-task state, not merely negation of completion. There are61 mode0 rows with targets inside native1..1240, but none target the currently initialized bitmap word249..279. Mobile completion currently reads proven receipts; lack of a receipt is not proof of complete native task history. Therefore this chunk does not implement those negative predicates or initialize new bitmap words.

## Verification scope

Actual Release Host compilation and focused pure compiler/immutable-predicate checks only. Checks include exact versus equal boundary, negative/zero/extreme values, absent callback, missing dictionary entry, source variable and lexical restrictions, retained mode1, unsupported modes and old enum numbering. No game/server/startup, task actions, full regressions, original GS or live receipt replay is executed. Cold replay linkage is compiled and statically reviewed, not behaviorally exercised.
