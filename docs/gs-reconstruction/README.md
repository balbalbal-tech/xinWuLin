# GS static reconstruction: current plan and acceptance boundaries

This is the architecture plan. The [foundation index](../gs-foundation/README.md) records each accepted stage and the [startup readiness checklist](STARTUP_READINESS.md) records the current first missing combinations. Their integration reports identify exact source commits and tests; an older stage report remains evidence for that stage, not a statement that later work is still missing. The [current boundaries](CURRENT_BOUNDARIES.md) preserve the paused column16 analysis restriction. Reference: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

The current direction is static reconstruction of GS configuration formats, scripts and host semantics, followed by adapters in our own server. Do not execute the supplied GS binary. Do not use `worlddb.bin` or its derived JSON/CSV/cached associations as server authority. Unity UI/art/geometry can be retained with independent provenance; cross-version IDs, coordinates, model names and wire messages require explicit evidence.

## Stages

1. **Entry, initialization and configuration**: preserve proven `Init`/`Cleanup` order; derive KAPK header/index, filename hashing, compression and bounds checks from the pinned binary. Preserve raw bytes/code pages; validate real packages, malformed inputs, missing references and package/loose-file precedence.
2. **Network foundation**: reuse the original `KProtocolProcess` and proven function names. Establish application-frame validation, connection/session boundaries, pool ownership and message dispatch. Keep empty/unknown handlers explicit; never call an unimplemented handler “compatible”. Raw envelope splitting is implemented; decoding, authenticated sessions and full login remain unavailable.
3. **Main loop and worlds**: recover `KSwordOnLineSever` (original spelling), `KCoreServerShell`, `KSubWorldSet`, world message queues and active-region/entity heartbeat order. Keep `KPlayer` associated with `KNpc`, not incorrectly derived from it. Distinguish original clock behavior from intentional NEW safety/monotonic-clock adaptations.
4. **NPC and quests after the foundation**: prove startup callbacks, static/random/scripted spawns and reachable scripts, then admission checks, task slots, events, kill identity, reward and persistence. Existing NPC/constable investigations are evidence only; gameplay implementation waits for the foundational modules.
5. **Own-server integration and client comparison**: our server reads GS inputs through explicit version/format adapters. Later compare original Unity message IDs/layout/login flow and independently proven art bindings. The current Godot JSON protocol is a new adapter, not evidence of GS/Unity wire compatibility.

For every module: retain source addresses and known original symbols in a mapping document; unknown fields are labelled inferred rather than invented original names. Run bounded behavior tests on our code with traceable GS fixtures, then append the verified stage to Git. A readable configuration file does not establish full script or host compatibility.

## Inputs received and verified

| Input | Bytes | Original Git blob SHA-1 | SHA-256 |
|---|---:|---|---|
| `data/maps_s.pak` | 27,162,910 | `ef81bca6a2989c585b2456036b11f3bec0ad2337` | `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585` |
| `data/settings_s.pak` | 3,532,496 | `a88deccfd26eadf9faa1763faf4c8dfa9e959aa5` | `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0` |

Both were retrieved as raw blob bytes and checked using Git's `blob <size>\0<bytes>` hash. Preliminary structural inspection identifies 32-byte KAPK headers and 16-byte directory entries, 56,068 map entries and 1,517 settings entries. Directory IDs are sorted and names are not stored as plaintext fields. The static hash/decoding reader now passes complete-package verification; see the [PAK foundation report](../gs-foundation/README.md). This does not establish config/script execution semantics.

## Implemented foundation and remaining execution boundaries

The [foundation index](../gs-foundation/README.md) links each independently tested and published slice. These results describe our managed code and static evidence, not execution of the original program.

| Area | Current implemented/tested subset | Not yet established |
|---|---|---|
| Input and startup | KAPK decoding, INI/Tab byte readers, exact source priority, cold table selector, required version read, owned ten-slot nonfragment cache/deferred reads and same-arena VFS/file/INI consumption | Full original Init, external services, deployment credentials or ServerReady |
| Actual source inspection | CLI uses mounted original files, 540 actual held regions / 4,320 neighbor stores; 301 members read, 265 complete NEW managed release, 36 stop at NPC records and are explicitly cancelled; 239 remain unobserved | Original positive member completion, fixed-record creation loop, random/script spawns and world registration |
| NPC definition inputs | Independent package and explicit-loose profiles resolve38 fixed records to20 template/resource keys; actual held raw-name/row fragments contain3811 Pack or4672 loose unique keys, with source first-value retention; the twelve-field Pack fragment holds89 known bytes and the full loose fragment retains its overflow refusal | Column16 continuation (paused), complete template loading, runtime profile selection, Unity identity and gameplay rules |
| Actor storage | Complete fresh local KNpc constructor, same-instance reset and bindings; actual owned compact/cold pool blocks, independent index/identity stores and actual identity registry and reservation-to-registry creation prefix; complete 2000-slot deployment profile with 1990 usable roots; several Player members and explicit NEW managed adapters | Whole NPC creation composition, complete Player construction, template initialization, reused/nonempty reset, original destruction and world activation |
| Scripts | Actual owned storage/reference records, fixed cold receiver initialization, complete tested base-opener registration path, and the following eleven-entry host registration with real closures, table relocation and string growth | Remaining host library setup, full VM creation, real KLua registration/loading, function execution and quests |
| Player momentum prerequisite | Same real General/Specified rules, vector/world mapping, VFS/file/INI/Release chain and shared cold/warm attempt gate with the local Player member; partial effects and real ownership are tested | Remaining enclosing Player construction/cleanup and original startup composition; this member is not full Player readiness |
| Network | Application-frame checks and71 handler names, raw ingress/local index ownership, actual Linux loopback listener/accepted candidates, mode0 setup/send, Buffer identity and internal Async Init/UnInit resources | Formal epoll installation and complete installed lifetime/event pump, payload verification/decoding, authenticated sessions, handler execution and client compatibility |
| Simulation | Proven normal 18 FPS gate, whole-world message then update passes, region stage order, player/NPC composition | Concrete entity heartbeat bodies, AI/combat, persistence, full clock behavior and services |

The supplied decode wrapper contains argument setup and NOPs without a nested transformation call. That is a documented [compatibility blocker](../gs-foundation/transport-callback-contract/README.md), not permission to treat unverified payloads as trusted. The original KPlayer/NPC association and raw state predicates also cannot be replaced by a default logged-in player.

Current next work follows the first unclosed Player, host-library and installed-connection dependencies in the [startup readiness checklist](STARTUP_READINESS.md). Specified momentum rules, Lua reference records and owned raw connections already have accepted implementations; their earlier stage reports must not be used to reopen those completed prerequisites. The column16 template continuation remains paused pending formal platform review, as recorded in the current boundaries. The already tested NPC creation prefix stops before template initialization. The original libc identity/locale and oversized integer conversion remain unresolved; a separately named narrow NEW parser adapter does not establish native equivalence. The existing heartbeat entry already updates the same held NPC and closes three early-return paths; its positive body remains unclosed. These are separate operations, not a ready game actor or complete VM. Each completed function is committed and pushed independently. There is no return to client-database authority and no original GS execution.

### Which entry is executable today

[GsConfigInspect](../../tools/GsConfigInspect/Program.cs) is the executable .NET foundation inspection entry. Its explicit options exercise the tested source readers, held layouts and bounded member ownership. Inspection output keeps pending operations and `ServerReady=false` visible. It is not an authenticated game service.

[GsNpcPoolInspect](../gs-foundation/npc-pool-cli/README.md) adds a separate executable configuration and pool-lifetime probe. It requires explicitly supplied original settings and the complete 2000 deployment profile. It constructs the actual 199-root first block or, when explicitly selected, reserves all 1990 usable roots, verifies Full, then releases ownership before writing bounded output. It does not create a template-initialized or world-registered actor and does not accept network connections.

The existing [server/Program.cs](../../server/Program.cs) is the historical gameplay/regression entry. Building that project verifies source integration only; it does not launch the recovered GS architecture or establish GS protocol compatibility. No historical Unity-runtime option or derived client data is used by the foundation inspection. The original GS program and scripts remain unexecuted.

The foundation modules intentionally separate an actual constructed object, a reserved local pool index, an assigned source identity, a template-initialized actor and a world-registered actor. Progress at one boundary does not automatically complete the later ones.

## Current known gaps

- Explicit supplied-source precedence and actual read-only configuration/map inspection are implemented. Other package/cache domains, host filesystem root discovery and complete deployment initialization remain outside the explicitly tested subset; the accepted ten-slot nonfragment cache and delayed reads are linked from the foundation index.
- GS map 100 versus Unity scene identifiers/coordinates/models is not established by a matching city name. Earlier worlddb-derived NPC associations cannot fill this gap.
- Existing 1201/1202 implementations are `REBUILT_PENDING_GS_AUDIT`; historical real-TCP tests prove only the tested implementation. See [dependency audit](../native-runtime/WORLDDB_DEPENDENCY_AUDIT.md).
- Missing script host functions, database services and full network compatibility cannot be inferred from readable tables. Complete original source recovery is not guaranteed.
- Godot active-skill/UI expansion is paused. Unfinished work is preserved as an [inert checkpoint](../recovery-history/2026-10-03-suspended-client-reference/README.md), not enabled by this documentation stage.

Formal prior reverse-engineering evidence: [static recovery](../gs-static-recovery/README.md). New findings are added only with file/byte/address provenance and scoped tests. Each verified stage is appended to `xinWuLin/main`; the GS and Unity source repositories remain read-only.
