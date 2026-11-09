# Weak task retention: final related real TLS combination regression

This validates production commit `bc5971aa22e278cd75f8c1b560040f3ca515ee8f` with the complete existing 389-check, 32-case authenticated loopback TLS suite. The generated Program is byte-identical to the earlier successful 389-check run. Of the 64 directly compiled sources, only `NewRebindTaskFormAdapter.cs` changed, from the strong-set implementation to the verified weak-key implementation. The restored project closure is byte-identical to the original TLS closure and contains no strong-baseline fixture class.

The unchanged `RebindQueuedHandoff/prepare.py --reuse-existing` preserved the pure fixture Program/project/manifest and hashes, then restored the original full TLS fixture. The run used a fresh `weak-retention-tls-fresh-root-20261109`; old saves were not moved, deleted or reused. No suite cases or assertions were removed. This is a new-source combination regression, not a retry of a failed or denied target.

All 389 checks passed across 32 real TLS scenarios in 79.00 seconds, exit 0. The unchanged bounded runner retained 120 seconds, 1024 MiB group and 768 MiB per-process limits, under the original shared runtime lock. Peak RSS was 793772 KiB group / 610940 KiB process. No guard failure occurred.

The outer disk monitor only adds a stop condition; it does not relax the existing guard. Starting free disk was 2456526848 bytes, above the unchanged 2.25 GiB preparation gate. A 100 ms monitor measured a peak increment of 8003584 bytes (about 7.633 MiB), below the 8 MiB hard ceiling. It would terminate only the guard's owned test process group if the ceiling or 2 GiB reserve was breached. Neither condition occurred. Final free disk after the run was 2448523264 bytes. The source hashes and preserved snapshot hashes were rechecked after execution. External dependency DLLs were not independently re-audited in this slice.

This verifies the related component combination, including previously added close/late-reply and borrowed-source refusal cases, not a complete production Main/Host or native-client acceptance. The prior isolated 36-check weak/strong GC fixture remains separate evidence.
