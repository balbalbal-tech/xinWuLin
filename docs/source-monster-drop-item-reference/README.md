# Exact drop-row / canonical item references

`references.ReadDropItemReferences(monsters, sourceRowId)` composes the authenticated reference reader and typed INI loader with the authenticated embedded canonical item corpus. `table.ReadItemReferences()` queries any supported typed drop table. The complete signed integer Genre/Detail/Particular tuple is used without aliases. Every matching numeric descriptor is returned with original source/table/line/hashes, full header layout and raw JSON. No first-match selection, item admission, creation, death hook or RNG consumption occurs. Rows with defaulted tuple fields retain that fact. Unsupported tables do not silently produce candidate choices.

## Authority and boundaries

Native selected-row offsets 0/4/8 are Genre/Detail/Particular. The selected call passes these in ESI/R8D/R9D; constructor 0x779c3a forwards them in ESI/EDX/ECX to dispatcher 0x77aea6, which calls 0x78c5c2. Attached byte-hashed static excerpts establish this chain.

**This exact source-tuple query is NOT native lookup equivalence.** At 0x78c5c2 native lookup truncates Genre and Detail to bytes, then forces Particular=1 for truncated tuples (2,14) or (1,6); otherwise Particular is truncated to a WORD. This query intentionally does none of that. Exact unmatched results must not be read as native lookup failure. Native map population, duplicate precedence, category-specific dispatch and item transaction authority are not established by a canonical numeric match. MagicRate meaning remains unassigned.

Canonical corpus: revision 5988037fa7f800370581c30c23d3b12a37655a9c, expanded SHA256 a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7; 180 decoded tables, 15 opaque, zero unavailable; 38,339 numeric descriptors. Opaque data remains unknown. Multiple tables and differing header layouts are separate flags; no normalization merges them.

## Bounded validation

Actual BusinessHost compilation passed with zero warnings/errors against existing built project dependencies, no stubs. Configuration-only checker passed 22 checks. Pinned drop027 has 12 rows: 11 unique exact matches, one ambiguous tuple (2,1,11), with other.txt and other1.txt both preserved (13 candidates total). Zero-weight rows remain visible.

Across 383 indexed drop INIs, 367 supported tables expose 2,113 rows: 1,528 unique, 572 ambiguous (all multiple-table, none differing-layout in this corpus), 13 with no decoded exact match. Six nonpositive Count tables, nine outside the safe ASCII projection, and one duplicate-section table stay unsupported. Full unmatched tuples/source hashes and issue counts are attached. The high-value 258/1/11 test remains unmatched rather than silently becoming 2/1/11.

Checker: build the actual Host first, build tools/source-monster-drop-item-reference-check, then pass the referenced-content index JSON path as its sole argument. Index SHA256 is pinned in the checker. No original binary or gameplay execution was performed.
