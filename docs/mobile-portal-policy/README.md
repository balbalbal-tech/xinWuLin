# Existing two-map portal data configuration

The actual `MobileWalkPortal.ForMap` consumer now reads its two existing records from
`config/mobile-portal-policy/legacy25-8.v1.json`, embedded in the actual Shared project as
`MobilePortalPolicy.Legacy25To8`. The bounded loader authenticates the complete resource
SHA-256, rejects duplicate/unknown JSON fields, enforces the existing two-map scope and
returns immutable, cached singleton records. There is no external path or mutable override.

This is an explicit **NEW existing-policy data carrier**, not recovered GS transfer logic.
The old inline rows are preserved exactly: 25→8 uses spawn283/template1165/arrival115;
8→25 uses spawn234/template1117/arrival163. Source trigger identities/positions are carried
forward from the existing implementation, not newly authenticated GS observations.

The target arrivals were independently compared to the original client relation catalog
at `10997606fbcb870f23762487239e6a5fa9f7db72`, compressed SHA-256
`fc05e8f280a6c97af02b2b0568c57af263b61db5bc7be4d49a0bd5376d758405`.
Both original `map_id`, `Id`, name, X and Z match exactly. Client arrival evidence does
not prove a GS foreign key, source trigger behavior, native projection or server script.

## Unchanged behavior and boundaries

- `ForMap` still admits only 25 and 8; unsupported IDs throw the same
  `ArgumentOutOfRangeException` with parameter `mapId`, before loading configuration.
- All identifiers, names and double-coordinate bits are identical to the prior records.
  Repeated lookups return the same object instance for each row.
- Activation radius remains the existing constant 2. Its movement-entry condition,
  navigation containment, reverse-portal overlap check, transfer lifetime, save fencing,
  capability gates and default launch are untouched.
- Mobile map definitions, spawn offset arithmetic, projection/domain identities, NEW
  single-map profiles and the other 691 unknown associations are untouched.

The data resource SHA-256 is
`5a9a8f448aebaeb4f57f960b4d547efd2cb9c0f686646fd7c460fe66c2f1449c`.
Changes to these existing-policy rows require updating their explicit reviewed pin; this
is not permission to admit arbitrary maps from an editable file.

## Configuration-only validation

Base source closure: `981497ecf0e353b2b16397281d8ef0e8dd996418`.
The baseline portal records were compiled from the exact original file with only its
namespace renamed for comparison. The actual new Shared assembly's `ForMap` results
matched every record value, each floating-point bit pattern, singleton behavior and
unsupported-ID exception. Both source-client arrival references matched independently.
See `configuration-parity.json` and `compile-integrity.json` for scoped evidence.

Actual Shared and BusinessHost projects compiled through the restored 71-project dependency
graph with SDK 8.0.415: zero warnings/errors. Shared has 172 PDB documents and Host 616,
all matching their physical source hashes. The new embedded resource matches the JSON
byte hash, and Host's copied Shared DLL equals the new Shared build. No stubs or old
assembly substitutions were used.

No Host execution, listener, original GS binary, transfer/gameplay regression, GUI,
client build or deployment was run. Configuration parity is not gameplay validation.
