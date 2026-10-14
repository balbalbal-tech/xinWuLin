# Explicit owner-HP fixture wire admission

This change is a NEW opt-in test profile. It is not a live Player state mapping,
combat implementation, saved HP update, original Player cadence or scheduler.
Both server and client must explicitly opt in. Defaultfalse retains all old
profile behavior. Authentication requires runtime mode
`new-mobile-owner-hp-fixture-v1`; it cannot silently join an ordinary profile.

Server setup: `MobileBootstrapOptions(..., EnableOwnerHpAdmission: true)` with
HeadlessFixture or GodotStaticBootstrap audience. The server-only internal
CaptureOwnerHpAdmission/RunOwnerHpAdmissionFixture seam supplies one explicit
checker opportunity. It is not called by a game opcode or timer. The dedicated
acceptance executable's --serve mode has an owned local file control directory,
solely to trigger that same seam while Godot uses the real socket. It is test
harness control, not a new game protocol. Startup logs and HUD state explicitly
say “HP同步测试数据 / fixture”, not real combat or saved progress.

Godot opts in with `--business-world-profile mobile-decompressed-bootstrap-v1
--mobile-owner-hp-fixture-v1`. Combining this with one-path/repeated movement is
rejected. No ordinary launcher default is changed. A production usable combat
profile remains out of scope.

## Source mechanism and wire

The supplied fixture uses actual unchanged Recovered_CheckerComposition.RunOnce,
shared448B checker, in-place slot1, original helper capacity/cache semantics,
original source self-route, drain and native0x34 builder. Known synthetic inputs
are explicit; unknown reads throw. The source sender packet must be exactly the
complete adjacent0x12/high and0x13/low group for the fixture rawNPC identity.
Extra groups, wrong route, wrong link/sender, or ambiguous high-bit HP fail.
Only the common nonnegative-int32 domain maps to mobile Hero property3.

The existing AttributeCodec is reused unchanged: Hero schema80 raw64 values,
10-byte mask, singleton masked85 index3,26B body/30B frame. Actual HeroCreateBody
and session ownership select schema; GUID TID11 is not cast to ObjectPropertyType.
The fixture initially has cache100 and default supplied HP75. These are test
preconditions, never the user's character HP or a newly recovered constructor.
Normal sender return preserves original count cleanup; enqueue is not a client
ACK. No retry/rollback is added.

## Client lifetime and notification

The raw64 MobileAttributeState stores an explicit local facade/connection/map/
creation envelope and schema. It preserves all raw bit patterns for its generic
schema-valid layer. The actual85 profile performs complete strict HP-only
admission before applying. Unknown object/field, trailing/malformed packet,
wrong schema or high-bit value is rejected. This strict all-input validation is
NEW managed safety, not native malformed-input partial-write equivalence.

Writes precede ascending1000+index notifications. A throwing notification retains
its committed prefix; later writes do not occur. Reentrant apply is rejected.
Retirement during notification prevents further writes. No transactional rollback
or equivalence to executing Unity multicast callbacks is claimed.

HP-only messages do not replace the immutable creation projection or reload the
model. A separate presentation snapshot reads current HP overlay and the original
known MaxHP. Existing label and bar consume those values. Display ratio clamps
HP/MaxHP to0..1, with no wire normalization or mutation of raw values.83,43,
leaving/reselection and disconnect retire overlays. An83→82 of the same GUID gets
a new creation reference and initial82 values. Existing movement-profile
recreation rejection remains unchanged.

## No wire epoch: precise limit

Mobile85 carries GUID/mask/values only. It cannot identify an adversarial old85
inserted after new82 of the same GUID. Server-side captured peer/selection,
same-gate validation and ordered enqueue prevent stale producer envelopes in
this bounded profile. There is exactly one production hero82 per selection;
there is no same-selection production hero recreation path. A future such path
must add a distinct captured creation token. Test-only reflection83/82 injection
verifies client retirement, not a nonexistent server replay detector.

## Verification status

See final build/run, wire trace, independent golden and Godot acceptance receipts.
Do not infer a runtime PASS from this source document. Headless Godot evidence
qualifies actual engine scene/model loading and label/bar property application;
it does not claim screenshot/pixel visual inspection or original Unity execution.

### Diagnostic attempts excluded from pass totals

The first semantic-control attempt stopped at a fixture readiness race before the
intended callback assertion. The fixture now waits, with a bounded timeout, for
both known initial objects; production behavior was unchanged. Only the final six
successful-build, intended-assertion failures count as killed controls.
The first Godot attempt lacked project.godot and did not run the acceptance scene;
only godot-final is final acceptance evidence. The additional legacy
MobileBootstrapHost regression was initially given the wrapped Godot projection
JSON instead of its flat test-projection.json. Source validation rejected that
wrong harness input before test assertions. The corrected harness uses the
unchanged official tests/MobileBootstrapHost/projection/test-projection.json
(blob 221988a21e51696ec658d681597042056db5069c). No production validation was relaxed.
