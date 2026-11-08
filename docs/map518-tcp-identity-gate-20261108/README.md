# Explicit-source identity gate over real loopback TCP

Depends on `0011d7cd5210a9f62835562798a1623c30de7d05`. Defaults and map availability are unchanged; 518 remains closed.

The existing request version/profile/catalog comparisons and result accepted/catalog/position comparisons are extracted into `NewConfiguredWorldIdentityGate`. The real Host and Main call those predicates at the same points in their existing gates. All authentication, directory authorization, mode, NPC, quest, population, runtime-map, and navigation checks remain outside and unchanged. The Main retains an explicit null-position guard for nullable-flow analysis. This is a predicate extraction, not a new authentication protocol or an activation flag.

## Why the scope is explicit

The existing verified Host binary predates the new catalog APIs. Compiling just the new catalog produces a different CLR type from the one used by that binary. Compiling the full Host source against it also requires recompiling dependent combat sessions with that catalog type. This test does not patch private fields, fake that binary's catalog identity, substitute a permissive Host, or retry a full build.

Instead it executes the exact production identity predicates with the actual shared FrameCodec on fresh IPv4 loopback TCP connections. The client identity comes from the actual startup input loader; the server identity comes from the actual explicit catalog loader. Cases are matching identity, legacy one-sided selection, changed digest, wrong version, and wrong profile. The probe deliberately sends only denied results, including when identity matches: it has no authentication or save/session authority. Pure result-predicate controls separately cover matching accepted fixture, denied result, missing position and wrong identity.

No access token is created/read, no save or Host is started, no map is mounted, and no successful authenticated entry is claimed. The network probe's always-denied reply is test-only and clearly separate from production response generation. Default-map compatibility is checked against the previous predicates and existing startup fixtures.

The actual Main and Host call-site replacements are statically checked; those full classes are not rebuilt in this focused component. Real authenticated Host/Client handshake, engine mount under this new startup mode, and visual acceptance remain pending. Existing actual MapLoader engine proofs do not close these integration gates. No display permission workaround is attempted.

Result: 47 checks passed (17 startup plus 30 TCP/predicate controls), 0 warnings / 0 errors. Original guard 5.02 seconds; group RSS 397176 KiB / single RSS 285360 KiB; no trigger. Five actual loopback connections were closed and the listener stopped. No authenticated entry or mounted map was produced.
