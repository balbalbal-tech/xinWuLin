# MobileWorldProtocol

Pure schema library for the accepted mobile wire layout. Namespace `Jianxia2.MobileWorldProtocol`, independent net8.0 project, no packages, no server/client scheduling and no historical-bridge conversion.

Pinned source: https://github.com/balbalbal-tech/jian2Code/tree/28a9d045635b830e32b03ef55364de13c1c4f6d8

## Public API

- `ObjGuid(ulong Raw)`: lossless raw64 identity, views `Uid`, `TypeId`, `ServerId`; `Create(uid,typeId,serverId)`.
- `InstGuid(ulong Raw)`: lossless raw64 identity, views `Uid`, `MapId`, `TypeId`; `Create(uid,mapId,typeId)`.
- `Vector3f(X,Y,Z)`, `Vector4f(X,Y,Z,W)`, `Packet(ushort Opcode,byte[] Payload)`.
- `PacketReader(ReadOnlyMemory<byte>,ProtocolLimits?=null)`, `PacketWriter(ProtocolLimits?=null)`. Explicit little-endian profile; U8/I8/U16/I16/U32/I32/U64/I64/F32/F64/Bool/Guid/Instance/Vec3/Vec4/String16/Bytes16/VarU32/String7. Reader Position/Remaining/EnsureEnd/Raw/Count; writer Length/Raw/ToArray/CheckCount. Neither is IDisposable.
- Malformed byte input and explicit guard failures use `ProtocolException : FormatException`.
- `MobileWorldCodec.EncodeCreateObject(CreateObjectMessage,ObjGuid sessionHeroGuid,ProtocolLimits?=null)` and `DecodeCreateObject(Packet,ObjGuid sessionHeroGuid,ProtocolLimits?=null)`.
- Creation bodies: `CreatureCreateBody`, `PlayerCreateBody`, `HeroCreateBody`. Full property arrays have exact25/24 or38/80 lengths. Properties default to full-size arrays plus empty optional structures; this supplies a parseable shape, not runnable zero-ID content.
- Paired Encode/Decode functions for Hello/HelloResponse, MmorpgLogin/MmorpgLoginResponse, CharacterCreate/CharacterCreateSuccess, CharacterListRequest/CharacterList, CharacterLogin/CharacterLoginSuccess, CharacterLogout, CharacterQueue, EnterMap/LeaveMap/LoadMap/LoadMapFinish/RemoveObject.

Do not recompile these sources inside a parent SDK-style project while also referencing this csproj. The integration owner must exclude this subdirectory from the parent Compile glob and add the ProjectReference once.

## Source equivalence and intentional boundaries

`../../docs/mobile-world-protocol-20261014/source-contract/mobile-world-contract.json` records every ordered field, count and condition. `../../docs/mobile-world-protocol-20261014/source-contract/source-index.json` holds raw source Git blob SHA-1, SHA-256 and fixed-ref URLs. Model/reader/writer generation reads this accepted contract; production code does not load JSON.

Creature TID10 and Player TID11 are supported. Hero selection is exact64-bit equality with `sessionHeroGuid` inside TID11, not a transmitted flag. Internal TYPE_HERO13 and all other82 branches are rejected by this bounded implementation. Existing-object replacement/re-read belongs to the consumer; this codec produces a fully parsed detached model and commits no state.

42 returns HeroGuid. The receiving session must bind it explicitly before interpreting the Hero82 body. 44 records a distinct lifecycle message and never changes codec state.45 is empty; this codec does not invent generation, readiness, duplicate-ack or stale-ack policy. Server scheduling and source-derived Region visits belong to the GS-adaptation layer.

Item flag order is0,1,2,3,4,8,10,11,13,14,15,17,16,20,21,18,19,22,23. Quest private blocks require parent status0x10000 before testing child flags. FullHero includes its second buff/three-cooldown block, seven independent inventory list counts, replacements and final stealth byte. Inactive model fields are omitted according to their actual wire condition. Property arrays retain raw signed integer bits; F32/F64 preserve bits on their primitive path, including NaN and infinity. The codec does not add finite-geometry business rules.

Explicit NEW guards:

- Default maximum ordinary payload65531 bytes, collection count4096, UTF-8 string/byte field65531 bytes. Limits may be lowered or collection limits explicitly adjusted; ordinary payload cannot exceed65531 and string fields cannot exceed65535.
- Counts are checked before allocations against collection limits and minimum remaining bytes.
- Every top-level supported decoder requires exact payload exhaustion; original handlers did not always do so.
- Full-property counts, body/context match and fixed item-slot array bounds are checked. Slot capacities follow source arrays42/128/350/300/300/300/128.
- Variable integers are limited to valid u32 width; original source did not bound its shift loop similarly.

Noncanonical inputs are NOT promised byte-lossless re-encoding: any nonzero bool decodes true and writes1; empty string/bytes decode null; invalid UTF-8 follows .NET replacement behavior; nonminimal in-range7-bit integers are accepted and written minimally. Golden fixtures are canonical and exact. Unknown property-index semantics, duplicate logical keys, content database existence, inventory capacity business rules and Unity side effects are not simulated.

MmorpgLogin.Token retains the length-delimited raw bytes. In normal login those bytes represent the source AccountToken UTF-8 string; on reconnect they are binary. The final IsReconnect field retains that distinction. No real credentials are embedded in tests.

Only success28/34 is implemented. Nonzero FormatArgs error tails were not accepted as closed schemas.36 has no fabricated encoder: source consumed no payload, which does not prove the server body was empty. Attribute84–87 and movement protocols are separate shared components that use these common primitives.

There is no TCP framing/compression codec in this library. Packet means opcode plus uncompressed application payload. Integrate with the verified plain-frame transport separately. Original native LZ4 streaming and large-packet fragmentation remain independent requirements.

## Verification

53 frozen fixtures were independently hand-transcribed from source into Python struct operations before SDK execution. The fixture writer never imports the C# codec, generated schema or encoder output. Rich fixtures exercise all optional base/player/Hero branches;19 fixtures isolate each item flag;10 isolate each private quest child flag with and without its required parent. Login previews test7-bit string lengths beyond127 and no outer list count.

Both checked-overflow Debug and standard Release build/test passed with0 warnings/errors and36,577 assertions each. Tests check frozen SHA-256, exact expected bytes, typed nonempty-field values, full consumption, every proper prefix of every82 fixture, trailing bytes, invalid body/session matching, unsupportedTID13, high64 GUID components, fixed property/slot/count/UTF-8 bounds and raw float bits. `artifacts/decoded-semantics.json` exports every creation fixture for independent field comparison.

No Unity runtime, actual mobile socket/nativeLZ4 session, old GS executable or end-to-end Host scheduling was exercised. These successes establish source-shaped payload codecs only.

### Coverage-sealed formal entrypoint

Use `python tests/MobileWorldProtocol/reproduce.py --dotnet /approved/path/dotnet` only with current SDK ownership. This is the sole formal reproduction entrypoint: it verifies the hard-pinned manifest and independent writer hashes, exact53-case names/order, and every binary hash before serialized offline restore/build/tests and again afterward. `check_frozen_fixtures.py` additionally proves deletion, duplication, renaming, reordering and expected-hash tampering are rejected. A direct dotnet invocation is only a runtime codec test and does not independently seal coverage.

The wrapper was added after the successful SDK runs, without changing C# or frozen fixtures. Its Python guard/negative tests passed; the new combined wrapper has not been rerun under SDK because ownership was already released. The underlying exact SDK commands and fixture hashes had already passed.
