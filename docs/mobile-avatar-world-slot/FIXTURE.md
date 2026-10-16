# Actual avatar world-slot fixture

Final actual run: exit 0, FINALPASS 29; Debug build 29229 had 0 warnings/errors. Both test inputs were byte-compared against the actual production candidate source tree. The original canceled poll was not treated as a pass; final evidence is results-actual/run.log and exit in the production candidate.

Uses original map-list/WOR bytes and real map25/map8 navigation, with explicit NEW finite WorldList deployment. Actual registry creates typed membership before admission. Checks paired NPC +74 equals allocator world slot rather than GS map100/105 or mobile25/8; other source region/cell/offset fields and aggregate Location remain unknown. Same-root transfer prepare/abort preserves source slot; commit changes only to destination owner slot, old and unpublished handles reject. Unbound transfer target, replacement same-map world owner, late binding and old untyped profile reads reject. Retiring world makes actual +74 reads reject.

This core fixture does not claim a new Host/network test, NPC menu execution, or native region-location reconstruction. SDK first-home/cross-assembly compile failures remain separate failed attempts; final passing inputs include the production accessibility correction.
