# NEW individual local waypoint deletion

Each local waypoint now has an explicit Delete button. Deletion removes only that waypoint from this window's ordered draft. The remaining entries are renumbered. The eight-point limit, fill-coordinate action, undo-last and clear-all remain; nothing automatically moves, transfers or persists.

Each point has an independent object identity. A row captures that exact reference and a row-generation token; deleting resolves the reference rather than a reused index or equal coordinates. Refresh retires old row callbacks before signal-emitting changes and checks both page validity and row generation after control updates. Detached old rows are cleaned up without continuing into a replacement page. Catalog, map, owner and view-generation guards remain.

Scope: LocalWaypoints.cs only, based on published blob 5bbe74d2e100edcfd88dcac7d1d5e55d17d67955. No held inputs or pending map changes are included. This does not add sorting or persistence.

Verification: source review and the follow-up reentrancy correction; combined actual Client API compilation passed at 2026-11-15 02:37:07 UTC in 60.404 seconds: exit 0, no warnings/errors and 12 existing CS9258 informational diagnostics. The graph combines storage bag-move changes, the independent non-Quanzhou NPC change and this waypoint-deletion source (1,653 C# inputs / 1,824 pinned inputs). The actual input manifest matches this source SHA-256 e15df36a33ff86a550d70e860d49d8e4708ef6af4455ea4421fd2172dcf71a36. All inputs remained unchanged and no compiler process remained. This is combined type evidence, not native acceptance.

Input manifest SHA-256: e402694fd5a5307007bc717338f27448bc977251782cfd6eebd638bf9cc59d77. Output DLL SHA-256: e62da8cef5e255ccb5eaf923298477ff3ae40cb06e41e71722d0b16ed34ae710. No generated artifact was executed. Native row layout, input event order and actual interaction have not been exercised. No gameplay request or real movement was executed.
