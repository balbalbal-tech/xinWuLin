# Schema15 startup and authenticated routing audit

Historical baseline audit: the later multipart-worldsave-selector slice now adds an
explicit internal schema15 WorldSave selector with real source-closure validation.
The baseline evidence below remains unchanged; directory defaults and TCP are still
not switched.

Status: **not activated**. This change is source evidence and a structural check,
not a playable feature, compiler pass, authentication proof or TCP test. The latest
implemented byte service remains b87768dbd. No runtime source or saved data changes.

## Why assigning an opcode is insufficient

1. New_ConfiguredManualLevelWorldSave's normal constructor selects only12/13/14.
   Its durable outer marker binds the profile/schema, quest deployment, creation
   identity, catalog/population/NPC inputs and policy. The named-careers creation
   policy explicitly requires trainingDamage. Adding only an aggregate selector
   would violate this outer identity, not safely migrate an existing character.
2. NewOrdinaryCharacterWorldRootFactory always passes trainingDamage:true. Its own
   identity pins the training equipment/damage protocols and its genesis requires
   the old Equipment partition. A new profile needs a separate factory/directory
   identity and fresh roots; replacing the current factory silently is prohibited.
3. A directory selection is not login. NewOrdinaryCharacterSelectionAuthorization
   is a one-use server object bound to exact WorldSave, transport, directory lease,
   selection ID, root hash and a15-second lifetime. It requires an empty access
   token. Direct-root authorization uses the existing fixed-time token comparison.
   A client cannot supply character IDs to construct an authenticated schema15 service.
4. WorldSave binds the opaque lease only after successful authorization and allocates
   connectionGeneration=stored+1. Host then enters the actual map/combat session;
   MapJournal commits the new generation. The equipment service must be constructed
   **after that successful entry**, not at save-open/login parse time. Its captured
   Store generation would otherwise become stale on entry.
5. Host negotiates equipment mode before authorization/entry writes. Its current
   equipment profile is exactly IsTrainingDamageProfile. Schema15 needs distinct
   opt-in negotiation and an unambiguous request/reply opcode allocation, with no
   alias of schema14's63065/63066. No new opcode is allocated in the candidate codec.
6. Existing equipment session validates live pose, map epoch, life sequence, root
   and connection, and Host handles retired frames, dead-player gates and stops on
   uncertain commits. The candidate service currently validates stored root/life,
   authenticated lease and a trusted active callback, not the complete live moving
   pose/roster. A production adapter must bind these real lifecycle checks, invalidate
   capabilities on travel/revive/disconnect and preserve no-write read/cancel semantics.

## Minimum safe staged implementation

A. Add an explicitly selected fresh-only schema15 WorldSave/factory identity while
   retaining every legacy identity byte. Test create/reopen, schema12/13/14 rejection
   and no token/lease reuse. Do not overwrite current character-directory saves.
B. Compile the real WorldSave and authentication closure, not a replacement type
   passed to old Host DLL methods. SelectionAuthorization takes the concrete
   WorldSave type, while INewCharacterRootSession.WorldSave and directory selection
   refer back to it. Overlaying only one file causes duplicate assembly type identity
   conflicts; expanding the real source closure is required. No fake auth class.
C. Extend explicit negotiation and create the service only after actual authenticated
   map entry. Supply the real host lock and current lease/connection/pose/life fence.
D. Register separate request/reply routing and retirement handling. Run actual framed
   transport tests for wrong mode/owner, old connection, stale pose/map epoch, death,
   replay, travel and uncertain publication; all must preserve Store authority.
E. Add read/state discovery and UI only after these pass. Existing candidate Claim
   stays server-only until genuine NPC proximity/generation/capability checks exist.

## Evidence and reproduction

Run `python3 tests/MultiPartRouteAudit/check.py <baseline-repository> <candidate-repository>`.
The committed evidence.json records SHA256 and size of seven exact source files and
16 structural assertions. The supplied source baseline was xinWuLin b40e2c878; the
candidate was b87768dbd. Assertions intentionally fail if upstream integration moves
these boundaries, requiring a fresh audit rather than treating old findings as fact.
Only small read-only Python work ran. No Host/Client compile, engine, network listener,
credential read, save creation, resource-limit change or protected-runtime retry.

Branch dot/multipart-route-audit-20261108 depends on dot/multipart-reply-service-20261108.
