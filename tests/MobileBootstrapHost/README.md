# Bounded decompressed mobile bootstrap integration

This is an explicit NEW, headless-only Host profile. The default shipped profile and Godot BusinessMain remain unchanged. It retains the existing plain u16LE length/u16LE opcode framing and JSON account/character controls, then uses source-shaped jian2Code world payloads. It does not implement LZ4, original mobile authentication, live movement, dynamic player visibility, broad AOI or complete original character state.

## Production path

The test project references the actual BusinessHost and links the actual GameConnection and framework-independent MobileBootstrapClient source. It does not replace Host construction, Lua version checks, map hashes, account ownership, persistence or write-start ticket fences. Normal fresh creation is sent over TCP. A fixed protocol profile is selected before the connection/selection scope activates. A mobile facade refuses a legacy runtimeMode; input opcodes each have one parser and never fall back to another parser.

The admitted sequence is existing JSON select success, map44, current-loader empty45, NEW ready adaptation42/Hero82. This order combines a recovered GS ready responsibility with mobile packet schemas and is explicitly cross-version adaptation. A single static Creature82 follows only a source ObjectSampleForRecipient; 45 does not directly enumerate creatures. The hero is session-local and is not inserted in the sampler's primary chain.

Two receiver tests observe the same static creature. They do not prove mutual player discovery or dynamic player membership. Receiver attach/detach preserves the region's shared cursor. One receiver leaving clears its local client scope and does not broadcast83 deleting the shared creature for another observer. A separate explicit authoritative fixture-retirement input emits83 to affected observers; it is not a restored GS expiry or NPC-removal producer. Fixed-chain membership never changes, and the retired subject's source attribute gate suppresses future samples.

## Scheduling and source scope

A NEW PeriodicTimer polling driver uses the same TimeProvider as the recovered KCoreServerShell frame clock. Its configurable poll milliseconds are an implementation parameter, not original network synchronization frequency. One Breathe call advances at most one source-gated frame. Only Advanced=true invokes StableCurrentRegionSampler.Visit. There is no catch-up loop and the same NPC is not also visited through an old RegionLoop.

Each restricted visit samples before its static NPC update callback. The callback is a diagnostic no-op/count for this static bootstrap fixture, not recovered AI or full NPC update semantics. No complete NPC frame-stamp deduplication is claimed. The fixed current-region fixture uses declared NEW main-chain/receiver identity links and source-field inputs; it is not a loaded original GS region database or neighbor AOI.

The existing recovered core has checked-range limits and no automatic64799-frame baseline reset. This slice preserves those limitations. MaximumElapsedMilliseconds=int.MaxValue/18 and MaximumGateFrameDelta=int.MaxValue/1000; long-running callers must stop within the supported range or a future separately reviewed reset adapter is needed. Do not silently reset the sampler or core to hide this boundary.

The legacy100ms movement ticker is unchanged for the legacy profile. The mobile profile never starts it and never binds a legacy movement session. It does not become the new profile's source synchronization clock. Periodic samples after first discovery do not repeat82 or publish full world snapshots.

## Projection boundaries

GS map100, original mobile map_info.Id25 and exported scene/asset10025 are distinct. Mobile InstGuid.MapId is25, with source world-map TypeId1. The current Host's existing affine coordinate policy remains NEW. Original model/prototype/spawn identities are pinned separately in projection provenance.

Hero CreateConfig1011 and Model0 sentinel for original equipment-part assembly are source-backed. The relationship from current1011 creation to Hero CharPrototype900 is not proven by an original table; when used,900 is an explicit headless-only test input under root authorization, not a verified renderable/default player prototype. This profile cannot be activated with HeadlessOnly=false and is not exposed by normal launchers.

Only initial male policy characters at the original reconstruction's unchanged new spawn, level1, EXP0, HP100/100, no owned items/equipment/skills or optional progression state are admitted. Rich existing characters fail selection rather than having their state replaced by an incomplete zero-filled view. Known Hero fields fill source Level32[4], HP64[3], MaxHP64[4] and EXP64[22]. Remaining zero arrays/empty nested containers are explicit restricted NEW defaults, not recovered original values. Creature template level is an explicitly NEW template projection and never GS authority; no absolute HP is inferred from the lossy native HP-ratio byte.

No UI resource loading or Godot rendering acceptance is claimed. The facade preserves a single scope owner, rejects stale loader callbacks and forbidden legacy world opcodes, and receives source packet shapes without inventing a full-Hero wire flag.

## Running

Use the verified .NET8 SDK, offline NuGet.Config, -m:1, BuildInParallel=false, UseSharedCompilation=false and disabled build servers. Do not run another SDK owner concurrently.

Build Debug and Release. The executable accepts:

- `--client-only`:21 synthetic protocol-fixture tests using the production client classes. Does not instantiate BusinessServer or load native Lua. This is not production Host integration.
- `repository-root maps-package projection-json fresh-report-directory`:real production Host TCP suite. Requires the verified official Lua5.5.1 `libbusiness_lua.so` with business/wanted/growth ABI available through the library search path. Never replace the native check with a stub. Original GS is never executed.

The real Host suite cleans its random credentials and temporary private stores in finally, and emits only sanitized outcome metadata. Output directories must be fresh. Reports distinguish passed, failed and not-run suites; compilation/client-only success cannot substitute for real Host TCP acceptance.

A portable formal wrapper is `python3 tests/MobileBootstrapHost/reproduce.py --sdk-root <verified-8.0.425-directory> --native-library <verified-libbusiness_lua.so> --maps <maps_s.pak> --output <fresh-directory>`. It verifies the maps/new local native build/source display projection identities, builds the actual Host graph offline in Debug/Release, runs both client-only and real TCP suites, and confirms private stores are cleaned. The pinned `.so` identifies this reproducible acceptance environment; a different newly built binary needs its own ABI/build receipt and an explicitly updated acceptance identity. It is not claimed byte-identical to the historical Linux library.

Empty45 has no wire selection epoch. The facade rejects obsolete local loader callbacks, and TCP preserves packet order, but this slice does not claim to distinguish a malicious or delayed raw45 from a prior selection when a new selection is already pending. No original field is invented to hide this cross-version boundary; overlapping loads/map switching remain unsupported.
