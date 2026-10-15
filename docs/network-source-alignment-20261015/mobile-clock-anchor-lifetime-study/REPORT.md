# Mobile clock units, anchor lifetime and reachable consumers

2026-10-15, static audit. No code modification or SDK execution. Builds on clock-heartbeat-source-study. Current inspected server/client snapshot: mobile-worldset-time24-next/source, not a fresh main checkout.

## Distinct source clocks

Original jian2Code fixed commit 28a9d045635b830e32b03ef55364de13c1c4f6d8:

4 is signed I64 Unix milliseconds. HandlePong writes AppTime.RealServerTime, whose setter subtracts local wall-clock Unix milliseconds. Its getter adds that offset to the current local wall clock and divides by1000, returning seconds. RealServerDateTime also uses the wall clock and stored offset. RefreshLatencyTime independently uses floating-point monotonic seconds minus last ping time; no RTT/2 adjustment exists.

5 is I32 timezone offset in seconds followed by I64 server-start Unix seconds. CalcServerDayTime uses modulo86400. SetOffsetServerTZ negates the I32 offset BEFORE converting to long and multiplying by10000000 ticks; int.MinValue is therefore an arithmetic edge rather than a meaningful real timezone. No5 production is currently enabled, so no normal Host value reaches that edge.

6 is U64 system-clock milliseconds; Unix epoch is not proved. MoveProver casts the seed to long, subtracts the long-converted local float monotonic-seconds*1000, and stores a signed offset.7 takes current local float monotonic milliseconds as ulong and adds the offset cast to ulong. These are mixed signed/unsigned source operations; the raw U64 contract must not be narrowed or replaced by a GS frame. This source extraction alone is not a runtime test of overflow-check compilation or out-of-range float-to-integer conversions. Float multiplication loses timestamp precision with long uptime; that observation does not establish a current correction bug.

7 carries F32 frame delta seconds, F32 surplus seconds (each Math.Min(value,.125f), upper cap only), then U64 system milliseconds. It is emitted after elapsed monotonic milliseconds >=1000, resetting the last sample when sent. A delayed thread does not emit a catch-up series for every missed second. The AppTime frame guard is Unity's local frame counter, not GS+1C.

## Lifetime

On connection, Enable creates a fresh thread/token;6 sets its offset and starts the thread. Repeating6 in the same enable lifetime calls Thread.Start again. Disconnect cancels the token; the next Enable replaces the thread. Enable/Disable does not explicitly clear the old offset, but the new thread starts only through a new6 in the observed chain, and6 writes the new offset before Start. A map change is not evidence for restarting this connection-level service. No periodic6 producer should be invented.

## Actual current reachability

The Host admits empty3 and returns4 using TimeProvider.GetUtcNow().ToUnixTimeMilliseconds.5/6 have codecs only;7 is not an admitted Host message. Live movement-proof/time collectors remain disabled. NativeClock in the actual client uses signed long Environment.TickCount64 milliseconds for latency and wall Unix milliseconds for display offset. Bind/Retire clear synchronization/pending state and bind the current connection generation; an obsolete connection sample cannot update its replacement. Same-connection delayed4 has no nonce and is not claimed replay-safe.

NativeClock's unchecked offset/subtraction/addition retain full I64 width. Ordinary DateTimeOffset Unix milliseconds do not approach signed64 limits, and TickCount64 is not the 32-bit ~25/49-day tick domain. No presently reachable long-uptime overflow boundary comparable to the repaired33-hour Core issue was found.

A local wall-clock jump after a pong changes the displayed estimated server time until another sample updates the offset. A server wall-clock jump changes the next4 sample. This matches the original wall-offset approach; it does not alter current movement advancement, path budgets, Core accepted frames or authoritative timeout state. ClockPresentation feeds the HUD; it is not an input to movement correction. Replacing it with a monotonic estimate would be a new policy rather than a demonstrated fix.

Result: no actual enabled-path miscorrection or source-supported small patch found. Preserve raw codec widths, keep4/5 wall-time responsibilities separate from6/7 monotonic-anchor arithmetic, and leave unused6/7 production unbound until its real consumer contract is established.
