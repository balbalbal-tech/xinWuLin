# Reached blue-NPC movement increment

This slice starts only after the original9061b6 has selected its configuration and reached9062be. It does not choose whether an NPC becomes a blue NPC. Original905e4a eligibility, world counters, elapsed-frame checks and BornRate RNG remain outside the slice.

The fixed original5660-byte blue_boss_settings.txt is retained verbatim and hash-verified. Each of its99 data rows has MoveSpeed0. The existing KTab raw reader and integer-cell semantics project the named field to the selected configuration's unsigned low WORD. This is not a complete manager loader: its stored original row count versus populated rows leaves an additional selector slot unresolved. No99-row snapshot is presented as a complete live manager.

ApplyReached9062be first reads the current D5 as an unsigned byte, then reads the selected unsigned WORD, adds and truncates to byte. It writes D5 even when the increment is zero, rereads the signed byte for attribute99, and rereads again for attribute9A. It neither saturates nor caches across the actual attribute writer. A subsequent explicit60a824 invocation reads that same mutable D5.

The test starts with a source-backed kind0 NPC template row, binds its D5 through the preceding reached component, and applies each source row's observed selected increment. This does not prove that every blue row would be selected for that NPC or that all prior gates passed. Synthetic overflow and callback-mutation cases are separately labeled as arithmetic boundary tests, not original nonzero MoveSpeed values.

No frozen construction entry, NPC pool, Host, world counter or network path was modified. Initial attributes99/9A writes are not a replacement for all subsequent9061b6 effects. Actual object lifetime and later D5 overwrites remain independent.

Validation:444 checks passed in3.01 seconds, exit0, no warning/error or guard trigger. The original shared lock and120s/1024MiB/768MiB limits were retained. Full source pinning covers4212 original code bytes, in addition to the preserved original table.
