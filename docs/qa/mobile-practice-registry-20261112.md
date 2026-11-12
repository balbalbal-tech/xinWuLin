# Mobile practice registry backing QA — 2026-11-12

Scope: the real registry backing layer, not authenticated Peer/Host authority or learned-skill availability. This adds only a test project, its unchanged tested Program and documentation. No production authority or availability wiring is changed.

## Accepted result

- One controlled runtime window completed two serial stages: identity verification, then the real fixture. Both exited 0; the fixture reported **55 assertions with 55 unique exact expected labels**. No retry was used.
- Covered: actual backing/link-byte readback, registration/publication, foreign token/link rejection, unbind/retire, address reuse with new lifetimes, stale handle/token rejection, and malformed generation/session/character/position/facing/resource/link inputs. Each rejected preparation is followed by a valid preparation to check that its pool slot remains usable.
- The fixture explicitly confirms a boundary: repeated positive caller generation/session values can be accepted on a new handle. These values and the opaque token are not authenticated here.
- Runtime: 6.649 seconds; maximum sampled single/group RSS 86,249,472 bytes. Final evidence allocation was 1,044,480 bytes including the external tool records. Cleanup completed, both final process scans were empty, and the serial lock was released. These observed disk/RSS checks are not kernel aggregate quotas.

## Source and identity scope

The test entry was compiled once against 48 existing implementation libraries. An instrumentation-only culture-name normalization correction was separately compiled before the successful identity checks; the original failed identity attempt remains a failure, not a successful full build. No production library was rebuilt for this regression.

The fixed static identity covers 50 assemblies, 722 PDB source documents, 22 public PE resources and six private PE source resources. PDB EmbeddedSource count is zero. The fixture process actually loaded 56 assemblies: 30 in the strict project context (including the test entry), one verifier and 25 framework assemblies. The 48-library allowance is not an actual-loaded count. Identity-only verification was a separate process; run-mode verification recorded identities in the fixture process itself.

At `b9385d97327635785f3064646dde2a126eaa0293`, all 593 distinct repository production-source/resource inputs and all 48 project definitions were checked against the tested closure. The other 50 distinct source inputs are generated compilation semantics, not repository production files. The exact navigation blob is unchanged. The ordinary project/MSBuild command in the [test README](../../tests/MobilePracticeRegistry.Checks/README.md) was not executed; this is not a fresh full-project build or CI result.

## Limits

This does not test the Host controller, PlayerConnection authentication, RequireOwner/Wenshu learning receipt, durable Store publication, player-visible UI, TCP, movement/heartbeat, skill dispatch or Lua execution. Reading embedded map/catalog data is covered and is not Lua execution. No learning or casting permission for skill 42 is added.

The exact 55-label final acceptance gate was external; the repository Program checks individual assertions and duplicate labels, then reports its count. Retained evidence SHA-256: assertion log `a8e04e844e088f995aae11a97b1f53a6e0a306aa30ee955c60ae0254f456a518`; fixture-process identity `f7bbfae87d0ff60a2b12855c2f2770df7a33e27fcb77fcda3ee1c89676e6c4d0`; final result `e9751ac15153031d29e53cee2a8e888881b164be969698b394b877b8433015d6`.
