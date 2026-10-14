# Mobile 84–87 attribute wire and GS semantic-boundary contract

Status: source-derived wire contract + NEW isolated Python codec/projection specimen. No SDK use, C# build, GS execution/emulation, shared runtime edit, repository publication, network send, or real-client interoperability claim.

Mobile authority: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. Fifteen exact CRLF source files are copied in `source/`; `source-index.json` fixes their SHA256, Git blob SHA1 and immutable URLs. GS authority: restored source-derived cores and evidence copied from the selected network repository. `gs-source-index.json` fixes all twelve reused evidence files. This contract does not assert that an historical PC/mobile bridge existed.

## 1. Exact framing and GUID

All opcode numbers in this document are decimal unless prefixed `0x`: mobile 84/85/86/87 are `0x54/0x55/0x56/0x57`; they are unrelated to GS opcode `0x34`.

A normal mobile frame is `u16 totalBytes; u16 opcode; body`. The count includes the 4-byte normal header. The body formats below start after that header. Large-packet handling, encryption/compression, TCP framing and session state are outside this artifact. Maximum normal body is 65531 bytes, but all supported property schemas fit far below it.

`NetBuffer.Read(out ObjGUID)` reads exactly one `ulong`; `ObjGUID` is an explicit union: UID at offset0 (u32), TID at offset4 (u16), SID at offset6 (u16), total 8 bytes. The codec's identity type is eight raw bytes, with optional little-endian UID/TID/SID and u64 views. It preserves SID, zero GUID, high bits, and all eight bytes. Do not pass it through a JavaScript Number, signed-int32 ID, decimal floating number, .NET System.Guid, string parsing heuristic, or PC NPC ID truncation.

Important platform boundary: source numeric reads use `BitConverter`, and writes use native memory copies. The source does not independently enforce network byte order. This implementation deliberately selects the little-endian deployment profile; it must not be described as proving big-endian client compatibility. On this profile GUID wire bytes are UID-LE4 + TID-LE2 + SID-LE2. Existing `ObjGUID.GetGuid4Gs` clears SID in a separate helper; 84–87 handlers do not call it. Their codecs must not normalize SID.

A source PC NPC ID (raw u32 at NPC+8) is not proof of a mobile GUID. A NEW authoritative entity registry must bind PC identity/lifetime to an exact mobile Guid8. No source-backed formula establishes TID/SID generation, reuse or lifespan here.

## 2. Bodies, index widths, masks and array order

| Mobile opcode | Source handler | Body | Property notifications |
|---|---|---|---|
|84|HandleValue32Update|GUID8, fixed mask32 bytes, one s32 raw union word per selected in-range bit|Each selected index, ascending; then icon reset and REFRESH_PK_MODE|
|85|HandleValue64Update|GUID8, fixed mask64 bytes, one s64 raw union word per selected in-range bit|1000 + each selected index, ascending|
|86|HandleOneValue32Update|GUID8, u16 index, s32 raw union word|None in this loader|
|87|HandleOneValue64Update|GUID8, u16 index, s64 raw union word|None in this loader|

The source resolves the GUID to the already-existing Locatable, then uses its ObjectProperty schema. The packet contains no property count, object type, mask-byte count, selected-value count, or per-value index for 84/85. In particular the mask is not the generic length-prefixed byte[] format. For count C, mask bytes are ceil(C/8); index i is byte[i>>3], bit (i&7), least-significant bit first. Values follow ascending indices, never caller insertion order. A 64-bit property's wire index is still zero-based (HP=3); 1000 is a client notification namespace offset only. Sending wire index1003 is invalid.

The source loads the complete fixed mask then scans indices0..C-1. High padding bits of the last mask byte are ignored; they do not cause extra value reads. This codec preserves those raw bits when decoding/re-encoding. Newly built masks leave them zero. All-zero masks are accepted by the source. The 84 handler still performs its two post-load actions when the object exists, even if no property bit is set.

The 32- and 64-bit arrays are union storage, not universally numeric integers: the update loaders read `_s32` and `_s64`, while float/double getters reinterpret those same bits. Serialization must preserve NaN payloads, negative zero and high integer bits, and must not perform a numeric float-to-int cast. Single-value 86/87 cannot be substituted for singleton-mask84/85 without changing notification behavior.

Source loaders mutate then notify each value sequentially. The proposed codec decodes a pure immutable value object; it is not a client-state application implementation and does not claim the source's partially-mutated malformed-input exception behavior. A downstream client simulator must preserve per-property write-before-notify order rather than invoking all callbacks after a full-array transaction. `BoardCastAttrDataChanged` catches exceptions around the multicast invocation; this is not a guarantee that later subscribers of the same multicast run after one throws.

For missing objects the 84–87 handler reads GUID and skips the property loader. It does not create an entity or infer a schema. This codec requires an explicit known schema from a registry; silently decoding unknown GUIDs under player schema would be a new unsupported behavior.

### Exact source schema sizes

| ObjectProperty type | Numeric type | count32 / mask32 bytes | count64 / mask64 bytes |
|---|---:|---:|---:|
|Static|2|4 / 1|3 / 1|
|Effect|3|4 / 1|3 / 1|
|Aura|4|4 / 1|3 / 1|
|Pet|6|23 / 3|24 / 3|
|Sword|7|23 / 3|21 / 3|
|Marten|8|23 / 3|21 / 3|
|Summon|9|24 / 3|24 / 3|
|Creature|10|25 / 4|24 / 3|
|Player|11|38 / 5|80 / 10|
|AutoPlayer|12|39 / 5|81 / 11|
|Hero|13|38 / 5|80 / 10|

Types0/1/5/14 have no initializing case in ObjectProperty.InitBuffer. They are outside this codec's supported concrete schema domain. Hero13 is an internal property type, not proof that new-object mobile GUID TID13 is accepted by world creation. The separate world contract resolves that dispatch; Player GUID11 and Hero propertytype13 have identical property counts.

For 84/85 body length is `8 + ceil(C/8) + (width/8)*popcount(mask limited to C bits)`. For86 it is14 bytes; for87 it is18. A Player85 HP-only body is26 bytes; the normal frame is30. A Player85 HP+maxHP body is34; normal frame38.

Creation is a separate format: ObjectProperty.ReadFromCreatePacket reads all s32 array values in index order, then all s64 values in index order, with no mask or count. This must not be inserted in place of a diff packet.

## 3. Proven mobile field semantics

| Mobile family/index | Proven meaning | Getter/type evidence | GS mapping status |
|---|---|---|---|
|64 / 3|current HP|Unit.HP returns long GetS64Value(3)|GS attr2, slot1, cache+b0 raw32, accepted pair0x12 high16 then0x13 low16|
|64 / 4|max HP|Unit.MaxHP returns long GetS64Value(4)|GS attr1, slot2, cache+c4 raw32, pair0x10 then0x11|
|64 / 5|current MP|Unit.MP, UNIT64_FIELD_MP|Proposed new resource-semantic association to GS current 内力 attr0x0f; not historical enum identity|
|64 / 6|max MP|Unit.MaxMP, UNIT64_FIELD_MP_MAX|Proposed association to GS max 内力 attr0x0e|
|64 / 11|current AP/TILI|Unit.AP, UNIT64_FIELD_SPELL_TILI_POINT|Proposed association to GS current体力 attr0x11; pair-only source loses upper16|
|64 / 12|max AP/TILI|Unit.MaxAP, UNIT64_FIELD_SPELL_TILI_POINT_MAX|Proposed association to GS max体力 attr0x10; pair-only source loses upper16|
|32 / 4|level|Unit.Level returns int GetS32Value(4)|No proven GS checker semantic selector association in this artifact|
|32 / 9|move speed (float bits)|Unit.GetMoveSpeed GetF32Value(9)|GS speed field/units/cadence association unresolved; must not reinterpret arbitrary GS WORD as IEEE float|
|32 / 10|turn speed (float bits)|Unit.GetTurnSpeed GetF32Value(10)|GS semantic association unresolved|
|32 / 11|arms speed (float bits)|ObjectDef UNIT_FLOAT_ARMS_SPEED|GS semantic association unresolved|
|32 / 12|magic speed (float bits)|Unit.GetMagicSpeed GetF32Value(12)|GS semantic association unresolved|
|no property index|position|Locatable.m_netPosition; create reads Vector3; movement handlers separate|Do not invent an 84–87 position index|

The Hero overrides GetMoveSpeed with MoveProver.MoveSpeedReal. Handler56 (decimal,0x38) reads u32 instance, u32 token, float speed, flushes/replaces MoveProver speed, refreshes Hero movement speed and sends a response. Thus index9 is not a complete Hero-speed synchronization mechanism. That flow, its C2S response and authority timing belong to the separate movement contract.

The full ObjectDef contains many additional exact mobile enum/index names; they remain mobile names until a separate GS semantic proof exists. Numeric equality between enum IDs, checker indices, GS source attribute indices and GS wire selectors establishes no equivalence.

## 4. No-loss domains and unresolved conversions

Four concepts must be separate: bit-lossless byte codec; lossless reconstruction of a GS value from accepted pair words; numeric-semantic widening; equivalence of gameplay units and observer disclosure.

1. Mobile raw32/raw64 codec and Guid8 are bit-lossless for their entire widths. Signed views reinterpret the same bits. No float/double normalization occurs.
2. GS HP/maxHP/current内力/max内力 each send complete raw32 as adjacent high16/low16 pairs, so `high<<16 | low` reconstructs all32 bits. Source cache and comparisons remain DWORD-sized.
3. Widening raw32 into mobile signed64 requires business signedness. Sources here establish raw transport and HP meaning, not a full signed/unsigned valid-value domain. The initial executable HP projection accepts only `0..0x7fffffff`, where both interpretations agree, and rejects high-bit values explicitly. It does not silently sign-extend or zero-extend ambiguous values. A later explicit gameplay policy may choose either, but must be recorded as NEW. Values above32-bit range cannot be round-tripped through an unchanged raw32 GS source/cache; do not truncate them.
4. GS current/max stamina store full32 in cache+d0/+cc but their emitted0x19/0x18 carry only low16. A PC-pair-only adapter has no lossless inverse for general32-bit stamina. Values that differ by65536 emit the same pair. To preserve full32 a future adapter needs the exact already-accepted cache value, correlated to that append and entity; it must not fetch a new current getter at drain. It must also retain original scalar capacity cost. That committed-cache/accepted-update boundary is not implemented here.
5. GS NPC+0x1800 caches64 but emits only low48 using types0x0a/0x0e/0x0f. Its semantic name and upper16 domain remain unresolved. No mobile64 index is assigned to it.
6. GS slot0's18-word broadcast subset, slot3–6 opaque selectors, slot9's10 properties and slot7 relation keys do not acquire mobile semantics by number matching. Keep them unmapped until named source/consumer evidence or an explicit new temporary rule exists.
7. Observers receive source-proven GS HP ratios/events, while absolute resource checker updates here are self-only. HP ratio is lossy; it cannot produce original absolute mobile HP/maxHP. Using normalized values such as ratio/100 would be an explicit gameplay representation policy and is not implemented or called no-loss.

## 5. Integration boundary: keep GS mechanisms unchanged

The proposed architecture is source-derived GS scheduling/cache/capacity/routing → NEW semantic projection → mobile wire codec. It is not mobile dirty flags or fixed full snapshots driving GS timing.

- Keep exactly one shared source-player checker and its448-byte data view; do not add per-observer caches and call them original.
- Keep original qualified Player-update visits, owner/NPC early exits, one current slot per visit, ten-slot advance/wrap, empty slot8 and independent slot7 relation handling.
- Keep each caller's source read order, dirty second reads, source/cache signed comparisons, successful-prefix writes and helper-specific capacity behavior. Do not prefetch getters into a fixed snapshot.
- A changed HP still costs the original two pending pairs and strict spare-capacity gate (`5-count>2`), even though it later becomes one mobile64 property. The three-pair raw64 operation retains its own strict gate. Do not budget by mobile property count, bypass unknown earlier fields, or add fairness cursors.
- Preserve helper write order: paired helpers high pair→count→cache32→low pair→count; scalar cache→pair→count; three-pair cache64→each pair/count. Only committed accepted values are projected. Capacity-rejected fields neither advance their cache nor emit a mobile update.
- Drain stays after slot advancement. Source old slot0 routes AOI because nextSlot==1; other pending slots route self. Normal return clears logical count only. No ACK-triggered cache rollback, delivery bool, deferred cleanup, retry or transport-timer inference is introduced.
- Preserve exact routing checks and captured identities. Self routing retains source owner/flag/resolver read order, sender capture and resolved link. AOI preserves source-region+eight-neighbor order, receiver filters, auxiliary recipients, per-receiver modifier, traversal budget100, and its budget decrement semantics. A mobile codec must not replace this with broadcast-to-all or an alternate nearby-player list.
- Do not feed a mobile85 buffer through a GS0x34 modifier. An AOI adaptation boundary must preserve recipient selection and modifier semantics explicitly before changing the wire format. Its mapping remains unimplemented here; HP projection is self-only.
- Full18 is a separate cached-subset detail path. It reads existing eighteen WORD caches in index order, including old/zero values. It is neither a full mobile property snapshot nor permission to call fresh getters or reset/force all diffs.

GS accepted semantic order can differ from mobile mask order. Notably slot2 checks maxstamina (mobile12) before currentstamina (mobile11). A single85 mask would notify11 then12. The safe default proposal is ordered singleton-mask85 packets, preserving semantic acceptance order while retaining source-driven callback behavior; do not use87 merely because there is one property. Coalescing is permitted only as a separately documented NEW decision or when it provably preserves intended ordering. No cross-slot coalescing or fixed snapshot timer is proposed.

There is no claim that changing packetization preserves old PC network frame boundaries. The user-authorized design changes wire serialization while retaining the source mechanism and route envelope.

## 6. Delivered executable proposal and tests

`mobile_attribute_codec.py` is a standalone Python3 executable specification, not C# production code or a wired server adapter. It provides:

- Guid8 raw representation and explicit LE component views.
- Raw-bit84/85 mask and86/87 single encoders/decoders for all11 concrete ObjectProperty schemas.
- Normal-frame size/opcode codec. Prefix parser exposes consumed length; strict parser rejects trailing bytes as a NEW guard.
- Notification IDs exposed from source semantics without executing Unity.
- `project_hp_pairs`: NEW partial projection of already accepted self slot1 HP/slot2 maxHP pair groups, common nonnegative-int32 domain, singleton-mask85 outputs. It returns all unmapped pairs separately, does not discard them or pretend complete coverage, and never sends anything.

The projection is intentionally not a total0x34 translator. A caller must not claim a complete migrated packet when `unmapped_pairs` is nonempty. No semantics are assigned to MP/stamina/unknown IDs by this specimen. The function cannot authorize dropping those fields in a live server.

Tests include handwritten wire goldens, independent source-formula parser comparison, every concrete schema/index and five raw boundary values,4,000 deterministic sparse/dense cases, float/double NaN payloads and negative zero, all-byte truncation, trailing bytes, ignored-padding preservation, unsupported types/index/width/duplicate failures, exact GUID component preservation, HP high/low grouping, ambiguous signedness rejection and explicit retention of unmapped records. Source manifests are rehashed as part of the test run.

Run: `PYTHONDONTWRITEBYTECODE=1 python3 tests/test_codec.py`.

C# implementation proposal after authorized SDK validation: separate `MobileAttributeWire` module with `ReadOnlySpan<byte>` parser, `Guid8` as exact UInt64/raw8, `BinaryPrimitives` LE and raw-bit value DTOs; no Unity dependency. Keep it outside existing GS cores, compile only its tiny offline test project under an exclusive SDK lock. Source and independent golden vectors in this artifact can be reused; do not claim the Python tests compile or execute the C# candidate.
