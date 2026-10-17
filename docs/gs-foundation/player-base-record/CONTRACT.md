# Original player packed-base record slice

## Scope

Pure source recovery of the20-byte packed five-base fields inside the original426-byte player base-info block. Original source pins and instruction addresses are adjacent. This adds no Host capability, save migration, birth defaults, combat damage change or DB acknowledgement.

`PlayerPackedFiveCodec.Decode` requires exactly20 bytes, little endian. Physical order is Strength,Dexterity,Vitalty,Energy,Observe. Low16 Strength/Energy become unsigned integers; Dexterity/Vitalty/Observe become signed16 integers. Every high16 becomes an unsigned cap extension. These are raw NPC bases, not projected attributes.

`EncodeNative` faithfully masks each base to16 bits and shifts the cap extension16 bits with32-bit truncation. Arbitrary input can lose information exactly as in the native stores. A NEW authoring/profile API must validate its own domain before invoking it. This function does not invent or validate provenance.

`OriginalPlayerBaseBlock.Load` accepts exactly426 bytes and clones them. It reads packed20 atBA, signed16 level atB2, signed8 route at69, signed32 owner key4 atEA and key3 atEE. `ReadProjectionInputs` sets the source loader's kind5 and accepts explicit known flat/percent adjustments from the caller. Missing adjustments remain unknown and the existing prefix projector rejects them. Its existing level1..99/route0..32 managed domain remains in force.

`WithNativePackedFive` clones and patches onlyBA..CD. All other bytes are preserved; this is a managed convenience, not the original full writer (which zeroes/populates the full block). No envelope offset/CRC/parser is implemented. No full-role database transaction, server commit acknowledgement, spawn producer or original birth values are claimed. A synthetic fixture or future NEW test profile remains explicitly synthetic even when encoded through this original byte layout.

## Validation

2026-10-17 UTC: first focused build completed naturally with0 warnings/0 errors; first actual focused consumer completed naturally with33 passing assertions. Both used the complete integrated tree and its exact seven candidate leaves plus three dependency leaves; no source fixes were needed. Coverage: literal LE values, unsigned/signed asymmetry, physical versus projection ordering, high halves, native masking loss, exact length rejection, cloned immutable views, opaque preservation, explicit prefix adjustment, unknown rejection and loaded-table domain boundaries. The original GS binary is never executed. No Host/Godot/TCP/DB test is part of this pure slice.

Actual logs: `integration/validation/player-base-record-focused-build-first.log` and `player-base-record-focused-first.log`; each adjacent `.exit` is0. Invocation: `dotnet build tests/GsPlayerBaseRecordSource/GsPlayerBaseRecordSource.csproj --nologo -m:1 /p:UseSharedCompilation=false`, then the built consumer with the complete absolute repository root. Hash receipts accompany the batch.
