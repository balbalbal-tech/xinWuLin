# Mobile original RoleModel equipment preview

The existing original `$RoleModel` in `LegacyRoleBagForm` now has a real selected-character renderer in the mobile equipment page opened by I/F4. It reuses the existing `SourceRolePreview` transparent viewport/camera and `ActorView` original model, skeleton, weapon socket and clothing renderer. No server/codec/network packet or invented equipment state is added.

## Actual authority and lifetime

The real BusinessMain equipment consumer already passes the current `MobileEquipmentState` and `MobileBootstrapSnapshot`. The UI binds the actual immutable Hero creation, full Hero GUID, state reference/Identity, panel and UI epoch. It checks Active before use. The renderer holds that same state/creation and only advances by `AppearanceRevision` using `AppearanceEquipment`.

Initial82 and checked417 authorize the appearance. Inventory106, sending an equip request and the original99/101 empty ACK do not independently change it. The existing facade checks417 against inventory and the pending acknowledgement before publishing its appearance snapshot. Closing/rebuilding the panel frees the old preview via existing `ClearRoleBagPreview`/`SourceRolePreview._ExitTree`; the disposed preview is never reattached. Each new panel gets a new renderer. State retirement,43/44/map changes, character leave/select and connection retirement follow the existing BusinessMain panel reset.

The existing body1011/male contract and six actual items are retained: five mapped weapons (1001,1010,2249,2171,2177) and Blue Whale upper-body7595. All use `OrdinaryPlayerEquipmentAppearance.Select` and the same exact ActorView setters as the current world actor. Unsupported mapping or resource/attachment failure hides and releases the entire preview and shows a diagnostic. It does not substitute an unknown weapon/armor, keep the old weapon, or report equipment success. Actual unequipped state correctly returns to the original unarmed/base body.

## Source and explicit NEW adaptation

- Original client fixed28a9d045635b830e32b03ef55364de13c1c4f6d8: `RoleAttrPageForm`148..152 creates UICharacter3DModel at `$RoleModel`;314..319 uses Hero.CfgId;373..431 reads actual equipped slots and calls LoadModle with body/weapon parts. `UICharacter3DModel.LoadModle` uses source fashion parts and weapon resources.
- Existing retained `LegacyRoleBagForm.json` derives from original Assets/Resources/RoleBagForm.prefab at asset pin10997606fbcb870f23762487239e6a5fa9f7db72; official retained resource blob66f8085426932bd22d2d2027963a49eeefc1eda2. No resource JSON or art is modified in this leaf.
- NEW Godot viewport bridge uses the existing RoleBag preview's central260-pixel framing while preserving the original174×574 collider and anchor position. Source 3D rotation is normalized for its 2D anchor as in the existing bridge. Click rotates30degrees; it is not claimed as the original PanelWithMouse drag interaction. Rotation is retained across same-state inventory redraws and resets with equipment scope retirement. Mount, fashion toggles, foot effects, female/other appearance domains and arbitrary equipment are not enabled.
- The scene actor and preview share the actual appearance mapping but own separate render nodes. The preview stays in its original standing/weapon-idle presentation; it does not replay movement or combat or mutate gameplay.

## Local check

Launch the supported equipment cross-map client with its paired server. Open I/F4. Equip a real supported weapon, wait for server-confirmed update, compare the central model with the world actor after closing. Reopen and confirm the same current appearance. Repeat with another weapon, Blue Whale armor and unequip. Closing, returning to character list, changing map or disconnecting must not leave the old model or let an old rotation button affect a replacement panel. Unknown/missing resources should produce an unavailable-preview message, never another item model.

This leaf records a production Godot compile and source contract checks separately. It does not claim an executed visual, mouse-click, equipment-scene or video acceptance. The startup guide remains `docs/mobile-growth-launch/README.md`; this preview needs no extra flag or resource path.
