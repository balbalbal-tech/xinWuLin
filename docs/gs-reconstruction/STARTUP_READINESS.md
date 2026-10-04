# Shortest evidence-backed route to a running GS-compatible server

The full reconstructed service is **not ready to start and accept a game client**. Building `server/Jianxia2.Server.csproj` proves code integration; its existing Program remains the historical fixture. Executable inspection tools and component tests are distinct from a recovered startup.

## Actual original startup ordering, still requiring implementations

The [lifecycle contract](../gs-foundation/lifecycle/README.md) captures package/log/version/configuration, service/client setup, the unidentified `0x10c8290` category, core/shell setup, database/relay/gateway connections and timer/version requests before ordinary Breathe. `StartupBoundary` labels are not implementations. Returning true from those injected callbacks cannot establish readiness.

The work below closes dependencies within that sequence. It is not permission to reorder or skip it.

| Gate | Already executable and independently tested | Remaining before an honest end-to-end claim |
|---|---|---|
| Configuration and resource ownership | KAPK/source priority, byte-based INI/Tab, actual required version309, map queries, General and ordered Specified momentum rules, actual owned INI arena bulk-clear/four-slot same-instance recycle, same-lease General/Specified/Release composition, actual ten-slot nonfragment package cache/deferred reads, actual closed VFS/normal file Open/Length/Read/Release, and actual same-arena file/INI/rule/release composition, and actual shared momentum owner/cold-warm attempt gate/local52-byte member | Original Init composition, complete Player composition and unresolved configuration/provider paths |
| Runtime and scripts | Actual table/context/tag/stack/bucket/string/keyword/reference-record, fixed zero-upvalue closure, actual initial context0 array/table, and actual interned-key/closure node operations and composed fixed cold normal initialization/global assignment with NEW managed protected-control adaptation, and actual35 base registrations/node chains/relocation/fixed32→64 rehash with real old/new backing lifetime | Original native EH/GC, _VERSION string/library tail and host registration, remaining KLua construction and script loading/execution; a filename catalog is insufficient |
| Entities and worlds | Actual1990 usable NPC roots under the2000-slot profile, source identity/registry/creation prefix, twelve-field Pack template fragment, held map/region parsing, partial Player members and actual fixed33/fixed34/fixed37-call owned Player construction prefixes | Complete template initialization; column16 continuation is paused;24 initial Player positions remain unresolved after independent +87328/+874f8/+87558 closure; the fixed37 path includes those three and stops before4d92d8→4f367a/+875a8; actual spawn-to-world registration and positive entity heartbeat bodies |
| Client transport and sessions | Source local pool, raw-envelope parser, frame-format checks/handler directory, tested owned-loopback raw ingress, an actual owned Linux-x64 listener factory and bounded KG_Buffer backing/reference lifetime, actual fresh Async construction/cleanup, and real owned mode-0 setup payload/field consumer with same-buffer header, real bounded Linux loopback send/release and actual first-use clock in one private persistent setup service, and actual acceptor startup/owned epoll creation-cleanup and actual native accepted-candidate ownership composed with mode0 setup and real failure cleanup, plus real unpublished Async construction/direct destruction without Release | Original event-pump and post-setup Async construction/epoll ADD/Async Init installation chain, identify/decode, authenticated gateway/role association and actual handler execution. Separate owned-loopback probing does not grant this status |
| Running simulation and persistence | Normal18Hz gate and proved world/region phase order | Actual services/entities wired into the loop, remaining timing/cleanup boundaries, saving and required database/relay/gateway behavior |

## Concrete completion test

A new real service entry must use actual implementations through Init, Breathe and Cleanup. It must load the authorized original inputs, complete required dependencies without successful empty callbacks, create and register actual entities, establish only proven transport/session states, process a supported client request against the correct held player/actor, and release/save the real owned state. Missing required files or unsupported behavior must stop that path accurately. No fake service acknowledgments, default authenticated players, invented decoder success or unconditional readiness flags qualify.

Current published commands are the [configuration inspector](../gs-foundation/bootstrap/README.md), the [real pool-lifetime probe](../gs-foundation/npc-pool-cli/README.md), and the [owned-loopback raw-ingress probe](../gs-foundation/raw-ingress/README.md). Their narrower results are useful and remain explicit. The [foundation index](../gs-foundation/README.md) records each independently tested stage; the [current boundaries](CURRENT_BOUNDARIES.md) records the paused template branch.

## Immediate dependency priorities

1. Close the next4d92d8→4f367a/+875a8 cleanup boundary after the accepted actual37-call Player owner; later members/root stores, complete cleanup and pool materialization remain separate
2. Close the base opener tail beginning with f96c02 _VERSION string TValue push/global assignment after the completed35-entry loop, then the remaining proved library/KLua dependencies. Native EH/GC and executable library/host behavior remain separate
3. Continue the now-composed accepted-candidate/setup segment using the accepted unpublished Async owner. Close Init receive-buffer/GetData and partial cleanup, installed UnInit and epoll identity/descriptor transfer in original order. Init stores callback identities; their later execution remains separately unresolved. Completed mode0 setup does not establish installation or authentication
4. Compose those completed pieces into the original startup sequence; keep the NPC template pause visible and do not route around it

There is no completion percentage or promised date here. Original GS/native/Lua code remains unexecuted, and worlddb-derived authority remains excluded.
