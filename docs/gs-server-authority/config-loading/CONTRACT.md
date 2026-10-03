# Static contract and confidence boundaries

## 1. Provenance and naming

Source pin: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

Original executable path `SO2GameSvrD`; blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`; original SHA256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`. Static-derived ELF: 26,589,960 bytes; SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The independent decoder-verified image has the same identity. Neither image was executed or loaded as a library.

Dynamic symbols confirm these original class names and vtable bases:

| Class | Vtable symbol VA | Address point |
|---|---:|---:|
| KIniFile | `0x1c265c0` | `0x1c265d0` |
| KTabFile | `0x1c269a0` | `0x1c269b0` |
| KPackFile | `0x1c26840` | `0x1c26850` |
| KAloneFile | `0x1c2c600` | `0x1c2c610` |
| KTabFileWritable | `0x1c26ca0` | `0x1c26cb0` |

`KIniFile::ms_Recycle` is `0x48fe160`; `KTabFile::ms_Recycle` is `0x48fe1d0`. Only these verified names are treated as recovered original names. `get_string`, `get_integer`, `backend_order`, `plain parser` and similar labels below are **our semantic aliases**. `objdump` displays many stripped functions as offsets from unrelated preceding exported symbols; those nearest-symbol captions are not recovered function identities. Object offsets below are observed layout facts, not recovered source member names.

## 2. File backend selection

The startup routine at `0x45220e` contains:

1. `0x45225e: mov edi,0`
2. `0x452263: call 0xf558fc`
3. Setter `0xf558fc` stores the argument at global `0x1e9c9e0`. Its ELF data initialization is 1; startup overwrites it with 0.

`0xf55a87(path, arg1, arg2)` chooses an ordered two-slot backend list:

| Condition | First | Second |
|---|---|---|
| arg1 != 0 or arg2 != 0 | 1: KAloneFile | none |
| both arguments zero; global != 0 | 2: KPackFile | 1: KAloneFile |
| both arguments zero; global == 0 | 1: KAloneFile | 2: KPackFile |

The loop returns after the first successful **open**, not after successful parsing. A malformed but successfully opened loose file is not shown here to fall through to a PAK copy. Backend 2 calls `0xf59772` at `0xf55b3f`; backend 1 calls `0xf80fce` at `0xf55bce`.

KAloneFile first resolves path roots through `0xf560df`. A leading single slash/backslash is rooted through a configured game root, so it must not be casually interpreted as a host OS absolute path. The rooted path then has `\` replaced with `/` at `0xf81030`; `fopen` is called at `0xf810b1`. If that fails, `0xf810da` lowercases ASCII A–Z only and retries `fopen` at `0xf81129`. High bytes are preserved in this loop. The reference `loose_attempts` accepts a path that is already resolved; it does not implement root settings or perform I/O.

Package order is a separate matter. The original small `server_package.ini` fixture contains `[Package]`, `Path=\data`, numbered entries `serverlist.pak`, `update_s.pak`, `settings_s.pak`, `maps_s.pak`, `script_s.pak`. This report does not infer package precedence from list order alone. PAK decoding and archive indexing are a separate module.

## 3. KIniFile

### Reachable loader and getter anchors

```text
factory 0xf56b28
  0xf56b51 -> 0xf55a87 file opener
  0xf56b7f -> 0xf56db8 stream read
  0xf56e5c -> 0xf57192 byte parser
      0xf5721e -> 0xf57056 CR/LF line split
      0xf5725f -> 0xf57404 first '=' split
      0xf5727e -> 0xf578d6 insert/replace
```

| Vtable slot from address point | Target | Observed meaning |
|---:|---:|---|
| `0x48` | `0xf57d70` | string getter with default |
| `0x50` | `0xf57e12` | signed integer getter, `atoi` |
| `0x58` | `0xf57e86` | unsigned getter using base-10 `strtoul`; not transcribed |

The first slots must not be guessed to be Load: `0xf56e72` serializes/saves, and `0xf5703c` clears lists. The load path above is established by calls and actual stream read instructions.

### Parsing

- Starts with `[MAIN]` in a 64-byte local (`0xf571c4`). `[Main]` is a different section.
- Splits on CR or LF. The line splitter clears a terminator before rechecking it, so CRLF can produce an ignored empty line on the INI path. The reference's separate CR/LF splitting has the same supported key/section result; it does not claim identical intermediate allocations.
- A key line must begin with ASCII `A–Z`, `a–z`, `0–9`, `$`, `.`, `_`, or `-` (`0xf5713a`). Leading spaces/tabs and high-byte first characters are not trimmed into valid key starts. Other lines are ignored except lines starting `[`.
- A section line is copied whole with a maximum of 63 data bytes (`0xf5728e`). There is no recovered “strip text after closing bracket” operation. Lookup wraps a requested section in brackets only if its first byte is not already `[`. Our lookup rejects names exceeding the original local capacity rather than overflowing.
- Key/value split is the first `=` (`0xf57404`); spaces, quotes, semicolons, and later equals signs are preserved. Accepted key lines without `=` point past the original terminator and are outside this safe subset.
- The hash at `0xf5744e` consumes signed high bytes; it does **not** normalize ASCII case or slashes. For byte index `i` beginning at 1: `u32(h + i * signedChar)`; subtract `0x8000000b` when greater/equal; `u32(-17*h)`; final XOR `0x12345678`.
- Section and key lookup compare hashes only. No secondary name equality check is seen in the recovered linked-list path. Insertion replaces the old value for an existing hash (`0xf57b9e–0xf57c0b`); the reference therefore also uses hashes rather than silently substituting a collision-safe string dictionary. Future production code should separately diagnose hash collisions without mislabeling that diagnosis as original behavior.

### Getter results

`0xf57c12` finds a value and copies bytes with terminating NUL. String getter `0xf57d70` returns 1 for found, 0 for missing. For missing values, a non-null default is copied only when the caller's output capacity is at most 4096; otherwise the logical output is empty. The reference returns bytes before the NUL, rather than recreating the full C destination buffer.

Signed integer getter `0xf57e12` uses a 32-byte buffer, hence at most 31 value bytes, then calls `atoi` at `0xf57e5f`. Missing: return 0 and write caller default. Found blank or garbage: return 1 and write 0. Leading ASCII whitespace/sign and numeric prefixes follow the defined decimal `atoi` subset; `12tail` yields 12 and `0x10` yields 0. Overflow is not safely specified by this evidence; our code rejects values outside signed 32-bit range.

## 4. KTabFile

### Loader scope

```text
factory 0xf5a0d4
  0xf5a0fd -> 0xf55a87 file opener
  path-dependent check 0xf76124
  0xf5a185 or 0xf5a1a2 -> 0xf5a394 stream load (transform flag 1 or 0)
  0xf5a60d / 0xf5a618 optional pre-parse transformation
  0xf5a7b7 -> 0xf5a8ac
      0xf5a8ea -> 0xf5a90c count pass
      0xf5a8fe -> 0xf5a90c cell-offset pass
```

The full pre-load transformation selector and algorithm are not implemented or called. Writable-table loading is also separate. The Python class is a **plain-byte table view**, not a claim to implement every original file Load path.

### Observed byte layout

Object `+0x08` holds column count; `+0x0c` row count; `+0x10` byte buffer; `+0x18` byte length; `+0x20` offset/length pairs. Each cell descriptor has 32-bit offset and 32-bit length, 8 bytes total. The first pass takes maximum column count over all rows; the second uses a zero-initialized dense descriptor array. Consequently short rows have empty cells through the maximum table width.

The scanner at `0xf5a90c` treats byte `09` as column delimiter, `0d` and `0a` as row delimiters. CR followed by LF is one row break. Blank lines remain rows. Quotes, comments and whitespace have no CSV-style meaning. A TAB at the very end of the entire byte stream consumes the last byte and finishes the current row before adding another cell; `a<TAB>` therefore has one column, while `a<TAB><LF>` has two. The reference deliberately tests this non-obvious boundary.

### Getters and name lookup

| Vtable slot | Target | Meaning |
|---:|---:|---|
| `0x10` | `0xf5b876` | row lookup by first-column bytes |
| `0x18` | `0xf5b918` | column lookup by first-row bytes |
| `0x20` | `0xf5a888` | column count |
| `0x28` | `0xf5a89a` | row count |
| `0x38` | `0xf5add4` | public index/index string getter |

The public getter subtracts 1 from both indices, calls internal `0xf5b6f0`, and preserves its status: 1 for nonempty cell, -1 for empty cell, 0 for out of bounds. On either non-1 result it copies the caller's default. Nonempty values are byte-truncated to output capacity minus 1. A capacity-1 output can be empty while retaining status 1.

Name lookup scans in order including the header row. It gets each candidate through a 128-byte buffer and compares with `strcmp`, thus retaining at most 127 data bytes and doing case-sensitive byte equality. First match returns a 1-based index; no match returns -1. Empty candidates do not match. The tests cover long-name truncation; this is not a Unicode-character comparison.

## 5. Raw fixtures, source lines and encoding

Four complete files are embedded in `source-fixtures.json`. Their exact original blob SHA1 and SHA256 are validated; no regenerated UTF-8 text is used as a substitute for their original bytes.

| Original path | Bytes | Tested lines |
|---|---:|---|
| `server_package.ini` | 105 | 1–8: package section, root, numbered entries |
| `maps/江南区/罗浮山.ini` | 207 | 1 `[Main]`; 5 `NpcSorts=1`; 7 `[NpcSort0]`; 9 name; 13 count |
| `settings/task/collection/npc.txt` | 177 | 1 header; 2 descriptive row; 5 numeric row `1002` / map `100` |
| `settings/task/killer/killer_mode.txt` | 605 | 1 header; 2 intentionally blank; 3 first data row |

GBK is a verified reversible representation for the Chinese bytes in these selected fixtures; it is **not** asserted as the encoding of every GS file or every string inside mixed legacy packages. Specific getter/parser paths shown above perform byte operations. The executable also imports `iconv`; no program-wide absence of transcoding is claimed. Keep source byte hash and path bytes separate from optional display decoding. Do not repair invalid byte sequences with replacement characters before matching names/hashes.

These examples prove byte-reader behavior and provenance only. They do not make a dormant quest reachable or prove any template's NPC spawn, client model, position, packet layout or gameplay rule.

## 6. NEW safety and remaining integration work

Our reference rejects NUL-containing input, Unicode input, non-positive/overlarge capacities, signed overflow, unsupported key lines without `=`, and oversized requested section names. It adds 8 MiB input/output limits and a 1,000,000-cell dense-layout limit. These are explicitly NEW choices. Full destination-buffer padding, allocator behavior and memory-unsafe edge cases are not reproduced.

Before production integration: settle the pre-load transformation selector, implement a rooted and traversal-safe file resolver, verify package-level precedence independently, preserve status/default behavior, and record which backend supplied each file. Keep missing/failed/empty inputs visible rather than silently manufacturing defaults for mandatory startup settings. Boot call-site field names can be audited with synthetic connection values; deployment credentials are not needed and are excluded from these artifacts.

No existing server/client/shared runtime code, exporter, CSV baseline, or previous frozen audit was modified in this stage.
