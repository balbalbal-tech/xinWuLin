# Map8 ordinary NPC in the cross-map profile

The existing explicit cross-map profile now has one independent ordinary NPC per supported map. Map25 keeps野叟; Map8 uses its original spawn45132/prototype1797/model4300, 明教接引人司行方. Fixed-map8 profiles remain Hero-only. No launcher or portal-marker file is included.

Source: original worlddb SHA25653a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7. The adjacent source extract contains exactly one spawn, prototype, resource and name row. Spawn level0 and prototype level80 remain distinct. Its exact mobile position is(14.93239974975586,0,10.260000228881836), heading180, race1/camp0/element0, no weapons, all four walk/run/turn values0. CHAR_NAME key(9<<32)+1797 supplies the name. Actual Map8 native navigation contains the point.

The existing converted asset is client/assets/characters/npc_10170.gltf (54348B, Git blob9a4b1a3075bf7c70c9b7233c5be79e0faaf3b223), referencing npc_10170.bin (216128B, d754337754b226a0fdf32be04119a1458b2259d7) and textures/7f276fbe7483f7c9.png (20713B,8bfd3f9a768ec29edf180c856abfa40ec8b4b044), with an idle animation. These are existing repository assets, not borrowed Map25 appearance or new payload binaries.

Both maps retain their own canonical creation, age, source backing root, region-owner identity and Player registry across transitions. Selection captures the exact entry.82/85 and171 validate its object/instance/receiver lease; inactive-map ownership cannot be substituted by the active global projection. The existing internal HP/retire helpers remain explicitly Map25-only. NPC state remains session-owned, not newly persistent across Host restarts.

The existing explicit NEW initialization policy for HP/MP100, opaque slots, capabilities and unrelated attributes is retained; it is not recovered original GS1797 state. The Map8 backing-coordinate bridge is also NEW. A same-name GS司行方 template exists, but the original GS105 NPC placement data does not bind it to mobile45132, so no GS identity, dialogue, faction transfer, combat or AI equivalence is claimed. The existing shared sampler transition policy is retained here; per-map native region-tail scheduling remains a separate limitation.

Validation: one Debug build (0 warnings, 0 errors) and 34 passing actual TCP8→25→8 lifecycle checks, including exact map NPC knownness, both canonical identities surviving switches, and persisted Hero map reopen. Paired client compilation and resource-reference checks are separate. No full map renderer or Windows execution claim.
