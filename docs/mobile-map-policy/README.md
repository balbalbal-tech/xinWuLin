# Existing mobile map bundle configuration

This is a NEW pinned data carrier for the three existing `MobileMapDefinition` rows,
not a new map registry, new map admission, or recovered GS/client foreign key.
`MobileMapDefinition` now reads the same constructor arguments from the embedded
`config/mobile-map-policy/existing-bundles.v1.json` resource. The full SHA-256 pin,
16 KiB read budget, strict JSON fields, duplicate-property rejection, finite coordinates,
and exact three-ID scope prevent external or silent expansion of configuration.

## Preserved boundaries

- Normal and portal `Resolve` still admit only maps 25 and 8, with the same exceptions.
- Map 9 remains diagnostic-only via `ResolveOfflineCandidate`, never default or portal admission.
- Scene/resource/navigation strings, world-policy identifiers, ordinary-creature flags,
  GS anchors and all double coordinate bits remain identical to the existing implementation.
- Existing map25 float-cast spawn offset arithmetic is unchanged.
- Portal clones, portal activation radius, and the independently pinned portal data carrier
  are unchanged; singleton objects and `Default` identity are preserved.
- The single-map-domain factory still bypasses existing spawn offsets and is not routed
  through these rows. Projection, movement, transfers, persistence and default launch are untouched.

The existing cross-version GS pairings remain explicit NEW policies. This extraction
adds no evidence that they are original GS foreign keys, transfer rules, or scripts.

## Validation scope

The comparison baseline is the prior `MobileMapDefinition` class with only its namespace
renamed. Configuration-only checks compare all public properties (including JSON-ignored
properties), floating-point bits, normal/portal rows, the diagnostic row, singleton identity,
unsupported-ID exceptions, and a single-map-domain factory example. The portal class is
not included in that comparison baseline because no portal code was modified.

Shared and BusinessHost are built in the real existing 71-project source closure plus the
previous portal policy and this map-definition overlay. This is not a claim that unrelated
new remote changes were included. PE/PDB metadata verifies source checksums and the embedded
resource; Host is never executed. See `configuration-parity.json` and `compile-integrity.json`.
No gameplay tests, listener, GS binary, GUI, client build or deployment are run.
