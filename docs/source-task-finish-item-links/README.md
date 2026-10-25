# Finish Item occurrences → read-only source declarations

**No item is granted, deleted, selected, observed, or made available. `RuntimeEnabled=false` and `TransactionAuthority=false` throughout.** A source match does not establish an obtainable item, a finishable task, native load success, native duplicate behavior, or transaction authority.

## Existing queries reused; only the missing bridge added

The inspected `GsTaskReferenceIndex` already preserves task rows and condition/prize ID references, but does not join Item tuples. `SourceItemConfiguration.FindAll` already returns every canonical raw-tuple candidate. `SourceNativeItemTemplateKeyConfiguration.FindParsedDeclarations` and `FindStoredDeclarations` already preserve the separate initializer declaration indexes. `SourceMonsterDropItemReferenceReader`/`ReadNativeInitializerKeys` are DROP-specific and are **not** reused to infer task `DelItem` dispatch.

The new `GsTaskFinishItemSourceLinks.Read(plan, prizeDeclarations)` is a thin configuration bridge over those indexes. It retains the exact original plan object, all plan diagnostics, and each `ItemDeleteRequest` occurrence object in source order. Repeated source IDs remain separate occurrence identities. The plan's unsupported branches are never repaired by matches on another leaf. There is no service/store/player callback and no shipping-binding or task-admission change.

For each occurrence, four independent lists are returned, without selecting a winner:

1. **Canonical exact raw tuple:** `FindAll(genre, detail, particular)`, across decoded numeric canonical source rows. Candidate source path, physical line, document/blob/raw-row hashes and raw configuration survive unchanged.
2. **Native exact parsed declaration:** equality to the initializer's parsed Int32 tuple in its existing 29 common-loader tables. Initializer-call order and physical-row order are unchanged.
3. **Raw-to-initializer-stored diagnostic equality:** only when the task tuple is already representable in 8/8/16, compare that same numeric tuple with the existing stored-key index. This is **diagnostic identity equality, not proven `DelItem` dispatch or lookup success**. Out-of-range task tuples are not truncated, wrapped or aliased. The DROP-specific forced-particular transform is never applied to a task tuple. Each candidate's separate parsed key, initializer-stored key, canonical key and existing DROP-specific projection remain visible as distinct source/evidence fields.
4. **Prize source declarations:** matching exact tuple prefix in pinned `gtask_prize.txt` Item rows, irrespective of requested versus declared quantity. These are source declarations only, not producer execution, awarded items or inventory. All matching physical rows remain, including multiple declarations and declarations with different quantities/tails.

A missing canonical match leaves opaque/unavailable sources unknown. A missing native match means no supported declaration in the 29-table view, not proven native lookup failure. A missing prize match is not proof of unobtainability. A single native declaration does **not** resolve canonical ambiguity or establish a native winner; all existing native `LoadSuccess`, `RowEligibility` and `NativeDuplicateOutcome` values remain Unknown.

## Prize source and provenance boundary

Pinned source revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `settings/gtask/gtask_prize.txt` SHA-256: `2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f`.
- `gtask_head.lua` SHA-256: `5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026`.
- `gtask_head.lua:1698–1709` guards empty arguments/name, interpolates the argument text into `gf_AddItemEx`, and conditionally applies expiry afterward. **This code is inspected, never executed.** Parsing a tuple prefix does not validate the name, tail, expiry, Lua expression, task/prize reachability, or the native add-item call.

`GsTaskItemPrizeDeclarationIndex.Pinned` requires exact source bytes and the complete existing numeric `GsTaskSourceRow` table in physical order. Missing, reordered, edited or incorrectly branded rows fail closed. Each declaration retains physical line, document hash, raw physical-row hash excluding CR/LF, all ten raw cells, complete raw argument text, raw token sequence and raw tail. Synthetic tests are explicitly branded and cannot claim pinned source provenance.

The source table contains 1,648 numeric prize rows, including **386 Item rows**. **377** have a supported tuple/quantity prefix and **nine** have empty argument strings. All nine remain visible as `UnsupportedArguments`: IDs **4011, 5160, 5161, 5162, 5163, 5164, 5165, 5346, 5347** (physical lines 1120, 1464–1469, 1650–1651). No default tuple or quantity is invented.

The NEW prefix domain is 4–32 comma-separated arguments with nonempty ASCII-digit Int32 tuple fields and positive Int32 quantity. Leading-zero text is retained. The remaining argument tokens are explicitly uninterpreted, even if they would not be valid executable Lua. Defensive bounds are 2 MiB, 4,096 physical rows and ten cells/8,192 total characters per numeric row. Copies prevent later caller mutation of source bytes/rows from rewriting the index.

## Precise count domains

| Source domain | Rows / occurrences | Distinct raw tuples | Canonical one / multiple / none | Native parsed one / none | Prize one / multiple / none |
|---|---:|---:|---:|---:|---:|
| All Item-condition rows (audit only) | 893 | 759 | 272 / 614 / 7 | 886 / 7 | 252 / 24 / 617 |
| Finish Item occurrences (bridge scope) | 746 | 563 | 254 / 479 / 13 | 733 / 13 | 204 / 26 / 516 |

The finish domain covers **634 main rows and 654 distinct condition IDs**. Matching prize declarations cover **276 of 893 condition rows**, but **230 of 746 finish occurrences**, representing **164 distinct referenced condition IDs**. These are different denominators; none is a task-availability count. Current raw-to-stored diagnostic equality happens to have the same cardinalities as exact parsed native declarations; the APIs and meanings remain separate.

All four pre-existing blocked main plans stay blocked: **924/949** lack condition 7001/7002, and **1007/1009** reference unsupported Plate. The resolvable Item leaves in 924/949 are retained with the enclosing missing-reference diagnostics, not promoted to supported tasks.

## Verification and artifacts

- Actual Host Release compilation and focused check compilation: **0 warnings, 0 errors**.
- **9,810** focused source/configuration assertions pass, including every occurrence's unchanged ordered candidate lists, all blocked plans, duplicate occurrences, multiple prize declarations, quantity mismatch, empty/negative/overflow/expression arguments, uninterpreted tails, source coverage/order/hash tampering, copied source bytes, no task byte wrap, and no DROP forced-particular normalization.
- Independent Python audit authenticates canonical chunk/expanded hashes, recomputes all **746 occurrence identities**, and verifies **2,934 ordered candidate links** against pinned source rows. It independently reproduces both count domains and all nine unsupported prize rows.
- `source-links.v1.json.gz` contains every main plan's source provenance/diagnostics and the Item occurrence links, plus the full 386-row Item prize declaration list. `independent-audit.json` and `verification.json` record exact inputs and results.

Build/run `tools/source-task-configuration/finish-item-links-check/FinishItemLinksCheck.csproj` with two arguments: StarterStory `Resources` directory and a temporary JSON output path. Then run `audit_links.py REPO_ROOT OUTPUT_JSON AUDIT_JSON`. These are configuration reads and pure queries only. No original GS/Lua, gameplay, full task replay, inventory observation, store mutation, receipts, grants or deletion are tested or enabled.
