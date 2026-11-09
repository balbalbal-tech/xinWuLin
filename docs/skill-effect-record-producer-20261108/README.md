# Original effect-record producer, finite owned slice

`SkillEffectRecords` implements the nonzero record writer at 6a7396 and reads its held output using the 5d6f4c/5d6fac layouts. This is actual record population, not a fake callback or empty-effect fallback. Original name tables are extracted from the provenance-pinned derived ELF; NAME_PINS.json binds all bytes and addresses. The existing complete disassemblies under docs/reverse/gs-ai/phase2/payload/evidence are rechecked by check_source.py.

Category3 maps receiver channel0, category4 maps channel1, category5 maps channel2. Record indices come from the original 38x32 / 578x64 / 64x64 name tables; category5 adds 578. Name comparison is byte-exact. Unknown names STILL consume an entry and preserve its previous +3C field. Counts above19 reject. The original writer has no safe negative-count or level bounds; this component adds explicit level0..20 and nonnegative-count guards.

Comma-only strtok semantics collapse delimiter runs and stop at NUL. After name lookup the count is incremented, then up to ten numeric tokens populate record+14..38, and up to five more populate +00..10. Missing tokens preserve prior bytes; extras beyond15 are ignored. +40/+44 remain unchanged. atoi-compatible ASCII whitespace/sign/decimal-prefix handling is implemented for representable int32 values. Overflow is explicitly rejected in a NEW preflight before mutation instead of pretending to recover undefined/out-of-range libc behavior. Empty-name input is also outside the safe domain. No global strtok state or concurrent native tokenizer interaction is emulated.

The owner clones a caller-observed 0x180E0 layout rather than claiming a complete original skill constructor. Tests use clearly synthetic images, actual original names, and synthetic argument strings. They verify all three categories, physical boundary levels, missing/unknown names, 20-record capacity, preserved bytes, sequential consumers, numeric limits, skipped empty fields and embedded NUL termination. Original GS is never executed.

## Remaining runtime boundary

Upstream 6a6200 calls 6a7396 at6a6f5d with category, generated string and level. The live 695-specific generated strings, skill Lua evaluation, cache identity/lifetime and receiver channel execution are not supplied here. This component is not wired to frozen NativeSkill701 or registration code, nor to Host. It does not apply damage. Next step is obtaining the actual upstream strings and accepted skill object lifecycle, not constructing an empty production table.
