# Receive pressure and retirement regression

This adds regression tests only. No new production defect, capacity, packet length or gameplay rule is claimed.

## Existing boundaries

- GameConnection has one receive loop per connection generation and a 512-packet queue. Its bound is before application decoding, applies to both JSON and binary opcodes, and is protected from old-generation publication. FrameCodec bounds each body at 65531 bytes, so the existing count limit also bounds retained raw payload memory. This does not claim a newly introduced byte-budget policy.
- MobileBootstrapClient separately bounds correlated control replies at 64 and pending controls at 32. Draining raw transport packets does not bypass its reply-consumer bound.
- BusinessServer reads and handles one frame at a time, rather than placing inbound frames into an unbounded application queue. JSON and binary input share its existing 60-packets-per-1000ms gate before dispatch. Its five-entry movement-command FIFO is a separate existing recovered command limit, already covered by movement tests and unchanged here.

The 512/64/32 and server rate boundaries are existing reconstruction policies, not newly inferred original GS limits.

## New real Host/TCP coverage

The test starts the production repeated-profile Host, uses the production client facade, creates and selects a real persisted fixture character, and waits for the actual speed acknowledgment to be admitted before pressure tests.

1. Pause client Pump and use the real server queue/writer to send 512 explicitly synthetic application payloads, alternating malformed JSON Pong and malformed binary49. Every 32nd payload has the maximum ordinary frame body size. Check exact FIFO and queue capacity without application decoding. The 513th packet closes transport; its notice is processed before stale malformed payloads, retiring client movement/world/control ownership and the server runtime.
2. Separately send JSON-only, binary-only and alternating sequences of 60 valid packets. Binary45 duplicates use the already-existing no-republish rule. Verify FIFO admission, preserve selected authority at exactly60, then send a deliberately malformed 61st packet at999ms. It must never reach either parser or the dispatch hook and must retire the server/runtime and client scope.
3. Advance to exactly1000ms and verify a fresh60-packet budget on the same connection.
4. Drain raw input while deliberately retaining correlated control replies. Exactly64 remain valid; the65th fails closed with the existing capacity reason and clears both queues. Advance the controlled host clock as needed so this independently tests the reply bound rather than the server rate bound.

Only the application payloads in the raw-client-pressure probe are synthetic; they are deliberately sent through the actual server queue and TCP writer. The clock is controlled and automatic timer callbacks are disabled. No original GS executable is run; no frame format or producer behavior is invented for production.

Run from a checkout with .NET8 and the existing map fixture:

    dotnet run --project tests/ReceivePressure/ReceivePressure.csproj -c Release -- <checkout> <maps_s.pak> <new-output-directory>

The test's output directory must be new; it contains private fixture saves, not production saves. Test counts include setup assertions and are not counts of separate gameplay scenarios.

Final Debug and Release each passed45 assertions. A private negative-control clone changed only the server gate from60 to61; the test then failed precisely because the61st packet reached dispatch. After restoring the pinned production server, Release passed45 again. The final evidence includes input and DLL hashes, actual command scripts and logs. No production file is included in this overlay.
