# Remote equipment417 state consumer

Fixed mobile GameSessionHandler3297–3309/4632 routes417 by full Player GUID to Player.LoadAllEquipItems87–100 and ResetAppearce. The equipment list is the same Player82 tail: U16 count followed by U32 slot and complete inst_item_prop. This codec reuses existing full item readers/writers, with existing payload/collection/string budgets.

NEW bounded state admission: remote-only explicit allowEquipment=false by default; at most42 unique slots0..41, whole payload validated before one application. Unknown full GUID is a strict complete-decode no-op (original skips the remaining payload). Hero is excluded. Count0 clears equipment. Same entry/creation/path/HP overlays survive417; repeated82 replaces equipment;83 recreation does not inherit it. Serialized owned overlay prevents callers mutating state through nested item lists. Projection exposes a detached equipment list; it does not resolve network asset paths.

No live facade enables417 or nonempty82 in this batch. Existing profiles keep the default gate closed. Later exact equipment-preview profile must pair real owner inventory and verified item-type resources. No equipment server producer, Hero inventory change, rendering or gameplay claim here. Original99/101 acknowledgements are UI notifications, not inventory snapshots.

Validation: one Debug console build,0 warnings/errors;15 real codec/state checks passed, driver43701 naturally exited0 at2026-10-15T15:26:40Z. Covers malformed/trailing payload, collection budget, invalid second slot atomicity, empty replacement, repeat82,83 recreation, preserved path/creation and detached snapshots. No Godot or Windows runtime test.
