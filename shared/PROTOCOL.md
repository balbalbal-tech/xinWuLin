# Jianxia2 reconstruction protocol v1

This protocol is a **new local client/server reconstruction**, authorized after inspection showed the Unity repository is a trimmed client with an in-process FakeServer. Extension messages below are not asserted to be original game messages. `Protocol.cs` is the typed contract; `FrameCodec.cs` is the transport contract.

## Transport and compatibility

- TCP, loopback only. No original game endpoint is contacted
- Frame: little-endian u16 total size including 4-byte header, little-endian u16 opcode, payload bytes. Size 4..65535; payload <=65531
- TCP reads are exact/stream-based and handle split/coalesced frames. Concurrent writes on each connection must be serialized
- Extension opcodes >=1000 below use UTF-8 JSON with camelCase property names. Every request has `version: 1` and optional string `requestId` (<=64 characters); clients should send unique IDs
- All request-specific success/error responses echo requestId. For up to 128 recent IDs per connection, same-ID/same-opcode requests return the cached response without repeating mutations. Reusing an ID for a different opcode is an error
- Version mismatch and malformed payloads fail explicitly. Unknown operations fail explicitly
- Server snapshots and chat broadcasts have an empty requestId because they are unsolicited world updates
- JSON is not used to reinterpret legacy payloads. Source-derived legacy primitives live separately in LegacyCodec: str16 and BinaryHelper varstr are distinct
- Legacy Hello C1(i32=1)/S2(i32 status) and Ping C3(empty)/S4(i64 Unix milliseconds) are implemented with exact source encoding. Legacy login C22 returns S23 with a nonzero result and instruction to use v1 authentication. Other legacy operations are explicitly unsupported, rather than fabricated. Opcode65535 remains reserved for original fragmentation; this reconstruction does not emit it
- Therefore this is not a drop-in original-server implementation. The new Godot client uses extensions for authoritative gameplay

## Message index

| Request opcode | DTO | Reply |
|---:|---|---|
|1000|AuthRequest `{username,password}` register|1002 AuthResult|
|1001|AuthRequest login|1002 AuthResult|
|1003|ResumeRequest `{token}`|1002 AuthResult|
|1004|EmptyRequest logout|1009 ActionResult|
|1010|CharacterCreateRequest `{name,appearanceId,archetype,gender}`|1013 CharacterListResult or1009 error|
|1011|EmptyRequest character list|1013 CharacterListResult|
|1012|CharacterSelectRequest `{characterId}`|1009 ActionResult, then1100 WorldSnapshot|
|1014|EmptyRequest leave current character, retain account/session|1009 ActionResult, then1013 CharacterListResult|
|1101|MoveRequest `{target:{x,y,z}}`|1009 ActionResult|
|1200|CastRequest `{targetId,skillId}`|1009 ActionResult|
|1201|EmptyRequest revive|1009 ActionResult|
|1250|EquipRequest `{instanceId,equip}`|1009 ActionResult|
|1251|UseItemRequest `{instanceId}`|1009 ActionResult|
|1252|PickupRequest `{lootId}`|1009 ActionResult|
|1253|QuestRequest `{questId:"training",action:"accept" or "claim"}`|1009 ActionResult|
|1254|InteractRequest `{npcId:900000}`|1255 NpcDialogue or1009 error|
|1260|MountRequest `{mounted:true or false}`|1009 ActionResult|
|1300|ChatRequest `{text}`|1009 ActionResult;1301 ChatLine broadcast|
|1400|EmptyRequest ping|1401 ActionResult|

ActionResult includes requestOpcode,success,error,message. Authentication errors are returned as AuthResult(success=false,error), never as a fake successful login. AuthResult success includes username, a reconnect ticket, and owned CharacterSummary list. Tickets must be kept out of logs.

## State and coordinates

WorldSnapshot1100 contains tick,serverUnixMs,mapId,selfId,players,monsters,loot,npcs,last30chat,rules. Only selected online characters appear as world players. Current player ID identifies local display state. Server owns all position, resource, combat, inventory, quest and economy values; clients send intent only.

Network uses original Unity coordinates (x,y,z), and the Godot display converts to (x,y,-z). Move target is a destination, not a teleport or velocity. Server advances with bounded fixed steps and configured speed. Optional original road collider triangles validate destination and the whole traversed segment. Shared-edge triangle adjacency, A* search and line-of-sight smoothing provide server-side paths around connected obstacles. Disconnected regions return no_path. This is reconstructed navigation on original road geometry, not a decoded Unity NavMesh.

New archetypes are sword/blade/spirit; genders are male/female. Skill IDs are strike/power/heal. Use PlayerState.Skills for current skill costs, ranges and ready timestamps, not guessed display cooldowns. `GameRules.AttackRange/CastCooldownMs/CastMpCost` are retained scalar defaults from initial API development; actual skill behavior is configured by GameRules.Skills.

With CatalogPath omitted the compatibility fixture is one map; with the catalog loaded, public worlds and private instances are isolated by ZoneId. PvP is disabled; harmful skills target monsters. Current enemy AI chases nearby players, attacks, dies and respawns. Loot is global first-successful-pickup wins. Quest reward is claim-once. Inventory IDs and quantities are server-owned; equipping swaps weapons atomically. Gold, inventory, quest, level/XP, HP/MP, position and cooldown timestamps persist.

Shipped rules set a3-unit spawn safe circle and4000ms revive protection; DTO defaults are0 for explicit opt-in in other test worlds. Enemies ignore protected/safe-zone players, never advance into the circle, and return/leash-reset to their spawn when disengaged. Harmful casting inside the safe circle returns safe_zone, preventing invulnerable farming. Harmful casting outside it ends temporary revive protection. PlayerState.InSafeZone and ProtectedUntilUnixMs expose this state.

Each character has a starter horse under the new rule set. Mount1260 changes only the active owned living character, persists Mounted and publishes its actual MoveSpeed. Default multiplier1.5 is server-owned. Repeating the same toggle is harmless; movement still follows server paths/bounds. Successful casting, death and revive dismount. Invalid/rejected casts do not consume resources or change mounted state. This does not reinterpret legacy112's RPC payload as JSON.

## Authentication and lifecycle

- Usernames: 3..32 ASCII alphanumeric/underscore/hyphen/dot, normalized lowercase; passwords: 8..128 characters
- PBKDF2-SHA256, random16-byte salt,210000 iterations,32-byte output; constant-time hash compare. Only local test credentials should be used. This loopback development service has no TLS or email/password recovery
- At most4 active characters per account (100 saved identities including archives); character name2..20 characters, no controls, unique case-insensitively
- Tickets use32 random bytes, only hashes held in server memory, expire after2hours for reconnect. Disconnect retains ticket; logout invalidates its ticket; server restart invalidates all tickets, then password login restores saved characters
- Selecting an already-online owned character replaces its previous world session. No other account can select or mutate that character
- Session peer flood limit60frames/second;10authentication attempts per minute per peer; max32 transport peers under default16-world-player rule. These are development safeguards, not an Internet-grade abuse defense
- Bounded send queues disconnect slow readers. Frame inactivity timeout5minutes; clients may send Ping
- Disconnect stops selected movement presence and saves. Normal SIGINT/SIGTERM shutdown atomically saves

## Error examples

unsupported_version, malformed_payload, unsupported_opcode, authentication_required, invalid_credentials_format, invalid_credentials, account_exists, invalid_session, character_not_owned, session_replaced, character_required, invalid_destination, not_walkable, dead, unknown_skill, cooldown, insufficient_mp, invalid_target, out_of_range, item_not_equippable, item_not_usable, already_full_hp, item_cooldown, loot_missing, quest_not_ready, invalid_chat, chat_rate_limited.

Schema definitions and server source are authoritative for the complete current list. Independent console TCP tests under tests/ProtocolServerTests validate behavior; see docs/QA_NETWORK.md for actual results.

## Phase two additive world/economy/instance contract

All of these remain explicit version1 reconstruction extensions, never aliases for old original opcodes. Existing phase-one fields remain valid. `ProgressionProtocol.cs` defines the new DTOs.

| Opcode | Request DTO | Response |
|---:|---|---|
|1500|EmptyRequest|1501 MapListResult(Maps,CurrentMapId)|
|1502|TravelRequest(MapId)|1009 result +1100 destination state|
|1600|ShopRequest(NpcId)|1601 ShopCatalogResult(Offers,ForgeOptions,Gold)|
|1602|ShopBuyRequest(NpcId,DefinitionId,Quantity)|1009 result +state|
|1603|ShopSellRequest(NpcId,InstanceId,Quantity)|1009 result +state|
|1604|ForgeRequest(NpcId,InstanceId)|1009 result +state|
|1605|SkillUpgradeRequest(SkillId)|1009 result +state|
|1700|DungeonEnterRequest(DungeonId=bandit_trial)|1009 result +private state|
|1701|EmptyRequest dungeon leave|1009 result +return-map state|
|1702|EmptyRequest dungeon reward claim|1009 result +state|

`WorldSnapshot` now includes ZoneId,MapName,MapAssetPath,OnlinePlayerCount,VisibilityLimited and optional DungeonStatus. `MapId` always identifies source geometry; `ZoneId` separates a public world from private runs using the same map. NPC IDs900000/900001/900002 are local to the current zone and advertise Role=quest/shop/forge and their actual Position.

Map lists contain only converted catalog entries. Travel changes the authoritative stored MapId and zone membership, requires a living character in the safe camp and has a one-second cooldown. Public world enemies, drops and local chat are zone-isolated. `CharacterSummary.MapId` reports the saved location.

`PlayerState` adds Defense,NextLevelExperience,InventoryCapacity,Quests and public LastAction/LastActionSequence. LastAction changes only for successful casts. Appearance IDs are whitelisted by gender: male1011/1012, female2011/2012. SkillState adds rank, upgrade cost and level requirement. InventoryItem adds equipment slot, required level, defense/HP bonuses, upgrade level, resale value and actual converted ModelPath.

The owner receives full private progression; other visible players receive neither bag, gold, XP, quests nor skill lists. Their equipment appearance rows have unusable InstanceId0 and no resale value. Current-map commissions are `hunt:<MapId>` through existing Quest1253; progress on other maps remains saved and reappears on return.

Economic1602..1605 and dungeon1702 require nonempty request IDs and keep successful durable receipts. A changed payload with an old transaction ID fails. Failure checks precede atomic mutation. Merchant and forge interactions require the corresponding NPC within6units; skill upgrades have no NPC proximity requirement.

Dungeon state is owned by its admitted roster. Solo entry or accepted-party leader entry requires all members ready in the same public safe zone. Its Wave/Completed/RewardClaimed fields are authoritative and saved; RewardClaimed is specific to the snapshot's owner. Re-entering an already active run does not reset it. Party membership changes do not confer admission to an existing run. Reward replay and cross-instance attack/loot attempts fail.

SocialOp1800+ is independently defined in SocialProtocol.cs; consult `docs/SOCIAL.md`. Public world chat1300 remains map-local. Party/private chat and trade use their explicit social channels and revision/confirmation rules.

Operator networking: default is loopback. Non-loopback `ServerOptions.ListenAddress` requires AllowInsecureNetwork or CLI `--allow-insecure-network`. This is an explicit insecure opt-in for future operator-controlled use; no TLS or public deployment was performed or claimed.


## Recoverable character lifecycle

- Op.CharacterArchive1015 and CharacterRestore1016 both use CharacterLifecycleRequest(CharacterId,ConfirmName) and return1009 plus an updated1013 list
- Account ownership, an offline character and exact ordinal name confirmation are mandatory. Foreign/missing characters return character_not_owned; online characters return character_online; wrong name returns character_name_mismatch
- Archive changes one persisted Archived bit. It does not delete or copy-away the character object, inventory, equipment, mount, map/position, quests, skills, economic receipts or private-instance membership
- Four-character capacity counts active identities only. Restore with four active characters returns character_limit. There is an explicit100-identity historical cap per account to bound retained list payloads; no archive is silently discarded
- AuthResult and CharacterListResult keep Characters as the active-only list for compatibility and add ArchivedCharacters. CharacterSummary includes Archived
- CharacterSelect rejects archived characters with character_archived. Restoring preserves the same character and item IDs. Names remain reserved while archived
- The UI should present a name-confirmation step for archive/restore and never describe archive as irreversible deletion
