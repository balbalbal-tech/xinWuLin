# Mobile network NPC menu

With the existing default-off `--mobile-npc-dialogue-v1` cross-map test flag, explicitly clicking the visible Li Fengshou requests RPC 241. A completed RPC 41 snapshot now opens the retained `LegacyNpcMainWindow` panel. Its authored labels, buttons, frame, fonts and textures are reused. A choice invokes the existing facade RPC 240 with its original insertion index, after stable display sorting by `Order`.

The Host must independently enable the bounded NPC dialogue test. This remains the explicitly NEW cross-version test adapter for the actual fixed Lua learning NPC; it does not enable generic NPC scripts, Input, text-ID formatting, dates/KMis or unsupported producers.

## Source behavior and small adaptations

`jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`: `NpcMainWindow.RunFunc` captures each cache insertion index before stable sorting and opens the window after the RPC callback. `NpcPanelCache.Reply` sends that index. Closing the original window does not send an exit choice. This implementation likewise closes locally without stopping receive synchronization or sending RPC 240.

Raw name and body use a newline join; unavailable Text4UI 404 and gossip fallback are not synthesized. Escape while this specific panel owns the modal is an explicit NEW local-close protection. Other Escape behavior and reconnect-modal priority are preserved.

Only complete EOF snapshots display. Pending responses disable all choices. Nonzero errors display actual server text and disable cached options. Zero-choice text remains visible; an empty zero-choice response closes the panel. Closing an in-flight panel prevents its late response reopening it. Owner, scope, controller creation identity, response sequence and panel token are checked before choice submission. Scope retirement or disconnection invalidates the view; existing reconnect UI reset closes the window immediately.

## Assets

Existing `client/assets/ui/source/LegacyNpcMainWindow.json` comes from `jianxia2` commit `10997606fbcb870f23762487239e6a5fa9f7db72`, `Assets/Resources/NpcMainWindow.prefab`. The five original dependencies already exist in the repository. Their exact Git object identities are recorded in `SOURCE_PINS.json`; no assets are replaced by this change.

## Focused verification

Actual Godot.NET.Sdk 4.6.3 Debug build and headless retained-panel fixture check completed-only display, stable equal-order sorting, original index callback, duplicate suppression, local close/stale callbacks, zero-option content, error text and foreign-modal priority (12 checks). This is real control/resource loading, not an interactive visual review or a replacement for prior facade/Host TCP tests.

To run the fixture in a disposable copy of the complete client project, copy both `tests/MobileNpcMenu/MobileNpcMenuCheck.*` files into the client project root, build its existing project, then run Godot headless with `--scene res://MobileNpcMenuCheck.tscn`. Keep original UI assets present. The fixture injects only its minimal adventure/modal shell and does not import maps or run native GS.
