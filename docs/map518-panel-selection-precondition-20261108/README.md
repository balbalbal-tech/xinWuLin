# Mobile dynamic-panel selection precondition (NEW, not connected)

## Source boundary

The retained original `NpcMainWindow.RunFunc` sends packet 241 with a live creature Guid, then constructs choices from received `NpcPanelCache.btnList`. Its reply closure captures the **received list index** (`sltIdx`), while `btnOrder` is separate presentation data. `NpcPanelCache.Reply` sends packet 240 with that integer and optionally a string. No teleport ID or prison qualification is encoded by this local choice. The source pins are in `tools/map518-npc-source/source-pins.json` (jian2Code revision 28a9d045635b830e32b03ef55364de13c1c4f6d8).

The follow-up source search checked the complete cached jian2Code tree (2037 entries) and jianxia2 Scripts subtree (1469 entries), plus current pinned root trees of jianxia2 and jx2Res. jianxia2 is a Unity project; jx2Res contains install_time_pack and vn.adnx.jx2. Names such as LoginServer/CenterServer in client source are not evidence of authoritative server dispatch. The larger cached jianxia2 recursive tree is truncated and is not evidence of exhaustive absence. No matching mobile server 241/240 prison implementation has been recovered. The GS prison Lua remains a separate namespace and is not used here.

## Executable safety subset

`shared/New_MobilePanelSelection.cs` is an explicitly NEW, single-threaded local UI precondition, not a recovered server rule. It binds an opaque snapshot token to the caller's NPC instance handle and received button count. Replacement invalidates previous snapshots; selection rejects wrong NPC, stale token, negative/out-of-range ordinals and double consumption. Invalid replacement also retires the old state. A 256-button cap is a new local defensive bound, not an original protocol limit.

It returns only the received ordinal. It sends no packet, creates no menu, handles no money or PK, grants no map access, and does not attach to Main or Host. Callers must explicitly invalidate on close, reset, disconnection or map/NPC change. No automatic timeout, transport security, session authentication or authoritative server validation is claimed. Runtime handles are opaque; tests use numeric fixtures, not a recovered Guid/spawn-ID equivalence.

## Tests and integration limits

The small test compiles the actual pinned `NpcPanelCache.cs` unchanged, with explicit test-only network/component stubs that record method arguments. It proves list order and reply argument behavior, not actual packet bytes or a live network. It also tests new guard boundaries, replacement, invalidation and all 256 permitted ordinals. Original `NpcMainWindow` is read as source evidence, not executed in this fixture.

A real integration still needs the authoritative mobile handler, NPC instance binding, lifecycle invalidations, server-side choice ownership/eligibility checks and reply outcome semantics. This helper alone cannot make travel safe or available. Existing 518 admission/availability remains disabled; no engine or visual test is claimed.

Validation: 276 checks passed, 0 warnings and 0 errors, 2.76 seconds under the unchanged guard (no protection trigger).
