# Canonical legacy item and appearance source consumers

The existing closed 22-item combat-test catalog (equipment and medicine) and separately pinned appearance-weapon catalog now source original bytes through CanonicalItemSourceBytes, the ordinary-weapon helper. Both still read and authenticate their own deployment selection manifests. The existing GBK decoding, full source lengths/Git blobs, source rows, field parsers, derived definition equality, closure checks and selection/save identities remain unchanged.

This removes redundant loose original-table reads from these shipping consumers, not source validation. The helper reconstructs exact authenticated GB18030 source bytes with full file and row hashes; the unchanged consumers then decode those bytes through their existing GBK parser. No item, effect, slot, grant, quantity, stat, cooldown or original-GS behavior is added.

Static validation reconstructs all six closed source tables (3586026 bytes, 15716 physical rows), proves exact equality to original files and deployment manifest SHA256/Git blob/length, and verifies every raw row hash. Actual Host compilation and portable-PDB checksum evidence are recorded separately. No gameplay/functional tests or Host/GS execution occurred.

Dependency: item-weapon-canonical-20261025 adds CanonicalItemSourceBytes. This overlay does not modify that helper or any project file. Raw source files stay packaged; independent verification callers remain supported.
