# Scalar prize source declarations (Exp, Money, Score, YinQuan, Activity)

**Read-only source evidence, not rewards, awards, task completion, or transactions.** No actor, level, balance, inventory, RNG, Lua, GS, helper or native grant function is executed. Runtime and transaction flags remain false. Existing task admission and all existing query views are unchanged.

## Cohort and gap

| Original prize kind | Declarations | Lexical main references |
| --- | ---: | ---: |
| Exp | 67 | 1,176 |
| Money | 20 | 71 |
| Score | 6 | 135 |
| YinQuan | 1 | 9 |
| Activity | 1 | 10 |
| **Total** | **95** | **1,401** |

There are **94 canonical nonnegative Int32 literal argument cells** and one unevaluated `Lv*Lv*Lv` cell (Exp prize 193, physical line 133), referenced by 13 main rows. All 1,401 occurrences are in the original finish-reward column 8 (zero-based), across 1,176 main rows. Accept-action expressions are still retained. Unreferenced declarations, repeated occurrences, duplicate candidate rows, missing IDs and malformed expression syntax are not erased or made reachable. Counts are scoped to the pinned StarterStory original tables, not the entire game.

Existing `StarterStoryActionRules` already compiles a bounded Exp/Money action subset behind whole-task admission and durable service boundaries. This addition does **not** expand that vocabulary. It supplies a separate immutable, full-source handler/argument projection—including Score/YinQuan and the Activity no-grant case—without manufacturing executable actions or evaluating runtime adapters. The 86 literal Exp/Money rows match existing compiler metadata in configuration-only checks; the existing amount/award policies remain separate and unchanged.

## Exact source semantics and limits

Original revision: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

| Source bytes | SHA-256 |
| --- | --- |
| `settings/gtask/gtask_main.txt` | `7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926` |
| `settings/gtask/gtask_prize.txt` | `2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f` |
| `script/task/global_task/gtask_head.lua` | `5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026` |
| `script/lib/globalfunctions.lua` | `2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae` |

- **Exp:** head 1668–1675 reads `GetLevel`, substitutes `Lv`, then assembles a `dostring` call to `gf_Modify('Exp', expression)`. The retained cube is not calculated, no level is supplied, and its literal amount/guard outcome remain null. Even literal source declarations do not establish that the source level read, substitution or dynamic call succeeded. Helper 333–400 has an Exp branch 336–342 rejecting absent amounts or amounts outside [-2,000,000,000,2,000,000,000] before `ModifyExp`. The projection distinguishes syntactically parsed literal from this source guard; it does not report experience awarded.
- **Money:** head 1735–1740 assembles `gf_Modify('Money', expression)`. Helper 347–354 rejects negative counts, then calls `Earn`. The original helper's native result and balances remain unknown.
- **YinQuan:** head 1743–1748 spells the table kind/handler differently from the helper selector **`YinJuan`**. Helper 367–369 calls `ModifyYinJuan(nCount, 1)`. Both spellings and the fixed second argument are retained, not normalized into another currency.
- **Score:** head 1766–1774 converts the argument with `tonumber`, returns for nil, then calls `ModifyPlayerCurWeekScore` and `ModifyTongCurWeekScore` in that order. They are two distinct conditional call declarations, not a single generic award. Reaching the second requires the first to return normally; neither membership nor actual score state is inferred.
- **Activity:** head 1751–1756 contains only the empty-input early return and a **commented** `gf_Modify` line. Prize 1115's literal 15 and 10 references are retained with **`NoActiveGrantCall` and an empty call list**. It must never be converted to an award request or a claim that some other activity mechanism does not exist.

Registrations: head 1899/1903/1907/1918/1919. Head 1923–1938 loads parameter columns 3..8, dispatches, and normally returns 1 without inspecting the handler's return. That return is not a success receipt. Head 701–709 identifies the two original action/reward columns; 1942–1947 rewrites lexical expression text. No substitution, truth evaluation, order-of-execution claim, or all-or-nothing behavior is imported from these snippets.

Conditional call lists cover only this scalar cohort's relevant calls, not every message/log/other side effect of a handler. A `LiteralSatisfiesSourceGuard=true` records comparison of an authenticated literal against the named source guard only; it is not proof of reachability, helper binding, actor state, native call success, a reward, or admission. Unsupported text retains raw text, null literal values, and diagnostics. The bounded literal grammar is not general Lua numeric or expression equivalence; signs, leading zeros, decimals, whitespace, overflow and arbitrary expressions are not evaluated. `Lv*Lv*Lv` is recognized only as retained dependency text, not a new expression language.

## API and ownership

```csharp
GsTaskScalarPrizeSourceIndex.Pinned(mainBytes, prizeBytes, headBytes,
    globalFunctionsBytes, catalog.Tables["prize"])
```

Use the **original complete prize rows**, never `EffectiveTables`, a filtered subset, a selected winner, or NEW content. Existing `GsTaskItemPrizeDeclarationIndex` validates the complete owned prize table; `GsTaskPrizeTargetSourceIndex` supplies already authenticated main-row identities and lexical reference metadata. `GsTaskFinishRowEvidence` and the existing reference/syntax records are reused. The only new line utility computes byte offsets/hashes, not another table/Lua parser.

`Declarations`, `FindPrize(id)`, `Tasks` and `FindTask(id)` retain all candidates and physical/source occurrence order. Task expressions retain non-scalar references too, with an empty `ScalarDeclarations` list. `SourceReferenceIdentity` is the existing source occurrence identity; scalar-specific `Identity` is a namespaced hash of it. Unknown lookups are empty within this catalog, not proof of global absence. The factory takes copied, bounded explicit bytes and no filesystem/runtime authority. Each source document is at most 2 MiB, existing numeric-table shape/line/row budgets apply, and raw byte-window scanning has an 8,192-line bound. Synthetic fixtures have visibly synthetic provenance and null handler/helper pins/windows.

All four consumed original files already have exact `-text` protection in `.gitattributes`; no new attributes, resource, project, preflight pin, runtime binding or unified-query changes are needed. The new globalfunctions dependency is only an already pinned source artifact, not a loaded/executed helper. Its full bytes are authenticated; evidence windows retain raw byte offsets/Base64 without assuming the entire mixed-encoding file is CP936.

## Reproduction and evidence

Build the real Host Release, then `tools/source-task-configuration/scalar-prize-check/ScalarPrizeCheck.csproj` (it references the built Host, not a replacement assembly). Run the checker DLL with absolute `StarterStory/Resources` and output-JSON paths. Run:

```sh
python tools/source-task-configuration/scalar-prize-check/audit_source.py \
  ABSOLUTE_RESOURCES CHECKER_OUTPUT_JSON AUDIT_OUTPUT_JSON
```

`configuration-inventory.v1.json.gz` preserves the 95 declarations and compact 1,401 occurrence records; the production API retains all task/reference metadata. `independent-audit.json` rederives every row/link/occurrence identity and exact handler/helper window from original bytes, including the complete active Activity body. `verification.json` records clean Host/checker builds, source/PDB identity, 7,262 configuration assertions and 5,108 independent assertions. Tests cover four source-pin mutations, filtered/NEW row ownership rejection, source-row/reference ambiguity and repetition, unsupported syntax/amounts, unevaluated dependencies, helper guard refusal and caller-byte immutability. No broad suite or gameplay was run.
