# NEW static directory to read-only coordinate draft

A portal row can explicitly fill its static entrance X/Z into the independent read-only editor. The current entity-results page has a separate OptionButton and explicit fill button; merely choosing an option does nothing. This deliberately does not reuse the existing ItemList left-click path, which can approach a current-map NPC.

The source must be the exact object in the current catalog and belong to the selected/viewed map and its matched projection. The player need not stand in that map, but changing the player's current map or owner invalidates the controls. All values must be finite and inside calibrated bounds. Missing calibrated editor disables filling; no coordinates are synthesized from runtime objects. Labels explicitly identify static map/name/spawn and do not claim live position or arrival.

Only X/Z text is written. No auto locate, viewport scroll, marker change, focus, clipboard, walk, travel or NPC interaction. The existing readonly draft lifecycle applies; ClearWindow retires the fill closure. Entity page/filter replacement invalidates the independent chooser through CurrentRows, so an old index cannot resolve against a new page. No changes to the genuine movement-coordinate editor.

Baseline66a40fbaca579cceda4c0a9a9402a3a5d32f0bcc. check_source.py verifies membership, selected-map/owner bounds, independent selector and absence of dispatch/presentation mutations. These are source assertions, not native interaction acceptance.

Fresh narrow official GodotSharp4.6.3 API compilation of both actual coordinate partials and existing dependencies with an owner facade passed: exit0,0.923s, no timeout, leader reaped and group empty. Four CS0649 warnings are only unassigned facade fields. No API library was executed. View changes passed exact subtraction: only fill closure cleanup and two UI hookup calls. No full-client/native GUI/original-image/network acceptance is claimed.
