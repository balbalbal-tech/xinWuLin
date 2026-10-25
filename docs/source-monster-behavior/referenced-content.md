# Exact NPC/monster referenced source content, initial bounded batch

The source-only `SourceMonsterReferencedContent` consumer verifies and exposes referenced file bytes. It does not evaluate drop rates, roll items, resolve item identities, execute scripts, load transitive includes, admit AI or spawn actors.

Load the absolute path to `config/source-monster-references/referenced-content.v1.json` with expected SHA256 `7d22c1f6395a76d22ea77c29e5281784730b35495e464cbba7a0baa975204d9e`. This is an explicit configuration query, not automatic startup loading. `ReadTemplateReference(importedConfiguration, sourceRowId, sourceColumn)` accepts columns 37, 46 and 52 only, obtains the exact header-checked cell through the existing behavior reader, and matches the original raw reference ordinally. Results retain its revision-qualified field key. No case folding, same-name lookup, path search or fallback occurs.

States distinguish `NotReferenced`, `ContentNotInBundle`, and `VerifiedContentUnsupportedExecution`. The last means only that file bytes were recovered and verified. It does not turn the original behavior reference into supported executable semantics. All files/results have `RuntimeEnabled == false`; source maps, coordinates, null global model mappings and NEW display fallbacks are untouched.

## Initial exact source witnesses

GS revision: `5988037fa7f800370581c30c23d3b12a37655a9c`. The full 699994-byte NPC table matches SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.

- Admitted 无赖 physical row 48, drop-file column 37: `settings/droprate/npcdroprate027.ini`, 873 bytes, Git blob `bc85e2e430bf05057bdccd9f3cfa2ff67241f45a`.
- 武松 physical row 80, BossAISetting column 46: `settings/npc/boss_setting/武松.ini`, 577 bytes, Git blob `f2aeb78efd861c23f49b72ae0348ec48e4813c21`. Importing this reference does not admit 武松. Connector output was transcoded; GBK reconstruction was accepted only after exact original Git-blob equality.

Full row keys, hashes and unchanged source-reference text are in `referenced-content-coverage.v1.json`. Slash conversion in repository metadata merely represents the same exact GS path components; it does not resolve another path. Original leading/backslash reference text remains authoritative.

The first non-description behavior-tree reference, `script/ai/brain/jingjitaixu/leixiboss1_brain.lua`, and its queried parent directories returned 404 at the pinned revision. It remains outside this bundle. This is a missing observation, not a claim that no script exists anywhere; no similarly named file was substituted. The admitted 无赖 row's BossAI and behavior-tree cells are empty.

## Integrity and validation

Strict parsing checks the caller-pinned bundle hash, exact keys/duplicate rejection, revision, bounded file/base64 sizes, original byte count, SHA256, Git blob SHA1 and exact raw-reference/path relation. GBK text is exposed only after lossless byte roundtrip; undecodable content stays opaque. The immutable base64 representation and copied raw bytes preserve duplicate INI keys/sections, comments, empty lines and CRLF. No INI normalization occurs.

Isolated .NET 8 compilation passed with zero warnings/errors. The real referenced-content parser consumed this bundle and verified both files. Existing full-bundle reader/behavior files participated in compilation; unrelated native-hash/file-reader signatures were compile-only substitutes and were not executed. This is configuration/schema validation, not full Host compilation or gameplay regression.
