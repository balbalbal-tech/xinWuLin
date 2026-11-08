# Explicit per-map source and original759 entry contract

Depends on dbc4d5a12 and the recovered518 bundle chain. This is an opt-in API,
not production activation. No catalog row, startup option, live save, travel
portal, resource installation or All31 combat membership is changed.

## API and default behavior

`NewConfiguredWorldCatalog.Load` and the existing `Compile` signature retain
their old behavior. They call a common implementation with no source contract:
legacy source revision and center-entry policy checks remain unchanged.
`CompileWithSourceContracts` is a new separately named API requiring a parsed
`NewConfiguredMapSourceContracts` object. Its initial scope is native-only;
it does not opt into experimental point-road modes. No current launch path
calls the new method.

The contract parser accepts one bounded, versioned, explicit518 source
association. It preserves global/catalog schema revision10997606 while the
518 resource source remains the actual jx2Res revision80d85636. It binds the
original worlddb hash, client/scene/resource identities, teleport759/type1,
exact source XYZ, source navigation raw-object identity and decoded navigation
payload digest. It rejects unknown properties, changed pins, unsupported
versions, numeric/identity substitutions and unsupported map associations.
The test fixture is under tests, not the production config directory.

Availability remains a separate gate. A source contract with the unchanged
disabled518 row neither reads its navigation nor makes it playable. For an
explicitly promoted in-memory test row only, the new API accepts the honestly
named `ORIGINAL-worlddb-teleport-point-v1` policy and validates its coordinates
and payload. That test creates no Host, network connection or changed catalog
file. The legacy API still rejects this policy. A contract must never be
interpreted as original prison travel eligibility or visual acceptance.

## Negotiated identity

The new API always uses semantic catalog identity, then domain-separates and
binds the source-contract semantic identity. Formatting alone does not change
the contract identity. Shared `BindCatalogIdentity` lets a future explicit
client input path compute the identical value; that input/launch path is not
wired here. Legacy identity calculation is unchanged. Restricted catalog views
retain the contract identity and cannot add maps. Old clients cannot silently
negotiate the new identity as a legacy catalog.

## Validation and integration notes

The small project compiles the actual updated Catalog and new shared contract,
using the previously verified Shared assembly for existing types. It tests:
legacy behavior/identity; disabled518 staying unread/unplayable; genuine
source759 acceptance only in the isolated in-memory positive fixture; map1
remaining unchanged; source/entry/payload mutations; contract schema errors;
shared identity calculation; and production config remaining byte-identical.
The prior production-gate suite is rerun against the updated Catalog and keeps
its original rejection outcomes.

Source-overlay tests referencing an older Shared DLL must include the new
shared/New_ConfiguredMapSourceContracts.cs, as the two map tests now do. Normal
Shared project builds include it automatically. No full Shared/Host/Client
build is attempted here. When integrating other branches, keep Catalog's old
public API and nullable contract identity field; do not remove existing guards.

Remaining: explicit client input/version negotiation, staged bundle layout,
isolated authoritative travel tests, actual rendered-image acceptance and
prison-specific rules. Display-socket failure is not retried. Formal518
availability remains SourceReferenceConversionFailed with null entry/pin fields.

Verified:41 source-contract checks plus11 unchanged legacy-Catalog boundary
checks passed. Both component builds had0 warnings and0 errors. Original guard
completed in7.03 seconds, group peak320636 KiB/process167596 KiB, no protection
trigger. Disabled fixture remained playable only on map1; the deliberately
promoted in-memory positive fixture accepted maps1 and518 with their distinct
real source revisions and original759 entry. ProductionCatalogChanged=false.
No Host/Client launch or production availability change occurred. Full project
build and current launch wiring remain untested/not implemented in this step.
