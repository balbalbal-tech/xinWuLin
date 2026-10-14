# Source-shaped clock payload codecs, without runtime admission (2026-10-14)

## Delivered boundary

This patch adds one production file, shared/MobileWorldProtocol/MobileClockCodec.cs. It implements pure payload encode/decode for the fixed jian2Code source's opcodes3/4/5/6/7. It does not change any host/client dispatcher, runtime profile, clock state, timer, timeout, connection-liveness rule, or gameplay authority. Payload codec support and connection-level support are different: the current bounded bootstrap/one-path/repeated profiles still reject these native packets.

Existing keepalive remains JSON1400/1401 with its already-declared NEW reconstruction policy. Native3/4 have no JSON request ID, and native6/7 are independent movement-clock messages. No PC GS heartbeat opcode/layout or timeout is substituted for these mobile contracts.

## Verified results

- Debug: PASS225.
- Release: PASS225.
- Python pinned-source structural assertions: PASS16.
- Source prebuild hashes verified unchanged after the final runs. Actual input, executable/dependency hashes and original logs are retained in COMPILE_INPUTS.json, DLL_PINS.json and TEST_EVIDENCE.json.
- SDK8.0.425 build servers shut down after testing. No original mobile/GS runtime or live production host was executed.

## Exact source-shaped payloads

All integer/float primitives use the reconstruction's supported little-endian profile, with exact-end and configured payload-bound checks. The original client uses native pointer writes and BitConverter reads on its supported target. There is no new global platform-endian claim.

- 3 C2S Ping: empty payload, 0 bytes. No timestamp or nonce.
- 4 S2C Pong: signed Int64 server Unix milliseconds, 8 bytes. AppTime.RealServerTime's setter subtracts local ToUnixTimeMilliseconds; its getter returns seconds. Sending seconds just because of the property name would be wrong. The handler assigns this value then refreshes elapsed latency. There is no recovered RTT/2 correction.
- 5 S2C system time: signed Int32 source timezone-offset seconds, then signed Int64 server-start Unix seconds, 12 bytes. Source display conversion negates the timezone-offset value; do not reinterpret a positive field as a positive east-of-UTC offset. The codec preserves the raw convention and performs no timezone conversion.
- 6 S2C movement clock anchor: UInt64 system milliseconds, 8 bytes. No proven Unix epoch is attached to this field. Its original handler calls MoveProver.SetServerSysTime, not AppTime's Pong setter.
- 7 C2S movement clock sample: binary32 frame-delta seconds, binary32 surplus seconds, UInt64 system milliseconds, 16 bytes. No nonce, path index, acknowledgment sequence, extra epoch or alignment bytes. New_safe's allocation capacity32 is not the wire payload length.

The wire codecs preserve signed extremes and raw float values. They do not infer finite/nonnegative server admission or impose the original sender's Math.Min(value,.125) as a decoder rule. A decoded7 is untrusted data, not authority to advance GS frames, grant movement, or acknowledge1400.

## Lifecycle/cadence constraints

The original SendPing writes no fields. TestLatencyTime sends only while no previous response is pending; its observed greater-than-one-second check is a client coroutine fact, not a newly chosen watchdog. The coroutine contains no retry/timeout/disconnect policy. HandlePong resets the original pending-latency wait.

The original6 calls Thread.Start on the enabled MoveProver thread. Repeating6 as an invented periodic synchronization policy is unsafe in that source lifecycle. Opcode7 production is triggered by that thread and uses its own source loop/caps. Codec availability does not activate the thread or establish the original server's acceptance/anti-cheat policy.

## Tests and their limits

MobileClockContract exercises actual production payload codecs against independently constructed BinaryWriter/hard-coded little-endian bytes; signed/unsigned boundaries; lengths; every truncated prefix and trailing byte; wrong-opcode/native-vs-JSON isolation; and payload limits. It then runs actual ConnectionKeepalive, proving native3..7 and valid JSON on opcode4 cannot acknowledge the outstanding1400 owner, while matching1401 still can.

A local TCP synthetic peer drives the actual production GameConnection and MobileBootstrapClient for all three bounded profiles. Native3..7 remain rejected with mobile_profile_forbids_world_opcode and retire the scope. No original Unity client or production server is executed by this test.

HostClockAdmission.cs contains the two exact host allowlist predicates extracted from the fixed current source by generate_host_admission.py, plus test wrappers. It confirms3..7 remain outside both ordinary and metric allowlists and1400/1401 remain inside their proper direction. This is a source-slice predicate test, not a live-host integration test. The full TryHandleMobileProfile fallback was inspected: outside the existing JSON-control and metric47/49/57 branches, only45 is admitted; the others close the peer.

source_contract.py separately verifies16 structural source facts about handler field order, units, source calls and independent clock responsibilities. It does not execute Unity, GS, a reporting thread, or a timer. Source pins include the separately checked evidence study; the production codec derives from jian2Code, not GS.

## Run

    dotnet run --project tests/MobileClockContract/MobileClockContract.csproj -c Debug
    dotnet run --project tests/MobileClockContract/MobileClockContract.csproj -c Release
    python3 tests/MobileClockContract/source_contract.py /path/to/pinned/mobile/source

The checked-in HostClockAdmission.cs is generated from the fixed source. To refresh explicitly:

    python3 tests/MobileClockContract/generate_host_admission.py server-business/Online/BusinessServer.MobileBootstrap.cs tests/MobileClockContract/HostClockAdmission.cs

No build or test command runs the original GS. No compatibility mode or new networking behavior is implicitly enabled.
