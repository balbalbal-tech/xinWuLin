# Bounded restriction integer evidence

This separate followon extends only the pure evidence adapter; the preceding family
manifest is unchanged. It preserves each accepted cell's exact raw text, conversion
reason, and int32 value in `Equipment.NumericEvidence` (ordered sex, body, route).

## Exact native call closure

NUMERIC_PINS.json pins the integer getter 0xf5afd8..0xf5b052, raw getter
0xf5b6f0..0xf5b7f3, and atoi PLT entry 0x44b298..0x44b2a8. The integer getter
requests a 32-byte buffer at 0xf5b00d. The raw getter returns −1 for zero-length
cells, 0 for out-of-range, and 1 for populated cells; it copies/terminates text,
truncating at 31 characters when necessary (0xf5b794..0xf5b7e9).
At 0xf5b025 the integer getter compares result to 1: populated text calls 0x44b298
at 0xf5b032 and writes EAX; otherwise it writes the supplied default. Loader
restriction columns supply zero, as pinned in earlier closure evidence.

The exact PLT relocation is 0x1e8e7f0, R_X86_64_JUMP_SLOT, atoi@GLIBC_2.2.5.
The whitespace-only→0 case has a public contract basis: [WG14 N1570, April 12,
2011](https://www.open-std.org/jtc1/sc22/wg14/www/docs/n1570.pdf), §7.22.1.2 paragraph 2
(printed p.341; PDF p.359) relates atoi to base-10 strtol, except error behavior.
§7.22.1.4 paragraphs 2,4,7,8 (printed pp.344–345; PDF pp.362–363) specify leading
whitespace, an empty subject for whitespace-only input, no conversion for an empty
subject, and zero on no conversion. §7.22.1 paragraph 1 excludes unrepresentable
atoi results from defined behavior; the adapter rejects overflow rather than
imitating it. This is the public committee draft, not a claim to reproduce a
particular installed library binary.

GNU libc's own `stdlib/atoi.c`, viewed through the [bminor source
mirror](https://github.com/bminor/glibc/blob/master/stdlib/atoi.c#L23-L28), implements
atoi by casting base-10 strtol's result to int. The [source-code browser snapshot
at glibc-2.39-288-gce65d944e3](https://codebrowser.dev/glibc/glibc/stdlib/atoi.c.html#27)
independently exposes that same function. These are source references, not recovered
original-server libc bytes. The local ELF proves the imported symbol/call;
standard contract plus GNU source supports this bounded conversion. Exact original
libbinary equivalence, locale extensions, overflow behavior, and arbitrary atoi
prefix spellings are not claimed. No original libc or game executable was run.

## Deliberately limited domain

Accepted: empty text→default zero; canonical signed-int32 decimal; ASCII whitespace
only→atoi zero, explicitly tagged `AsciiWhitespaceAtoiZero`. Accepted whitespace is
space, tab, CR, LF, VT, FF; canonical table byte validation still independently
rejects embedded row/cell separators where applicable. No Unicode whitespace or
locale-dependent byte inference is used. Inputs over 31 ASCII characters, NUL,
non-ASCII text, overflow, noncanonical numbers, mixed whitespace/numbers, suffixes,
and other atoi spellings remain unsupported. The parser returns an explicit reason
and null value for unsupported inputs; the query keeps its unsupported status.
No per-row exception exists and no trim/normalization is performed.

Static comparison across the five pinned source families: 45,489 restriction cells,
36,046 canonical integers, 9,439 empty cells and exactly four whitespace-only cells.
The four newly supported cells are ring sex fields on physical lines 57,58,1963,1964;
raw strings/hashes are retained in NUMERIC_PINS.json. All other field interpretations
are unchanged. Native body decrement and signed16 narrowing remain downstream.

Actual Host build: zero warnings/errors; PE/PDB mismatches: zero. No native, Host,
gameplay or predicate execution; no live Equip/save edits. Evidence support is still
partial native restriction coverage, not permission to equip.
