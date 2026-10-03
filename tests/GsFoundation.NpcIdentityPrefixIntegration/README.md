# Actual cold-pool / NPC identity integration

This serial public-API test uses the actual cold pool, local reservation, held NPC,
index writes, raw identity write, heartbeat entry, storage reuse and owner disposal.
It uses neither reflection nor an injected ready-object provider.

The literal identity argument is only input to the proved scalar helper. No global
counter, seed, uniqueness, registry, template or world admission is inferred.
Duplicated identities are deliberately accepted by that helper. NEW local handle
generation remains separate, and local release deliberately does not reset source
identity. Positive-index heartbeat stops at its established unsupported body.

Build with the official .NET 8 SDK, serial `-m:1`, and run the generated test DLL.
Original GS/native/Lua and worlddb are not used.
