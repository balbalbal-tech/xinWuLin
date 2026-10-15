# Explicit Player pool index and root slot

Entry now records its allocated PlayerPoolIndex separately from RootSlot. Resolve, retirement, pool identity checks and heartbeat observations use the explicit Player index; root registration/generation remains keyed by handle slot. Player raw Index must match the allocation record. Current bounded default allocation intentionally produces the same numeric order as before, including Idle Player zero/root one. No reflected slot corruption or invented transfer registration is used.

This is the prerequisite for a shared Player pool across two map registries; this batch does not share arrays or enable transfer. A later shared owner must also provide one serialization gate and exact registration-local release so disposing one registry cannot destroy another map's Player. NPC entity ownership from the immediately preceding batch remains intact.

Validation: driver 4731 naturally exited 0; both Debug builds had zero warnings/errors. Existing actual owned-pool 69 checks and NPC entity 15 checks passed. No spatial AOI, original global 1800 pool or same-NPC cross-map movement is claimed.
