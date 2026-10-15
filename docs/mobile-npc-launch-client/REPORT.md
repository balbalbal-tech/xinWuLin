# Explicit NPC network-test client launch opt-in

Current official BusinessMain.MobileBootstrap.cs blob1e4401730b8ad7d393630351c8d49004b10d5e9a did not forward the already published MobileBootstrapClient enableNpcDialogue option. The facade therefore remained default-off even when the server was explicitly configured for the new bounded NPC test.

The new client user argument is --mobile-npc-dialogue-v1, without a value. It defaults false. It requires the existing mobile-decompressed-bootstrap-v1 world and equipment-crossmap-v1 profile. Repetition, near-spelling/version variants, equals-value syntax, an attached positional true/false value and incompatible modes are rejected before any connection, using the existing startup error diagnostic. The flag is passed into MobileBootstrapClient's existing constructor; it does not issue241/240 or create menu controls. Enabled startup prints a concise NEW network-test/no-UI/no-automatic-RPC diagnostic.

Direct Godot user arguments, after the engine's -- delimiter:

    --business-world-profile mobile-decompressed-bootstrap-v1 --mobile-repeated-v1 --mobile-ordinary-creature-v1 --mobile-equipment-crossmap-v1 --mobile-npc-dialogue-v1

The separately authored Windows launcher uses two independent optional JSON booleans in runtime/business-launcher.local.json: MobileNpcDialogue controls only this client argument; MobileNpcDialogueTest controls only the server's --mobile-npc-dialogue-test true. Both default false. The server additionally requires its Bounded profile. The client does not accept the server-only Bounded launcher option. Setting the client key does not implicitly enable the server. The launcher implementation and its tests are owned by the paired launcher batch, not duplicated here.

The underlying facade remains explicitly callable by network integrations/tests. This launch change does not provide a playable NPC menu or select a dialogue automatically. Old server/profile defaults remain unchanged; actual24860 visibility and the existing facade lifecycle gates still control whether an explicit request can be sent. Original date/KMis/event chains are still deferred.

Changes: one existing BusinessMain launch file and one pure argument parser. A small executable links the exact production parser to test default-off, accepted supported profile, duplicate/malformed/value flags and mode rejection. Actual Godot compilation uses the previously verified complete4.6.3 tree with only these two source overlays; no import or visual QA is claimed. Validation:13 production-parser checks passed, parser build0 warnings/errors. Actual Godot.NET.Sdk4.6.3 Debug driver67529 naturally exited0 with0 warnings/errors in1m27.88. A first attempt54817 ended with csc exit137 without a C# diagnostic; the successful exclusive retry used identical source/SDK/project bytes. No cause for137 is asserted. Attempt logs remain local rather than being added to the publication.
