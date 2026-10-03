# Original GS fixed-NPC definition contract

## Results and source boundary

Fixed GS repository pin: `5988037fa7f800370581c30c23d3b12a37655a9c`. Map-input reader was independently published as `3fcb3ab`. This slice reads the same 38 original fixed records from Quanzhou map 100, never an NPC search locator or worlddb input.

Two explicitly separate source profiles close all 38 record-to-template-to-resource-table references:

| Profile | Paired name matches | Names changed | Unique template hashes / resource keys | Template / resource references |
|---|---:|---:|---:|---:|
| Original `settings_s.pak` only | 38 | 38 | 20 / 20 | 38 / 38 |
| Four explicitly supplied pinned loose definition files | 38 | 0 | 20 / 20 | 38 / 38 |

The original normal opener is loose-first. The second profile uses supplied loose `npcs.txt`, ordinary NPC resource table, and both replacement tables, while the fixed records remain the proven maps package inputs. It is an explicit file-source profile, not proof that a complete world or original executable has run. Model files and the live script registry have not been observed. No NPCs are created and no original GS, Lua, or unknown program is executed.

All path/name identity is original bytes. The pack contains legacy Vietnamese-byte template names and Chinese resource keys; converting the whole table through GBK or UTF-8 would corrupt identity. Hex is authoritative. Source-row numbers are provenance; the actual template lookup key is the recovered name hash.

## Why source provenance changes the answer

`evidence/source-inputs.json` contains eight exact original table identities, raw path bytes, counts and full SHA-256 values. Package member IDs do not recover arbitrary filenames; these are explicit path queries.

- Pack `npcs.txt`: member `38ebcb17`, 621,395 bytes, SHA `2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a`
- Loose `npcs.txt`: 699,994 bytes, blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`, SHA `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`
- Pack ordinary resource table: member `c8f8f9d8`, 118,164 bytes, SHA `1bfd2a79dab33febd3a4eb024c8a035d1f8bd319a2cb7da3f2cc170dd624b379`
- Loose ordinary resource table: 128,004 bytes, blob `6bd6fa09dd796c3f41d0581e84f0f3043545636a`, SHA `79d0c7dd395821abbc19ff4cc85f947ef3c82cefcf3736d779171fc0e9ea3955`
- Loose `settings/npc/npc_replace_name_old.txt` and `npc_replace_name_new.txt`: each 21,510 bytes, same original Git blob `99cb3bf35cc0aa4940f6c5656689205aef2df708`, SHA `d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7`. This equality was checked against their actual bytes; all 38 matching pairs are identity replacements
- The package old/new replacement members have different original bytes and are not interchangeable with these loose files

The dedicated selector audit at `docs/gs-server-authority/config-selector` proves the original cold state and fixed `xx_config.ini` Switch=0 (SHA `56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5`). Hence these fixed read-only table inputs select plain parsing. This conclusion is not based on a `.txt` extension. The new catalogue requires the existing `ConfirmedPlainBytes` contract; unknown or transformation-required forms fail. It does not replace the separate selector implementation.

## Exact static semantics

The immutable ELF SHA is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Seventeen bounded original machine-code witnesses and five literal strings are in `evidence/elf-witness.json`; human-readable disassembly is adjacent. Nearest-symbol annotations printed by objdump are not source method names.

### Fixed 80-byte record fields

- `0x6ce4aa..0x6ce670` reads the 80-byte record, then the script payload length from uint16 +78
- `0x6ce5ce..0x6ce5fc` passes record+32 (display) and record+0 (template) to the paired-name replacement helper, both capacities 32
- `0x6ce626 -> 0x4ca85e` is the AddNpc chain; the literal `AddNpc` at `0x13634e0` supports this semantic identity
- The complete fixed reader and `0x4ca85e..0x4ca9f5` do **not** load uint16 +72/+74/+76. In the proven fixed branch these values are unused. All 38 original tuples are `(0,3,1)`; they remain raw fields and are not assigned guessed direction, faction, level or HP names
- AddNpc consumes template name, display name, int32 +64/+68 coordinates, uint16 +78 script length, and payload +80. The caller supplies argument values 1 and -1; this wrapper does not consume its saved argument 1 and stores the supplied -1 at NPC+0xa0
- `0x4ca8c1` supplies creation override sentinel `0x10`, not record+74. `0x5ad579..0x5ad588` copies template byte+0x44 (read from table column 2 at `0x5f7114`) into NPC+0x15c when that branch applies; `0x4cab8c..0x4cab9f` skips overriding it when argument=0x10. “Kind” is a semantic alias; the original C++ member name is not recovered. This is not a claim that every later script leaves it unchanged

### Template key and optional name replacement

- `0x4c77fd..0x4c7829` initializes `g_NpcTemplate` from `\settings\npcs.txt`, then loads the paired name tables
- `0x4cde90` opens both `\settings\npc\npc_replace_name_{old,new}.txt`; either open failure exits with replacement count zero. When present, it uses paired same-number rows starting at row 2 through the smaller table height, first two columns, capacity 32. It does not cross-join by a translated display string
- `0x4ce256` scans in stored order. It first compares both hashes, then both exact `strcmp` strings, then copies both replacement fields with the supplied capacities. First match wins
- Subtle source difference is preserved: stored replacement hashes use `0xf5676f` (ASCII lowercase, no slash rewrite); query hashes use `0xf5680b` (also `/` to `\`). Therefore exact text equality alone does not guarantee a match if names contain slash bytes. Actual 38 keys contain no such ambiguity
- `0x5f6eec` loads template rows from row 2. It skips empty first-column names and names longer than 63 bytes after the 128-byte getter. At `0x5f70cd` it hashes the name; at `0x5f70db` it separately stores the row number. These are different values
- `0x4b306a` mode 0 computes an ASCII-lowercased, signed-high-byte, wrapping-uint32 hash; empty input returns 0. It does not normalize slashes, unlike the PAK filename hash. `0xf64d1c` confirms ASCII lowercase rather than Unicode/culture conversion
- `0x5f8128/0x5f816a` perform template name-to-hash-to-map lookup. `0x5ad429` checks that key exists before ordinary NPC creation; absent template fails that branch. Lookup's separate zero-template fallback at object+0x60 must not be mistaken for a valid created NPC
- Full input tables contain 36 (pack) and 26 (loose) repeated-hash groups, but each of these 38 resolved keys has exactly one candidate. This slice reports all candidates and does not invent the winner for unreviewed hash/duplicate collisions

### Resource and script references

`npcs.txt` column 11 is the original header `NpcResType`. Its raw bytes join the first column (`Npc显示类型`) of `普通npc资源.txt`; columns 2/3/4 contain model/material/animation filenames. Both complete profiles resolve all 38. For example, 野叟 raw template 谪臣 resolves to ordinary-resource row 233 and `011.mesh / 011a.Mtl / 011a.Ani`; 武器店老板 resolves to row 205 and `003.mesh / 003a.Mtl / 003a.Ani`.

This is a proven original-data reference join, not proof that the dedicated server renders those files. In the examined template loader, columns 11/12 are skipped as it goes from numeric column 10 to 13. No full client resource path, file availability, Unity model ID or visual equivalence is inferred. All ten original resource cells are retained in the evidence; material, animation and attachments are not silently discarded.

Script validation occurs **before** name replacement. `0x6ce5b0 -> 0x6f654c -> 0xf6841c` hashes the original script path and tests the existing script registry. This call does not open or compile the Lua file. A failed lookup clears the first path byte. A successful lookup leaves the raw path for AddNpc's NPC+0x1058 copy. The original copy uses `strncpy(...,79)` and a terminator indexed by the source length; the reader allows up to 127, so this broader unsafe behavior is not reproduced. Actual 38 payloads are at most 41 bytes.

All 38 script paths are absent from the two supplied KAPK member-ID sets. This does not mean the scripts are absent from loose files or never registered. Original loose 野叟 and 武器店老板 scripts have independently verified hashes/blob identities in `script-positive-observations.json`; the remaining loose paths are unobserved in this slice. Original `script_s.pak` and `update_s.pak` were missing from the pinned repository data directory in the filesystem audit. No script execution or live registration is claimed.

## Read-only C# subset and deliberate safety boundaries

`server/GS/Npcs/Recovered_NpcDefinitions.cs` is NEW, namespace `Jianxia2.Server.GS.Npcs`. Actual class/global symbols `KNpcTemplate` and `g_NpcTemplate` are retained in the evidence; new containers have `Recovered_` names because they do not reproduce the full original class layout.

- Reuses committed byte-based `KTabFile`; copies constructor inputs through that parser and returns fresh byte arrays and read-only candidate collections
- `Recovered_NpcNameReplacement` implements the witnessed paired lookup, byte capacities and first match. Both source tables must be explicitly provided; omitted-source/open-failure policy belongs to the file adapter
- `Recovered_NpcDefinitions` exposes name-hash candidates, source row, raw resource/default-script/init-script cells; it does not manufacture numeric stats or NPC instances
- Resource resolution uses the existing exact-byte table lookup; source row is metadata, not a native ID. Fields remain byte arrays, with no encoding conversion
- Keeps existing 8 MiB/table, NUL rejection and 1,000,000-cell bounds; adds 100,000 rows and at most 3,000 replacement pairs. The original replacement loop tests its limit after writing; this adapter rejects oversized input instead of reproducing a potential out-of-range write
- Original modulo arithmetic is explicitly `unchecked`; indices and bounds use checked project arithmetic. Empty, overlong, unknown-format, ambiguous and absent cases have tests or explicit results
- No I/O in production module; tests/verifier read only explicitly supplied original files. No Lua executor, models, network, servercfg, credentials or worlddb are read

## Verification and reproducibility

At the repository root after integration:

```sh
dotnet build tests/GsFoundation.Npcs/Recovered.GsNpcs.Tests.csproj -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/npcs/bin/tests/Debug/net8.0/Recovered.GsNpcs.Tests.dll \
  ../inputs/gs-packages/settings_s.pak ../inputs/gs-authority-source-texts \
  docs/gs-foundation/npc-definition/evidence
python -B docs/gs-foundation/npc-definition/verify_contract.py \
  --settings ../inputs/gs-packages/settings_s.pak --maps ../inputs/gs-packages/maps_s.pak \
  --pak-reader docs/gs-foundation/pak/gs_pak.py \
  --fixed-report docs/gs-foundation/map-inputs/evidence/quanzhou-fixed-npcs.json \
  --elf ../analysis-inputs/SO2GameSvrD.decoder-verified.elf \
  --loose-root ../inputs/gs-authority-source-texts
sha256sum -c docs/gs-foundation/npc-definition/SHA256SUMS
```

The isolated staging run overrides project references to byte-identical previously frozen Configuration and PAK source projects; dependency hashes are recorded. All obj/bin files are outside the source tree in root `runtime/gs-foundation/npcs/{obj,bin}`. The `.NET` suite reports 22 synthetic categories and 1,654 assertions including both 38-record profiles. The independent Python verifier rechecks all source table hashes, all 38 raw records directly against original maps members, the two complete reference chains, dependency hashes, two positive loose-script identities, and all seventeen ELF/five string witnesses. These are static/algorithm passes, not GS runtime or rendered gameplay passes.

Frozen whitelist is `SHA256SUMS` plus its listed files. Exclude staging `research/`, `runtime/` and any bytecode cache. Do not copy entire original packages, ELF, full tables, or scripts into the repository as part of this slice.
