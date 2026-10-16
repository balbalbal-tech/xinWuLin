# NEW resume ticket ownership

Scope: the reconstruction's JSON account/session protocol (AuthResume 1003), not the GS account identity protocol.

A valid resume previously copied the same ticket hash onto another peer without removing the old peer's authentication. A subsequent Logout from that replaced peer revoked the shared ticket. Character selection itself was serialized by the host gate, but the old authenticated peer could select again.

The candidate validates the ticket before changing anything, retires the requesting peer's prior selection, then under the existing host gate retires every other peer authenticated with that exact ticket. It clears the replaced peer's account, token reference and reply cache, and queues one session_replaced result. The same ticket is retained by the new peer. Other tickets for the same account are unaffected. Invalid resumes do not transfer ownership.

A peer-local reply generation is captured in every queued outbound frame and checked at the existing actual-write gate. Transfer invalidates earlier ordinary replies, including connection-only replies; recovery-safe and travel-terminal-safe frames retain their existing special gates. Bytes whose socket write already started cannot be recalled. Actor publication retains its existing exact selection/ticket authority checks.

This does not rotate tickets. A holder of a still-valid ticket can explicitly resume again and take ownership. It is not a token-theft defense. Explicit Logout by the current owner still revokes that ticket; Logout by a replaced peer no longer possesses the token reference.

## Focused validation

The fixture uses real overlapping loopback TCP peers, real registration/character creation and original finite mobile admission. Its baseline mode runs the official preimage and checks that old-peer Logout invalidates the fresh resumed session. The candidate mode checks invalid resume preservation, retired old lease, denied unauthenticated reselect, harmless old Logout, independent same-account tickets, current Logout revocation, and a single replacement notification. A real writer barrier holds an old Pong before write; transfer must discard it before the newer old-peer response. There is no fabricated Player owner or reflection-based state mutation.

Driver 68867 ran both relevant stages successfully: official baseline 8 checks and fixed 20 checks, each with Debug 0 warnings / 0 errors and natural process exit 0. The shared shell then reached the separate client reconnect fixture, whose compilation failed on four ushort `Contains` calls; the overall driver exited 1. That unrelated third stage is explicitly not claimed as passed. Driver 28356 had earlier stopped at a fixture Packet type ambiguity, since corrected.

The test build tree was the previously tested mobile-npc-disabled-diagnostic Host tree, augmented with official a31 client networking inputs and the separate reconnect candidate. It is not represented as a complete checkout of current main. The only production file in this batch was read from fixed official a31ee350f8a7b37140349364cdfbab061e316aa0. Exact official before SHA256 21b7d0a4e390a0c7a37f7613499d8ffe38c6202b6f0d17c3902c107cd432122f; tested after SHA256 23f57abadab2ec56186aa9869cb85c53f34fb91e2a9d9a26358ae14977521b91. The fixture includes existing client source via its test project but drives raw TCP directly; no reconnect UI state is used to manufacture the server result.

Publication formatting correction: apply_patch had appended one extra EOF LF to the downloaded preimage. The exact official preimage is restored, and the candidate removes the same final extra LF. Published after SHA256 3eee28c2d5b16cc99ac9c1d46c03bac64a2915c2cfb9f2e9a546f4f92f9d3c59. The already tested after-image differs only by that terminal LF; these final formatting bytes are not claimed to have been recompiled. No code token or behavior changed.
