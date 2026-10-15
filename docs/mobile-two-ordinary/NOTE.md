# Bounded second original NPC in Map25

The existing cross-map profile admits Map25's two configured human NPCs: 24849 (野叟) and original spawn24848/prototype1166/model4152, 山河幻境接引人. Map8 retains45132. Other profiles keep their previous singleton/empty definitions. The finite shared table is used by server and client; no arbitrary NPC IDs or whole-map population are enabled.

The adjacent extract is from original worlddb SHA256 53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7. Spawn24848 is map25/type1 at (77.2667007446289,0,83.0531997680664), heading180, spawn level0, prototype level80, race1/camp0/element0, both weapons0 and all four configured movement values0. The point is inside actual Map25 navigation. Name key38654706830 supplies 山河幻境接引人. No original GS template/placement equivalence or dialogue is asserted. Existing explicit NEW HP/MP/opaque initialization policy remains.

Existing repository resources were read at8923fca3723e264b84df30fa6b192c36fec3f501: npc_10107.gltf 62515B blob04862a766ac99907da1d8f9a50a9eb69d2895ce4; npc_10107.bin 198108B blob66735ee893187a38257d9327578452041bd6ed69; textures/e739de07aa71329b.png 17588B bloba9f0e0c795b21d9be1821593d7c55d8fb634a094. The glTF has an idle animation. No asset binary is part of this patch.

One persistent sampler per map owns all its configured subjects; Hero is appended through the existing receiver lifecycle. A map with two NPCs and Hero has three cursor ordinals. Each NPC owns its own real constructor root/FIFO/authority and private managed two-slot pool. Numeric slot1 is local to that private pool, never a shared-world lookup. This remains NEW bounded pool ownership, not recovered native global registration. Source IDs, exact subject references, canonical creation identities and receiver leases govern routing. Knownness is per source/creation, so83 or171 for one instance cannot clear or mutate its neighbor. The legacy internal HP/retire entry stays explicitly24849.

This change does not enable combat, NPC AI, dialogue or new motion. Full map rendering and Windows execution are not claimed by the server's targeted TCP check.

Validation: final Debug build succeeded with zero warnings/errors; 42 actual TCP checks passed, including independent82/85, scoped HP mutation,83 removing only24849 while24848 continues sampling, cross-map identity preservation and cold reopen. Initial paired-client compilation found an ambiguous Packet type; the client author supplied an explicit alias and the final incremental build/run passed. Client Godot/asset checks are reported separately.
