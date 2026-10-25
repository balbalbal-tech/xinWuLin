# Source literal-level batch 02: additional Shaolin monk scripts

This cumulative authoring batch adds31 exact original GS script files referenced by31 additional master rows. Discovery used the fixed GS commit's `script/skill/少林武僧` directory and exact, case-sensitive LvlSetScript joins to the master table. Three unreferenced directory files were not imported. Original script bytes are retained as base64 in `literal-sources.batch-02.v1.json` to preserve their GB18030 encoding, with upstream path, original Git blob, SHA256 and byte length per file. The whole bundle also has a trusted SHA256 checked by the authoring consumer before individual source pins are checked.

Cumulative coverage is deliberately separated:

- 57 available original script files reference60 of2,895 master rows.
- 56 rows have315 parsed source levels.
- Four other available rows (34,43,176,2378) have28 explicitly unsupported levels.
- 2,835 master rows remain outside the materialized source inventory.

The four unsupported scripts contain numeric literals exceeding the published reader's +/-1,000,000 bound, including11468801,12582913 and155713736. They remain `literal_skill_unsupported:integer_domain` with no emitted parameter records. Their exact source bytes/pins remain available for later investigation. This batch does not widen the production reader, reinterpret packed values, replace them with zero, or mistake available bytes for supported semantics.

`literal-levels.batch-02.v1.json` includes the exact batch01 rows unchanged and the additional source-backed rows, maxima, level records/statuses and remaining-row list. It is not a runtime admission list. Native table/script default precedence is still not merged. No changes are made to the existing26 runtime cost records,18 MP consumers, eight table-cost owners, six primary execution profiles, targets, cast/ownership policy or launch defaults.

## Authoring and strict import

The existing `tools/skill-literal-levels/SkillLiteralLevels.csproj` includes the new inventory reader through its default SDK compile glob. Commands:

- `--write-batch02 <repository-root> <new-output.json>` generates cumulative batch02.
- `--verify-batch02 <repository-root> <batch.json>` strictly regenerates and compares canonical bytes against pinned originals.
- Existing `--write` and `--verify` commands continue to reproduce batch01 byte-for-byte.

The additional bundle is pinned to SHA256 `364f36f81bad8cacbe55042f1c92a8333233cbc1f02e7a18c3114830c646748f`. It cannot overwrite existing inventory paths, and its source files must have exact original path/blob/length/SHA256 identities. Unsupported curves/functions/syntax remain rejected by the unchanged safe reader; nothing is executed. Future batches require separately reviewed inventory pins.

Validation: isolated authoring build zero warnings/errors; strict batch02 import and repeat byte identity; published batch01 strict import unchanged; all batch01 row objects preserved; altered source-bundle bytes and same-size altered output cost both rejected. Cumulative output is230,616 bytes, SHA256 `a1b4ed62b8d33cba3d0a7311db6516ee5c905ac70f3f874373a625d319f17336`. These are configuration/schema checks, not gameplay, native Lua, original GS or full Host tests.
