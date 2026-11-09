# NPC position output and reached25 message prefix

This source-derived component replaces the coordinate-calculation gap inside a reached64a1ae NPC notification path. It implements640600 and6d99d0 and the exact25-prefix packing at64a280–64a2db, with explicit original object/world field reads.

Read order is virtual NPC test,world74 admission,90,8C,84,80,7C,then a SECOND world74 read used to select the world. Negative first world writes -1,-1. Non-NPC leaves caller-provided output DWORDs unchanged. Invalid region writes0,0. Valid region reads both origins before adding cell<<5 and signed offset>>10, wrapping every DWORD calculation. A changed invalid second world is not normalized to the first world or silently rejected as a missing region.

The resulting prefix is byte25, resolved NPC identity, DWORD wrap(x+(y<<24)), and DWORD((y&FFFF00)>>8). This is thirteen bytes only. It deliberately stops before attribute1 and the remaining flags/tail of the actual seventeen-byte packet, and must not be transmitted as a complete packet.

The test also uses the retained bound NPC from the existing registration's64a1ae callback, rather than replacing it with another identity. World/region data and NPC fields in tests are explicit synthetic owners, not evidence of a live map/pool. Original full64a1ae type resolution, attributes, visibility, send routing and successful transport remain unresolved. The continuation's later capacity work does not prove the incomplete packet was sent. No Host or frozen entry changed.

Fresh ELF comparison covers217bytes640600,187bytes6d99d0 and91caller bytes. Test cases preserve signed shifts, extreme DWORD coordinates, repeated reads, changed world, invalid-region versus invalid-world distinctions and original argument/resolved identity separation.

Validation:909 checks pass in3.26 seconds under unchanged120s/1024MiB/768MiB guard;exit0,no guard trigger.
