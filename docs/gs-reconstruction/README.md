# GS static reconstruction: current plan and acceptance boundaries

Updated 2026-10-03. Reference: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

The current direction is static reconstruction of GS configuration formats, scripts and host semantics, followed by adapters in our own server. Do not execute the supplied GS binary. Do not use `worlddb.bin` or its derived JSON/CSV/cached associations as server authority. Unity UI/art/geometry can be retained with independent provenance; cross-version IDs, coordinates, model names and wire messages require explicit evidence.

## Stages

1. **Entry, initialization and configuration**: preserve proven `Init`/`Cleanup` order; derive KAPK header/index, filename hashing, compression and bounds checks from the pinned binary. Preserve raw bytes/code pages; validate real packages, malformed inputs, missing references and package/loose-file precedence.
2. **Network foundation**: reuse the original `KProtocolProcess` and proven function names. Establish application-frame validation, connection/session boundaries, pool ownership and message dispatch. Keep empty/unknown handlers explicit; never call an unimplemented handler “compatible”. This is not yet socket framing or full login support.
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

## Current known gaps

- A complete mapping of loose files versus package entries and load precedence is still being traced.
- GS map 100 versus Unity scene identifiers/coordinates/models is not established by a matching city name. Earlier worlddb-derived NPC associations cannot fill this gap.
- Existing 1201/1202 implementations are `REBUILT_PENDING_GS_AUDIT`; historical real-TCP tests prove only the tested implementation. See [dependency audit](../native-runtime/WORLDDB_DEPENDENCY_AUDIT.md).
- Missing script host functions, database services and full network compatibility cannot be inferred from readable tables. Complete original source recovery is not guaranteed.
- Godot active-skill/UI expansion is paused. Unfinished work is preserved as an [inert checkpoint](../recovery-history/2026-10-03-suspended-client-reference/README.md), not enabled by this documentation stage.

Formal prior reverse-engineering evidence: [static recovery](../gs-static-recovery/README.md). New findings are added only with file/byte/address provenance and scoped tests. Each verified stage is appended to `xinWuLin/main`; the GS and Unity source repositories remain read-only.
