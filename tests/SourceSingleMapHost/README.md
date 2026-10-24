# Single-map Host initialization only

This test exercises the real BusinessServer, BusinessStore, TransferWorldCatalog and typed region owner. It is not a replacement Host and must never call a working listener or game loop. StartAsync is tested only as an expected refusal before TcpListener.Start.

Inputs: original pinned definition directory, Phase A configuration, pinned map navigation gzip, original maps_s.pak, existing npc-learning script data, existing bootstrap projection JSON, a new scratch directory and output receipt.

Production order is SourceSingleMapStartup.Prepare, SourceSingleMapStartup.Load, BusinessServer.CreateUninitialized, StartupScope.Initialize. No old save is read. An uninitialized abandoned scope cleans only its own exact files. A successfully initialized fresh world remains for inspection, but cannot be reopened in this fresh-only stage.

This stage has no population, client handshake, transport, movement, travel, combat, task or equipment admission. Phase A still reports RuntimeActivationSupported=false. The unused required legacy projection DTO is not instantiated as a retained creature. Configured coordinates and .32/-.16 projection remain unchanged.

Passing compilation is not passing this integration test. Missing original inputs or the official Lua bridge must be reported as blocked, never replaced with synthetic source data.

Fresh cleanup uses held file handles plus OS identity and bounded expected content hashes. Static same-byte replacements, changed contents and links are retained. This is not a claim of protection against a malicious concurrent rename between verification and unlink. A partial temporary write whose contents do not match the planned snapshot is conservatively retained, not swept. Linux x64 is exercised; Windows file identity support is implemented but not executed here. Other platforms fail closed before fresh writes.
