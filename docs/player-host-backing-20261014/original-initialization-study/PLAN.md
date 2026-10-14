# Real Host Player initialization: minimum address and identity connection

2026-10-14. Read-only source investigation and proposal. No Host/code/store changes,
SDK invocation, original-GS execution or Git writes. New files contain this report
and static evidence only. Inputs are pinned in INPUTS.json; SOURCE_PINS.json binds
12 instruction-contiguous windows (2,163 bytes) to the fixed GS ELF. Prior frozen
checker candidate remains unchanged. Original nearest dynsym names are not used as
names for unexported functions.

## Result

The current metric registry already owns suitable real managed Player and NPC
lifetimes. The shortest path is to extend that existing ownership boundary with
canonical, knownness-preserving Player storage and a separate, generation-bound
connection registration. It does not require another independent wrapper or a new
HP timer. It does require explicit NEW integration policy: current selection is
not original Player construction, native link attachment, task load completion or
arrival at the checker. Those claims remain separate.

Current useful facts are exact, not inferred defaults:

- Entry.Player is the actual private Player object stored in players[PlayerSlot].
  Entry.Root is the actual constructed NPC stored in rootSlots[1]. Resolve checks
  these references, handle identity, SlotGeneration and Region.Member. Retire
  invalidates registration before unlink/dispose. Inspect exposes opaque diagnostic
  object identity, not native pointers or writable backing.
- P+178 must contain the actual NPC pool index, presently Root.CurrentIndexAt0c=1.
  It is not character ID, SourceId, Player pool index, peer ID or ObjGuid. The global
  NPC pool table must resolve that same index to that same root lifetime.
- N+13c already holds the actual Player pool index written by unpublished NPC
  initialization and reconciled with players[index]. Metric uses slot1/count2;
  idle uses slot0/count1. A real source-backed Player must distinguish these.
- P+2fc has no current backing. Peer.Id is a monotonically increasing signed64
  transport identity; input.PeerId is merely its invariant string representation.
  The fixture's checked(int) conversion is not a production link registration.
- The current Player.Active=1 is an explicit heartbeat projection. Original P+0c
  is assigned the pool index. Metric slot1 happens to agree; idle slot0 does not.
  Do not overwrite/alias P+0c with Active or promote that coincidence to proof.

## Source allocation and initialization order

### Storage construction is a pool event

4bbbaa allocates an array block and calls 4d9010 at4bbc36 for each element.
4bbc3b advances by **0x92e90**, with matching destructor-unwind stride. The allocation
arithmetic is consistent with that stride. This proves the inspected pool-array
stride, not that every represented byte has a known value, nor that every login
constructs a new Player. Reserve a disjoint address extent covering the actual
Player projection; 0x92e90 is a source-backed conservative choice for this known
array layout. Do not reuse the callback-only0x87320 extent as whole-Player proof.

Within constructor4d9010, earlier evidence already establishes:

1. 4d914c constructs the checker atP+5cf0; its data owner starts0.
2. 4d91a6 constructs local queueP+5f70, then4d91b8 its separate nodeP+5fa0.
3. 4d9224 constructs taskM=P+68f8 with owner0;4d9236 constructs save memberP+47120
   with timer0/owner0.
4. 4d948f writes P+178=0 and4d949d writes P+180=0. Both are repeated at4d976a and
   4d9778. These are reached scalar stores, not permission to zero the whole object.
5. 4d9512 separately binds task ownerP;4d964d sets counterP+8731c=-1.
6. 4d9a78 sets P+2fc=-1. Numerous intervening member calls remain mandatory for a
   claim of complete native construction. The existing recovered construction
   prefix cannot be declared complete by directly jumping to its later stores.

### Acquisition and NPC association are later events

Complete function4cb2f2..4cb5e9 shows:

1. 4cb325 acquires a Player index and pointer from the global Player pool. Failure
   returns without the later work.
2. 4cb372 calls Player reset4dacd6. Within that reset,4daf8a binds the save member
   (owner first, then fresh global-frame timer), and4dafa4 resets/binds checkerP
   at slot0. Neither call proves constructor execution on this acquisition; the
   checker reset is separate from counter initialization.
3. 4cb383 calls4dcf06 with the acquired Player index. That complete49-byte leaf
   writes **P+0c, P+5f60, P+5fb8**, in that order. Do not implement only Active.
4. The function stores the supplied16-byte identity atP+188/P+190, then obtains
   an NPC through4ca9f6 at4cb3f0. This NPC allocator has additional behavior; no
   claim is made that current mobile root construction runs all of it.
5. After nonnull NPC,4cb41b copies its identity to the Player;4cb44d writes the
   Player index to N+13c;4cb45d reads N+0c and4cb462 writes that index to P+178;
   4cb470 writes the NPC pointer to P+180. It subsequently sets NPC flag0x200 and
   further fields. Do not reorder owner reset after NPC association and call that
   a recovered full initializer.
6. Failure after acquisition reaches cleanup4db5de before Player pool release.
   Separate cleanup stores clear P+178/P+180 at4db90e/4db91c and set link=-1 at
   4dbd18. Cleanup also resets the counter earlier at4db6e4. Managed retirement
   guards are not proof that all these native cleanup services executed.

## Actual source link attachment versus the Host adapter

The complete function6487b8..6488d0 admits a supplied unsigned link only when it is
<=0x707 (1800 values, including0). It traverses existing Players. A candidate must
have currentP+2fc=-1, a nonzero16-byte identity atP+188, and identity equality with
the supplied16 bytes. Only then648880 writes the supplied link and64888d writes
another supplied DWORD toP+304. Its direct inspected caller67b924 calls it at67b967.
The input tuple semantics and broader original connection protocol are not recovered
by this study. A separate writer67d60a follows Player allocation in67d52c, with a
literal identity and different caller arguments; it does not license treating all
link writes as the same authenticated path.

The current Host authenticates accounts and exact selected character/Peer objects
through different managed machinery. It has no proved original16-byteP+188 identity.
The proposed bridge is therefore explicitly **NEW connection registration**, never
fake16-byte identity, a claimed successful6487b8 call, or unchecked narrowing of
Peer.Id. Parent-approved design constraints:

- Use a distinct1800-entry source-link domain0..1799. Player pool slot, NPC pool
  slot, source-link slot and signed64Peer.Id remain separate identifiers.
- Each allocated link entry carries the actual Peer object and Id, exact selection
  object/WholeSelectionEpoch, character generation, runtime handle/slot generation,
  Player lifetime/address generation and an independently nonreused registration
  generation. Source0 is a valid link, unlike invalid pool slot0 conventions.
- Register under the existing Host admission/retirement gate after authentication,
  exclusive selection and real runtime identity checks succeed. Only successful
  registration publishes the canonicalP+2fc value to the live raw-memory provider.
  Before then the live provider refuses that field; constructor's known-1 store
  remains a distinct source fact, not a grant of live readable connection state.
- The routing boundary belongs to that Player/registration lifetime. Every send
  compares sender identity, link and captured registration/selection/Player
  generations against the current entry before invoking SendMobile with the same
  existing selection/map/actor-creation egress guards. A link-only lookup is unsafe.
- Retire the old registration and checker binding before unlinking pools or
  releasing/disposal. A recycled numeric link receives a new registration generation.
  An old callback/envelope must fail even if its number now names a new Peer. Do not
  use currentPeerByLink to upgrade an old source send into the new session.
- The link-domain allocation limit is a declared NEW bridge policy aligned with
  the inspected source domain, not a claim to reproduce original socket admission.
  Fail before partial publication if all1800 slots are occupied. Same-Peer reselection
  also changes generation and revokes the old envelope.

## Minimum actual Host change boundary, combined with fresh Task3097

This is the recommended next implementation batch; this study implements none of it.

1. Extend NewMobileRuntimeRegistry's existing private Player/Entry ownership,
   rather than create a parallel fixture Player. Register a nonzero opaque P for
   the exact object and lifetime, plus the existing root's opaque N and real pool
   tables/counts. Reserve disjoint extents independently of SourceId/PeerId/GUID.
   Topology's existing NEW token is not by itself a whole-Player address allocation.
   Root and Player mutation/reads stay under the current serialized admission owner.
2. Own one canonical finite Player store with per-byte/field knownness. Install
   only proven reached stores or explicitly identified NEW admission facts. Keep
   P+0c/5f60/5fb8 as the actual Player pool index, P+178 as the exact current NPC index,
   P+180 as its registered address, and P+2fc behind successful link registration.
   The same store must serve the existing business/prechecker/tail/checker providers,
   including Write64; never build a second cache dictionary as authority.
3. The owner may compose already recovered task construction, callback queues,
   member operations, counter stores and the frozen checker binding. Keep constructor,
   task-owner bind4d9512, save-member bind4daf8a, checker-owner reset4dafa4 and full
   loaded-state processing as distinct events. A NEW bounded creation policy may
   deliberately invoke recovered components, but must label that business-to-source
   mapping NEW and must not call unfinished full constructors/reset providers successful.
4. Follow fresh-player-task3097-plan/PLAN.md for persistence: fresh-v2 alone captures
   a real constructed TaskStorage value3097=0 into the existing Tasks map with separate
   coverage provenance and the existing atomic durable fence. Old missing keys stay
   unknown. A transaction-owned task object can establish that saved scalar's origin;
   it does not become a selected runtime's live child merely because both are called
   Player. If the transaction object is not retained, future runtime state needs a
   distinct explicit restoration policy and its own actual task child. Do not replay
   fresh construction as if it loaded an existing character's table.
5. At selected runtime initialization, one actual Recovered_PlayerTaskStorage at
   M=P+68f8 must be shared by all live task/business facades. Its owner must bind to
   the same P at the represented owner-bind event. The fresh-v2 saved scalar is
   evidence for that key only, not a completed task load. Keep the7e68d0→mandatory
   7e692e→4e7732 gate unavailable until supplied. No missing config/mission/script
   provider returns success merely because3097 is known.
6. Only after a truthful task-derived/explicitly bounded initialization event may
   the already implemented66-byte setter write P+92978 and N+19d8. The containing
   4e7c9c wrapper still includes task effects and native34/type71 sending; invoking
   the small setter alone must not claim this wrapper or loading completed.
7. Publish the runtime only after its mandatory owned registrations are valid;
   keep actual Player Visit/checker scheduling disabled until real Region membership,
   saved per-RegionT, prefix/callback providers and complete reached packet groups
   are supported. Prepared identity/backing is a useful actual Host improvement even
   while that later gate remains closed. Failed preparation retires only its own
   registrations and must not leak a live Player, task provenance or outgoing packet.

The minimum source edit boundary is the existing runtime registry/contracts, the
Host's selection/retirement and sender-registration integration, and the fresh-v2
creation/schema/receipt/validation files listed in the parallel plan. Reuse current
PlayerTaskStateBinding, PlayerCallbackBinding, PlayerLifetime, PlayerBusinessMemory
and the frozen PlayerCheckerBinding. No extra packet opcode, independent wrapper,
fixture timer, old-save migration or combat change is part of this proposal.

## Remaining gates and acceptance tests

Known identity mapping does not settle all initializer fields, callback/list state,
mission/config/date/script providers, task load completion, native type71 mobile
projection, other checker groups or Region traversal. No flags/unknown NPC19d8,
unsupported Player offset, or missing external callback may default to0/success.

Before any live networking claim, the next batch should demonstrate:

- Registry P/N identity and pool reciprocity; distinct SourceId, pool slots, link
  slots, Peer.Id and GUID; Metric pool-index1 and explicit refusal/correct policy for
  idle slot0 rather than inheritedActive=1.
- P+0c/5f60/5fb8/P+178/P+180 canonical readback; unknown reads fail; original load
  order preserved, including fresh repeated pool/index reads.
- Task owner0 after construction, later sameP owner bind; checker owner0 followed
  by separately supplied reset toP/slot0; counter event independent. No forced slot1.
- Link0 validity,1799 validity,1800 capacity refusal, longPeer.Id without truncation,
  failed registration leavesP+2fc unavailable, and no GUID/Peer-derived addresses.
- Disconnect, same-Peer reselection, slot reuse and same-numeric-link newPeer all
  reject old send capabilities before enqueue; exact outgoing map/creation ticket
  still required. Read-side and write-side lifecycle guards are both exercised.
- Fresh-v2 scalar origin/durable receipt and old-v1 unknownness as specified by the
  parallel plan; recreation/reload does not inherit a stale task/checker binding.
- Any claimed native initializer completion has every required earlier call; a
  bounded NEW initializer reports its own scope instead. Backing-only tests never
  count as real Player scheduling or successful mobile HP publication.
