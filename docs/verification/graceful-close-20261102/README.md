# Graceful client shutdown verification stage

This stage changes 17 client production files only: two networking files and fifteen configured-world Main hooks. Host and Shared production source are unchanged. The existing seven ancestor Directory.Build.props files remain part of the build.

The opt-in terminal lifecycle fences new business writes, drains admitted writes and existing Main callbacks, half-closes TCP sending, then requires actual clean peer EOF. The application-fault latch remains an independent failure condition. Transport success does not itself prove a business operation or Store commit. Ordinary sending behavior outside this opt-in lifecycle remains covered by the original ten controlled-stream assertions.

## Observed results

- Full Host and Client builds: zero warnings and zero errors.
- Networking lifecycle: 42 checks with the actual new Shared artifact.
- Original normal-send regression: 10 unchanged assertions.
- Observer and driver lifecycle: 19 synthetic Python checks.
- Loaded-module identity binding: 30 CLR checks; separate actual Godot module-identity-only run passed.
- Actual Q0-02 read-only reconciliation: 61 Main checks and 44 strict communication checks passed, including true bidirectional EOF. Independent Store audit found only two resume commits, ending at root 19 with 60 save files. Task 1207 remained completed with 70 XP; task 1208 remained Active at 0/3. No Accept replay or new task reward occurred.

These are local cloud/headless observations, not Windows GPU or visual acceptance. The evidence summary records artifact hashes and scope. Raw saves, account identifiers, nonces, and runtime logs are not published. The referenced local test harnesses and audit records are not bundled here; this release does not claim repository-only reproduction of those tests.

## Preserved failures and remaining limits

The first Q0 attempt failed before connecting because Assembly.Location was empty. A separate strict ptrace observation was blocked by environment permissions; an empty trace is not evidence of no network activity. The later ordinary Godot identity-only run did not replace that denied observation. The successful Q0-02 socket-relay test is a separate actual communication observation.

The ordinary frontend Godot regression remains not run because an original loading image is unavailable. Original worlddb landmark-row provenance and full texture-metadata coverage remain incomplete. The older 17-window task campaign used different build inputs and is not combined with these results.

Remaining 1208 combat and 1209 task-chain execution on this graceful build is a separate continuation, not a completed result of this release. This does not claim that all skills or tasks are configuration-driven or implemented.
