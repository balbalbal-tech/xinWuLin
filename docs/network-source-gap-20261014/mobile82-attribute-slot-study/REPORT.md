# 82 property slots: bounded source mapping and canonical-state plan

## Decision
A useful next step is a versioned, typed **canonical Creature instance state**, not another serializer with zero-filled arrays. Populate proven configuration identities and explicit NEW runtime resources, retain/update them across frames, and have82 read that state. Use the published ordinary registry/adapter under a new controlled profile. Do not relax the old bootstrap's zero-tuple contract silently.

Highest-priority unknowns are (1) unclosed opaque flag/reserved slots required by a complete82, (2) an authoritative NPC HP/maxHP and movement-state owner, and (3) genuine Player CharPrototype identity.1011 is appearance/create configuration;900 is handwritten asset-FakeServer data and cannot be promoted into a recovered production prototype. Native resource Third is not proven to mean mobile AP.

## Evidence and scope
Fixed jian2Code28a9d045635b830e32b03ef55364de13c1c4f6d8 ObjectDef provides complete numeric indices. ObjectProperty.cs34–92 allocates/defaults the receive buffers;156–167 then reads **every** I32 and I64 slot from82. Creature uses25/24 and Player/Hero38/80. `SetObjectType`270–273 writes a separate type member, not slot0. Do not put OBJECT_TYPE_FLAG1059 into wire slot0 on that basis.

SLOTS.json enumerates every slot and literal getter/flag call in13 pinned files. This is a bounded direct-consumer scan, not an assertion that absent matches are unused throughout the entire game. Receiver context matters: e.g. Hero.cs reading a target's I64[21] can refer to a Creature master-team GUID, not Player create time. Consumers through getters and calculated currency/potential indices are summarized below.

The current Godot bootstrap actually consumes Hero I32[4] and I64[3,4,22] for level/HP/maxHP/experience; its Creature projection consumes level only and **rejects any other nonzero I32 or any nonzero I64** (MobileBootstrapPresentation.cs140–141). The ordinary projection checks lengths/level and identity, keeps complete arrays in its registry, but does not yet render/use all original properties. Preserving a field is different from consuming it in gameplay.

## Complete I32 classification
K = semantic role known, may be represented by explicit stored NEW state/config with validated domain; this does not establish an original numeric default. D = semantic name is known but numeric enum/units or source-state bridge still needs closure. U = meaning/bit layout insufficient: mandatory unknown, do not infer zero or copy unrelated native fields.

|Slots|Original meaning and evidence|Classification / minimum next action|
|---|---|---|
|common0|OBJECT_FIELD_FLAGS, enum name only|U; type tag is separate; no guessed mask|
|common1|LOCATABLE flags; ObjectDef INVISIBLE1/VACUOUS2|K for these named bits; explicit visible/non-vacuous state can have empty set; unknown additional bits not fabricated|
|common2|UI-name flags; Unit.HasUINameFlag; ObjectDef NONE0/HIDE1/master-name bits|K; explicit no UI-name overrides is a real stored empty set|
|common3|UNIT_FIELD_FLAGS|U; don't translate CharPrototype bools by position|
|common4|Level, Unit.cs63|K; Hero actor.Level already real; Creature NEW instance level must explicitly choose template80 versus spawn-level0 override policy|
|common5,6,7|Race/camp/element; Creature.cs15, Unit937/942 and enum labels|K config identities for1116:1/0/0. Persist typed instance configuration; don't conflate faction/team/PVP|
|common8|Move mode|D; mode enum and runtime conversion unclosed|
|common9,10|F32 move/turn speed, Unit882/892 and UnitController269|K semantic/bit representation; D native-unit conversion. Use explicit metric-profile speed state, not integer cast or native speed1 copied as float4|
|common11,12|F32 arms/magic speed; Unit887 consumes magic speed|D; combat rate units/valid zero behavior not established|
|common13|Aura-state mask; Unit953/958/963; bit1<<AURA_STATE|K explicit set of active aura states. Empty NEW state allowed only if actual instance has none; template isUndead/isJoinCombat booleans do not automatically set these bits|
|common14,15|Nav physics/ignore masks; Unit141/146 and NavAreaMask formula|K explicit navigation overrides; zero means no added mask/no ignored mask in that formula, not all navigation disabled|
|common16|PVP flags, Unit917–922, named bits in ObjectDef|K stored permission set; no-PVP may be explicit empty set|
|common17|PK mode, Unit927|K exact enum: NONE0, PEACE1. **Zero is not peace.** No arbitrary GS numeric-copy|
|common18,19|Team side/battle group, Unit932/947|D enum/identifier domains; named fields known, side sentinel and native bridge not proved|
|common20,21|Current spell group/summon spell id|D; absent-state numeric sentinel unclosed in reviewed consumers|
|Creature22|Creature flags; bit2 causes opcode164 on click; bit256 is follow-master-hostile; PlayerController tests low bits3|U as complete mask; these isolated tested bits are known, template22 booleans are not this bit layout|
|Creature23,24|Left/right weapon overrides, CreatureController321–335|K. Wire0 explicitly falls back to prototype weapon, not “always unarmed”.1116 defaults0/3035; store override/default policy|
|Player22|Player flags; ObjectDef PLAYER_FLAG plus Hero lock/duel/PK consumers|K for proven named bits; initialize actual no-lock/no-duel state explicitly, don't synthesize unknown bits|
|Player23,24,25,26|Route/sect/career/gender; Player41–45 consumes last3|D mapping from current server IDs/string gender; do not equate GS SourceSex1/2 with unverified mobile enum|
|Player27|Battle title, Player126|K id field; D valid none/id table until resolved|
|Player28|VIP level, Player35|K stored level with explicit no-VIP policy; no recovered default claim|
|Player29|VIP privilege|D privilege encoding|
|Player30,31|XLXF battle camp / official-career route|D enum/identity mapping|
|Player32|Display mount id, Player51/PlayerController2564|K display state; source tables/sentinel must be validated|
|Player33,34,35,36|Display pet/title/equipped-pet id/summon GUID|D precise domains and sentinel interpretation; no “all equipment absent⇒all these0” inference|
|Player37|Interacting, PlayerController999–1001 treats nonzero as key|K explicit not-interacting0; active key domain still required|

## Complete I64 classification
|Slots|Original meaning and evidence|Classification / minimum next action|
|---|---|---|
|common0,1,2|Object/Locatable/Unit64 flags|U; named reserve/flag fields without decoded semantics|
|common3,4|HP/maxHP, Unit49/51; HpPerc divides these|K. Hero existing persisted HP/maxHP already maps; Creature needs actual bounded health state. Positive maxHP and consistent dead state are required; serialization-time invented100/0 is forbidden|
|common5,6|MP/maxMP, Unit53/55|K. Existing StoredMobileRuntime/StoredMobileMetricResources provides actual canonical MP/maxMP and can be mapped for admitted profiles|
|common7,8,9,10|Battle/shaqi/juqi/juqi-max points|K named resource roles; D native/resource identity. NEW explicit feature-disabled resource states need declared semantics/limits, not guessed aliasing|
|common11,12|Tili/AP and maximum, Unit57/59|K role; **Third→AP is D/unproven**. Could add separate canonical AP with explicit NEW policy rather than relabel Third|
|common13,14|Flat cooldown-time modifier and percentage-time modifier|K exact formula SpellCooldownInfo76–80: RecoveryTime*(100+slot14+CDPctTime)/100+slot13+CDTime. NEW no-modifier0/0 is a genuine neutral state if no modifier system is active|
|common15–19|Five F64 potential values; ObjectDef.F64POTENTIAL returns15+type|D individual PotentialType indices/unit identities; server scalar unspent Potential is not these five doubles|
|type-specific20|Creature64/Player64 flags|U complete meaning/layout unclosed|
|Creature21,22,23|Master team/guild/duel-target GUIDs; Hero451/486/506 reads target ownership|K ownership roles; NEW explicitly unowned state may use the separately proven null-GUID contract; don't copy current player's own group ids blindly|
|Player21|Create time|D timestamp epoch/unit; CreatedUtc cannot be cast without closure|
|Player22|EXP, Player53|K current persisted Experience already maps|
|Player23|Level-up EXP threshold|K threshold role; requires stored/derived versioned growth policy, not Experience or arbitrary0|
|Player24,25|VIP EXP/next threshold|K resource roles, versioned no-VIP/growth policy required|
|Player26|Fight value, Player37 casts read value to uint|K score role; current combat stats aren't an established score formula|
|Player27–73|47 currencies, ObjectDef.S64CURRENCY(type)=27+type-1; Player178|D concrete CurrencyType identities and units. Current cash is not automatically slot27; empty unsupported economy still needs a declared currency-domain map|
|Player74|Battle score|K score role, owner/mode policy needed|
|Player75|Change-PK-mode time|D epoch/unit and meaning of stored time|
|Player76,77,78|Auction license/chat personality/chat-interval halve|U sufficient value encoding not established; names alone do not prove integer/bitset/timestamp semantics|
|Player79|QiHai level, Player49|K level role; explicit NEW no-QiHai state can be modeled, domain validation still required|

## Actual original initialization/default evidence
- ObjectProperty default(ObjectValue32/64) clears receiver storage before every full82 replaces it. It is **not** server spawn initialization evidence and cannot justify unspecified outgoing slots.
- Hero.Clear718–733 sets GUID null and HP/maxHP0 while tearing down the character. Those zeroes are retirement/reset values, not live Hero spawn HP defaults.
- CreatureController's weapon0→prototype fallback is an actual decoding/rendering policy, so a stored “use prototype” override0 is meaningful. It does not prove every server initializes weapon overrides0.
- Constructor defaults for m_isDead/m_isInCombat/movement locals likewise do not authorize absent wire values: Unit.ReadFromCreatePacket199–213 reads explicit booleans and nested state after the property arrays.
- No source-proven general live Creature/Player attribute-default array was found in this finite source set. asset-FakeServer remains a test fixture, not an original server initializer.

## Smallest implementable canonical-state chain
1. Introduce a versioned NEW ordinary-Creature instance owner with configuration provenance24849→1116, model4075, race1/camp0/element0 and left/right weapon policy0/3035. Template level80 and spawn level0 remain separately named inputs; declare the NEW instance-resolution rule instead of asserting original precedence. Preserve GUID/creation/map ownership and mutation revision.
2. Store instance HP/maxHP, optional MP/maxMP, dead/in-combat, movement and explicitly supported named masks as actual runtime fields. Select bounded NEW initial values at creation and mutate the same state through gameplay transactions;82 and later updates read it fresh. Existing Hero health and admitted canonical MP are immediately reusable; no need to wait for unknown historical numbers. For1116's noncombat profile a versioned health policy may choose positive health/max and disable combat explicitly, but isUndead/hideHPBar does not itself supply those numbers.
3. Keep attribute semantics separate from array completeness. Known slots can be mapped and independently tested now. Unknown opaque slots require an explicit mandatory source/provider or later evidence; do not silently convert an incomplete map to a complete all-zero82. The full-array encoder must reject an incomplete production state contract.
4. The new controlled ordinary profile must connect to the already published registry/adapter. Old bootstrap ProjectNpc rejects newly populated race/weapon/health slots and must remain unchanged unless an explicit different profile admission is added. Do not reuse its narrow display tuple as a universal consumer.
5. Tests should prove stored initialization provenance, HP/resource mutation reflected in subsequent82, template/spawn separation, weapon fallback/override semantics, F32 bit encoding, missing opaque-provider rejection, and creation retirement. Real recipient Ready/map ownership remains the separate already studied publication gate. No new ACK or synchronization timing is inferred.

## Configuration source
/tmp/jianxia-mobile-asset-mapping-20261014/source/unity_npcs.json3488–3584: spawn24849/entry1116; prototype race1/camp0/element0, level80, model4075, weapons0/3035. All four configured movement/turn speeds are0; these are template values, not proof of effective running-unit speeds. source/export_unity_native_data.py115–132 documents entry→prototype lookup.22 prototype boolean fields are not a recovered runtime flag-mask bridge. Respawn/deadDisappear60000 is not Locatable lifetime. No implementation/SDK/Git activity in this study.
