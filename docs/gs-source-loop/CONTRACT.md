# Opt-in source-loop observation and scheduling bridge

This isolated module follows the already pinned GS outer order: message phase,
one core Breathe, accepted post-core tail, then a0us or1000us wait request. It
cannot skip frames or perform several core calls within one Step. The managed
service lock is released before every wait; cancellation is checked before and
inside the lock, after receive, after release and between steps. Reentry and
overlap reject. Default options disable the pump. No Host selects this mode yet.

The .NET bridge is explicitly NEW platform observation, not original libc ABI:
TimeProvider.GetUtcNow supplies one wall sample split into Unix seconds and
microseconds, including pre-epoch floor behavior. Process.TotalProcessorTime
supplies actual process user+kernel CPU duration; integer TimeSpan.Ticks/10
converts100ns units to microseconds, then truncates to original low32. Stopwatch
and elapsed wall time never stand in for CPU. Negative/failed observations fail
closed. POSIX XSI clock uses one million ticks per second. On Linux .NET8 reads
procfs utime+stime and scales with sysconf(_SC_CLK_TCK); its resolution differs
from libc clock. Windows uses GetProcessTimes. No exact precision equivalence
or Windows runtime test is claimed.

The wait adapter maps0 to Thread.Sleep(0), and1000 to a cancellation-aware1ms
WaitHandle wait. These preserve requested delay categories, not exact elapsed
wall delays or original OS scheduler semantics. There is no busy spin inside
the service lock. Current packet writer, channels, flush schedule and all
skill/GS frame consumers remain unchanged.

Source references are in PLATFORM_PINS.json and the preceding source-frame-
clock evidence. The focused consumer uses injected clocks/waits and the real
platform provider for one read only. First focused build on 2026-10-17 passed with zero warnings/errors (7.57s);
all35 checks completed with exit0. No code or fixture was changed after that run.
No Host/TCP/Godot
or native GS execution is part of this module.

Monitor ownership is a NEW managed boundary. Contended acquisition uses a 1ms
TryEnter request with cancellation checks, so shutdown does not wait indefinitely
for another lock owner. This is separate from the original post-core 0/1000us
wait. A phase exception releases the monitor and propagates out of Run without
an automatic retry loop; pause/restart policy remains a future Host concern.
