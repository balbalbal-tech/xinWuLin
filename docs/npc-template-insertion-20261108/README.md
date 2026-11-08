# Reached NPC template insertion: duplicate keys retain first payload

The loader calls5fe38a, forwarding the pair to5fe658. Its tree search compares unsigned32 keys through45d3a8. On an equal existing key, the final comparison is false and control reaches5fe87f: it constructs a result from the existing iterator plus false, without calling insertion5fecd8 or assigning the payload. Fresh insertion takes a separate path and returns true. The caller records but does not use the insertion result to overwrite the old row.

`InsertReachedParsedTemplate` adds this original first-wins behavior to the finite template-field owner. It runs only after the row/name/key and column parse stages have succeeded. It computes the recovered original name hash, narrows the parsed defense value to byte, and preserves an existing field on duplicate. The constructor's duplicate rejection remains a NEW validation of a supposedly complete observed snapshot, separate from runtime row insertion. Empty-name rows cannot reach insertion and are rejected before mutation.

## Actual data consequence

The previously pinned3528 original rows with explicit numeric defense values yield3504 unique hashes,24 duplicates, and2 conflicting later defense values. Both conflicts have first value1 and later0. Using last-wins would change the finite template default. Tests load all these selected rows in source order into one held container, verify every insertion result/count/retained field, then use each resulting field for reached9B restoration and the separately reached non-player refresh. ASCII-fold collisions are also tested independently.

This is a complete load of the SELECTED numeric-field projection, NOT the complete original NPC manager. Blank defense cells (1417 among eligible names) remain excluded pending exact KTab parser behavior; their position and potential collisions can affect a future full-table result. All other0x16C template fields, allocation failures, name lifecycle, tree memory ownership and actual NPC binding remain outside scope. No active-game default is inferred solely from this selected projection.

The new behavior is justified by seven complete FDE byte ranges totaling883 bytes. Original GS is not executed. Source data are real; NPC/current-attribute observations in composition tests remain synthetic. Host, frozen construction/registration and full ChangeDefendSeries entry remain unmodified.

Validation: 14093 insertion/composition and 14119 existing key/lookup checks passed. Original120s/1024MiB/768MiB guard unchanged, 3.26s each, no guard trigger.
