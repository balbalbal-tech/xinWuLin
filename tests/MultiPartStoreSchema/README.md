# Real Store multi-part profile bootstrap (schema15)

This slice changes the actual FreshCombatQuestStore, not a shadow writer or a
mock Store. New server-only CreateMultiPartEquipmentGeneric/OpenMultiPartEquipmentGeneric
entrypoints select NEW-all31-multipart-equipment-bootstrap-fresh-v1 / schema15.
Creation requires a new empty directory and the existing trusted ordinary creation
policy/deployment. Existing OS lease, durable snapshot/commit publication, complete
aggregate decoding, owner lease/CAS checks, commit-chain and recovery machinery are
unchanged. Existing profiles12/13/14 keep their selectors and omit the new nullable
partition completely. Cross-profile opens and implicit migration are rejected.

## Explicit second step: source-bound issuance

Fresh stores still start with partition version1/revision0, empty arrays and no
instance. The server-only ClaimMultiPartTrainingWeapon method explicitly advances
to version2/revision1. It issues exactly one training weapon through the real
NewOwnedTrainingWeaponPolicy (original weapon tuple0/5/29, pinned source row and
reconstructed stats), registers the full 64-hex-character ID at bag:0 and records
an owner/root-bound receipt. Its NEW claim policy is distinct from legacy training
inventory/effect rules. This is a temporary once-per-character grant rule, not an
original GS reward claim. No arbitrary item or location can be supplied by callers.

Authenticated lease, live-player and expected-root checks run under the actual
Store lock. Retired leases, stale roots, invalid/replayed IDs and second grants fail.
The durable commit changes only the independent partition and Store revision;
legacy inventory and training equipment remain untouched. History validation
requires exact empty genesis, the authorized source-bound claim/movement transitions, or exact
partition preservation. Reopening verifies original source instance integrity and
location/identity conservation. Existing version1 files open without being rewritten;
only the explicit claim advances them. This is not a general multi-slot system.

No top-level protocol/UI caller is added. A future Host route must separately validate reward
or NPC capability before invoking the claim method. Combat effects, general inventory spending/trade and arbitrary multi-item issuance
remain unimplemented. The earlier candidate location planner is not connected to Store.

## Version3: authoritative bounded equip/unequip

EquipMultiPartTrainingWeapon/UnequipMultiPartTrainingWeapon now execute inside the
real Store lock and commit path. They require the exact issued 64-hex instance ID,
generation, authenticated live lease and current root. They move only that same
weapon between bag:0 and worn:2, append a unique root-bound operation receipt, and
preserve the claim, source-generated instance and all unrelated aggregate fields.
Partition version3 is reached only through an explicit move; v1/v2 retain their
existing shape and bytes. Duplicate operations, double equip/unequip, stale roots
and wrong identities/generations reject. Move budget is4096, with no pruning.

Slot2 is grounded in the previously pinned original equip_shop Lua mapping:
weapon detail5 maps to equipment position2 (script lines40–65, get_equip_pos201–205;
SHA256 22bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195).
This is a NEW live-owner training-only admission rule, not a claim to implement all
original level/faction/body qualification semantics. Source identity and generated
stats are revalidated by NewOwnedTrainingWeaponPolicy. No arbitrary slot argument
or second item is accepted, so this is NOT yet general multi-slot swapping.

## Service entry: prepared movement capabilities

The real Host source MultiPartEquipmentService now provides Prepare/Confirm/Cancel
entrypoints for the new profile, compiled together with the real Store in this test.
It takes the caller's authenticated Store lease and host synchronization lock, checks
session liveness, character/connection scope, request sequence, expected root and
exact instance/generation, and creates a server-captured ten-second one-use ticket.
Confirm accepts only a ticket, never replacement action/identity/root. It consumes
the pending ticket before validation, rechecks the current root and expiry, and
invokes the authoritative Store command with the original lease. Store performs its
own final lease/CAS checks. Preparing/cancelling causes no durable mutation. No
reward claim method is exposed by this service; NPC permission cannot be bypassed.

This is an actual compiled and invoked service component, NOT an installed wire
route. Existing NewTrainingEquipmentSession remains schema14-only and unchanged.
Shared wire encoding and an explicit WorldSave selector are now implemented below.
Top-level TCP registration, NPC reward capabilities and UI remain future integration.
Tests use a controlled clock and explicit session-active callback, not a mock Store;
production wiring must supply the real connection lifecycle and shared host lock.

## Shared request codec (not an installed route)

shared/New_MultiPartEquipmentProtocol.cs defines a distinct version1 mode for
schema15 Prepare/Confirm/Cancel. It deliberately declares no TCP opcode, does not
reuse schema14 opcode63065, and has no Claim command or client-supplied owner.
Transport wiring must select the service from an authenticated connection, never
from client identity fields. State discovery, default startup wiring and top-level routing remain unimplemented.

The canonical JSON encoder/decoder limits requests to768 bytes and requires all
fields. Prepare accepts only Equip/Unequip with expected root, full lowercase
64-hex instance identity and positive generation. Confirm accepts only a ticket;
Cancel carries no action/root/instance/ticket. Version/mode/enum validation, numeric
strictness and exact canonical re-encoding reject duplicate, unknown, missing,
case-aliased, reordered or extra data rather than assigning ambiguous meaning.
Clients must use the shared encoder, not pretty-printed or reordered JSON.

The isolated test compiles this actual shared source and actual service source,
round-trips all request variants, rejects malformed/ambiguous inputs, then decodes
a request and invokes the real service and Store, including durable cold reopen.
The earlier typed mapping remains tested. HandleFrame now provides the actual service
byte boundary below; this is still NOT a top-level TCP dispatcher or network test.

## Strict replies and actual byte-facing service entry

New_MultiPartEquipmentReply provides canonical replies bounded to1024 bytes, with
five closed codes: Prepared, Committed, Cancelled, Rejected and OutcomeUnknown.
Only Prepared carries a nonempty ticket and exact10000ms lifetime. Prepared and
Committed require a strict state view with current root hash/revision, full instance,
generation, bounded location and latest receipt hash. Other replies contain no
state, ticket or lifetime. Unknown/missing/duplicate fields and noncanonical input
reject just as in the request codec.

MultiPartEquipmentService.HandleFrame is now actual production source that decodes
a frame, invokes the existing prepared service under the shared host lock, and
encodes the resulting reply. Cancel also checks session activity and request sequence.
Malformed input throws before dispatch, rather than reflecting untrusted request IDs.
Expected denials carry no raw exception text or state. A faulted Store, or failure
after a successful commit while producing its reply, returns OutcomeUnknown and
closes the service. It must not retry or claim the transaction did not happen.

The test performs encoded Prepare→decoded Prepared→encoded Confirm→decoded Committed
against the real Store; tests replay, cancellation and strict reply validation. A
real AfterCommitPublish fault verifies OutcomeUnknown, no retry, and cold reopening
the complete committed worn state. Top-level routing is still intentionally absent:
adding an opcode alone cannot safely select a schema15 owner, since current normal
character-directory/default startup pins schema14. The explicit WorldSave selector
implemented below still needs authenticated lifecycle wiring, not opcode reuse.

## Entered-map session factory and independent identity

MultiPartEquipmentSessionFactory is the trusted composition entry for schema15.
Its immutable SHA256 identity binds schema/profile, codec mode/version, claim/move
policy hashes and the exact-pose/one-map-entry lifecycle rule. It is not a password,
client authentication token or replacement for the outer WorldSave profile marker.

Create requires an already authenticated real AggregateLease and a real MapJournal.
The Store must affirm IsCurrentMapOwner after its actual combat genesis/resume commit;
a merely prepared journal, wrong profile, identity, live generation or dead context
cannot create a session. This factory never calls BindAuthenticatedOwner, generates
credentials, creates a save, changes schema14 or manufactures a journal.

The callback used by every service operation rechecks the real Store map owner,
connection activity, original map epoch/generation, trusted live character/alive
state, and exact live-position equality with the persisted position. Uncommitted
movement rejects; it does not silently checkpoint pose. Retiring the journal or
connection invalidates prepared capabilities. Travel/revive requires a freshly
created service after the new real entry, not adoption of the old service scope.

Tests create a genuine Store MapJournal and WorldCombatCore with the actual registry,
commit map genesis, then perform framed prepare/confirm against the factory-created
service. They reject pre-entry creation, legacy profile, wrong identity/generation,
dead live context, uncommitted movement and retired journal/connection; old bytes
and source identity remain unchanged. The geometry fixture only satisfies the
journal dependency; no attack, hit, AI, network listener or Host process runs.

An explicit WorldSave selector is implemented below, but character-directory/default
startup and TCP remain unchanged. This supplies a verified post-entry constructor,
not an end-to-end login flow or a usable player UI.

## Explicit real WorldSave selector

The actual NewConfiguredManualLevelWorldSave now accepts an internal explicit
multiPartEquipment selector on its normal-source constructor. It is mutually
exclusive with legacy training equipment/damage and requires the existing named
ordinary creation/deployment rules. Default callers still select12/13/14 exactly
as before. CareersV2 directory creation remains schema14-only; no directory default
or existing player root is silently redirected.

The new outer marker has its own schema15/profile and session identity wrapper.
Existing-root opens compare the exact marker before opening the aggregate. The
selector calls actual Create/OpenMultiPartEquipmentGeneric, preserving existing
filesystem/process leases, durability, token authorization and no-import handling.
No new login shortcut or protocol route is added. Fresh root creation uses existing
WorldSave credential generation; tests never read or print its credential files.

This validation compiles the actual modified WorldSave together with the unchanged
real NewOrdinaryCharacterDirectory and NewOrdinaryCharacterSelectionAuthorization
sources to close concrete-type dependencies. Only duplicate-overlay warning CS0436
is suppressed in this isolated test, not analyzers or resource controls. No stub
WorldSave, fake authentication type, source exclusion or complete Host build.

Tests load the real31-map catalog/navigation and source deployment, create/reopen
schema15, assert unauthorized state and bad-auth refusal without mutation, check
session-identity marker binding, reject cross-open of schema14/15, preserve legacy
root bytes after rejection, and reject conflicting selectors before root creation.
Actual authenticated map session tests remain covered separately in this same run.
The later slice below verifies real directory selection/authorization. Token-file login,
TCP routing and client UI are still not claimed.

## Opt-in independent character factory and real selection authorization

NewMultiPartCharacterWorldRootFactory implements the existing trusted root factory
interface for a NEW directory only. Its identity binds schema15/session identity,
creation domain, start map, catalog, quest deployment and source policies. It uses
the actual WorldSave selector and verifies empty multi-part genesis. Inspect/Open
require complete existing roots and exact source/profile/name/career identity.
It preserves the existing named career1/2 domain; it does not silently enable the
schema14 CareersV2 policy. The ordinary default factory remains unchanged.

The test now compiles both actual factory sources and uses the real directory's
Authenticate/PrepareCreate/ConfirmCreate/Select/OpenGameplay APIs. Selection alone
leaves WorldSave.OwnerLease null. The real one-use SelectionAuthorization rejects
wrong transport, selection ID and a management credential presented as a world
credential; only the exact transport/selection with empty token binds the lease.
Replay rejects. The test then commits actual map entry and creates the scoped
schema15 service, which performs a framed equipment move. Reopening the directory
preserves the owned character/equipment but requires fresh gameplay authorization.
Opening this directory through the legacy factory fails its distinct identity check.

All tests use fresh isolated directories and an ephemeral in-memory test management
credential. No existing account, world-token file or saved user's credential is read
or emitted. MemoryStream represents transport identity only, not a socket server.
Server bootstrap/lobby configuration is not switched to this factory, TCP Host mode
negotiation/routing and client UI are still absent, and Claim is seeded by trusted
test setup rather than pretending to implement NPC reward authorization.

## Selected-stream TCP frame adapter

MultiPartSelectedFrameRoute adds an opt-in per-stream adapter with dedicated
request63130/reply63131. Source search found neither opcode in the prior shared or
Host sources. It does not register them in NewConfiguredWorldHost or start a listener.
The caller supplies already-decoded negotiation/selection fields, the trusted
one-use selection authorization, real save, shared lock and map-entry callback.
Wrong mode/profile/inactive session reject before authorization. The existing
AuthorizeDirectorySelection binds to this exact stream before map entry is invoked;
the factory then demands actual committed map ownership and live-pose constraints.

ProcessNextAsync permits one reader, uses existing FrameCodec, accepts only the new
opcode, and sends strict service reply bytes. EOF, malformed input, I/O failure or
unknown transaction outcome closes this equipment route. A response-write failure
after commit is not proof of rollback; callers must reconcile persisted state, not
blindly retry. The caller retains transport and core/journal lifetime ownership.

A real loopback TCP test uses a server NetworkStream bound to actual directory
selection authorization, restores the real map journal/core, and exchanges prepared,
confirmed, replayed and retired-session requests. It rejects schema14 opcode aliasing
without writes and verifies directory cold reopen of the committed unequip result.
Wrong stream/mode cannot authorize or invoke map entry. An ephemeral port and a
15-second test cancellation bound are used; no existing Host or live service runs.

The following slice adds actual selected Join wire parsing. The full current lobby
is still not redirected: default Host/bootstrap/UI remain unchanged. Future embedding
must preserve the established lifecycle without another concurrent stream reader.

## Selected Join negotiation over the actual TCP stream

The optional lane now defines Join63128/JoinReply63129 with strict bounded canonical
request/reply codecs. The request carries only version, mode, session identity and
public selection ID; there is no password, access token, path or client character
selector. The ID is not a capability: AcceptSelectedAsync still requires the genuine
server SelectionAuthorization object previously issued for this exact stream/game.

AcceptSelectedAsync reads and validates negotiation before any authentication/entry.
A mismatched session identity or selection returns a state-free rejection without
map entry. Successful authorization precedes the real entry callback and factory.
The reply carries the actual committed owner/connection/map/epoch/root and an optional
owned equipment view, with matching nested root hashes. No fictional item is granted.
An exception after entry starts returns OutcomeUnknown, not a claim of rollback.
A failed response write is never followed by a second response attempt.

Actual loopback tests now send the Join bytes, reject bad identity/selection without
entry, validate the real selected/authorized/root snapshot, prepare and confirm a
move over the same stream, and reject another Join inside an established equipment
lane. Codec tests reject malformed, duplicate, unknown/credential fields, excess
size and mismatched nested roots. The supplied selection came from the real directory.

Existing NewOrdinaryCharacterLobbyHost and NewConfiguredWorldHost are NOT redirected:
this is an explicitly invoked selected-session lane, not activation of the normal
client lobby/Join flow. No default listener/configuration or UI has been changed.

## Opt-in actual client protocol component

client/Business/NewMultiPartSelectedClient.cs now implements selected Join and
Prepare/Confirm/Cancel using the shared FrameCodec and strict request/reply codecs.
It adopts Join state only when session identity and actual selected character match.
Each request is sequential and its reply must have the correct opcode/request ID.
Prepare must preserve the exact displayed root/item; Confirm must advance exactly
one Store revision while conserving instance/generation and moving to the intended
location. Only verified committed server state replaces presentation state.

The client does not grant, predict a successful move or retry. Prompt expiry is
locally enforced and still server-authoritative. Rejection clears trusted state and
requires resynchronization/rejoin. Uncertain confirmations and I/O failures close
the client; a sent Confirm failure marks OutcomeUnknown. Disposal cancels pending
I/O and prevents a late reply from repopulating state. The caller owns the stream.

Tests compile the actual client source (no Godot/UI stub) and connect it over real
loopback TCP to the selected Join adapter, real directory authentication/map entry
and Store. They cover adoption of server state, exclusion of parallel readers,
prepare without optimistic changes, committed unequip, cancellation, prompt expiry,
retired-session denial/resync and disposal. No existing client lobby or UI is wired
up and the complete Client project/Godot is not built or launched.

## Original bag interaction/controller slice

The optional NewMultiPartSourceBagView and NewMultiPartBagController now connect
this client protocol to a projection inside LegacyRoleBagForm. This test exercises
the actual controller over the real TCP/Store chain, including cancellation of late
preparation after panel close, stale button/view generations and confirmed moves.
See ../MultiPartBagUiCompile/README.md for the separate actual UI source compilation
and explicit remaining native-rendering/click/default-entry boundaries.

The real aggregate decoder still rejects duplicate JSON properties, unknown fields,
wrong schema/profile/marker identity and bad content hashes. Old profiles reject
even an explicit new partition field. A caller cannot pass a new partition into
public Store mutations. No existing save was overwritten or migrated.

## Actual validation

The test's Store project compiles every actual production Store source file and
its actual level-table resource into All31ManualLevelAggregate.dll, referencing
only the original project's existing dependency DLLs. The test process references
that newly built assembly and the existing Host dependency metadata; it does NOT
run the old Store implementation or rebuild/start the Host. No fake Store classes.

279 checks passed (including the original 271): real create/schema15; strict empty ownership; retired lease and
stale root rejection; real durable world update preserving partition; byte-identical
reopen; history verification; fresh-directory and cross-profile rejection; semantic
forgeries of instance/location/revision/version/missing partition or required revision/unknown or duplicate
field/wrong schema; original-DLL-produced schema13 fixture copied and opened without
migration; new builds creating/updating/reopening old12/13/14 without adding the new
field. Malformed recovery tests rehash only independent test copies' final aggregate
and commit so rejection reaches semantic validation, never edits a real player's save.

Additional checks cover real source-bound claim, lease/CAS/replay/once-only rejection,
old-profile refusal, full-ID/location conservation, unchanged unrelated partitions,
actual durable update and cold reopen, and semantic owner/source/location/duplicate
instance/rollback forgery rejection.

Movement checks exercise real equip→unequip→equip, wrong ID/generation, retired
lease/stale root/replay, unrelated world update preservation, byte-identical cold
reopen, semantic location/receipt/generation/missing-history forgery rejection.
All seven actual durable Store fault points are injected on isolated new saves:
prepublication recovers the whole old bag state; postpublication recovers the whole
new worn state. The faulted Store latches uncertainty and refuses another command.
Every recovery retains exactly one original instance and no legacy inventory delta.

Service checks cover read-only prepare, unknown action/wrong generation/root,
wrong or consumed ticket, exact expiry boundary, cancellation, intervening durable
commit, sequence replay, actual equip/unequip, confirmation replay, connection
retirement, final real Store lease recheck, dispose and cold-reopen conservation.

Original guard120s/group1024/process768MiB: exit0,bounded_failure=null,15.29s;
peak group733928/process554748KiB. Actual Store, WorldSave, directory/authorization,
root factories, service/map factory, TCP/Join, shared codecs and actual client protocol/
bag controller compiled; all279 checks passed. No protection triggered. No protection changed and no full Host/Client started.

Run: dotnet run --project tests/MultiPartStoreSchema/Test.csproj
-p:UseSharedCompilation=false -p:BuildInParallel=false
-p:HostAssemblyDirectory=<validated Host Release dependency directory>
-- <repository with current config> <nonexistent test directory> <isolated old13 fixture> <real maps directory>

Parent e70e56ccfdfdc24f5c773d08501dc0b300519f4b. No full Host/Client build, native UI,
TCP integration or legacy-player migration. Frozen candidates untouched.

Branch: dot/multipart-source-bag-ui-20261108, stacked on client protocol 638e413ab.
Full Host/Client build and native UI were not run. The dedicated loopback route was
verified; the existing complete player login/Host protocol was not.

Native follow-up: ../MultiPartBagNative now verifies the actual optional original bag
with Godot mouse events and a real directory/Store/TCP fixture (19 native +2 durable
checks). Its --native-bag-server test mode bypasses the console suite only to serve
that separate bounded fixture. No default entry or screenshot acceptance is claimed.
