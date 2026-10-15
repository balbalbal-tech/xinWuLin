# NEW visibility-only region coordinates

This optional pure adapter classifies canonical Unity X/Z into a caller-supplied GS rectangle. It does not change Metric movement, business Q16 mirrors, save coordinates, packet positions, Root Location/Context knownness, collision or walkability. Host does not reference it or enable AOI.

`Load(map, rect, navigationPath, flipZ)` validates the existing navigation format/scene, reuses NavigationMesh validation and computes bounds from its actual binary32 X/Z vertices. Supplied bounds metadata is ignored. Rect and flipZ are mandatory. Positive X maps to positive classification X; flipZ explicitly selects reversed or direct Z. Inside the finite bounding rectangle, normalized u/v map with `floor(u*(nativeSpan-1))` into inclusive integer ranges `[left*512,(right+1)*512-1]` and `[top*1024,(bottom+1)*1024-1]`. Outside points are rejected, never clamped. The rectangle contains non-walkable holes: successful classification grants no movement permission.

The resulting `VisibilityRegionCoordinate` is NEW classification, not an authenticated native position. Recovered_RegionGrid computes region/cell indexing unchanged. BindTopology reuses the original eight-neighbor order and requires all explicit region identities; it invents no terrain or membership. Retain this immutable adapter with the selected navigation/world lifetime; replacing a resource requires rebuilding it.

Current inputs: mobile8 uses original NavMesh_21/scene10008; fixed GS105 `.wor` rect85,87,101,101 is read by the existing DescribeMap parser in the check. Mobile25 uses NavMesh_16/scene10025 but no guessed GS100 rect is supplied by this batch. Bounds observed:25 X11.25..144.2333374/Z10.15000057..85.25000763;8 X2.25..73.63333893/Z3.30000019..59.46667099. NPC/portal pairs do not prove a cross-version coordinate calibration.

Current ScriptX/Y1447/2800 are NEW business mirrors, not native absolute coordinates. Original NewWorld e497be..e49db7 shifts script coordinates left5; that does not establish that these NEW mirrors have original script-coordinate meaning. Metric binding explicitly makes live native Location/Context unknown; this module leaves them unknown.

Original receiver flag4 tests P+8720c. Current backing has a known NEW initial zero there, plus exact P178/root identity and P2fc lease link. These do not close original global-pool/world/region lookup, spatial membership, auxiliary receivers, observer modifier, or budget origin. Budget filtering/truncation is not evidence that an object left visibility and must not directly cause83. Mobile known-creation enter/leave policy still requires its own explicit decision. No Player4dc0c2 update is enabled.

Validation: session49432 natural exit0, Debug zero warnings/errors,13 finite bounds/flip/rejection/exact source105 rect/eight-neighbor topology checks passed. No Host launch or AOI behavior test.
