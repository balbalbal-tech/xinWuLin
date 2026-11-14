# NEW window-local read-only map place notes

This is not original-game persistent favorites. After a successful calibrated read-only coordinate location, the user may explicitly save that confirmed coordinate under a 1–24-character name. Later text edits do not change the saved candidate. Maximum eight notes; duplicate map/X/Z pairs and invalid names are rejected with a reason. Every note has keyboard-accessible view and delete buttons; the list is scrollable.

Viewing a note selects its exact catalog map and fills only the read-only X/Z draft. It does not locate the marker automatically, restore viewport state, bind an entity or send walking/portal requests. The user must explicitly choose the existing calibrated location action. Missing map images do not grant positioning authority.

Notes survive browsing other selected maps in the same window. Close/reopen, exit, changed catalog identity, player owner or player current-map change clear them. Callback guards recheck generation, live controls, catalog/owner/currentMap and exact retained note identity. Coordinate-name input participates in the existing keyboard-input guard.

Validation: actual pure note model checks cover bounded names/finite coordinates, duplicate rejection, capacity/delete, identity deletion, unchanged binding and owner/catalog/close invalidation. The complete real map View class (28 partials) and associated real helpers compiled with official Godot API: 55 inputs, no diagnostics. Only external SourcePrefabView.Descendants uses an explicit compile-only boundary; no View private member or helper is substituted. API output was not executed. This is not full Client compilation or native keyboard/layout/scene acceptance.
