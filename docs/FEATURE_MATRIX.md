# Playable online development release: feature and verification matrix

A converted file is not automatically a gameplay feature. Network tests and in-engine input tests are reported separately from native-screen checks. This is a coherent new-rule online development game, not original commercial-server parity or production certification.

| Capability | Implemented release scope | Evidence |
|---|---|---|
| Source preservation | Unity commit `10997606fbcb870f23762487239e6a5fa9f7db72`, no changes | Clean source checkout and provenance inventories |
| Maps | 29 available maps, 264 original Tilemaps / 1,492,916 drawn cells, scene animation, source road meshes, Chinese travel catalog | Converter validation over all payloads; all 29 actual Godot viewport captures visually reviewed; server map/zone and travel tests |
| Models | 1,530 source-derived glTF resources: bodies, monsters, bosses, NPCs, mounts, clothing pieces, weapons | All native imports; representative animation/CPU skinning validation; four body selections and riding/weapon attachment tests |
| Accounts/characters | PBKDF2 accounts, ownership, four active slots, four body appearances, exact-name reversible archive/restore | Real TCP abuse/ownership/slot/persistence tests; native registration/create/select; in-engine confirmation/cancel/archive/restore inputs |
| World | Authoritative road navigation, rate/bounds checks, per-map isolation, nearest-player AOI, persistent map membership | Real socket movement/zone/privacy tests; four-direction keyboard and pointer input; actual map travel |
| Combat | Three archetypes, strike/power/heal, resource/cooldown/range checks, monster AI, death/revive, safe camp, riding | Real TCP authority tests; in-engine combat/death/revive; native core combat and riding |
| Growth/economy | Leveling, three gear slots, 25-item catalog, seven gear tiers, NPC buy/sell, +5 reinforcement, skill ranks, map hunts | Exact item/gold/stat accounting, replay guards, forged/invalid request rejection, restart persistence; real UI transactions |
| Dungeon | Private solo/party-leader three-wave boss challenge, persisted members/monsters/loot/wave, exactly-once per-player rewards, return map | Real TCP isolation/authority/restart/reward-capacity tests; full Godot UI clear/reward/exit |
| Social | Friends, four-person parties, explicit invitations, private/party/world chat, atomic bilateral item/gold trade | Real sockets, revision confirmations, range/zone/death/disconnect/capacity/replay cases, real-clock timeouts; two-client Godot UI settlement |
| Presentation | Source artwork, notebook interfaces, original music, 75 serialized ambient emitters, limited original-effect sprite compositions, monster/NPC identities, mount attachments | Native world screenshots and in-engine presentation checks; offline effect previews explicitly labelled separately |
| Resilience | Bounded frames/queues, session resume, atomic saves, disconnect cleanup, clear failures | Fragmented/coalesced/malformed input, state privacy, 16-client bounded tests, real server restart plus client resume |

## Coverage reports

- `QA_NETWORK.md`: 30 distinct scenarios including one real-clock timeout case; latest 29-scenario fast regression passed twice with 2,409 assertions each
- `QA_CLIENT.md`: complete in-engine input/UI + real-server exercise and separate process restart. Includes four body appearances, economy/dungeon/social/archive flows. Exact final counts/hashes are recorded there
- `QA_NATIVE.md`: actual cloud desktop keyboard/pointer/viewport observations, screenshots and any graphical limitations
- These are bounded local tests, not a load-test claim or external deployment

## Source behavior / new rules / missing scope

`SOURCE_FEATURE_BASELINE.md` distinguishes working source code from partial stubs and newly implemented behavior. Original framing primitives are retained and independently tested. Missing account/world/quest/balance rules use explicitly versioned new protocol messages and documented data (`NEW_VERSION_RULES.md`), never fabricated old-server compatibility.

## Remaining limitations

- 14 source maps lack dependencies; 57 character/conversion inputs are missing or unsupported. One active source tile in 10009 has no texture; its exact metadata and warning remain visible. They remain in exact manifests rather than counted as completed assets
- Source Unity NavMesh binary is not decoded; server movement uses converted source road triangles. Some decorative obstacles may therefore be traversable or overlap differently from Unity; this is not original collision parity
- All clothing resources are preserved, but current equipment cosmetics principally show selected body and weapon; not every legacy costume/appearance system is implemented
- Original particles/shader composition are not 1:1. Five source-sprite effects use newly implemented timing/composition
- Guilds, guild wars, auctions, offline stalls, payment/cash-shop backend, GM/live-ops suite and long-lived MMO content are not included; source named handlers do not prove those systems worked
- Linux Godot .NET is tested. Windows helper scripts, macOS, Android and iOS are unverified; no mobile-control/export claim
- Default networking is loopback TCP. TLS, distributed hosting, public service hardening and production concurrency/load operations are not validated
- `gs` executable was never run; no original server was contacted. Exact reference-server interoperability remains unverified
