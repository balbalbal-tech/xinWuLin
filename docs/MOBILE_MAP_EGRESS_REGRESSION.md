# Mobile outgoing selection retirement regression

## Scope and finding

The current mobile adapter is restricted to map100; it does not implement a
same-connection cross-map transition API. Existing Peer selection identity and
exact-ticket checks already reject queued old actor frames at actual socket-write
start. The tests add coverage rather than inventing a new map-generation feature.
No production change is included in this regression overlay.

The source lifecycle study supports separating capture/materialization from source
AOI eligibility. It does not justify converting an owner removal intent directly
into mobile83, resetting the source sample cursor, or claiming that a local token
identifies an old empty45 already in flight. None of those are changed here.

## Controlled real-host cases

`tests/MobileMapEgress` starts the production BusinessServer and uses real TCP
clients, normal registration/creation/selection requests, original mobile codecs,
and the host's controlled clock. The existing before-write and after-optimistic-
check hooks pause a writer before its final authorization/write-start boundary.

Twelve combinations cover Hero82, sampled Creature82 and explicit fixture83;
before/after-check pause; and character leave or logout/login before reselect.
The replacement reuses the same Hero GUID and instance. The test waits for the
actual replacement selection to commit under the host's lock, then releases the
writer and verifies no old frame reaches the wire before the new44. Current42/82
still arrive. For83, both recipient writers are paused before either removal can start;
after one recipient retires and both writers resume, the other recipient still
receives its legitimate removal. No callback arrival order between peers is assumed. The fixture does not assume semaphore
FIFO, network timing, or a sleep to prove the selection boundary.

Host reflection is read-only and limited to observing the existing selection
epoch under the host gate. It does not enqueue packets or alter authority.
Fixture83 is the existing explicit object-retirement boundary, not a recovered GS
AOI expiry producer. The present adapter has no live outgoing position-sample
producer; this suite makes no end-to-end position-sample delivery claim.

## Writer-failure integration mode

`--writer-fault` first creates a selected, ready receiver. Its next source-sampled
NPC82 throws IOException at the writer hook. With no further client request or
client disconnect, the server must release its selected character and unlink the
receiver. This verifies the real CloseLoop → reader cancellation → Run finally →
Unselect chain for the separately supplied Peer writer-finally-close repair.
A true partially-written stream fault is covered by the separate peer transport
fixture, not this scheduling hook.

## Evidence boundaries

A baseline failure of writer-fault mode is a real reproduced lifecycle defect.
A deliberately disabled final selection guard is only a mutation-control test of
the retirement suite; it is not a claim that the production baseline lacked that
guard. Already-started frames may finish ahead of the transition; none are recalled.
Godot rendering, legacy GS execution, dynamic map switching, and in-flight45
classification are outside this suite. Run manifests record the exact dependency,
commands, input hashes and executed DLL hashes.

## Final validation

Original host: normal retirement suite passes 84 checks. Final writer-close
repair: Debug and Release each pass 84 retirement checks and 4 writer-failure
checks, followed by three restored Release runs of both suites. Original host
with the final fixture fails exactly at automatic retirement without client
input. Deliberately removing the final selection authority guard fails the old
Hero82 wire assertion. The mutation was restored, and production dependency
SHA256 is 48fe88ab82d0c2f5cbaba7a35ea7c0bd27b0df314ef63e24c4fab4b19a0b7663.
See MOBILE_MAP_EGRESS_TEST_EVIDENCE.json for exact commands and binary hashes.
