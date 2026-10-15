# Native position to owned region identity

Fixed GS static source6D9ADE..6D9C9C,6DD720..6DD7AB and6CDE00. No original binary execution.

This adapter reuses the published Maps/RegionGrid coordinate calculation and RegionTopology owner/index validation. It returns the actual supplied region object from the actual supplied world's array, plus source packed region identity, cell coordinates and Q10 offsets. It does not allocate a native region, prove terrain loaded, migrate membership, or establish a world slot. Caller must use the actual WorldSlotAllocation result, not mobile mapID or a guessed0/1 slot.

Exact rules:
- Native X/512 and Y/1024 truncate signed division toward zero. Lua NewWorld's X/Y each undergo low32 <<5 before this routine; Unity positions have no such proven original mapping.
- WOR rect is inclusive. World+20/+24 hold width/height, +2C/+30 origin region X/Y. Outside [origin,origin+size) makes region=-1 after four cell/offset outputs were initialized0.
-6DD720 takes packed low16 X/high16 Y, subtracts origins in16-bit signed deltas, rejects negative/out-of-bounds, otherwise returns dy*width+dx. Existing safe grid/topology restrict nonwrapping dimensions; no unsafe negative native array indexing is reproduced.
-6D9ADE checks returned index against World+28. >=count writes region=-2. The existing complete rectangular topology's count equals width*height, so that corrupt/inconsistent-world branch cannot arise here. The original lacks a negative-index guard after lookup; the adapter never treats that as permission to read before an array.
- Region pointer is World+18 array + index*0x1F88. The adapter supplies managed identity plus that byte offset, never fabricates a native address.
-6CDE00 writes Region+4=(X&FFFF)|(Y<<16), +168=X<<9, +16C=Y<<10.6D9ADE subtracts these origins, divides each local coordinate by32, then writes (remainder<<10) offsets. Existing grid computes the same safe subset; no second coordinate implementation is introduced.

Known physical bounds from actual WOR bytes: map100 rect76,85,105,102 (540 slots), native X[38912,54272),Y[87040,105472); map105 rect85,87,101,101 (255 slots), native X[43520,52224),Y[89088,104448). Row-major X-fast order. These rectangles and source-position inputs cannot calibrate the NEW metric bridge by themselves.

Tests embed the two exact original WOR byte sequences already used in the world-slot allocation check, parse via actual DescribeMap, and bind explicit test-owned slots. No NPC/Player or live transfer is constructed.

Validation: driver35089 exited0; Debug build0 warnings/errors;18 actual WOR/owned-topology checks passed. No live transfer or visual run.
