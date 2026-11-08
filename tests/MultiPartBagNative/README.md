# Isolated native source-bag interaction probe

This is a new opt-in component test, not a retry/narrowing of a protected full-scene
run. It builds the actual UI/SourcePrefab/client code and uses the original complete
LegacyRoleBagForm data and exact project fonts/textures. The running UI assembly's
MVID is checked against its freshly built PE; prepare.py records source, dependency
and asset hashes. No fake SourcePrefab, client state or authoritative Store is used.

A separate small .NET fixture reuses the actual Store, WorldSave, independent schema15
character factory, real directory authentication/selection and map journal/core. It
performs a trusted test-only weapon grant, then serves the real selected Join and
movement TCP adapter. The current probe sends actual Authenticate and Select frames to the explicit
NewMultiPartLobbySelection component, which invokes the real Directory and creates
the same-stream authorization. No selection-receipt bootstrap remains. A public
fixture-only credential is used solely for a fresh disposable test directory;
no user credential is read or printed. The port file contains only public port
and session-policy identity. This does not activate the default Host or NPC grants.

The Godot probe opens the original bag, checks actual native labels and enabled
controls, and sends mouse motion/press/release events at measured native button
rectangles. It prepares/equips, prepares/then closes to cancel, then prepares and
confirms unequip. The server must observe exactly two movement receipts for one
instance and reopen the final bag state from durable storage.

All execution uses the existing runtime.lock and the unchanged backpack guard
120s/group1024/process768MiB. Build and runtime children are in that guard's scope.
It uses only headless Godot and supported per-process XDG directories; no Xorg,
system settings, user desktop, full Client/Host build or existing save is used.
Native control input/layout checks are not a pixel/screenshot/visual acceptance claim.

Prepare: python3 tests/MultiPartBagNative/prepare.py <fresh-stage> <validated-client-root>
Run under the original lock/guard: bash tests/MultiPartBagNative/run.sh
<repository> <stage> <baseline-config-repository> <real-maps-directory> <host-dependencies>

No default entry is enabled. Results must be recorded only after the actual run.

## Recorded result

Passed19 native checks plus2 actual server/cold-reopen checks. Godot processed actual
mouse motion/down/up events at native control centers: equip, confirm, prepare
unequip then close/cancel, reopen and confirmed unequip. The exact source prefab
loaded, instance text matched server state, controls stayed within the1280x720
viewport, and disabled actions remained disabled. Native log has no ERROR/WARNING.

Unchanged guard: exit0, bounded_failure=null,10.78s, group905544/process530048KiB peaks.
Both source builds completed with0 warnings/errors. An initial probe compile failed
on the ambiguous Godot.Environment/System.Environment name before the engine ran;
qualifying System.Environment fixed it. No runtime/resource denial was retried.
See evidence.json, native-passed.txt and server-passed.txt. The full279-check console
suite was previously passed; this invocation ran only the new native fixture.

The optional view is now native-control tested, but no screenshot/pixel appearance
or default gameplay entry activation is claimed. Branch
 dot/multipart-native-bag-probe-20261108 depends on source UI50442e233.

## Optional client entry

`NewMultiPartBagEntry` is explicitly mounted by a caller only after successful
schema15 Join, on the Godot main thread and in the scene tree. Call `Bind(joined)`
once. It creates the visible entry button and handles unmodified, non-repeating
B key events outside text inputs. The bag starts closed. A retired/resync session
cannot reopen the bag. Removing the entry closes its panel but does not take
ownership of the client's stream or install another reader.

This component is not attached to the default lobby or GameUi. The normal lobby
still needs explicit schema negotiation and lifecycle integration before opting
in. The native probe mounts the production entry after the genuine selected Join,
then uses mouse input to open and B to reopen, and checks stale-session rejection.

The entry probe explicitly sets and asserts a 1280×720 logical viewport. Headless
Godot otherwise supplied a 64×64 dummy window despite the project window settings;
that made the new corner entry button's center unreachable in the initial probe.
Earlier bag-only native checks did not establish normal-resolution layout. This
probe still establishes native geometry/input behavior, not rendered pixels.

## Unified state over the single connection reader

The current native probe uses actual GameConnection.ConnectAsync and its sole
ReadLoop. The normal ConnectionReceiveDispatcher drains packets on the Godot
thread into NewMultiPartConnectionDispatch. JoinDispatchedAsync then creates the
same NewMultiPartSelectedClient consumed by the existing bag controller/view.
Neither the state client nor the bag starts a second stream reader. Client
retirement disposes its adapter but does not close a replacement connection.

Both transport entries use the same Join/root/item/receipt validation and
prepare/confirm/cancel state transitions. The legacy explicit Stream entry is
retained for exclusive-reader callers and passed all 279 prior Store/client
checks after this refactor. Never use that entry on GameConnection's stream.
The single-reader probe now passes 34 native checks and two actual Store/cold-open
checks. A separate actual loopback component checks an explicit OutcomeUnknown
reply remains unknown after the dispatcher becomes terminal (30 total checks).

An initial probe attempted the next click while cancellation was still in flight:
the real UI correctly kept it disabled. The probe now awaits that server response
before its next action. No guard limits or authorization gates changed.

Normal lobby handoff/Main registration is still not automatic. The subsequent authenticated-selection stage below removes the test-only
selection bootstrap and exercises the real Directory over TCP.


## Actual authenticated selection stage

The production `NewMultiPartLobbySelection.AcceptAsync` is an explicit, bounded,
schema15 directory entry. It decodes the existing lobby protocol, checks
strict request sequence/session/directory scope, authenticates through the real
Directory, and opens the real selected root before issuing an unforgeable
same-stream SelectionAuthorization. A weak one-shot stream claim prevents two
lobby readers. The returned selection owns the root lifetime; the caller then
supplies its authenticated map lifecycle to the existing equipment route.

The current native probe now uses real lobby WireClient Authenticate/Select and
JoinLobbyDispatchedAsync on its single GameConnection reader. The current client begins with an empty real directory and requests a named
character through the bounded gateway before selection. The server's trusted test-only weapon grant remains explicit
and is not exposed as a player request or claimed to be an original NPC reward.

35 native checks and 6 service checks pass, including pre-auth List rejection,
wrong credential rejection, second-reader rejection, real authentication/selection,
two atomic moves preserving one instance, and actual cold Store reopening.
Both changed source closures compiled with zero warnings/errors. First attempt
missed the test file's System.Text.Json import and stopped at compile time; the
import was fixed and the unchanged guard run passed (17.3 seconds).

Selection-retirement recovery, ordinary default Host startup, ordinary
GameUi mounting, and schema16 are intentionally not enabled here. Unsupported
recovery authentication is rejected without fabricating a retirement proof;
creation is now enabled only after the expected-factory check below. The gateway only accepts actual schema15
roots; old saves are not migrated or rewritten into a different profile.


## Creation and outcome follow-up

The gateway now requires an actual NewMultiPartCharacterWorldRootFactory and
checks the Directory's immutable factory identity before reading any request.
Only this exact schema15 creation policy is available; schema14/16 factories
cannot use it. Two internal Directory properties expose only that identity and
its existing write-fault latch, under its original lock; persistence is unchanged.

Create uses the actual PrepareCreate/ConfirmCreate transaction. A committed
operation owns its original name/career: an exact repeat returns the original
receipt even with the old request revision; changed payload is rejected. Outcome
queries use the actual Directory outcome. Confirm failure reports outcome_unknown,
stops the session, and a faulted Directory cannot serve another request until a
cold reopen. Pending remains pending, not a success or proof of rollback.

The native probe exercises the actual client's creation adapter/codec from an
empty directory, then real selection and the existing mouse-driven equipment UI.
It does not claim mouse testing of the separate character-creation window.
36 native checks and 13 service checks pass. Additional actual TCP/Directory tests
cover career3 rejection for schema15, exact-operation idempotence, altered payload
rejection, outcome/cold-open agreement, and an injected post-root/pre-receipt fault.
Two preflight checks use an unread empty stream solely to prove factory mismatch
and a known fault latch reject before reading; authority/creation tests use TCP.

Schema16 coordination remains separate: NPC's fixed f6cb9d6f6 root transactions
have no new Factory/SessionIdentity/Host registration yet. This gateway does not
relax schema15 to accept them. Shared Store files were not modified in this slice.
Default startup and selection-retirement recovery remain unchanged/unavailable.
