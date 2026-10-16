# Actual selected remote-player pane

This leaf consumes the real same-map `RemotePlayerScope` and its rendered actor. Left-button press/release uses the existing `SourceClickGesture`; the release is re-picked in the physics tick, including ordinary-object occlusion and current scene solid collision. A drag, GUI-owned click, changed connection/map/scope, replaced full-GUID creation or death lifetime cannot select or retain the old target. Selection emits no packet and initiates no approach. The existing finite renderer admits remote type11; the source's broader type12 domain is not enabled.

The selected pane binds actual `scope.Project(entry).Name`, nullable `Level`, `Health64`, and `MaximumHealth64`. Unsupported level/unknown health is `—`, never a fabricated zero. Level1..2 and live84 capability checks belong to Networking; this UI does not infer a successful upgrade. MP is unknown and its fill/background are hidden. The actual Male1011 contract uses the original `nam` icon. Source social/player actions and AutoCombatTarget side effects remain unbound.

## Original code and art

- Original client: `balbalbal-tech/jian2Code` at `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `SecondHeadForm.cs` and `SecondHeadData.cs`; cache evidence in `mobile82-flags-full-search/cache/`.
- `SecondHeadForm.SetInteractiveGO` selects types11/12. `OnReset` reads Name/Level/HP/MP; `myOnAttrDataChanged` only listens to1003..1006, not level slot4. The live level refresh after84 here is explicitly **NEW**, not recovered original automatic level redraw.
- Existing official resource `client/assets/ui/source/LegacyMainWindow.json`, b2ea98054a5fac7c144548275bf6b93fd798506d Git blob `8cc2d99dd50e79697ba3edfe5b61e04d352442ce`, contains the original `Assets/Resources/MainWindow.prefab` NGUI branch. Original asset pin `10997606fbcb870f23762487239e6a5fa9f7db72`; source prefab SHA256 `4041f656a7e2ddebf4ce15f2860f949f1eb9db0ee0fcc1650c998d12707709a4`.
- `LegacySecondHeadForm.json` is an exact node subset: all13 `$SecondHeadIcon` nodes plus their3 original ancestors, in original order. Node objects, file IDs, transforms, label/font/atlas data and1920×1080 top-center layout are unmodified. Retained ancestor child references are intentional: SourcePrefabView skips omitted siblings.
- Existing official dependencies: UI_BG_9edae7ec1a.png blob `ab9e173a7d5b898b86e373e6e1fb0b98f00e07f8`; UI_Login_73fd9578ab.png blob `0d0d70795321298eda23352f8399c250d832ac29`; UTM CAFETA_98_04d2424978.ttf blob `17e8ea57b11bd91e9f06ac86254de6f128c922ce`. These are existing assets, not new replacements.

## Explicit differences and boundary

NEW read-only Godot bridge, source-distance-squared70 threshold using current rendered actors. It clears an out-of-range/dead target immediately; the source has auto-open state and0.1s alpha transition, which are not reproduced. HP background is dimmed to avoid its source full-fill texture falsely appearing full; unknown MP renders `—`. The source icon click popup, friend/trade/team/PK and AutoCombatTarget behavior are disabled. No EXP is disclosed for other players.

The only modified existing production file is `BusinessMain.MobileNpcInput.cs`, based byte-for-byte on the frozen second growth UI leaf compiled by driver16827. The independent new overlay does not mutate either prior frozen leaf. A small hook runs remote observation/input/physics; original NPC logic and real261 menu remain intact. Source-only checks and a production Debug compile are recorded separately. No Godot scene, actual click, screenshot, visual or network-driven UI runtime acceptance is asserted by a compile result.
