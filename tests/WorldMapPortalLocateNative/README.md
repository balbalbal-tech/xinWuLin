# NEW read-only portal location on the local map

Each portal row offers an explicit static-map locator where the actual image and
calibration exist and the coordinate is within the original bounds. The action
centers the existing portal marker, preserves zoom, and brings the image viewport
into view. It does not move, teleport or promote unavailable/remote portals into
usable routes. Existing travel buttons and admission rules are unchanged.
Window/catalog/selected-map fences retire stale callbacks. Missing calibration
or out-of-bounds coordinates disable the locator.

One native View run passed 64 checks. Real maps 25 (Quanzhou) and 8 (west Quanzhou)
use the existing project PNGs and OriginalWorldMapLocalMap calibration, not
fixture-generated images. Three native zoom clicks precede native locator clicks;
actual scrollbar offsets match calibrated expectations, are nonzero, and the
canvas size stays unchanged. Current available and remote unavailable portals,
out-of-bounds rejection and owner retirement are covered. Point/portal/NPC
navigation events remain zero. Catalog portal rows are deliberately synthetic
boundary fixtures, not a claim that those specific portals exist in source data.
PNG headers and hashes are in resource-metadata.json; full asset/source hashes
are pinned in receipt.json. No rendered-pixel or authoritative movement claim.

Fresh stage, 21 current source documents, PE/PDB identity, original csproj/deps,
official CopyLocal symlink property and pre-runtime link identity checks retained.
Original-base hash checks passed before/after. Links are not enforced read-only;
no target permissions, old stages or archived city outputs were changed.

Original shared guard: 60 seconds / 2048 MiB group / 1024 MiB process.
Single pass: 7.27 seconds, group peak 442768 KiB / process peak 278700 KiB, no
trigger. Original 150 MiB preparation and 2.25 GiB startup prechecks remain,
with 2 GiB retained reserve. Actual budget 3 MiB, logical 26 MiB; final-budget.json
includes stage, directory allocation and archived evidence. No rerun or deletion.
