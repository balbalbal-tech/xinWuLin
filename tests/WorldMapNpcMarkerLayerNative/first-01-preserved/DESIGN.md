# Map25 optional original-qualified NPC marker layer: isolated design

Basis: exact65-row source/current projection comparison in docs/world-map-ui/npc-marker-layer-design-20261110. Original map25 static marker predicate is same map/nonplaceholder/charFlags.isShowMinimap;55 rows qualify. isHideName is false for all65. Do not substitute the51 MapNpcshow curated-left-list rule, infer other maps (including106TID), or claim live original availability. Index55 binds projected map/spawn/prototype/name/X/Z/entityId/retainedrowhash. Original binary rowhash is not independently rederived in this narrow comparison.

Baseline: verified4824 labels View69cf plus444 curated/helper442/c53. View candidate8c3e, two additional production files. No production applied. No runtime planned until resource budget and explicit window are approved. Source-data55 is not an action permission utility.

## In-place behavior
Independent checkbox only on map25: NPC图标：仅原版静态资格（泉州）. Default unchecked keeps all current sourceNPC icons. Only those icon.Visible properties change. No BuildWindow, no catalog/row mutation, no sourceName/location changes, no walk/portal handlers. The sourceNPC directory, query,51-curated mode, selected static confirmation outline and confirmed point-walk marker retain their existing node instances. Monster, portal, self/runtime markers unaffected. The existing3 portal short labels retain position and their original conservative collision reservation (including hiddenNPC space); they are not recomputed or moved by the toggle.

Counts describe rendered NPC icon bindings, not all live NPCs: visible/rendered, original source qualification55 and current image match count. Tooltip states55 and51 are independent. Unknown or identity-mismatched sourceNPCs cannot gain original qualification. In original mode they can be omitted, but remain in the separate directory and retain existing allowed actions.

## Lifetime
Reset to all on public SetCatalog, actual current-map/owner epoch change, explicit Open after closed, Close, scope change, and explicit SelectDetail (including reselecting same map). Returning from overview through explicit selection therefore defaults all. Same-map normal zoom/fit/passive resize/internalRefresh can rebuild preserving the mode. On exit the state closes; later Open resets. No hook in generic ClearWindow/BuildWindow, no new asynchronous work.

The old checkbox closure checks view generation, current selected25/detail, captured owner epoch and exact catalog reference, current valid choice/holder and holder belonging to current imageScroll. A callback from closed/rebuilt/replaced owner cannot change the new flag. Mode switching in place does not force pending TextChanged to be captured or discarded, so actual input controls remain intact.

## Planned native counterexamples
Real map25 65→55→65 under actual checkbox input, with3 portal labels and full NPC list unchanged. Curated-list51 independent. Before toggle physically right-locate one of10 ineligibleNPCs, then verify its static confirmation outline remains the same visible node/position even as only its source icon hides. Preserve raw search/coordinate control instances and text. Same-map zoom/fit/resize preserve original mode but retire old checkbox; explicit reselect/other map/Close/catalog/owner/scope reset all. Late old callback must not hide new owner's icons. Exact row identity mismatches must not gain qualification. No new Main/network/permission flow. Representative widths alone will not be presented as full window/pixel/OS acceptance.

Prepared only; no new test run, cap change or fixture workaround.
