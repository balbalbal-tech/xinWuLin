# Adventure movement acceptance

This module is a NEW finite gameplay policy over the exact converted Unity Quanzhou
navigation. It does not recover original GS collision, coordinate conversion, movement
speed, arrival triggers, or NPC spawning. No original GS executable is run.

The only persistent position is StoredAdventurePlayer.Position (AdventurePosition).
Actor Map/X/Y are checked derived views; script integers use floor. Unity X/Z are
derived by the declared NEW 0.32/-0.16 map100-to-client10025 projection. The original
Unity NPC display positions are retained. Provenance, semantic pairing and projection
errors are in Online/Adventure/Resources/quanzhou-navigation-provenance.json.

## Integration

The owner must hold the existing BusinessServer gameplay gate for every service call.

- Load AdventureNavigation.Load(exactPath). The resource is
  server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz.
  Copy it to the published application or pass this exact package path; there is no
  missing-map fallback. Only this navigation resource is included here, not render art.
- Construct AdventureMovementService(store.State, navigation, store.Save, admission,
  timeProvider). The admission callback must reject other unsaved source operations,
  recovery/isolation, and gameplay action locks. Returning null grants only movement.
- Call Bind(characterId, peerId) only after authenticated selected ownership is
  established. A repeated bind by the same current owner preserves its session.
  State(characterId, peerId) is read-only and never resets the path/session.
- Strictly decode AdventureMoveRequest/AdventureStopRequest; take selectedCharacter
  and ownerToken from the authenticated server session, never from the request.
  Call Move/Stop and send the returned request-correlated reply. Requests supply only
  a destination, signed-in context and a monotonic sequence. The existing peer reply
  cache may replay a duplicate request result; the service never reapplies its intent.
- Tick(authenticatedSelectedCharacters) is the sole ordinary movement advancement.
  It is internally limited to one scheduled batch per 100ms even if called faster.
  Maximum catch-up is one 100ms step, speed is 4 Unity navigation units/s, maximum
  32 simultaneous moving actors and 16 waypoint transitions/actor/tick. Tick returns
  changed actor IDs to publish through the current authenticated owner only.
- A complete batch changes the one canonical position and both revisions/mirrors,
  then saves the whole snapshot exactly once. The service does not create arrival
  receipts, update map membership, invoke quests, or call the trusted teleport seam.
  Movement remains within map100; initial membership is owned by character creation.
- Include IsSaved in the global business save barrier. Save failure retains the exact
  unsaved batch, stops all pending routes, and blocks new moves. Checkpoint retries
  that exact batch at most once/100ms. Success does not resurrect any route.
  The maximum write attempt rate is 10 whole snapshots/s, independent of player count.
  An 8MiB maximum snapshot therefore has an 80MiB/s theoretical worst case; this
  bounded first implementation is not a scalability claim.
- Unbind(characterId, peerId) on leave/logout/disconnect/replacement. No destination,
  path, session nonce or rate state is persisted. Reconnect/restart begins stopped at
  the last durable position. Any external authority revision or position change
  retires the previous path before another movement effect.
- CanContact(position,npcKey) is only geometric range/clear-segment admission.
  Actual NPC/quest identity, source task eligibility, inventory and reward rules must
  still be checked by the owning server. Do not derive an arbitrary NPC from a client
  display name or auto-change player coordinates to an NPC locator.

Opcodes 2010..2014 are StateRequest, Move, Stop, Reply, Changed. The network and
scheduler integration belongs to BusinessServer and is outside this module's files.

## Run, after acquiring the shared build lease

Verified 2026-10-06: build passed with 0 warnings and 0 errors; 11 scenarios and
1686 assertions passed. `VALIDATION.json` is the preserved **initial historical**
run, before the checkpoint-recovery notification fix; its old source hashes must
not be presented as the final source version. See [version status](VALIDATION_STATUS.md)
and the later [authority regression](../AdventureHost/results/authority-regressions/movement-regression.json),
[regression manifest](../AdventureHost/results/authority-regressions/regression-manifest.json)
and [final real TCP manifest](../AdventureHost/results/final-20261006/manifest.json).

dotnet build tests/AdventureMovement/AdventureMovement.Tests.csproj -m:1 --disable-build-servers /p:UseSharedCompilation=false
dotnet run --project tests/AdventureMovement/AdventureMovement.Tests.csproj --no-build -- <repository-root>

The console host checks the real hash-pinned navigation, all five original NPC routes
using actual service ticks, step speed and collision, burst and duplicate clocks,
request replacement/stop, owner/session/generation/sequence fencing, death/isolation,
disconnect and restart, production state validation, atomic file reopen, failed save
freezing and exact-prefix retry. A 32-actor test verifies a single whole-state save
per tick rather than one save per actor.

These are navigation and persistence checks, not a Godot visual result. Full map,
ground, rendering, 887 map textures, font, and the four newly bound NPC model closures
must be present and rendered in the final client before claiming the world is playable.
