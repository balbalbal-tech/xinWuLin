# Typed finite mobile world/region binding

This NEW adapter binds the existing real MetricNavigation and its exact
MobileMapDefinition to a verified original WOR descriptor, allocated world index,
and distinct typed region objects. It preserves source map ID separately from
mobile map ID, allocated world index, region-array index and packed region+4 ID.
No arbitrary object is supplied as the world: the typed owner itself owns every
region in its recovered rectangular topology, including all original rectangle
slots regardless of terrain-file availability.

The existing WorldSlotAllocation mechanism supplies the current deployment slot.
A successful callback constructs this limited spatial owner; it does not claim
that original KSubWorld terrain, objects, missions or script initialization ran.
Configuration is explicit NEW deployment input, not inferred historic startup.
The actual navigation object is reused by reference, never rebuilt from bounds.
Map-list GBK stems and exact original WOR bytes must match the verified 100/105
sources. The location API accepts native GS integer coordinates only and reuses
6D9ADE/6DD720/6CDE00 through the recovered location/topology components. No mobile
metric-to-native coordinate calibration is supplied.

Original members (maps_s.pak SHA256
97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585):
- map100 \\maps\\江南区\\泉州.wor: 113B, rect76,85,105,102 (540 slots), SHA256
  565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3.
- map105 \\maps\\江南区\\泉州府西.wor:119B, rect85,87,101,101 (255 slots), SHA256
  94fdc9b047f3f1c6b66c84a59009f487727d76c128ca3c93b1b58878c35f7681.
The caller provides these bytes; tests embed exact base64 and original map-list
rows. This batch adds no raw GBK resources requiring Git text conversion rules.

Receivers are explicitly unbound: ReceiverFields throws unsupported. No empty
list, successful broadcast, NPC/player membership, or AOI admission is invented.
The object implements only the source-qualified IRegionReceiverTopology. Future
receiver bindings must use actual registered node/Player/NPC owners. Host AOI is
not enabled; entry/exit ordering must be integrated before filtering increments.

World lifetime belongs to the returned set, spanning ordinary player selections.
Dispose retires all its worlds; world topology/location operations and retained
region property reads then refuse. Foreign array/region identities refuse via
existing topology guards. Coordinates in a returned immutable location remain
historical data, not a live lease. Any future consumer must revalidate the owner.

Finite source domain is exactly mobile25/source100 and mobile8/source105, up to
two unique actual navigation inputs. Existing WOR/grid/allocation safe-domain
checks apply. Unknown requested source fails explicitly; construction exceptions
retire already-created world owners. This is not full WorldSet recovery.

Validation: isolated .NET 8 Debug build, 0 warnings/errors; 19 checks using the
actual existing navigation resources and original WOR bytes passed. No live Host,
network AOI sender, terrain initialization or historical deployment was tested.
