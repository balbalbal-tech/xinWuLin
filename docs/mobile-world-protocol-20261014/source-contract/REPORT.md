# Mobile login/world contract, 2026-10-14

## Result and boundary

Authoritative bytes: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. Target reconstruction base: `balbalbal-tech/xinWuLin@4478d39d2cbd7e628f10d76b64909dc1b8dceaa8`.

`mobile-world-contract.json` contains 23 packet schemas and 38 nested structures, including complete binary-consumption branches for Creature, Player and full Hero opcode 82, inventory item status flags, and private quest records. Every cited file is freshly fetched at the fixed commit, retained byte-for-byte, and verified against the GitHub Git blob SHA-1. `source-index.json` also contains SHA-256, source URL and line count. This is a proposed source contract for acceptance, not shared implementation or original-runtime verification.

The division of authority is explicit: mobile source defines opcodes, fields and client consumption; the separately investigated old PC GS informs lifecycle, timing and relevance mechanisms only after adaptation. Existing NEW32/NEW36 historical-bridge work remains frozen. These mobile IDs must live in a distinct protocol namespace/session mode. Matching numeric IDs do not make the old NEW bodies mobile-compatible.

Main findings:

- Opcode82 contains exactly one GUID and one dynamically selected body. There is NO `fullHero` wire flag, body-size prefix, object count, map generation or property-count field.
- New Creature uses GUID TID10. New Player uses TID11. Exact equality with `Hero.Instance.Guid` selects Hero under the TID11 branch. Internal TYPE_HERO=13 is not a new-object dispatch case. Existing objects are re-read using their existing concrete class; existing Hero takes its reset/load path.
- Full Hero always includes Player plus inventory, quests, unlocks, a second buff/cooldown block, modifiers, replacement triples and stealth bool. A short Player/Creature body cannot stand in for it.
- Minimum empty-option payload lengths are Creature382, Player910 and fullHero963 bytes (plain frames386/914/967). These are parse-size profiles, not valid all-zero game entities.
- Mobile45 is empty and can be sent before a Hero controller exists. Mobile42 establishes the Hero singleton GUID used to dispatch Hero82. Mobile44 only records `GameState.HeroGuid`, a separate property.
- Native LZ4 streaming remains outside the closed plain-frame contract. No direct original Unity-client TCP interoperability claim is made.

## Scalar and identity rules

A plain frame is `u16 totalLengthIncludingHeader; u16 opcode; payload`, range4..65535. NetPacket.cs60–93. NetBuffer reads integer/float bits using native BitConverter, so little-endian must be declared as the supported target profile, not a portable-endian property of the source. Vector3 is three f32 in x,y,z order; Vector4 adds w. Bool is one byte, any nonzero reads true; canonical output0/1 is sensible new-writer validation.

- `string16`: u16 UTF-8 byte count, then bytes; zero decodes null. This applies to ordinary packet strings and item/quest runtime property strings.
- `bytes16`: u16 byte count, then bytes; zero decodes null.
- `string7`: 7-bit continuation length, then UTF-8 bytes. Used by CharacterPreview through BinaryHelper, not ordinary packet strings.
- BinaryHelper sequence counts use the same 7-bit continuation integer. Do not replace the u8/u16 counts explicitly read elsewhere with it.
- ObjGUID is one u64. On the supported LE profile: UID at bytes0..3, TID at4..5, SID at6..7. Preserve all64 bits. A raw-u64 or lossless8-byte representation is appropriate; truncating to UID is not.
- InstGUID is one u64: UID at0..3, MAPID at4..5, TID at6..7.

Sources: NetBuffer.cs195–318; ObjGUID.cs3–23; InstGUID.cs3–21; BinaryHelper.cs83–94,219–235; Utils.cs237–264.

## Login and map packets

Fields are ordered; counts are not implied unless stated.

- C2S1 CMSG_HELLO: i32 version, observed1. S2C2: i32 error.
- C2S22 CMSG_MMORPG_LOGIN: string16 deviceModel, operatingSystem, graphicsDeviceName, graphicsDeviceVersion, platform; u32 channelType; i32 languageType; u32 gsId; u32 accountId; token; string16 accountSession; bool8 isReconnect. Normal token is string16 AccountToken; reconnect token is bytes16. Same length boundary, distinct meaning. No credentials are captured in this artifact.
- S2C23: u32 discarded field; i32 error; string16 error text; bytes16 reconnect token. All four are consumed before switching on error. Success sends33 for a saved character or31 otherwise.
- C2S27: string16 character name; u32 createConfigId. S2C28 success: i32 zero; u32 playerId; optional u32 areaId if any bytes remain. Nonzero error tails are not closed here; they enter FormatArgs/error-text processing. Success immediately requests33.
- C2S31 empty. S2C32 repeats CharacterPreview until payload EOF, WITHOUT an outer count. Each preview: u32 playerId; string7 nickname; u32 charTypeId; u32 createConfigId; u8 career; u8 gender; i64 experience; u32 level; u32 vipLevel; i64 createTime; i64 lastOnlineTime; string7 effectItems; u32 lastMapId.
- C2S33: u32 playerId. S2C34 success: i32 zero, then GameState.NewInstance. Nonzero FormatArgs tails are outside this bounded contract.
- C2S35 empty. S2C36 handler consumes no fields and changes-character; that does not prove its server payload was empty.
- S2C37: u32 queuedPlayers.
- S2C42 SMSG_PLAYER_ENTER_MAP: ObjGUID hero; InstGUID instance (consumed/discarded); vec3 position; vec3 direction (consumed/discarded). Payload40. Creates MapState, sets IsInWorld=true, sets Hero.Instance.Guid, calls OnNewInstance to clear movement/buffs/modifiers.
- S2C43 SMSG_PLAYER_LEAVE_MAP: ObjGUID hero; InstGUID instance (discarded). Payload16. Sets IsInWorld=false unconditionally. Only movement/buff cleanup compares the incoming GUID with Hero GUID after zeroing SID. This local comparison is not permission to normalize other GUIDs.
- S2C44 SMSG_PLAYER_LOAD_MAP: ObjGUID hero; InstGUID instance; vec4 loadPosition. Payload32. Changed instance starts scene loading; same instance calls BeforeLoadScene and SceneLoadFinished immediately; afterward OnLoadMap records identity/position.
- C2S45 CMSG_PLAYER_LOAD_MAP_FINISH: empty payload. SceneLoadFinished sends it only when SceneModelFile is nonempty. Hero controller access before send is null-guarded.

Sources: GameSession.cs314–403; GameSessionHandler.cs447–613; InstPlayerPreviewInfo.cs42–56; IpcAppearance.cs7–11; IpcPreviewValue.cs5–8; GameState.cs98–115; LoadComplete.cs13–43.

A minimally feasible reconstruction sequence is33→34(success)→44→45→42→82Hero, then visible82Creature and later85/83. This is a NEW adaptation policy, not an observed historical total order. `BeforeLoadScene` deletes objects, so sending Hero82 before a later44 can create then destroy it. Source does not prove original server82 waited for45. Other runtime/UI callbacks and assets were not executed.

An empty45 cannot carry a map generation. Server-only session/generation state can reject45 in the wrong state, but cannot prove an old45 is distinguishable from the new45 if it arrives while a subsequent map is awaiting readiness. Do not append an epoch/requestId/instance to the mobile payload or claim correlation that is absent.

## Opcode82 creation, exact inherited order

`HandleCreateObject` reads ObjGUID, then AppGame.SpawnGameObject consumes the body. No trailing exhaustion check is present in the shown creation path. A stricter reconstructed parser should disclose its validation as an adaptation.

1. Full property arrays, no count/mask:
   - Creature:25×i32, then24×i64 (292 bytes)
   - Player/Hero:38×i32, then80×i64 (792 bytes)
2. Locatable tail:
   - InstGUID discarded
   - vec3 position, vec3 direction
   - u32 modelId, u32 spawnElapsedMilliseconds, i32 lifeTimeMilliseconds
   - ObjGUID master; if nonzero, string16 masterName
   - ObjGUID attach; if nonzero, string16 attachNode
   - Client computes spawnTime=now−elapsed/1000; lifetime−1 skips assignment, otherwise lifetime=spawnTime+value/1000. Zero master/attach gives60 bytes.
3. Unit tail:
   - u32 characterPrototypeId; bool8 isDead; bool8 isInCombat
   - bool8 isMoving; if true: vec3 facePosition; vec3 targetPosition; f32 keepDistance; u32 movePathIndex; u32 pointCount; pointCount×vec3
   - bool8 isTurning; if true: vec3 targetDirection
   - u16 buffCount, then buff records
   - exactly three cooldown groups, each u16 count then cooldown records
4. Creature only: u32 spawnId; string16 nameOverride. Null/empty leaves prototype name unchanged.
5. Player/Hero instead append the Player tail below. Hero then appends the full Hero tail.

Sources: ObjectProperty.cs34–93,156–166; Locatable.cs60–84; Unit.cs199–241; PathMoveComponent.cs86–121; Creature.cs27–36; AppGame.cs975–1031; HeroController.cs107–116.

### Player tail

string16 slogan; string16 name; u32 createConfigId; u32 guildId; string16 guildName; i8 guildTitle; string16 guildNickname; bool8 hasPlayerNavPath.

If hasPlayerNavPath: vec3 targetPosition; f32 keepDistance; u32 movePathIndex; u32 pointCount; pointCount×vec3. There is NO facePosition in this Player path; it is separate from the earlier Unit movement block.

Then u16 visibleEquipmentCount; each: u32 slot and ItemProp. Then Interactive: bool8 isInteracting; u64 lastInteractingTime, always. If interacting: u32 actionId; bool8 follower; ObjGUID other; string16 appearance text. The inner text grammar is not audited, but its binary boundary is exact.

Then u32 equippedTitleId; bool8 titleUsesNickname; if true string16 titleNickname.

Sources: Player.cs60–100; PathMoveComponent.cs160–178; InteractiveData.cs22–48.

### Full Hero tail

1. Five u32 inventory capacities: bag, bank, lifeBag, seaPearlBag, elementSealBag.
2. Seven independent u16-counted item lists: equipment, bag, bank, lifeBag, seaPearlBag, elementSealBag, wardrobeBag. Each item is u32 slot + ItemProp. These are separate from Player visibleEquipment.
3. u16 questCount, QuestRecord entries; then u16 watchedCount, entries(u32 questTypeId,i8 status).
4. u16 unlockCount, unlockCount×u32.
5. u16 heroBuffCount, Buff entries AGAIN.
6. Exactly three u16-counted cooldown groups AGAIN.
7. u16 modifierCount, Modifier entries.
8. u16 replacementCount, each three u32, all consumed/discarded by source; their meanings are not inferred.
9. bool8 isStealthLogin.

HeroController resets the Hero, parses the complete body, then calls OnLoadPacketFinished; this triggers other gameplay/social requests. A headless parse test is not a full Unity post-login feature test.

Sources: Hero.cs745–756,216–229; ItemStorage.cs156–193; QuestStorage.cs54–88; GameState.cs215–224; Unit.cs243–264.

### Nested entries

Buff (including list key): u32 key; ObjGUID caster; u64 spellInstance; u32 spellId,spellLevel,effectIndex; bool8 isInAura; u64 duration,surplusTime; string16 extraArgs. Minimum51 bytes. Semantic loading depends on existing spell/effect prototypes.

Cooldown (including list key): u32 key; u64 recoveryTime; u32 storageMax; i64 elapsedStartTime; f32 moreCount; i32 cdTime,cdPctTime; f32 extraMax,extraRecover. Fixed44 bytes. Group0/1/2 is implicit, not transmitted.

Modifier (including list key): u32 spellId; i64 hpCost; f32 hpPct; i64 mpCost; f32 mpPct,castDist,castDistPct,missileSpeed,castSpeed,effectRange0,effectRange1; i32 effectLevel. Fixed56 bytes.

Sources: BuffDataInfo.cs61–76; SpellCooldownInfo.cs22–33; SpellModifierInfo.cs23–36.

### ItemProp and quest closure

All item branches are completely enumerated with widths/counts in the JSON. Header is seven u32: serial,guid,type,count,owner,creator,status. Conditional blocks are independent and read in source order: bits0,1,2,3,4,8,10,11,13,14,15,17,16,20,21,18,19,22,23. Never sort these bits. Repeated durability reads in multiple flags are real repeated wire fields. Arrays inside ItemProp are u8-counted, strings string16. Source: inst_item_prop.cs177–471.

QuestProp: u32 discardedFirst,typeId,status; i64 acceptTime,expireTime; u8 conditionCount×(i64 progress,i64 userData); u8 argumentCount×(u8 key,i64 value); u8 stringArgumentCount×(string16 key,string16 value).

Only when status&0x10000 is nonzero, append conditional private prototype fields in this order:

- 0x20000: u8 conditionCount×QuestCondition
- 0x40000: u16 chequeCount×QuestChequeReward; u16 itemCount×QuestItemReward
- 0x80000: five u32 beforeDialogues, then five u32 afterDialogues, no array counts
- 0x100000: u32 subclass
- 0x200000: QuestObjInst(two u32)

QuestCondition: u32 type; varu32-counted u32 ids; u64 number; varu32-counted u32 args; varu32-counted bool8 flags; QuestObjInst(two u32), no null marker. ChequeReward=u8 type,u64 value,bool8 extra,f32 chance. ItemReward=four u32(type,count,career,gender),bool8 extra,bool8 binding,f32 chance. This private tail is not a full QuestPrototype object. Sources: inst_quest_prop.cs39–80; QuestStorage.cs114–185; QuestCondition.cs17–25; QuestCheque*.cs; QuestItem*.cs; QuestObjInst.cs7–11.

## Removal and updates

83 is ObjGUID only, payload8/frame12. It invokes DeleteGameObject; it does not itself prove which server relevance transition emitted it.

84/85 are ObjGUID, a fixed-size bitmap determined by known target class, then i32/i64 values in ascending set-bit order. No value count, generation or class tag. Creature bitmaps4/3 bytes; Player/Hero5/10. 86/87 are ObjGUID,u16 index,i32/i64 value. The original handler reads only GUID if the target is missing. Bulk updates broadcast changed-attribute events; single updates do not. HP is i64 index3; MaxHP4. Hero movement speed is supplied through MoveProver/opcode56, not simply inherited Unit property9.

The independently produced attribute contract supplies detailed bit/padding/value semantics and fixtures; use it for implementation acceptance. This world contract does not claim the old GS emitted85 rather than87 for a specific historical damage event.

## Feasible smallest vertical slice and tests

Recommended first slice after root accepts the schema:

1. New mobile protocol namespace, lossless64-bit GUIDs, explicit LE target profile, strict bounded plain-frame reader/writer. Keep historical bridge routes and codecs frozen.
2. C2S33/S2C34 success and44/45/42 map transition in a reconstructed headless integration test. Login1/2,22/23,31/32 can precede it when that service layer is connected; their binary layouts are recorded, but account credential validation is not inferred from this client.
3. Full Hero82 with every mandatory field/count present, optional lists empty initially; valid reconstruction model/prototype/config identifiers provided explicitly. Creature82 after Hero establishment, then85 HP change and83 removal. This proves a real mobile-shaped creation/update/removal slice without pretending the remaining gameplay services exist.
4. Adopt the GS investigator's verified eligibility, activation and delivery order as explicit adaptation rules. Do not infer global mobile snapshot cadence, whole-world polling or universal AOI-leave packets from client handlers.

Required tests before calling it implemented: exact-byte expected fixtures and full payload consumption for42/43/44/45/83; all three82 profiles and optional master/attach/name/path/title/interaction branches; item flag combinations in source order; each private quest bit with/without parent0x10000; malformed truncation/count/index/unsupportedTID tests; duplicate82 re-read, missing target update, removal/re-entry; frame boundary split/coalescing; near-u64-max identity preservation; negative i64 and raw f32 slot bit patterns. Strict bounds/exhaustion/atomic updates are intentional new safety behavior where source does not enforce them.

Original Unity runtime validation additionally requires real mobile DB/config/assets and native LZ4 transport. No old GS executable was run, no SDK was started, no Git/Library publication or shared code edit was performed.

## Provenance and verification

All44 fresh files verify both SHA-256 and the Git blob SHA-1 formula.110 source references are range/hash checked.23 opcode names independently match the fixed source enum. Minimum nested/body sizes were recomputed from the contract tree. `verification.json` records scope; `verify_contract.py` is a documentation/source integrity test, not a packet decoder.

The previous audit's34 overlapping hashes are exactly reconciled across entire files: normalize fresh CRLF to LF, then append one extra LF. Example Creature.cs raw3428 bytes/SHA256 `9baa089753169c87b57b75e7bc2fe5f160179eb24cf7ead02c107bcd7dc393f9`, Git blob `ad316caa2339ce8fdf09041285f33bbe67311ceb`. The normalized3270-byte representation hashes to old `e8e25d489326610d121f108b99c0396d9e4598fd893fab3843b175f18bf8839b`. Fresh159 vs old160 split lines reflects the extra newline. `prior-hash-comparison.json` records all34 whole-file matches; this was not concluded from excerpt comparison alone.
