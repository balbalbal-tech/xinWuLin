# Meihua strict-provider test

This runs original pinned configuration through the already source-built
modern Lua bridge and tests the new pure provider. It does not run an original
GS executable and does not claim ordinary-network integration.

After integration, build `MeihuaRootArithmetic.csproj` and place the runtime
CombatSkills Resources beside the test output, including native/skillfunctions.lua,
native/skills.txt and meihua/2374.lua + 2377.lua. Put the existing modern Lua
bridge on the loader path. Pass one prior generated cloud-test
`business-world.json` with a valid L1 route0 owner and equipped1005 glove.

That fixture is **not a real user account**. It is read-only, never packaged
with source artifacts, and never rewritten by this test. In-memory asymmetric
attribute inputs are explicitly synthetic test values, not production grants.
The test verifies both exact source vector/cost and missing/forged producer
rejection, real glove source construction, historical revision behavior,
independent scalar contribution, NPC-only settlement, RNG counts, lethal
clamp and exact JSON round trip.

`MeihuaPresentationProbe.tscn` is the separate Godot source/receipt-lifecycle
check. Its receipts are synthetic and cannot prove a real Host dispatch.
