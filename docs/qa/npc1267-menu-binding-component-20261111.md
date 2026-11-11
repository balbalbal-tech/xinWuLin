# NPC1267 source-menu binding component

This change adds one pure client helper. It checks that an already-accepted source menu still matches the current map/epoch/revision, NPC entity/spawn/prototype/generation, source row/name and visible quest choice. A mismatch requires a fresh NPC selection. A match only permits opening an Inspect flow; it does not grant eligibility, capabilities, acceptance, completion or rewards.

The helper's exact production bytes were compiled with the published1267 reducer and real Shared protocol assembly. All64 assertions passed:27 negative cases×2 assertions and2 roles×5 assertions. Actual source and loaded-assembly checks covered8 harness documents plus271 Shared documents and11 resources. Compilation emitted one unused FakeClock field warning in existing test support.

These fixtures used synthetic previously-accepted menu and roster records. They did not load the real NPC catalog or test the menu clock, Main callbacks, asynchronous transport, Godot, Host or the player journey. Those integration checks require a separate test batch.

This release does not include the uncompiled Main/UI integration. The helper is not wired into the current player interface by this commit. Existing source-menu validation and expiry remain the caller's responsibility. No project/default startup, schema14 behavior, schema22 activation, schema23, Host or Shared source is changed. The previously published Manual deadline and equipment death-reply fixes are untouched.
