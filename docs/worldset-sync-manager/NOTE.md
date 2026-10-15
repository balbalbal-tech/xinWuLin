# SyncSysManager finite owner and update

Static source: fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. No old binary executed.

- c3af73..c3afc1 initializes exported 48-byte `SyncSysManager::syncs` (3d5c8a0), a `std::map<int,ISyncBase*>`, and registers its map destructor. It is not a Player list. Signed ascending key iteration is retained.
- c3a95a..c3a98d assigns `map[key]=object`, returns1; replacement does not destroy old object. c3aa1c..c3aa84 finds by key. c3a98e..c3aa1c calls nonnull object's deleting destructor virtual+8 before erase; thrown destruction leaves the map entry.
- c3aa84..c3abd2 (334B): first clock low32, first-call lastTick initialized to supplied rawDWORD, unsigned delta strictly greater than1000; commit lastTick before iteration; fresh virtual+20 object call with captured tick; second clock and unsigned CPU delta greater than1,000,000 logs elapsed/count. Exceptions preserve committed lastTick and skip remaining calls/final clock/log. Count logging uses map size. `CTickCount` supplies wallclock elapsed milliseconds separately; clock is CPU-clock input, not that elapsed clock.

## Actual registration and unresolved service

Whole-text direct-call scan finds one c3a95a caller, f44ed4 in lazy getter f44e6c..f44ee8. It finds key1, otherwise allocates0x39a68 and constructs NVNHall at f43d44..f43e67 before registering. This does not prove arbitrary indirect registration absent or that startup always creates it. e794c2 explicitly removes key1. The static map begins empty by construction; this module never presents an empty map as proof that a running GS requires no services.

NVNHall vtable1c26440 gives object vptr1c26450, slot+20=f44df0. That 124B function first calls c3a856 and then visits100 room objects at +80+i*8d8, invokes room virtual+20 only when room+bc is nonzero. Base ctor f4ae40 initializes +78=0/+7c=1000; c3a856 uses unsigned delta >= interval and commits +78 before c3a520. No existing restored NVNHall/room instance supplies this work. All object callbacks remain mandatory. No dummy Hall or no-op service is supplied; Host coordinator remains disconnected.

## Supported managed domain

One explicit owner lifetime models the global map and first-call state. Source map construction/find/register/remove and threshold order are retained within serialized, stable-membership callbacks. NEW guards reject null registration, callback-time mutation and update reentry before those unsupported changes. The original permits some std::map mutation patterns; they are not claimed here. Guard cleanup is not source-state rollback. The owner does not emulate RB-tree layout, allocator failure, static guard concurrency, native CPU-clock scale or diagnostics formatting. Diagnostics must be provided; no default clock or log sink. It neither owns a fake original object graph nor automatically disposes registered objects at managed shutdown.

Validation: Debug build passed with zero warnings/errors; 12 focused checks passed (driver91587 natural exit0). No Host, Core, network timing or gameplay change.
