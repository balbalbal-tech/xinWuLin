# Player-root extension Host verification

This console fixture starts the rebuilt BusinessServer and a production MobileBootstrapClient, connected through a transparent loopback TCP observer. It uses ordinary registration, character creation, real equipment requests, actual navigation/portal movement and durable saves. The assembly references already-built DLLs; it does not rebuild the Host.

Scope:
- Reject missing/catalog18 handshake before account creation; accept catalog19 ordinary registration.
- GS42 / mobile11076 with real1005 gloves and Gas3; GS51 / mobile11058 with real1010 staff and MP65.
- Actual187, accepted188, ordered193/194/195, actual176, terminal197, one-primary settlement, exact costs, target identity, HP conservation and current target/wire agreement.
- Wrong weapon, cooldown, depleted resource, exact captured request replay and actual47 cancellation. Monster-to-player176 is identified separately, not mistaken for duplicated player damage.
- GS26 self support: self-target original packets, oneMP, no invented NPC hurt176, bounded10000ms duration/60000ms cooldown, replay, rejection and movement cancellation. The+1.05m self-position and non-self NPC target are rejected. Cancellation waits for actual accepted188 and a durable pending receipt before sending47.
- Focused GS26 retaliation run: keep real blade1001, use original1038 to engage the live701/L2 monster, and independently check the concrete source8→actual7 vector on public176 and committed HP. The written NEW policy floors the amount removed, so it does not mean8→6.
- Historical world50 hash, exact frozen13 definition prefix, unchanged entire cold state and historical copied save/marker bytes.

Test boundaries:
- This is real network/Host verification, not a render/video test or original-GS execution.
- Reflection inspects the live owner and speed epoch. For negative requests forbidden by local preflight, the fixture advances only the client's issued-serial counter before writing actual187. It does not replace Host clock, RNG, resources, arithmetic, transport or received frames.
- Read-only Host state and committed receipts are observed under the existing owner gate where required. The final full fixture uses ordinary leave/select between resolved attacks to retire the monster encounter while explicitly proving that the same role gas/casts/activation remain unchanged. No HP/MP values are injected and the skill matrix does not depend on medicine supply CAS.
- Damage assertions check conservation and packet/committed-owner identity. They are not an independent mathematical oracle for original damage fidelity, nor a claim of original multi-hit/child, balance or visual parity.
- GS42 v1 is three independent single-primary casts, each Gas3, not a one-cast triple combo. Its zero-channel primary may precede movement cancellation: the test binds the exact195/176 to the receipt, requires them before197, and observes an additional1.4seconds without delayed damage. Cross-direction wire timing does not prove Host47 processing order. GS51 must cancel before any primary.
- Every attempt writes its own build/TCP log and exit status. Runtime exceptions are retained, with exact non-auth skill frames in failure-wire.jsonl. Successful runs retain pre-cold-wire.jsonl and summary.json.

Usage: run.sh CHECKOUT VERIFIED_MAPS BUILT_HOST_DIRECTORY MATCHING_CLIENT_NETWORKING NEW_NATIVE_DIRECTORY FRESH_EVIDENCE DOTNET [COPIED_OLD_SAVE ...]

Always provide copies of historical saves. Authenticated account records are confined to the test output; do not publish those saves. The captured wire evidence deliberately excludes authentication/token traffic.

Focused modes: set EXTENSION_FOCUS=cancel for cancellation diagnostics, or EXTENSION_FOCUS=mitigation for the standalone live26 retaliation plus cold-start checks. summary.json explicitly identifies either mode; never treat a focused pass as the full matrix.

The separate diagnostics/ColdTamperProbe.csproj links the same frozen Host DLLs and starts actual Host constructors against private save copies. It does not claim TCP coverage. Pass CHECKOUT MAPS A_SAVE_WITH_ACCEPTED42_OR51 FRESH_OUTPUT. It proves a valid copied file loads without mutation and rejects wrong extension PolicyId, wrong Hash, removed marker and forged display identity without rewriting those files. Do not use a support-only save as the extension baseline.
