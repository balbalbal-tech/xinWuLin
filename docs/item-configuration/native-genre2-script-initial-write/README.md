# Genre-2 authored script-field bytes and conditional INITIAL hash write

## Scope and authority

This additive evidence API projects physical column 24 for **11,275 owned genre-2 declarations**, across 14 of the 29 pinned common-loader tables. There are **11,239 canonical declarations and 36 native-only declarations** (the latter remain in `activity_item.txt`; no canonical `sourceKey` is synthesized). The owner still retains all 30,343 data rows: 30,216 declared keys and 127 unsupported key/prelude rows. The new view excludes 18,464 genre-0 rows, 477 genre-1 rows and the same 127 unsupported rows. It includes, without changing the usable adapter, the three genre-2 rows in `usable.txt`.

The claim is conditional: **if these exact untransformed source bytes load and this declaration's template is selected**, the observed constructor path initially stores the bits described here at item `+0x574`. This is not a successful native load, eligible item, selected duplicate winner, resolved script asset, executable Lua, registered callback, final item state, gameplay effect, grant/equip policy or admission claim. The API exposes unsigned **32-bit hash bits**, not an inferred signed script ID. Later family-helper/final-state preservation remains **Unknown**.

The source revision is `5988037fa7f800370581c30c23d3b12a37655a9c`. Canonical expanded SHA256 is `a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7`. The data-only ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original binary, loader, RNG or Lua is executed.

## Exact producer, copying and initial store

`GENRE2_SCRIPT_INITIAL_WRITE_PINS.json` pins full FDE ranges, instruction windows, vtable/PLT evidence, all 29 source-table hashes/blobs and exact line-ending identities. The three disassembly files contain complete functions, not only favorable snippets. Previously established common-loader, map-copy and constructor-helper pins are reverified against the same ELF.

1. `0x78a040..0x78a288` declares initializer calls; the common loader is `0x78a288..0x78c11d`. Source ownership/order is reused from `SourceNativeItemTemplateKeyConfiguration`, not recomputed from table names.
2. At `0x78bc5f..0x78bc82`, the loader passes template `+0x58`, physical column `24`, an empty default, and capacity `0x50` (80). KTabFile address point `0x1c269b0`, slot `+0x38`, resolves to `0xf5add4`.
3. Complete getter `0xf5add4..0xf5ae5b` calls `0xf5b6f0..0xf5b7f3`. For a nonempty cell shorter than 80 bytes, it copies its byte count and writes a NUL at that count. For a cell of 80 or more bytes, it copies **80 bytes**, then overwrites byte **79** with NUL: the retained C-string payload is at most **79 bytes**. This is byte truncation, even through a multibyte character; no replacement Unicode text is fabricated.
4. For an empty cell, the inner getter writes byte zero and returns `-1`; the wrapper applies the empty default through the imported `strncpy` with capacity 80 and explicitly forces byte 79 to NUL. Return status is still `-1`; the producer ignores it. `GetterResult` is this conditional field-getter result, **not** table-load success. `RawCopyBytesBeforeForcedNull` excludes default padding. For empty input it is 0, `ForcedNullByteOffset` is 79, and the first NUL is at 0.
5. The constructor calls selected-template lookup at `0x77aef7` and copies `0x114` bytes into its local template at `0x77af0e..0x77af19`. It does not rebind a canonical tuple or choose a duplicate winner in this API. The source projection assumes the owned declaration's template was selected.
6. At `0x77b1f9`, it tests the first byte at local template `+0x58`. Nonempty calls `0xf5680b` at `0x77b212`, then writes the 32-bit return at item `+0x574` at `0x77b21e`. Empty bypasses the hash call and directly writes **zero** at `0x77b22d`. This happens before the constructor's genre-family dispatch.

The static producer destination audit covers the column-24 getter through the remaining per-row getter/direct-store sequence. Only the column-24 getter overlaps `[template+0x58, template+0xa8)`; no subsequent direct write overlaps it. Subsequent resolver calls use the separate temporary buffer. The constructor has no overlapping direct local-template store after its full copy and before the hash. Complete previously pinned helpers preserve this local hash input on the selected path. This does **not** extend to claiming preservation of item `+0x574` after subsequent family processing.

## Byte-oriented hash, not Unicode/path normalization

The complete no-callee routine is `0xf5680b..0xf568b7`, 172 bytes, SHA256 `83133aebd124986af9543a6f5900bd562ccb7e6072056c2ea3bf1f5036b3d8bf`.

For each non-NUL byte, it changes ASCII `A..Z` to `a..z`, otherwise `/` to `\`, in a local byte. All other bytes remain unchanged. This applies to encoded bytes, including ASCII-range trailing bytes of a multibyte character. It is **not** Unicode lowercase, Unicode normalization, path canonicalization, file lookup or case-insensitive source identity.

For 1-based byte position `i`, the byte is sign-extended from 8 bits. With unsigned 32-bit wrap:

```text
sum = state + i * signed_byte
if unsigned(sum) >= 0x8000000b: sum -= 0x8000000b
state = -17 * sum
result = state XOR 0x12345678
```

The comparison/subtraction happens once, not mathematical modulo reduction. The native helper alone would return `0x12345678` for empty input; **the constructor does not call it for empty input**, and writes zero instead. That distinction is explicit in `Branch`, `HashCalled`, call/store addresses and fixtures.

`RawBytesHex` re-encodes the owner's already byte-authenticated `gb18030` cell. `TemplatePayloadBytesHex`, `TemplateCStringBytesHex` and `HashInputBytesHex` remain separate. The template projection contains only its payload and first NUL, **not a claim about all 80 buffer bytes**. The owner verifies complete row/source hashes, Git blobs, exact separators and forbidden cell delimiters. No source text, row hash, key, duplicate ordering or line ending is rewritten. Each table retains its explicit identity: only `left_pearl.txt` is LF, the other 28 are CRLF, all with the pinned final separator; the genre-2 tables themselves are CRLF.

## Coverage and collisions

- 8,320 nonempty cells take the conditional hash-call branch; 2,955 empty cells take the direct-zero branch.
- 1,973 distinct nonempty authored texts; maximum source length 76 encoded bytes; no current truncation or embedded NUL.
- 353 raw-text duplicate groups, 353 template-payload duplicate groups and 353 initial-bit duplicate groups. Every row in each group remains in initializer-call/physical-line order.
- No distinct-value truncation collisions, byte-fold aliases or hash collisions occur **within this pinned cohort**. This is not global uniqueness or native winner evidence.
- API collision views retain any same-template/different-raw, same-folded/different-template, or same-bits/different-folded-input groups, including branch identity for a hypothetical nonempty hash yielding zero.
- Independent fixtures verify 79/80-byte boundaries, a multibyte split, ASCII/slash aliases, unchanged raw text and a genuine `aa`/`cr` hash collision. No colliding row is selected or removed.

The API is `SourceNativeItemGenre2ScriptInitialWriteConfiguration.Current`; `.Rows` and `.ForDeclaration` reuse exact reference-owned declarations. Structurally copied or foreign-owner records are rejected. Parsed/stored lookup methods preserve candidate order and exclude all out-of-domain declarations. `ExcludedDeclarations` retains rather than reinterprets unsupported/prelude rows.

## Minimal verification and compatibility

The initial component check compiles this additive production file with the checker against a **copied, hash-pinned real Host DLL**, not a fake Host or a full source copy. Host SHA256: `9d613e975fc8c235be05ff359f9193d6c064d43950f1eda5b4ef590a900d1c9c`; the parent's existing Host proof had 679 documents / zero mismatches. The copied DLLs/PDBs total about 25 MB. The checker is separate from Host in this mode; the parent performs the final integrated Host build.

Build: **0 warnings, 0 errors**. Component PDB: **6 documents, 0 mismatches**. Focused configuration checks: **125,503 passed**. All 11,275 C# projections match independent Python rederivation digest `353b3d014cd3768267ca2b04308c0d22d1484e31815cdfd7b6855bb26a42e1b3`.

`stable-output-baseline.json` and `configuration-check-result.json` retain exact old-output comparisons: 18,021 restriction rows (all eleven families), 30,343 native declaration rows, 127 prelude rows, 30,343 base-scalar rows, 477 usable rows, and all five actual configured-consumable outputs (two existing static profiles and three existing NEW no-state profiles). Existing equipment/consumable pure derivation validators still reject nonempty column 24. No selection, profile, gameplay, runtime admission, client presentation or shared query is modified.

After integration, from repository root:

```bash
python3 tools/source-item-genre2-script-initial-write-check/pin_source.py \
  . /path/to/hash-pinned-data-only-ELF /tmp/genre2-script-static-proof
dotnet build tools/source-item-genre2-script-initial-write-check/SourceItemGenre2ScriptInitialWrite.Check.csproj -c Release
dotnet tools/source-item-genre2-script-initial-write-check/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll \
  docs/item-configuration/native-genre2-script-initial-write/GENRE2_SCRIPT_INITIAL_WRITE_PINS.json \
  docs/item-configuration/native-genre2-script-initial-write/stable-output-baseline.json
```

For the component-only mode, pass `-p:HostBinaryDirectory=/absolute/path/to/pinned/copied/Host-DLLs` to build. This compiles only the new adapter and configuration checker against those actual assemblies. It is not a replacement for the parent's integrated build. `--baseline` reads old Host configuration only; no Host entry is executed.
