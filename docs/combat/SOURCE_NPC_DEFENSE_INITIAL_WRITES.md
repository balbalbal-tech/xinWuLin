# Original NPC defense initial-write projection

This is a pure, disconnected projection of four already-parsed original GS table integers. It neither reads a source table nor initializes an NPC. Its output records the four initial mode-0 assignments in source instruction order. It does not implement callbacks, caches, later buffs or final current defense values. No active configuration, Daxumi snapshot, AI, damage, inventory, save or execution capability changes.

## Static source chain

The pinned unpacked ELF hash and exact half-open instruction-range hashes are in the adjacent evidence JSON. The ELF was read/disassembled, never loaded or executed. No original bytes or raw table rows are included here.

The loader reads one-based columns 19,20,21,22, defaults each integer to zero, and stores the low AX word into template offsets +0x72,+0x74,+0x76,+0x78. The input API begins after integer parsing, so it does not claim to reproduce malformed-cell/default parsing. A 0x16c-byte template value is inserted after the map key; the initializer looks up that template. In the observed initialization block, each word is loaded and CWDE sign-extends it, then calls the attribute setter with mode 0. That branch writes the supplied integer into attributes[index]; it is not an additive modifier.

The exact ordered mapping is:
- Physical defense (column 19) -> attribute 0x1b.
- Physical defense percentage (column 20) -> attribute 0x9e.
- Internal defense (column 21) -> attribute 0x1a.
- Internal defense percentage (column 22) -> attribute 0x9d.

Consequently the pinned 无赖 row's four parsed inputs 4,3,0,4 yield initial 1a/9e/9d values 0,3,4, not 4,3,3. This is a static initialization conclusion, not an assertion that live defense cannot later change. The original Daxumi amplifier block reads 9e for positive Z and 9d for negative Z. The current reconstructed consumer deliberately uses the explicitly NEW target policy 4,3,3; its source comments and canonical rule string already identify that adaptation. It is not changed or relabeled as original by this work. In particular, physical column 19 must not be mistaken for the value of slot 1a.

## Model and real pure tests

SourceNpcDefenseInitialWrites.Project preserves the low 16 bits of each signed 32-bit input, sign-extends the resulting word, and returns a new read-only four-record list. The explicit unchecked conversion is necessary even in a checked build. No global state or NPC reference is accepted.

The real C# test built under official .NET 8.0.426 with checked arithmetic and warnings-as-errors, zero warnings/errors, and passed 327766 assertions. It exhaustively covers all 65536 low-word patterns with positive/high-word, negative and sign-bit variants, distinct field order, integer boundaries, the original example and independent read-only results. The independent Python byte-store/signed-unpack model passed 262160 synthetic vectors. Neither test executes the original binary. Counts are assertions/vectors, not gameplay cases. The new file was compiled directly by the isolated test; this batch does not claim a complete Shared, Host, client or game build.

Run dotnet build tests/SourceNpcDefenseInitialWrites/SourceNpcDefenseInitialWrites.csproj -c Release, then dotnet run --project tests/SourceNpcDefenseInitialWrites/SourceNpcDefenseInitialWrites.csproj -c Release --no-build. Run python tests/SourceNpcDefenseInitialWrites/check_instruction_model.py separately.

A future source-defense profile must be an explicit separately selected capability, bind exact source table/row provenance to the runtime snapshot identity, validate its supported numerical domain and lifecycle, and preserve or deliberately version the existing NEW default. This pure projection grants none of those permissions and supplies no implicit fallback from one policy to the other.
