# Reached blue-NPC admission and bounded world-name lookup

Run905e4a restores the ordered NPC lookup, kind0, flag4000, signed-level selection, world/frame/template history, elapsed gate, current count, configured name Number, cap and final Rand100 comparison. Failed early gates do not consume RNG. A probability0 or >=100 still consumes Rand100. Template key is reread for the second query; the cap WORD is reread when clipping. Count5d78e4 remains an actual dependency and may create a missing map entry as in the original, rather than being silently replaced by a pure dictionary query.

Name90c752 uses the corrected44-byte AE0 stride and DWORD+40 Number. It scans the actual supplied AD8 bound, not AD4. NEW safety domain: an attempted read beyond explicitly observed backing storage throws, instead of capping the count or guessing adjacent memory. A matching early entry may still return before a later unavailable entry is reached. Both NPC name and stored converted name must be NUL-terminated in observed memory. No Unicode normalization is applied.

The original6db5c2 loader reads map INI Name through4ce422 and separately obtains AD8 from Npc_S.dat. Neither its conversion nor an actual world-specific INI/dat pair is invented here. Test names and world observations are synthetic explicit already-converted records. Full template selection remains the supplied9060e8 dependency, including its unresolved additional manager slot.

Acceptance only returns the original boolean. It does not directly run the D5 slice:9061b6 must independently re-resolve NPC and level and execute its flag, counters and preceding changes. This separation avoids treating a cached admission record as the execution record. No frozen constructor, Host startup or network path was changed.

Validation:27 checks passed, exit0 in3.01 seconds, no warnings/errors or guard trigger. Fresh original-body verification covers839 bytes. The existing120s/1024MiB/768MiB guard and shared runtime lock were retained. Tests cover every early return, delay and count rejection, probability extremes, wrapped negative limits, exact call order with cap reread, first-match return and unsupported AD8/storage mismatch.
