# Mobile clocks versus PC GS heartbeat: static evidence

Fixed mobile source jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8; GS@5988037fa7f800370581c30c23d3b12a37655a9c, ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. No executable or SDK was run for this audit.

## Previously published mobile contract

The 3/4/5/6/7 payload layouts, units, no-RTT/2 rule and duplicate6 thread-start boundary are already recorded in [clock protocol](../../mobile-clock-protocol-20261014/REPORT.md), [native ping](../../mobile-native-ping-20261014/SOURCE_CONTRACT.md) and [system time5](../../mobile-systemtime5/NOTE.md). They are referenced rather than copied into this archive. The later lifetime audit in ../mobile-clock-anchor-lifetime-study/REPORT.md adds overflow/reachability analysis.

## PC GS: independent application heartbeat

Existing evidence reused from /tmp/jianxia-restored-20261014/network-repo/docs/gs-network-transport-20261013. [published source pins](../../mobile-clock-protocol-20261014/SOURCE_PINS.json) rechecks three complete ASM ranges against the original ELF bytes; no new broad dump.

-487eb6 at487ecd requires request application length5. Valid controlled role index1..1799 is checked at487ee4..487f13. Accepted path calls67dc66 then49bd7a at487f59 and constructs9B reply at487f5e..487f84: byte20h, original request DWORD+1, DWORD zero. The echoed4B meaning is not established. It is NOT a recovered server Unix-millisecond producer. Correct length with no role returns without reply; wrong length marks/enters disconnect handling.
-49bd7a: time(NULL) result stored connection+40 at49bdb2; current engine frame via4772f6 stored connection+38 at49bdde. Neither value is taken from the request's echoed4B.
-453f28: signed division at453f48 selects one slot by current frame modulo maxConnections; requires valid role and state3.453fae..453fb7 computes native32 subtraction and signed strict `>2160` (0x870). Exact2160 does not qualify. Downstream connection counter+50<=0 goes to disconnect; positive counter follows separate missing-disconnection/reset behavior. Do not turn this into every-peer-every-frame checking or a wall-clock timeout. Core18 nominal frame rate is configurable/gated and does not authorize relabeling this contract as an exact120-second guarantee.
- Other activity may update last-ping fields through independently recovered paths, e.g. Ready; this study does not claim only heartbeat reception updates them or fully recover all callers.


## Boundary

The native PC GS0x20 heartbeat is not the mobile6/7 clock contract. No timeout conversion, periodic6 sender or client-clock authority over GS frames is established. [published source pins](../../mobile-clock-protocol-20261014/SOURCE_PINS.json) preserves identities of the original source ranges; those complete disassembly files are not duplicated here. No new runtime pass is claimed.
