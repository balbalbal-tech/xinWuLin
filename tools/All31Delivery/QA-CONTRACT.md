# Read-only All31 normal-input QA contracts

Product source: frozen client083c8f0b…bf80d4e. No product changes here. Actual engine only root; Windows NOT_RUN.

## Actors and UI paths
`ConfiguredWorld_<mapId>` is the mounted world root. The presentation child is not explicitly named: recursively find `Actor_<EntityId>` within that current root, rather than inventing an absolute middle path. Source NPC and Monster actors use this identity. Their label is `SourceIdentityName` (Label3D), with original source name. Source model roots live under `SourceProjectionPose/Facing`. Actor `EntityId`, `Dead`, `NativePresentation`, `ModelPath` have actual generated Variant getters.

Portal carriers are `PortalNpc_<SpawnId>`. A synthetic supplementary guide has a child `Actor_<0xE0000000+MapId>` and source-independent NEW identity; do not count it as a source Monster/NPC row. Source model0 portals deliberately have no original body; pulse/guide choices remain marked NEW.

Original NPC read panel: `NewNpcReadSourcePanel`, `NewNpcReadBody`, `NewNpcReadOptions`, original source option row button names from the model. Use actual visible clipped button intersection/normal mouse, not `emit_signal`. Quest1201–1203 executable entries are map1 only; other map task menus remain readonly.

## Health and readonly distinction
Candidate actor child `SourceOverheadHealth` is the original atlas-based Control. It is created only after a fully admitted complete HP snapshot.9 protected source Monsters have no HP child at all and expose `all31_readonly_reason` metadata; normal selection displays that reason and sends no Attack.12 maps have no candidate HP (including67's one readonly Monster), so no health nodes there is correct.

Actual generated bindings expose HP bar `ScreenBounds` (Rect2) and `ChangedDraws`; State is an ordinary CLR class, NOT a Variant property available via GDScript `get`. For authoritative generation a readonly generated field getter `_newConfiguredCombatLife` exists on Actor; using it is diagnostic only. Full HP values can be validated from complete hashed wire snapshot plus a readonly C# inspection of bar.State if needed. Never inject state or call production setters.

Bar `_Process` priority110 executes after normal actor/camera work. Wait for actual projection processing, especially on the new bar's first frame. Anchor is actor.GlobalPosition+(0,.08,-1.12), pixel unit .007 along camera horizontal. Project anchor and anchor+horizontal*.007; their screen distance is scale. Bounds is center projectedPoint, size100x5*scale (offset50x2.5). Visible iff authoritative bar has value, actor tree-visible, not Dead, anchor not behind camera, and viewport.Intersects(ScreenBounds,true). Offscreen healthy bars MUST hide. Dead candidates hide bodies in this All31 mode (source-motion flag is mutually excluded).

## World map and travel
Open by normal M or header button. `ConfiguredWorldMap` owns `WorldMapWindow/WorldMapPanel`; search input `WorldMapSearch`; choose map by `WorldMapSelect_<mapId>` or `WorldRegion_<mapId>`. Original content has189 catalog references but only server playable31 are admitted;168/170 keep explicit NEW point-road text.

In current map detail, each portal row has an HBox containing actual destination text (`name → destination`) and action button `WorldMapPortal_<SpawnId>`. Multiple NEW-guide options reuse the same SpawnId/button name under different parent rows; locate via parent destination text and real visible geometry, never the first matching name alone. Buttons on other-map details are disabled (`需先到达此图`). Current available action is `前往传送NPC` with tooltip explaining walk-not-remote-teleport.

Clicking it sets pendingPortal and closes map UI. If farther than1.8 source XZ distance, real normal movement is requested. Only once authoritative position is within1.8 does Main send TravelRequest. The server controls changed epoch, source/destination and roster, then complete health. Do not emulate selection by signals, direct method calls, packet injection, or edited position. Preserve portal/NPC/Monster/ground priority and modal capture.

## Lifecycle evidence
Compare complete round map/runtime/epoch/instance/subset/checkpoint/hash; never judge partial pages as actor truth. Map1 native attack leaves75HP; travel away/back and restart must preserve instance/life/HP via authoritative store. Empty snapshots are a complete published state. Only same map1 source death affects1202; external-map kills must not produce task credit/XP. Guide autoRead is map1-only, no outside movement interruption. Old pages and stale actors from prior epoch must never become current.
