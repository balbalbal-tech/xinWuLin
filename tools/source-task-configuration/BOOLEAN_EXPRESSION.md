# Pure bounded source condition expressions — not activated

`GsTaskBooleanExpression` compiles canonical positive source condition IDs, `&`, `|` and parentheses to private immutable nodes. AND/OR are equal precedence and left associative, matching verified GS embedded Lua4 parser evidence in `expression-contract/`. Parentheses override grouping. Evaluation is ordered and short-circuit; source `1|2&3` is `(1|2)&3`.

This module is intentionally NOT called by task source admission, service conditions, capability checks or receipt replay. No source row/task becomes runnable; existing conjunction rules remain authoritative. It creates no generic script/action execution surface.

## Safety contract

- Every referenced ID must resolve before execution to an existing trusted compiled condition, with matching SourceId and one of the eight supported read-only kinds. Unknown or unsupported leaves fail compilation even in a branch that could be short-circuited.
- It snapshots immutable compiled leaf values, so later dictionary replacement cannot alter a compiled tree. The condition compiler still owns leaf parameter/source provenance validation; this internal module must not receive client-created records.
- Current condition kinds have boolean success semantics. Original TaskID(mode1), Lv, ExTask, Sex, CheckPlayerRoute(mode1), Equip return1/nil; Tv(mode1/2) uses Lua4 comparisons/logical combinations. The callback is a typed reconstruction boolean, never a coercion of Lua number/string values. Lua4 numeric0 is truthy; accepting arbitrary raw values would be wrong.
- Null source cell is rejected. Only an explicit empty string compiles to true with no leaf calls. No normalization removes whitespace or repairs unsupported text.
- Bounds:512 source characters,32 distinct references,16 parenthesis levels,4096 supplied definitions. Noncanonical IDs, duplicates, overflow, missing/extra operands/groups, whitespace, scripts and other punctuation are rejected. These are deliberate NEW bounded host limits, not claims about original Lua language limits.
- A callback exception propagates, never turns into successful truth. Authoritative callback context must be immutable/read-only. The pure module does not swallow side effects or manufacture state.

## Required before any flow integration

Keep source admission, ordinary/mobile profile capability restrictions, stored catalog identity, historical receipt replay and equipment proof visitation consistent with the same compiled tree. A successful OR branch does not authorize any unsupported leaf. Preserve absent source cells, existing storage/NPC/faction gates and distinct missing-variable policies. Do not route destructive Item/Exp completion actions through this read-only expression evaluator. No current whole-task activation is claimed.

## Validation

The actual module compiles against the actual Host assembly, with no stubs; pure checks use existing condition compilation and synthetic boolean state only. Exhaustive three-leaf truth tables cover equal-precedence versus parenthesized variants, plus evaluation order, short-circuit, exceptions, reference snapshotting, budgets and malformed/unresolved/unsupported inputs. Source example300|301 is bound to original TaskID266/267 leaf shapes, without executing a task or reading a live save. No gameplay, server startup, original GS or receipt replay execution.
