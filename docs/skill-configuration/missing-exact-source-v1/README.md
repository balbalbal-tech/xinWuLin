# Nineteen missing exact skill paths: bounded source recheck

**No exact source was recovered (0/19).** `inventory.json` preserves all 19 original master identities, raw requested paths, exact comparison spellings, source pins and per-path findings. No existing configuration or admission changes are made.

The selection is exactly the 19 `missing-exact-path` rows from pinned `config/skills/source-script-index-v1.json`, matched to the pinned master-coverage artifact. They represent 19 unique requested paths and 261 known-maximum master-row levels. They are **not** the separate 19 unsupported unique-script levels whose script bytes already exist, and they do not include the 41 empty-script master rows.

## Existing evidence checked

- **Original GS snapshot:** `5988037fa7f800370581c30c23d3b12a37655a9c`. Nine already-available exact-parent directory inventories contain none of the 18 requested entries they cover. The tenth parent, `script/skill/n其他`, has a prior `NOT_FOUND`/404 receipt for ID 30134; this is retained as an unresolved parent request, not proof of global source nonexistence. No original source was fetched again.
- **Already-supplied db.zip:** Library identity `libfile_56b5e94cac4881919cc1d96fb818538f`, archive SHA-256 `90963a9039399008ec0b5871cb729d64b747465ae602d81db20b6ae9fbca7f0f`. Only `db/script.bin` was inspected: 60,611 stored bytes, SHA-256 `ececaca03d542ecc22567c10d0bbfa2f3489487cfa1593a25ac63ed18b9ca1e3`; bounded raw-deflate output is 640,739 bytes, SHA-256 `9106aa90fd77469907d24bd9578d664b7f21c1fb04a86d9c6e0dc70374400c1a`. Its 907 names were redecoded and matched the existing script index, with no duplicate names, trailing bytes or exact requested-path matches. Script bodies were not parsed or executed. This backup's revision/namespace binding to the pinned GS snapshot is not established, and no names from it are substituted.

The nine directory inventories, prior 404 receipt and backup index are pinned individually in the inventory. Raw transport envelopes are not republished. Original path spelling, case, Unicode and punctuation are preserved; slash representation only makes a repository-relative comparison key and is **not** evidence of native fallback behavior.

## Native normalization and stopping boundary

No source-proven native loader normalization or pack-file resolution contract was established for these missing paths in this bounded check. An available native-symbol-name lookup did not identify one; absence of those names does not prove normalization is absent. **No fallback is enabled.** There is no case-folding, alias matching, punctuation conversion, translation, path-component substitution or similarly named-script recovery.

All 19 remain `unresolved-exact-source-required`. Continuing recovery requires authentic bytes at the exact requested identities with provenance; this slice stops here rather than inventing replacements. This result makes no playability/default-only claim and changes neither the combined query's catalog nor the 26 runtime-cost rows/admission.

Validation was configuration-only: master/index identity checks, bounded archive/index decoding and deterministic output reproduction. No original GS/Lua execution, gameplay tests, listeners, user-computer access or Git writes.
