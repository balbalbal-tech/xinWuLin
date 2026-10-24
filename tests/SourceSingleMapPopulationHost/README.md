# Single-map generic source population, initialization only

Requires the separately reviewed B1 Host patch. This batch does not publish or activate B1. StartAsync remains rejected; there is no listener, observer/network delivery, client activation, movement, combat or game loop.

The test accepts B1's eight arguments (definition directory, domain config, exact map9 navigation gzip, original maps_s.pak, npc-learning script data, legacy required projection JSON, scratch root and result path), followed by a source preparation envelope. The envelope is private execution input with absolute paths, not a portable launch profile. Prepare uses the original generic parser/planner and the already pinned domain navigation/package snapshots. Load requires both domain and independently derived population identity.

The four included visual JSON files explicitly declare UNKNOWN historical association and empty mappings. They use NEW client-only idle placeholders, not recovered GS-to-client model mappings. Resource proofs are reused from the published gs100-shared-placeholder-visual-evidence.v2.json (blob 94690312480e468589bf1db923724e13bfa117a2); map9 descriptor assignment is NEW. This test does not render or independently establish client-resource closure. Source row evidence is derived from the actual GS108 production reader and pinned settings table.

Current GS108 original input execution: 129 anchors, 255 requests; 210 canonical roots allocated/attached/live and 45 outside the unchanged .32/-.16 projection's pinned navigation. The two fixed kind0 records remain blocked by the existing kind6-only policy. Their original HP/level are not rewritten.

Checks include retained input snapshots after corruption of private path copies, exact population identity persisted by the first fresh write, native/metric/scalar comparisons for every root, fail-closed eligible-allocation conflict, partial-root cleanup, injected post-bootstrap cleanup, and inherited B1 file-ownership checks. No original ELF is executed and no old save is read. Partial temporary-write and concurrent rename limits documented by B1 remain applicable.
