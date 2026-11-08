# Public topology-bound original terrain reader

Host data-source audit confirms New_MobileWorldRegionOwner owns identity/spatial
topology, not terrain. Its public Descriptor, Regions and each region's Coordinate
provide the original region path without private session access or NPC registration.
The current shared stationary session still constructs unknown static arrays; this
change does not fill or mutate them.

`MissileWorldStaticReader` binds an existing public world owner and a hash-verified
original maps package. It maps actual region ARRAY INDEX through that owner's actual
region object/coordinate and descriptor.GetRegionPath, then reuses the existing PAK
reader and RegionGrid section decoder. Only a proven full raw-grid Replace result
is exposed. A missing PAK member or no full section yields unknown, never an inferred
original-open failure/empty grid. Overlay1170/1570 always remain unknown here.

The input package is copied and SHA256 checked before use. Decoded immutable grids
are cached per index, but every access, including cached reads, checks the original
world's public lifetime and exact world/region identity. No reflection, unchecked PAK
enumeration-to-slot mapping or display-coordinate conversion is involved. Disposing
the supplied world invalidates this reader. A supplied expected hash attests the
package selected by the caller; it is not a dynamic trust policy or permission grant.
The finite loader is single-owner/caller-lifetime controlled; its own lock does not
serialize concurrent world retirement with every downstream consumer operation.

Validation creates only a public finite topology set, using actual original map_list,
WOR and existing navigation. It does NOT create a runtime NPC root or shared session.
The original Quanzhou X90/Y85 member maps to real topology index14, not synthetic7
or PAK enumeration position. All512 cells are compared against the original section;
foreign world access, an absent member and cached access after retirement are checked.
The fixture's finite deployment is NEW, not evidence of a running Host's world slot.

This closes an independent normal read path to correctly indexed original static
terrain. It does not automatically join that data with a Host occupancy snapshot.
Such a join still requires matching source map/world epoch, region identity and owner
lifetime, while gameplay writes additionally need the existing lock/revision protocol.
No live array filling, region activation, collision candidate production, new Host
endpoint or frozen registration occurs.

The test references existing assemblies only (no dependency rebuild), uses the original
120s/1024MiB group/768MiB process guard and waits for other routes to release the slot.
Results and guard outcome are recorded alongside this file. No full Client/Host build.

Protected validation passed1030 checks in3.51 seconds, peak group341372KiB. Build/run
exit0, no warning/error output and no guard trigger or retry. The public topology
lookup verified original X90/Y85 at index14 with all512 raw cells matching.
