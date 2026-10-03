# Independent implementation review

Scope: a separate read-only source review of the new script inspection composition, existing ScriptStartup/selector APIs, CLI input handling, tests and documentation. The review did not execute tests, original GS or Lua, and did not read restricted configuration bodies or database inputs. Runtime results are recorded separately in evidence.

## Findings and disposition

1. Cross-feature input collision: old input keys included input kind, while FileSource identifies loose entries by normalized path. Resolved by global normalized loose-path rejection across input kinds in Bootstrap and before disk reads in CLI. NPC/script cannot ambiguously override the same xx_config key.
2. Output-budget failure discarded an already-observed selector decision. Resolved by retaining that decision/state while emitting no partial failed-table rows or counts.
3. A single-table output-limit test did not cover the aggregate cap. Added a complete 90 KiB manifest followed by a 57 KiB init projection; the earlier table remains, the later table is atomically rejected and the selector is not reset.
4. Source hash must not overstate authenticity. Documentation explicitly labels table hashes as content identity of selected bytes; selector expected hashes retain pinned-versus-caller-selected basis.
5. Missing catalog member is not an observed original open failure. NotSupplied remains distinct and does not touch the selector; unknown selector remains unsupported with actual table origin/hash preserved.
6. Documentation's “all outputs” wording was overly broad because existing Bootstrap/CLI build paths differ. Corrected to distinguish new acceptance artifacts from existing project runtime paths.

Final independent source review found no blocking issue. It checked shared manifest→init order, fresh isolated selector scope, raw prefix/duplicates, empty versus parsed/unsupported status, source-priority failure without fallback, pre-read argument validation, candidate-only meaning and post-decode resource limitations. Added decode/size/parser first-package failure assertions were also reviewed.

Reviewed final core file SHA256: `eb4f41dd3ff461eff20c38b59abaea7785a7778789dc2471bf80348ea60cb5e7`.
Reviewed test Program SHA256: `5fe44e8773472894cb7373360472322ff96a0504845015d072d2a6f0d687805e`.

These two hashes identify the reviewed source snapshot. The delivery manifest records the final complete stage.
