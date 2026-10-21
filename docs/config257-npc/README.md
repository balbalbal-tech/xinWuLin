# NPC configuration slice, reconstructed after workspace loss

Formal256 baseline 81a39eacd1a712be0c3163daddf09d4bfdab67ed.
This is NEW build-time presentation admission, not original arbitrary NPC import.
The JSON controls five existing prototype/model bindings, model/prop resources, stats display, and fallback headings. Run tools/generate_ordinary_npc_presentation.py then --check; rebuild client.

Actual consumers: projection uses exact prototype/model pair; adapter uses catalog model/prop/heading/stats; MobileBootstrapAssets verifies actual manifest membership and complete GLTF dependencies. No packet-controlled paths. Null/empty paths rejected. Canonical wire weapons must match configured prop, unsupported left weapons rejected. Existing identity, scope, lifetime, async cancellation and publish guards remain.

Player branches unchanged. No AI, drops, reward or spawn permissions added.

Prior lost-workspace PASS results are historical only. Current validation is recorded separately after execution. Asset tests need actual converted assets; focused projection tests do not prove Godot visuals or asset loading.

## Spawn-data increment

config/ordinary/npc-spawns.v1.json now owns the 33 pre-existing spawn definitions. tools/generate_ordinary_npc_spawns.py generates the data lookup inside shared/New_MobileOrdinaryDefinitions.cs. Existing named collection ordering and profile opt-ins remain unchanged. The generator requires exactly the spawn IDs referenced by those collections, rejects duplicate IDs, nonfinite coordinates, non-horizontal placements, invalid heading, invalid weapon/ID integers and control-character names.

Original source identity/positions are copied exactly from formal256, with all float32 bit values checked. Deployment membership and generator are NEW policy, not a recovered generic GS spawn importer. No new spawn ID, automatic enablement, AI or loot is introduced.

Server New_CanonicalCreatureState.SelectCombatSpawn and client ForMap/projection consume this same generated catalog. The server's pinned original template and ValidateTemplate gates remain intact; edits to original root-template fields may intentionally fail those gates. This slice supports configuration changes within existing downstream spawn selections, not arbitrary source-template replacement.
