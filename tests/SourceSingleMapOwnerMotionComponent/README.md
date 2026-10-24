# Real single-map confirmed owner progress component

This is a NEW v2 component profile, not a GUI/production listener launch. It uses real GS108/client9 or GS100/client25 prepared inputs and actual authentication, creation, selection, Ready, canonical player factory, source walk queue, pinned nav, live NPC collision roots, store commit and owned duplex transport.

`Program.cs` runs the actual facade lifecycle, authentication/resume version rejection, natural completion, non-collinear repeated pending goals, explicit Stop, collision/old-speed failures, factory/Ready/write cleanup. `ProgressChecks.cs` adds bounded v2 codec and rendering-state checks using the real pinned navigation: replay/order/epoch/intent, no extrapolation, corner preservation, 64-sample bound, Stop Moving/Idle and terminal consistency. These are C# component tests, not rendered-frame acceptance.

Arguments: definitions-root, strict-single-map-config, pinned-navigation, maps-package, Lua-script-data, compatibility-projection, unique-scratch-directory, result-json, population-envelope. Run through `run-client-component.sh` in the candidate root.

`E2_SAVE_FAILURE_ONLY=1` runs the movement failure branch after the actual root is Moving and its native token has advanced. It verifies no progress or terminal publication after failed commit, unchanged preceding durable bytes, retired runtime/client buffer, and expected explicit recovery-required shutdown with released store lease. It does not reset the production recovery latch to continue testing.

`E2_COMPONENT_CLOCK=fixed-dt-56ms` is optional diagnostic evidence. Wallclock tests are the primary synchronization evidence. All temporary rules, short-segment turning, low-tick/latency, fresh-only persistence and launch limitations remain in the candidate implementation notes.
