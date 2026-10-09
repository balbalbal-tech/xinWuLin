# Reconstructed Quanzhou movement cadence correction

This is a NEW reconstructed-server scheduling policy, not a recovered original GS scheduler. Speed remains 4 Unity navigation units/second. The original navigation, per-call distance cap, role/owner/session gates, persistent authority, collision checks and atomic whole-state save contract remain in place.

## Failure

PeriodicTimer's nominal 100ms wake interval was checked again against the previous actual admitted callback and the later checkpoint-attempt timestamp. Slightly early callbacks were discarded and the phase was reset on accepted callbacks. Actual service measurements showed repeated roughly 200ms publication gaps, even with a no-op save. The client could consume a received 0.4-unit segment in 100ms but then had no new position to display.

## New bounded timing rules

- A fixed 100ms movement phase advances by its period rather than resetting to each callback's arrival time. Up to 1ms early admission accommodates timer jitter. This tolerance grants no movement time.
- Each session accumulates only real monotonic elapsed time, bounded to 200ms. One admitted call consumes at most 100ms, so its path budget remains at most 0.4 units. Excess stall time is discarded. A large scheduling stall re-anchors the phase; there is no in-call catch-up loop.
- The same monotonic timestamp cannot admit multiple steps. Retained elapsed credit does not authorize movement with client-supplied timestamps.
- An accepted new destination, stop/cancel, death/admission denial, authority change, failed save, unbind or session replacement discards the old movement credit. Reconnecting never resumes an old route.
- Healthy movement commits follow the movement scheduler and are not delayed by the later I/O-attempt timestamp. Failed persistence retries have their own 100ms throttle, freeze the exact unsaved prefix, and never repeat movement. Recovery does not resurrect the stopped path.
- One movement batch still commits once. Nominal 10Hz has a 1ms timing tolerance; this is not a strict arbitrary rolling-window ten-write quota. Persistent failure retry throttling remains strict.

A 200ms callback delay still advances at most one 100ms step. A client cannot be promised smoothness if the server remains overloaded indefinitely. This repair removes artificial skipped ticks under a healthy periodic clock; it does not infer unseen path data or compensate with faster animation playback.

## Validation contract

The associated isolated scheduler tests cover 99.9/100/101/200ms calls, real elapsed-time distance ceilings, same-timestamp repeats, intra-tick clock cost, fixed-phase jitter, long stalls, destination replacement, stop, failed save/retry, authority changes and session replacement. The unchanged original movement suite must also pass. Real PeriodicTimer before/after traces and full Host/TCP/Godot replay are required in addition to deterministic tests. Do not describe compilation alone as a smoothness check.

The candidate service passed 826 scheduler checks and the unchanged original suite's 11 scenarios / 1686 assertions. In sequential 8-second real-periodic samples, the old disk-persistence variant supplied 60 updates from 80 callbacks and its published points caused 24.34% stationary replay frames after warm-up; the candidate supplied 79 updates (one startup re-anchor rejection) and zero stationary replay frames after warm-up. See VALIDATION.json and full per-callback traces. These counts vary with host scheduling; they do not constitute a universal no-stutter promise or replace full TCP/Godot integration verification.

Portable verification commands, from the repository root:

    dotnet run --project tests/MovementCadence -- .
    dotnet run --project tests/AdventureMovement -- .
    dotnet run --project tests/MovementCadenceRealtime -- .

The realtime harness uses disposable fictional state and writes its measurements beside the test executable. It does not use an existing player's account or save.
