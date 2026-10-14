# Owner HP wire admission server side

Author source complete; no SDK/build/test was run by this worker. Integrator owns all SDK and live tests. Base main6878b0d09b2ee02ed761c7eb71114d15914faf07; source tree provided by integrator, not replaced.

Owned edits: BusinessServer.MobileAttributeAdmission.cs (new), MobileBootstrap.cs, Jianxia2.BusinessHost.csproj, and exactly the Peer.Enqueue whitelist call in BusinessServer.cs; tests/MobileAttributeAdmissionServer/{csproj,Program.cs}. No other source edited.

Opt-in: MobileBootstrapOptions(..., EnableOwnerHpAdmission:true), only HeadlessFixture or GodotStaticBootstrap; rejects idle/metric/repeated mixing. Authentication runtime mode `new-mobile-owner-hp-fixture-v1`; startup log and internal status explicitly label server-only test data, no live Player/combat scheduling. Defaultfalse does not enable85. No C2S opcode, timer or persistence.

Internal seam: CaptureOwnerHpAdmission(uint characterId) returns opaque OwnerHpAdmissionEnvelope. RunOwnerHpAdmissionFixture(envelope,uint hp=75) consumes once, validates ready owner/peer/selection/ref identity under _gate and executes actual recovered checker. Same gate revalidation at synchronous SendMobile/Peer.Enqueue. Envelope reuse and stale ownership fail. Source native34 strict parsing requires one exact17B12/13 pair group, declared rawNpcId11223344 and sender600000; link must match explicitly bound peer. Only common nonnegative-int32→Hero85 index3 accepted. Queue normal return is not ACK.

Diagnostic snapshot records real final slot,count,cache,owned nativepacket and read/call trace even when a fixture's sender validation throws. Real slot1 uses every earlier/later reached read with explicit exact-width fixture known values; unknown read throws. Default entry is slot1/cacheHP100; supplied HP75. Native source numbers and zero test cache inputs are synthetic declared preconditions, not live Player fields. No relation invocation at this slot; empty relation arena is explicitly declared test state.

Server tests cover real RunOnce golden/native+85 bytes, fresh HP double reads, strict capacity, dirty preceding64 field blocking HP, unknown reads, route resolution order, sender normal0/negative/positive versus throw, high-bit rejection, malformed source packets and no Creature→Hero assignment. These are source files awaiting SDK execution. Total integration tests must additionally cover authentication/ready gate, stale envelopes, disconnect/reselect, default admission, socket writer/client apply and Godot evidence.

Known wire limitation:85 has no epoch. Current producer prevents stale sends using captured refs+same-gate ordered enqueue. It cannot identify an arbitrary old85 inserted after a new82 with same GUID. Peer.Enqueue can normally decline after its own latches/stop transition; normal source cleanup remains unchanged, and diagnostic completion makes no delivery claim.

Current production profile emits one hero82 per MobileSelection; it has no production83→same-selection hero82 path. Therefore the selection reference is also this profile's hero creation lifetime. Test-only reflection injecting83/82 may verify the client overlay but must not be used to assert the old server envelope becomes stale. Any future real same-selection recreation must add/validate a distinct source creation token before retaining this envelope API.
