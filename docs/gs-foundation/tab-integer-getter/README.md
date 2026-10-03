# KTabFile integer getter

The finite getter `f5afd8` is now implemented on the existing read-only `KTabFile`:

```csharp
Recovered_IntegerResult Recovered_GetInteger(int row, int column, int defaultValue)
```

The caller must explicitly supply its default. The result holds the source status
and assigned integer value. This closes the defined supported getter domain; it
does not load a complete NPC template, assign NPC fields, execute GS or choose a
runtime locale.

Debug and Release each pass **14 scenarios / 39,023 assertions**. The original
Configuration C# suite remains byte-identical and passes **953 checks** in each
configuration against the new assembly. New static verification passes **24 tests**;
the original configuration evidence passes **193 checks**, and its original frozen
hash manifest passes against preserved historical bytes.

## Source contract

Pinned ELF SHA-256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
The original `KTabFile` vtable symbol is at `1c269a0`; the object address point is
16 bytes later. Its slot `+0x50`, at `1c26a00`, points to `f5afd8`. The method's
original C++ name is unavailable; `Recovered_GetInteger` is a semantic alias.

Three complete function bodies are pinned and instruction-decoded:

- `f5afd8..f5b052`: integer getter
- `f5b6f0..f5b7f3`: zero-based raw-cell reader
- `f5add4..f5ae5b`: public one-based string getter used for observation reuse

The integer getter saves `this`, signed row, signed column, explicit default and
output pointer. It subtracts one from each index using **DWORD arithmetic**, passes
a 32-byte stack buffer to `f5b6f0`, and retains the raw return status.

| Raw status | Condition | Integer action |
|---|---|---|
| 1 | Nonempty cell | Call imported `atoi`; store its result at `f5b03b` |
| -1 | Zero-length cell | Store caller default at `f5b046` |
| 0 | Out of bounds | Store caller default at `f5b046` |

Finally `f5b048` returns the original raw status, not a new success flag. The native
function has no output-pointer validation; the managed value result does not
reproduce invalid-pointer faults.

The raw reader uses signed row/column bounds. Out-of-range returns zero without
touching its buffer. Empty writes only buffer byte zero and returns -1. A nonempty
cell shorter than 32 copies its length and appends NUL. Length at least 32 copies
32 bytes and then overwrites byte 31 with NUL. In both nonempty cases, at most
31 logical data bytes reach `atoi` and raw status stays 1.

All int32 index inputs are supported within the existing bounded managed table
domain. The native subtract wraps `INT_MIN` to `INT_MAX`, which is still out of
bounds for these tables. Other indices have the same one-based inclusion predicate.
Tests cover both extrema, neighbors, every valid/invalid small boundary and 20,000
random full-width pairs. This is not a claim about unsafe native dense-index
overflow in tables outside the existing one-million-cell limit.

## Reuse and explicit NEW restrictions

`f5afd8` calls the raw reader directly; it does **not** call the INI getter. The
existing public Tab string getter shares exactly that raw reader, index convention,
status and logical byte prefix. Calling it with capacity 32 lets this managed
implementation reuse those observations without changing its original public code.
Its missing/empty default-string buffer writes are irrelevant to the integer branch,
which does not read or parse that buffer. Native stack-buffer residue and exact
internal buffer-write footprints are not exposed or claimed equivalent.

The ELF imports `atoi@GLIBC_2.2.5` and also imports `setlocale`. No native parser or
locale state is run/read. The approved NEW numeric domain is therefore explicit:

- Inspect only the actual truncated 31-data-byte prefix
- Refuse any high byte in that prefix; bytes discarded by truncation do not matter
- Use the unchanged `AtoiDefined` helper for ASCII whitespace, optional sign,
  decimal digits and stopping at the first nondigit
- No digits produces zero with raw status 1, even for a nonempty whitespace-only cell
- Refuse a decimal value outside signed int32 instead of guessing native overflow

A refusal throws the new `Recovered_TabIntegerDomainException`, derived from
`ArgumentException`. It records `SourceCellStatus=1` and `NewReason` equal to
`NonAsciiBuffer` or `SignedDecimalOverflow`. It records only that the raw cell read
was successful. There is **no** completed native GetInteger return, output value,
errno or source failure-code claim on this path. The table remains unchanged.

The old INI getter and `Recovered_ByteContract` are byte-identical. Existing Tab
constructor/string/find methods are unchanged. Embedded NUL and unsupported input
formats remain excluded by the existing constructor contract.

## Real GS table calls

Tests read original inert table bytes from the approved package and loose file,
verify exact SHA-256 values, and compare column-2 calls to an independent physical
line/field extraction and BigInteger-based ASCII oracle. No row is assigned to an
NPC. Two different populations are reported so description rows are not mistaken
for necessarily reached template rows:

| Profile / rows examined | Numeric results | Empty/default | NEW domain refusal |
|---|---:|---:|---:|
| Pack: all 3,862 data rows called directly | 3,852 | 6 | 4, rows 2–5 |
| Pack: original name-filter-qualified rows | 3,852 | 3 | 0 |
| Loose: all 4,952 data rows called directly | 4,698 | 252 | 2, rows 2–3 |
| Loose: original name-filter-qualified rows | 4,698 | 247 | 0 |

The name filter is the independently proved column-1 capacity-128 read, nonempty
test and length-at-most-63 condition. Refused description rows have excluded names
in these exact inputs. Thus direct-row refusals do not prove a numeric-loader
blocker on qualified rows. Passing this column-2 getter test still does not close
other loader columns, narrowing stores, callbacks, template publication or startup.

Package table SHA: `2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a`.
Loose table SHA: `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
The original parser, package reader and table hashes are reused without worlddb.

## Exact shared-source boundary and reproduction

Only `server/GS/Configuration/KTabFile.cs` changes:

- Before: `c2b140fe53e443be6c1e07e7c9b216da4077ee3fd8a94fe07118b02364e150cf`
- After: `10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d`

The complete before copy, unified diff and one-file delta manifest are included.
All 26 baseline files match published `9795ee3b41864092c7e092f2642bf3a705c2cfde`.
The preparer accepts only that exact before/after pair for Tab and exact baseline
bytes for all other files. A second-file change, including INI, is rejected.

Historical proofs run against preserved before bytes; unchanged C# assertions
compile against the current one-file overlay. The old frozen manifest is not
rewritten to pretend it accepts the new Tab source.

With the approved .NET 8 SDK, Python and objdump available, from repository root:

```sh
python -B tools/gs_tab_integer_getter/run_checks.py \
  --dependency-root "$PWD" \
  --elf /path/to/SO2GameSvrD.decoder-verified.elf \
  --settings /path/to/settings_s.pak \
  --loose-npcs /path/to/approved/loose/settings/npcs.txt
```

In isolated staging, `--dependency-root` points to the published checkout. The
aggregate creates only runtime historical/current trees, executes both new/old C#
configurations and the static verifiers, and records logs under
`runtime/gs-foundation/tab-integer-getter`. Builds use two processors and a 512 MiB
GC limit. Tests stay outside the server source glob. Original GS/native/Lua code is
never executed. This slice does not perform a whole-server integration build.

`FILES.sha256` is the exact integration whitelist. Original tables, package, ELF and
runtime outputs are excluded. The next independent step can consume this getter
for individually proved GS template columns; it is not part of this deliverable.
