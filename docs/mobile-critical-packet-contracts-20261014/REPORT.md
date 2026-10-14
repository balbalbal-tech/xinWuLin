# Critical binary packet contracts (2026-10-14)

## Result and scope

No production codec change is warranted by this audit. This patch adds a focused executable regression. MobileMetricWire already covers five supported movement directions, all truncations, common invalid floats, and one-path state. This test adds independent non-symmetric sentinel byte oracles, path-index boundary decoding, direction confusion, creation packet identity/body selection, independent minimal Creature/Player bytes, every truncation of those creation examples, and equipment/inventory capacity boundaries.

Source of wire truth: jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`. No GS packet layout is substituted. SOURCE_MANIFEST.json records the exact files inspected. Fixtures are synthetic source-order examples, not traffic captures. Python PASS means eight source oracles agree; only five are implemented movement codec directions. It does not claim opcode 48 is supported. The C# executable tests the actual production codec. No dispatch, movement authority, or gameplay rule changes are included.

## Verification

- Debug: PASS, 1368 checks.
- Release: PASS, 1368 checks.
- Python: PASS, eight source byte oracles; five implemented movement directions and three oracle-only directions.
- SDK 8.0.425; isolated codec copy and separate obj/bin. Build servers shut down after validation.
- Default CLI home was read-only; successful runs used a writable temporary DOTNET_CLI_HOME. No production change was needed.

## Exact payload contracts

All offsets are bytes, exclude the four-byte plain frame header, and use little-endian supported-target primitives. The mobile NetBuffer uses native pointer writes / BitConverter reads rather than an architecture-neutral network-endian definition. Reconstruction explicitly selects little endian. Vector3 is X/Y/Z, three IEEE-754 binary32 values; GUID is one UInt64.

- 47 C2S: epoch U32@0, position Vec3@4, direction Vec3@16, target Vec3@28, keep-distance F32@40, absolute path-start index U32@44, suffix point count U32@48, points Vec3[]@52. Length 52+12N. Implemented.
- 47 S2C: object GUID U64 prefix, then the above fields. Length 60+12N. Source oracle only, not implemented.
- 48 C2S: epoch U32@0, position Vec3@4, direction Vec3@16, path index U32@28. Length 32. Source oracle only, not implemented.
- 48 S2C: object GUID U64 prefix, then C2S fields. Length 40. Source oracle only, not implemented.
- 49 C2S: epoch U32@0, position Vec3@4, direction Vec3@16, keep-server-moving/offmesh bool U8@28. Length 29. Implemented. Source bool accepts every nonzero byte; do not reinterpret noncanonical true as false.
- 49 S2C: GUID U64@0, epoch U32@8, position Vec3@12, direction Vec3@24. Length 36, with no trailing bool. Implemented.
- 56 S2C: epoch U32@0, key U32@4, speed F32@8. Length 12. Implemented.
- 57 C2S: epoch U32@0, key U32@4. Length 8. Implemented.
- 82 S2C: GUID U64@0; full property arrays selected by GUID TID and session Hero identity, then Locatable, Unit, and subtype tails. TID10 Creature: 25 I32 then 24 I64 (tail begins @300). TID11 Player/Hero: 38 I32 then 80 I64 (tail begins @800). Hero adds Hero tail after Player tail only when GUID equals session Hero. No wire `fullHero` discriminator. Variable-length packet. Minimal empty Creature=382 bytes; minimal empty non-Hero Player=910 bytes. These are examples, not fixed admission lengths.

Source references: GameSession.SendHeroMovePathStart/Sync/Stop and SendMoveSpeedSyncResp; GameSessionHandler.HandleMovePathStart/Sync/Stop, HandleMoveSpeedSync, HandleCreateObject; PathMoveComponent.WriteToCreateUpdateMovePacket4Hero / StartMoveFromNavPath4Player / ReadFromCreatePacket; Locatable/Unit/Player/Hero.ReadFromCreatePacket; AppGame.SpawnGameObject.

## Invalid-index policy and deliberate differences

47 index is absolute start of the suffix, not an index into the transmitted point array. Therefore index=3,count=2 is legal. Reconstruction's extra safety policy bounds index and count and their sum to 4096. Tests pin `(4096,0)`, `(4095,1)`, `(0,4096)` as valid and `(4097,0)`, `(4096,1)`, `(UInt32.MaxValue,0)` as rejected in both encode/decode. Count overflow is rejected before allocating. These caps are not claimed original-server behavior.

82 visible equipment has exclusive capacity 42; Hero equipment/bag/bank/life/sea-pearl/element-seal/wardrobe capacities are 42/128/350/300/300/300/128. Unknown TID and mismatched full-property arrays/body identity are rejected. Slot 41 succeeds, 42 and UInt32.MaxValue are rejected on decode and encode. Each Hero inventory is tested at its final valid slot and first invalid slot.

82 nested movement paths preserve source U32 absolute path indices and bounded collection counts. They do not reuse 47's 4096 absolute-index policy. They are pure source schemas; validity against a live path belongs to session handling. This audit does not silently apply 47 policy to creation or introduce 48 dispatch. Duplicate inventory slots and nonfinite creation vectors are not newly restricted here; this report does not claim such validation exists.

## Run

From a source tree with this overlay:

    dotnet run --project tests/MobileCriticalPacketContracts/MobileCriticalPacketContracts.csproj -c Release
    python3 tests/MobileCriticalPacketContracts/source_oracle.py docs/mobile-movement-protocol-20261014/fixtures/source-fixtures.json

The C# project references only shared/MobileWorldProtocol, and requires no network, renderer, game assets, navigation fixture, or server SDK runtime. Full host admission and unsupported-packet routing are outside this codec regression.
