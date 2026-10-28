# Exact original ELF initial Sin/Cos data + recovered validation chain

This stage closes an **initial-data provenance gap**, not runtime engine binding.
No new original function is claimed.22 frozen sources are reused unchanged.
8 cases /219 checks PASS; normal/copied poisoned-ancestor builds are identical,
0 warnings/errors. Two prior manifests /50 files unchanged. Total local stage<2MiB.

## Source-proven initial data

The pinned original ELF is an EXEC image. readelf identifies exported8-byte OBJECT
symbols in file-backed writable .data:

- g_nSin at1E94DC0 initially points to1E94BC0; its GOT1E8A8B0 has GLOB_DAT relocation.
- g_nCos at1E94DC8 initially points to1E94CC0; its GOT1E8C050 has GLOB_DAT relocation.

Using actual PT_LOAD file mapping (not text-section offset assumptions),512 table
bytes and16 pointer bytes are extracted/pinned. initial-tables.json contains all
128 signed DWORD values. The64 entries are the range consumed by recovered
64-direction lookup, not a guessed named array symbol size. The two pointer fields
have no separate relocation entries in this pinned ELF. verify_initial_tables.py
rechecks whole ELF hash/type/architecture, PT_LOAD ranges, symbol records, GOT
relocations, exact raw pointers and every table byte/value.

Sin begins1024,1019,1004; index16=0,32=−1024,48=0.
Cos begins0,−100,−199; index16=−1024,32=0,48=1024.
These are the original initial bytes, not Math.Sin/Cos or a synthetic linear table.

## What tests establish

The test backing installs the source initial pointers/entries at their original
virtual address tokens. GOT resolution to this image's own symbols is an explicit
test projection from the recorded relocations, not a running native loader.

All64 direction entries are read through recovered wrappers and compared with the
exact source data. All64 original table vectors are passed through recovered Angle
with explicit distance1024 to verify index selection. The full local Validation
→ original lookup/region/template/Position → Angle → Probe chain uses these same
initial tables and gives the expected caller result under explicit distance15 and
world-flag0. Flag1 blocks. Missing Distance or WorldFlag still throws.

This replaces synthetic Sin/Cos contents **only in these new tests**. Earlier
frozen packages accurately describe their own synthetic fixtures and are not edited.

## Limits that remain

.data is writable. Static initial contents do not prove absence of runtime writes,
initializers, dynamic symbol interposition or process-specific relocation. A test
mutates a table entry and verifies subsequent reads change, avoiding any immutable
runtime claim. Actual player/NPC/world/region/tree data and identity/lifecycle
bridges remain artificial test backing, not reconstructed live GS storage.

Distance506118 and WorldFlag6D9C9E remain required explicit boundary fixtures. The
whole-chain nonzero result is caller-control evidence, not real navigation, walking,
casting or production AI. No original executable, Lua or initialization code is run.

Reproduce tests/OriginalTablesCheck.csproj, verify_inputs.py and
verify_initial_tables.py --elf cloudlane-task-native-inventory/derived.data.
Author validation pending independent root review. No production edit or Git write.
