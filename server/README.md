# Jianxia2 authoritative reconstruction server

.NET 8, no external NuGet packages. The server uses real TCP sockets, server-owned world state and durable account/character records. These are explicitly new rules for the migrated Godot client, not a claim to restore the original GS0 implementation.

## Run the 29-map world

From `target/`:

```sh
dotnet build server/Jianxia2.Server.csproj
dotnet server/bin/Debug/net8.0/Jianxia2.Server.dll \
  --port 9001 \
  --data-dir ./runtime/server \
  --rules server/data/game_rules.json \
  --catalog client/assets/maps/catalog.json \
  --world-rules server/data/world_rules.json \
  --economy-rules server/data/economy_rules.json \
  --dungeon-rules server/data/dungeon_rules.json
```

Defaults bind `127.0.0.1` only. `--port 0` selects an ephemeral port. `--listen IP_LITERAL` changes the address, but any non-loopback address also requires explicit `--allow-insecure-network`. This operator-only option is a code capability, not a deployment performed by this migration. **The transport has no TLS and is not production-secure.** Use local test credentials; do not expose this build directly to the Internet or send real passwords over an untrusted network. No firewall changes or public binding were used for QA.

SIGINT/Ctrl+C and SIGTERM save and stop. On restricted hosts, set `DOTNET_CLI_HOME` to a writable temporary directory. If command execution isolates network namespaces, start server and client from the same process tree. Do not run two server processes against one data directory.

Test API: `GameServer(ServerOptions)`, `StartAsync()`, `Port`, `StopAsync()`/`DisposeAsync()`. Options include `Port`, `ListenAddress`, `AllowInsecureNetwork`, `DataDirectory`, `RulesPath`, `NavigationPath`, `CatalogPath`, `WorldRulesPath`, `EconomyRulesPath`, `DungeonRulesPath`. Omitting `CatalogPath` preserves the original single-world compatibility fixture for the phase-one regression suite; `NavigationPath` optionally supplies its road geometry.

## World and movement

- All 29 successfully converted catalog entries become separate authoritative zones, each with its own original road triangles, safe spawn, enemies, NPC positions, drops and local chat. The 14 source maps with missing material are not invented or exposed as available
- A character's map and position persist. `Travel` validates owned living state and a safe camp, changes server zone membership, then sends the destination snapshot; it does not merely change a client background. Requests to attack/pick up objects from another zone fail
- Source coordinates are Unity `(x,y,z)`; the Godot display reflects Z. Road geometry is from exported original MeshCollider triangles, not a claimed decode of Unity binary NavMeshData
- Shared-edge triangle adjacency, A* and visibility smoothing generate paths. Every movement segment is revalidated against the triangle union, including narrow gaps and degenerate-triangle rejection
- Base movement is 5 units/sec. Each character starts with a horse under the new rules; its persisted toggle multiplies speed by 1.5. Successful casting, death and revive dismount
- Shipped camp radius is 3 units; revival protects for 4 seconds. Enemies do not enter the camp or attack protected players. Offensive casting in camp is forbidden; attacking outside ends temporary protection. Disengaged enemies return/leash-reset to their spawn

## Combat, progression and economy

`game_rules.json`, `world_rules.json` and `economy_rules.json` make the new values explicit and editable. They are not copied as numerically compatible GS0 rules.

- Sword baseline: 100HP/50MP/15 attack. Blade adjusts +20HP/-10MP/+3 attack; spirit adjusts -20HP/+30MP/-3 attack. Each level adds 10HP/5MP/2 attack; XP threshold is current level ×30, with a level100 cap
- Starter inventory remains an equipped +5 sword, spare +9 blade and five 40HP potions. Potions have a one-second use cooldown; none is consumed at full health or while dead
- Three skills: strike (0MP,700ms,range4), power (10MP,3s,range6,180% base damage), heal (10MP,5s,35 base self-heal). Rank1..5 adds 20% effect per rank above1; each upgrade costs server-advertised gold and requires the next advertised character level
- World zones have configured recommended levels1..29, four regular/elite enemies and a boss. Level-scaled HP/attack/XP/gold, tiered equipment and iron-ore drops are server-owned. Model paths are taken from the converted character manifest
- Every world has a once-per-character local `hunt:<MapId>` commission, alongside the original training quest. Progress is local-zone kills; rewards include gold and XP. Histories persist across travel. Only current-map commissions are repeated in snapshots
- 25 item definitions cover starter weapons, potion, ore, and seven tiers of weapon/armor/accessory. Three equipment slots are independently atomic; armor/accessory defense and HP affect actual combat, not only UI labels
- Merchant900001 supports buying and selling within6 units. Equipped items cannot be sold. Blacksmith900002 offers deterministic equipment reinforcement, using gold and iron ore; it is reinforcement, not an unimplemented recipe-crafting system
- Buy/sell/forge/skill-upgrade and dungeon reward claims require a nonempty request ID. Successful receipts, item instance IDs, costs and resulting state are persisted atomically. Replaying a successful economic request after reconnect/restart cannot duplicate rewards or charge twice. Reusing its ID with another operation/payload fails
- Bags are bounded to100 distinct item entries, stack count9999. All costs, quantities, ownership and level checks happen before committing. Economic persistence failures roll back in memory and fail closed

## Private cooperative dungeon

`bandit_trial` uses the converted 成都府南 geometry by default. It is a genuinely separate `dungeon:<unique-id>` zone, not a shared open-world monster reset.

- A solo player or accepted-party leader can enter from a safe camp. Every party member must already be online, alive, in the same public zone and within6 units of the leader; failure rejects the whole admission. Maximum party size is4
- Three configured waves `[2,3,1]`, with additional guards and scaled HP for parties; the last wave includes a boss. Dead dungeon enemies never respawn. Clearing each wave advances persistent run state
- Living admitted members in the instance share kill XP. Completing all waves unlocks a separate reward for each admitted member; its claimed flag and transaction receipt persist. A different account cannot enter or loot another instance by guessing IDs
- Membership, return map/position, wave, enemy HP, remaining drops and claimed rewards survive disconnect and process restart. Social parties may be rebuilt after reconnect, but saved run ownership remains authoritative
- Leave returns that character to their original map/position. Once all admitted members leave, the run is removed. A newly created run requires fighting all its waves again; replaying a completed request does not reset it or issue another reward
- `dungeon_rules.json` controls source map, wave counts, health multipliers, reward base values and capacity. A single-map test fixture can reuse its home geometry when the configured source map is absent

## Recoverable character lifecycle

Accounts have four active character slots. The character selector can archive an owned offline character only after exact name confirmation, preserving the full record and freeing an active slot. Restore requires a free slot and the same name confirmation. Archived characters are returned separately and cannot enter the world until restored. Names and item IDs remain reserved. The historical cap is100 saved identities per account; nothing is permanently deleted by this flow. Archive/restore and preserved progress are checked across process restart.

## Social and trade

The social module implements persistent friend lists, accepted invitations, parties, party/private chat and revisioned two-party trade with explicit confirmations. It does not reveal private bags through presence snapshots. See `docs/SOCIAL.md` for the exact contract, consent/revision checks, expiry and persistence behavior.

## Snapshots, privacy and limits

Only the owning client receives its full bag, gold, XP, quest state and skill growth. Other visible players expose public appearance/combat state and up to three equipped appearances, with no usable item instance IDs. `LastAction`/`LastActionSequence` let peers animate public strike/power/heal actions without disclosing private skill lists.

Map membership is authoritative; visibility is an additional nearest-player AOI limit (default12), optionally radius-limited. `OnlinePlayerCount` and `VisibilityLimited` distinguish total zone population from visible actors. Full bags never require broadcasting everyone else's full bag. Frames retain the u16 size budget; optional history/farther actors/drops are reduced before encoding. Independent QA includes 16 users with 100-entry bags.

Defaults also bound transport peers, frame rates, authentication attempts, chat length/rate, queued sends and frame inactivity. These safeguards are not a claim of Internet-grade abuse resistance or large-scale MMO deployment readiness.

## Persistence

`state.json` contains PBKDF2-SHA256 password hashes (random16-byte salt,210000 iterations), character state, quest/skill history, economic receipts, friend data and active private runs. It contains no plaintext passwords and no reconnect tickets. Tickets are random32-byte bearer values stored only as hashes in server memory, valid for reconnect for2hours; restart requires password login, then restores the owned characters and their saved zones.

Saves flush to a temporary file and atomically replace the whole state file. Keep runtime data out of Git and deliverable archives. A corrupt or unsupported-version save is not silently reset. Public-world enemies are freshly spawned after restart; private-run enemies and player progress are durable. Normal inventory/economy mutations save immediately; movement/resources autosave each second and on disconnect/shutdown.

## Reproducible verification

```sh
./tests/ProtocolServerTests/run.sh
```

No xUnit/NUnit or downloaded NuGet dependency is required. `docs/QA_NETWORK.md` records the actual scenario/score/hash evidence, including the unchanged phase-one729-assertion baseline, real TCP fragmentation, ownership/reconnect, movement, combat, resources, commerce, multi-map isolation, saved private runs, privacy/AOI and real-clock social expiry. A clean build alone is not a gameplay acceptance test. All network QA uses loopback and synthetic accounts.
