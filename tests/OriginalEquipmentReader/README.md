# Original multi-part equipment configuration: phase 1

This independently compiled source-reading component is not wired into gameplay.
It does not mutate any Store, grant an item, identify an owned instance, authorize
an operation, or extend the existing one-training-weapon save schema.

Source: balbalbal-tech/gs commit 5988037fa7f800370581c30c23d3b12a37655a9c.
The five equipment tables already tracked under CombatTestItems/Resources/original
are read as exact pinned bytes, decoded using strict GB18030, and addressed by
one-based physical line plus exact detail/particular tuple. Every record retains
all 30 cells and source hash. The initial five real rows cover weapon 379, cloth
14, shoe 196, cap 196 and ring 11. This is not a claim that all rows are admissible.
Unsupported numeric/stat syntax fails closed, and blank attack/defense stays null.
Requirements, trade/discard/repair fields remain original strings, not permissions.

## Slot and persistence boundary

The original table families and subtype values (cloth100, shoe101, ring102, cap103;
weapon detail varies) are distinct from native equipment slot numbers. The existing
CombatTest adapter uses temporary saved slots cloth1/weapon2/shoe3/cap4/ring5.
Those values must NOT be promoted into a proven original slot mapping. The existing
SourceEquipmentCatalog only admits an explicitly qualified native weapon slot2.
Ordinary configured-world inventory is an opaque key/quantity aggregate; its
TrainingEquipment Store currently gives one claimed weapon a dedicated owned
instance and Claim/Equip/Unequip receipts. This component does not alter either.

Next phases: prove original slot mapping and per-row qualification; design a
versioned multi-instance/multi-slot aggregate with conservation and migration
boundaries; add transactional operations and authenticated protocol; then bind
UI actions and perform durable/reconnect acceptance. No compatibility or damage
formula is inferred from the configuration reader alone.

## Verification

`dotnet run --project tests/OriginalEquipmentReader/Test.csproj -- <original-item-directory>`
compiles the entire new production source without host stubs, Godot or Host launch.
64 checks pass against the actual five tables: identities, provenance, exact base
stats, missing-vs-zero, raw restrictions, wrong tuples, header/out-of-range lines,
corruption/truncation and detached immutable records. Unchanged bounded guard:
180 seconds, group2048/process1536 MiB; exit0, bounded_failure=null, 3.26 seconds,
peak group299736/process160948 KiB. Full Host/Client build and end-to-end gameplay
were not run. Parent branch is a95aaa35093a9331a4fdb1249fac2edb830039e9; no frozen
candidate was changed.

## Verified immutable table snapshots (2026-11-08)

`OriginalEquipmentSource.Load(family, bytes)` now creates a detached table
snapshot for repeated, out-of-order `Read(line, detail, particular)` calls. It
checks the existing 4 MiB input bound before copying, then hashes and decodes the
same private byte copy. This prevents caller-owned bytes from changing between
identity verification and decoding. Text lines are retained in a private immutable
array; callers cannot mutate the snapshot or bypass row parsing.

The prior static `Read` API remains available and uses the same strict row parser.
The existing identity, numeric/stat, family and raw qualification logic is
byte-for-byte unchanged. Empty numeric source cells still fail rather than being
converted to zero. A verified table is not an admitted item list: supported rows
can be read while unsupported rows in that same authentic table remain rejected.

This removes repeated whole-table hashing/decoding for batch configuration
consumers. No speedup benchmark or performance threshold is claimed. Original
source values remain evidence; the snapshot API is a NEW engineering adapter,
not a recovered original equipment permission, original cache implementation or
expanded gameplay policy. No runtime consumer has been switched to this API.

The complete existing fixture now passes **232 checks**, preserving the prior64
and adding batch/single parity, real alternate-line reads in nonsequential order,
post-load caller byte destruction, corrupt re-load rejection, tuple/line failures,
raw restriction preservation, and four real pinned rows with missing scalars
(cloth652, cap1976, shoe1980, ring1096) that remain rejected by both entry points.
All 5 original tables are used; no Lua file is read.

Final execution used the fixture's own prior180s/group2048/process1536MiB guard
and the shared runtime lock, with the same original dotnet command. Result:
exit0, bounded_failure=null,3.01s; peak group295660/process154804KiB.
The unchanged run_bounded.py SHA256 is
30bdf1313d7f0460100a000e0bde6880e315e80e3573aa6a571aa0684f614139.
See snapshot-validation.json for the final command and measurements.
Earlier successful intermediate runs passed212 and232 checks before final
private-byte-copy hardening; only the final232 result validates published code.
No failed/protected run was retried and no guard parameter was changed.

All-branch source history showed only the existing cfe55b5e7 reader, with no prior
snapshot API. Parent is cfe55b5e7a2839884f6bfe95e8a86d80c79a904e. This branch does
not contain the separately published coverage audit or either pending capacity/
persistence candidate. Full Host/Client, Store, scenes and playable end-to-end
flows remain untested by this parser-only slice.
