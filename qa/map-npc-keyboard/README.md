# NEW explicit selected-NPC approach

Base: a9008c9aecb0884a5504093b9b1e516a237ef500. One View source change. The existing NPC list mouse ItemClicked approach block is byte-for-byte retained.

Keyboard selection now exposes an explicitly labelled approach Button; selection alone never sends. Activation re-reads the selection and uses the same state RequestNpc and synchronous NpcWalkRequested event. Curated, remote-map, monster and non-source rows gain no approach permission. No SourcePoint, journal or transport source changed.

Each selection retires the previous button with a local selection generation. Activation requires current row generation, exact catalog, owner/current map, live list/results/button ancestry, allowlist and current single selected row, then RequestNpc performs catalog-row identity validation. Cleared selection cannot dispatch. Close/reopen and list rebuilding invalidate the view/row generations.

Fresh 53-source real map-class compile: 27 View partials and existing real dependencies, with only the existing external SourcePrefab boundary facade. First run failed because ItemList has no NothingSelected signal; that unnecessary subscription was removed, and the failure is retained in RESULT. Second run exit 0, no diagnostics. API artifact was not executed. No pure/native input or server interaction was run. Tab/Enter/Space behavior still requires native acceptance; compile is not such acceptance.
