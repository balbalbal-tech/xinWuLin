# Actual NEW NPC read-only interaction acceptance

The existing configured-world BAT/menu26 now passes the same pinned NPC source catalog to server and client. It does not enable quest acceptance, completion, progress mutation or rewards. Original saves are not migrated; the world save schema and inventory stay unchanged.

Cloud Godot4.6.3 Mono headless run20261026T164854Z passed actual movement/contact, mouse opening of source NPC menus, original publisher/verifier dialogue pagination, source function preview and an NPC with no source choices. Delayed replies after M/Escape/travel cannot reopen old UI. The 31.2-second delay test kept the same connected session/epoch and explicitly verified expired-token rejection; disconnect/reconnect was separately exercised. Twenty explicit TCP negative cases passed. Quest transitions and reward writes are both zero; before/after inventory/task projections match.

There were101 ground clicks,10 NPC clicks,14 UI clicks and14 paired wheel press/release events. The offline audit verified635 authoritative positions,4,665 rendered frames and4,662 segments with no errors. One WARNING belongs to the deliberately induced disconnect; there are no engine script errors. Three earlier harness runs are preserved: synthetic wheel presses lacked releases, leaving Godot mouse-focus capture on an old row. Fixing the test event lifecycle removed that blocker without modifying product pagination.

Runtime DLL SHA256:
- Client:9fd037273120005fd72f9a89d3447eae2e7a227429208e3508694b3396afa639
- Shared:c5416b690fc0feeec9d3fc67deb63b377aee7a119e32944c369d5b6151583a8e
- Host:44384242155581dbfddef11b4ea4a9923f2caeb3354000741884e4c58a70dfa5

The source matrix covers1,152 retained NPC definitions, while the current31 maps contain748 source NPCs. In that31-map subset there are1,090 source quest-role choices and153 function-source choices, covering608 unique quests. These are source/menu counts, not608 executable quests or748 separately mouse-tested NPCs. Missing/unverified models use the requested Wulai placeholder. Before/after dialogue previews are not a claim that all TalkNPC condition narratives are implemented.

The original NPC frame, row grid and font assets are reused from existing main. Eligibility is not inferred from names or model appearance. Original opcode/server authority has not been recovered for this NEW feature. All execution buttons remain disabled; source previews are clearly labeled read-only. Actual task execution is a later, separately isolated stage.

This is not Windows/GPU pixel acceptance or all-scene completion. See the neighboring source-tool and actual-runtime evidence packets for reproducible hashes and verification entrypoints.
