# Byte-only API contract

## KIniFile

Original class vtable `0x1c265c0`; parser `0xf57192`.

- `new KIniFile(byte[] rawPlainBytes)` takes a defensive copy and parses the established plaintext subset. It never modifies caller bytes.
- `Recovered_Hash(ReadOnlySpan<byte>)` preserves the signed-byte/uint32 hash at `0xf5744e`; no ASCII case fold or slash normalization. `AA` and `CR` both hash to `0x92341702`; storing the latter replaces the former. This original hash identity is intentionally retained.
- `Recovered_GetString(sectionBytes, keyBytes, defaultBytes, capacity)` returns a `Recovered_ByteResult`: status 1 for found (including blank), 0 for missing. Missing values copy a non-null default only when capacity <=4096. Returned logical bytes exclude the terminating NUL and full C buffer padding.
- `Recovered_GetInteger(sectionBytes, keyBytes, defaultInt)` returns status and signed integer. Found data is first limited to 31 bytes, then interpreted using the defined decimal atoi subset. Missing uses caller default; blank or non-numeric found text yields status 1 / value 0. Overflow is rejected.

Default section `[MAIN]` is uppercase and case-sensitive. Accepted key starts are ASCII letters, digits, `$._-`; leading whitespace/high bytes are ignored as starts. Section lines are copied whole up to 63 bytes. The first `=` separates key/value; spaces, quotes, later equals and inline comment characters are retained. Duplicate section/key hash identities reuse the same slots and later values replace earlier ones.

## KTabFile

Original class vtable `0x1c269a0`; plaintext scanner `0xf5a90c`.

- `new KTabFile(byte[] rawPlainBytes, Recovered_TableInputForm inputForm)` requires `ConfirmedPlainBytes`, defensively copies input and parses the plaintext table. Every other mode is unsupported. There is no general original `Load` API claim.
- `Recovered_RowCount` and `Recovered_ColumnCount` retain blank rows and maximum table width. Short rows have logical empty cells up to that width.
- `Recovered_GetString(int row, int column, byte[]? defaultValue, int capacity)` uses 1-based indices. Status 1 = nonempty, -1 = empty, 0 = out of bounds. Empty/out-of-range use caller default. A null C# default is a NEW convenience for an empty default; it does not reproduce original null-pointer dereference behavior.
- `Recovered_FindRow(nameBytes)` scans the first column, including the header row; `Recovered_FindColumn(nameBytes)` scans the first row. Candidate bytes are limited to 127 through the original 128-byte buffer behavior. Matching is byte-exact and case-sensitive, first match wins, missing returns -1.

TAB splits cells; CR/LF split rows; CRLF is one row break. Quotes and comments are ordinary bytes. A TAB at EOF does not create another cell: `a<TAB>` has one column, `a<TAB><LF>` has two. Byte truncation may split a GBK/multibyte character. Display decoding belongs outside the module.

## Ownership and safety

All stored arrays are private copies. `Recovered_ByteResult.Recovered_CopyBytes()` returns a fresh copy each call. A caller can change original input, default arrays or returned arrays without mutating an already constructed reader/result. Readers have no public mutators and concurrent independent reads are tested; no promise is made about an external thread mutating the caller's array during the actual copy operation.

The following bounds are NEW safety decisions inherited from the Python subset:

- 8 MiB maximum input and output capacity
- positive output capacity; capacity 1 can return empty logical bytes with status 1
- at most 1,000,000 cells in the conceptual dense table, checked with wide arithmetic even though the C# representation stores ragged arrays
- reject embedded NUL, accepted INI key lines without `=`, oversized requested section names, and signed numeric overflow
- reject null constructor input and unsupported/unknown table input forms

No encoding conversion, regex parsing of source text, package cache, filesystem access, process launch, timer, socket, serialization/save, dependency on Unity/worlddb or gameplay interpretation exists in the module. `System.Text.Json` and ASCII formatting appear only in tests/oracle generation, not in the reader implementation.

## Evidence level

The C# module is NEW reconstruction of a supported static contract. The class names and behavior anchors come from the pinned original ELF; golden output comes from the separately reviewed, SHA-pinned Python transcription. Matching both implementations is useful regression evidence but cannot independently prove every reverse-engineering interpretation. Unsupported original behavior remains explicitly outside scope.
