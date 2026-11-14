# Entity directory first/last pages (NEW)

The existing map entity directory now offers first/last page buttons when the filtered source directory has at least three pages. It retains the existing 60-row page size, filters, and previous/next controls. The buttons only change the local directory page. They do not select, locate, approach, attack, interact, or transmit requests.

The production change is a new partial helper and one call in `FillNpcResults`. Callbacks require the captured row generation and current view, visible/live attached controls, and an enabled button. An older list callback cannot change a rebuilt list.

Base: b5297dc2e14a91d2646ce7752876c924fb34d3a0, preserving its ordinary-detail sort reset. This candidate does not contain the separate portal return-focus change.

Validation: the source wiring check passed. The nine checks in Program.cs use explicit Godot doubles; a separate official Godot 4.6.3 API compile checks the actual helper with an explicit owner facade. The fresh bounded run on 2026-11-14 passed all nine controlled checks and both compilations (exit 0). All process leaders were reaped and groups empty in 1.459 seconds; no timeout. The API output was not executed. Neither is a full View or Client build, and neither exercises a real Godot scene or native layout. Native keyboard, compact layout, and large-directory paging acceptance remain pending.
