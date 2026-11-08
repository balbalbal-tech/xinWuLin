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
The schema15 startup/WorldSave selection, top-level TCP opcode registration, shared
wire encoding, NPC reward capabilities and client UI remain future integration.
Tests use a controlled clock and explicit session-active callback, not a mock Store;
production wiring must supply the real connection lifecycle and shared host lock.

## Shared request codec (not an installed route)

shared/New_MultiPartEquipmentProtocol.cs defines a distinct version1 mode for
schema15 Prepare/Confirm/Cancel. It deliberately declares no TCP opcode, does not
reuse schema14 opcode63065, and has no Claim command or client-supplied owner.
Transport wiring must select the service from an authenticated connection, never
from client identity fields. State discovery, startup selection and top-level route registration remain unimplemented.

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
WorldSave/character-directory startup pins schema14. That integration requires an
explicit new profile selector and authenticated service lifecycle, not opcode reuse.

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

Formal WorldSave/character-directory profile selection and TCP negotiation/route
registration remain absent. This step supplies a verified post-entry constructor,
not an end-to-end login flow or a usable player UI.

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

191 checks passed (including the original 175): real create/schema15; strict empty ownership; retired lease and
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

Original guard120s/group1024/process768MiB: exit0,bounded_failure=null,9.53s;
peak group418884/process240148KiB. All actual Store sources plus actual Host service/
entered-map factory and shared codecs compiled and all191 checks passed in one run. No protection changed and no full Host/Client started.

Run: dotnet run --project tests/MultiPartStoreSchema/Test.csproj
-p:UseSharedCompilation=false -p:BuildInParallel=false
-p:HostAssemblyDirectory=<validated Host Release dependency directory>
-- <repository with current config> <nonexistent test directory> <isolated old13 fixture>

Parent e70e56ccfdfdc24f5c773d08501dc0b300519f4b. No full Host/Client build, native UI,
TCP integration or legacy-player migration. Frozen candidates untouched.

Branch: dot/multipart-entered-session-20261108, stacked on audit c60a5c20a and implementation b87768dbd.
Full Host/Client build, native UI and end-to-end player protocol were not run.
