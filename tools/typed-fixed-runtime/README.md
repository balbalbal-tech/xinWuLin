# Typed fixed NPC preallocation, not activation

This incremental prerequisite depends on the explicit SourceVisualPresentationKind contract.
It does not change the old dynamic plan or opcodes 2970/2971/2972, does not add a real mapping,
and does not add any NPC to a game map. It must not be reported as fixed-NPC world activation.

## Source and NEW representation

SourceFixedTemplate retains all 54 cells and nullable source Kind/HP/Level. Nonempty malformed
numeric cells fail; empty cells are unknown. Original GBK row bytes are hashed, map/table and
visual source pins match. Template lookup hashes must come from the validated GS catalog.
SourceTypedFixedPlan reads a pinned original region section and record ordinal, including its
name, coordinates, raw words and script bytes. The original region record identity is retained;
no dynamic sort/attempt, DAT anchor, fake UID or model identifier is invented.

NewFixedNoncombatPolicy requires an explicit profile, positive internal level/HP, an explicit
accepted source-kind set, and a reason. There is no default policy. Engine kind0 and disabled
HP recovery are NEW noncombat representation constraints, not source kind substitution.
Raw72/74/76 are retained but not interpreted as facing. Engine direction0 is temporary NEW.

SourceFixedAdmission requires FixedIdleOnly mapping, an accepted known source kind, explicit
supported cross-version projection and a navigation predicate before allocation. It keeps
projection and navigation hashes. A live caller must bind that predicate to those exact nav
bytes, just as the existing dynamic planner does. No diagnostic origin or map8 fallback exists.

SourceFixedRootLease creates the actual ordinary budget-pool membership and recovered fresh
root through existing NewSourceStationaryNpcRuntime, with exact UID/pool/FIFO/owner/position and
engine-value readback. This root has no damage, AI, death, drops or respawn APIs. The existing
SourceStationaryNativeSeed is used only as an engine carrier behind this NEW factory; its
source-named level/HP/kind fields are never presented as recovered fixed-NPC source facts.
Caller must reserve UID in the common runtime allocator and own/dispose this lease. Failure
uses existing native allocation cleanup; failed readback disposes the newly created runtime.

## Still required for production world integration

1. Compile all original fixed records into this typed plan, rather than SourceBoundTemplate's
   mandatory monster fields. Keep dynamic behavior and old plan hashes/version unchanged.
2. Add canonical fixed state/map entries and actual-world membership receipts, bounded by
   existing fixed-record capacity. Common UID reservations must include dynamic/retained entries.
3. Names come from each original fixed region record, never Sorts.First(dynamic template).
4. Use explicitly negotiated independent fixed/v2 origin identity packets. Never write a fixed
   origin into AttemptIdentitySha256. Source HP/level remain optional and hidden in the client.
5. Keep missing mapping, unsupported projection and policy absent cases blocked per record.

No dotnet, Godot or game acceptance was run. C# source remains subject to compilation and review.

## Position readback correction

The factory reconstructs native position from Inspect().PrivateShimLocation using checked
BaseX + (OffsetX >> 10) and BaseY + (OffsetY >> 10), and checks actual direction0. It does not
use inspection NativeX/NativeY constructor caches as position evidence. Overflow or mismatched
position/direction throws inside the existing failure-dispose boundary. No native execution
was performed. UID reservation, loaded-world membership and the exact navigation predicate
binding remain caller responsibilities and are not proved by this unpublished root lease.
