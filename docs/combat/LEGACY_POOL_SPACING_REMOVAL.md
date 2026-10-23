# Remove artificial legacy pool spacing restrictions

The owner's source-first rule supersedes the earlier request for 5–6m test spacing. This small change removes two actual spacing gates; it does not restore original GS distribution by itself.

## Exact scope

Shared MobileConfiguredSpawnCatalog no longer requires minimumSpacing=5 or maximumNearestNeighbor=6, and no longer checks the nearest monster distance. Those two old JSON properties are optional nullable legacy metadata and are not used to drive gameplay. Missing properties are supported structurally; unknown properties remain forbidden. The exact existing deployment digest is unchanged, so arbitrary edited layouts still fail source/deployment identity validation. A new source-world configuration does not need these artificial legacy metadata fields because it has its own source-driven schema and reader.

ConfiguredOrdinaryPopulation.Preflight no longer rejects pairs less than five metric units apart. It still requires the original fixture count, canonical descriptors, unique unreserved UIDs/slots/native cells, exact native projection and region/cell coordinates, world identity, map navigation disk clearance and a real path. No source, collision/navigation or UID safety gate is removed. No arbitrary radius is substituted for the deleted spacing rule.

The fixed 24 test positions and quantity, original embedded bytes/digest, retained NPC entry and separate 28-entry passive camp remain unchanged. They are legacy isolated fixtures, not original GS map distribution. No old data or save is deleted. GS source HP144 and source respawn540 game frames are untouched; the legacy camp HP1440 remains explicitly NEW, not original HP.

## Actual source-world relationship

BusinessServer.MobileBootstrap selects SourceWorldPopulation when SourceWorldEnabled; only the alternative branch creates the old 24 configured pool. The original source-world population never passed through these two legacy spacing checks. The separate source map catalog reads GS INI sort/number fields and Npc_S candidate anchors. Requested attempts, anchor count and actual admitted live NPCs are different quantities. Existing NEW attempt-index modulo anchor cycling is not claimed to reproduce original GS random selection. Removing these checks does not change that selector, establish a coordinate transform or authorize unsupported AI/combat. Original GS source selection and map projection require their own source-evidence integration, not a replacement uniform grid.

## Verification

The real Shared project and new pure test built with official .NET8, checked arithmetic and warnings-as-errors, zero warnings/errors. Fifteen checks passed: the exact deployed fixture remains25 total/24monster; absent/null/changed spacing metadata and sparse/dense coordinate mutations reach the unchanged digest rejection rather than the removed spacing restriction; prototype, duplicate UID/nativecell, population, projection and negative native coordinate checks still reject at their original gates. These mutations are intentionally not accepted as trusted source spawns.

The first reduced cloud snapshot lacked the existing alias config resource; copying the exact existing config inputs resolved that snapshot-only build failure. It is not a production dependency change. No listener, game, original binary, navigation rollout or old save was run. Full integration results are recorded separately when available.

## Final exact integration

An independent source copy at commit 1915d43c5013628b91afa4fa7a01f351db87ef45 plus the four frozen code paths built the complete client, Host and pure test with zero warnings/errors. The 15 pure checks passed again. All 71 actual Host restore projects and 2626 required closure inputs were present; 2824 merged source files had no drift. Seven client and four Shared embedded resources remained byte-identical, including the unchanged legacy24 layout. Neither Host nor client was run. This confirms compilation and those pure rejection checks, not original GS population or gameplay acceptance.
