# Receive-time liveness versus delayed UI dispatch

## Actual defect and bounded repair

On official client baseline0f84d2a136b7fc400c5bdb088f8d5b02d94a5189, the TCP worker could receive a complete correlated JSON Pong before its deadline, then the main thread could pause for map loading/high load. Pump called the NEW keepalive timeout update before draining that already-received reply. A real TCP reproduction sends the probe at1000ms, queues its full reply at2000ms, and pumps at12000ms. Baseline driver85666 built cleanly and failed the expected assertion with keepalive_ack_timeout. This is a simulated monotonic/UI scheduling stall with a real socket, not a measured Windows map-load duration.

The fix retains the existing NEW1400/1401 policy: interval1000ms, one identical-ID retry after5000ms, final deadline10000ms after the initial probe. It invents no native heartbeat period and changes no server watchdog.

GameConnection records the local monotonic timestamp only after FrameCodec has read a complete packet, inside the exact socket-generation enqueue gate. The Mobile facade supplies its existing injected monotonic clock to the transport. Timestamp metadata is private, weakly held, and never read from peer payload. Dequeue validates the transport generation and consumes the receipt once. Diagnostic public queue insertion cannot create a receipt; old-generation or replayed receipts do not qualify.

Pump remains FIFO. It does not search ahead for a Pong or reorder a later map event. A front packet received within the current pending probe's interval may be dispatched before evaluating the delayed main-thread timeout. This permission is rechecked at every packet boundary and does not acknowledge the probe. At an empty queue, or a late/untrusted front packet, the original timeout update runs before further dispatch. A late map44 is not dispatched after failure. Only the existing strictly decoded exact request ID, Ping opcode, connection and authentication owner can acknowledge. Its receive time must be before the strict deadline; an already-failed owner is never revived. Ordinary timely packets alone still end in timeout once that finite prefix is consumed.

The current Mobile Pump has no per-frame packet budget. The predicate carries no continuation grant: a future budget split must recheck each receipt, as the segmented-prefix test does. The existing transport queue remains bounded512. The independent120-second control/phase UX deadlines are unchanged; this batch does not pretend all possible UI stalls or server-load failures have been removed.

## Original-source boundary

Fixed jian2Code commit28a9d045635b830e32b03ef55364de13c1c4f6d8:
- KConnection.OnReceiveCompleted builds complete packets and pushes them to Session; Session.Update drains while IsRunning. Network receive and main-thread dispatch are separate. KConnection has socket/compression close paths, not this reconstruction's JSON10-second acknowledgment policy.
- GameSession.TestLatencyTime1457–1484 sends native3 only when no sample is pending and elapsed is strictly greater than1 second. While pending it increases displayed latency and yields, with no retry/timeout/disconnect. Native4 handling is a clock/latency sample. That path is unchanged.
- Native mobile6/7 movement-clock/reporting is distinct and not converted into a liveness watchdog.

Static GS evidence, pinned ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:
-487EB6 validates a5-byte native0x20 application request and produces the independent echo response;49BD7A stores server time and engine frame in the connection.
-453F28 selects one connection slot by frame modulo capacity, requires role/state3 and tests signed32 frame difference strictly greater than2160. Counter+50 influences subsequent disconnect handling. This is not an exact wall-clock120-second timeout and is not reproduced by changing JSON or UI clocks.
- The current Host's five-minute per-frame read cancellation is another declared NEW transport policy. A reply already received by the client proves that this specific failure arose in the client dispatch/watchdog boundary, not that all Host load/timeouts match GS.

Original GS was neither run nor loaded. SOURCE_VERIFICATION.json records source hashes and1089 instruction bytes rechecked against ELF load segments. Saved assembly text hashes had changed since the older study; those text hashes are recorded as mismatches rather than reused as proof. The actual bytes at each instruction address matched the pinned ELF. No new original-source files are published here.

## Validation

Driver55425: Debug0 warnings/errors,89 actual TCP/receipt assertions passed. Cases cover timely/last-timely/exact-boundary/late reply, missing and old-ID reply, FIFO prefix, prefix without ack, late map packet, incomplete frame finishing after cutoff, untrusted queue insertion, malformed envelope, old transport generation, consumed receipt replay and segmented-prefix semantics.

Driver96947: existing control-deadline249 and phase-deadline614 assertions passed against these same modified client sources, both Debug0/0. Counts in the existing clock-loop tests may vary by scheduling. Full Windows UI/Godot execution is not claimed. Wire bytes, map authority, visible objects, attributes and the Host are unchanged by this patch.
