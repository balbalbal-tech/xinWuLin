# Reached terminal probability and scaling

This adds an executable entry at 5cb7c1 to the existing terminal scaling owner. It queries the original probability dependency, always requests Rand(100), and only on signed sample < threshold queries/applies 5cf9be. Both branches subsequently query/apply 5cfc74. The failed branch retains the observed local34C instead of clearing it. Successful first scaling writes 1 before the second dependency runs.

The real mutable amount is shared with the existing two scaling methods. Arithmetic wraps at the original 32-bit addition and 64-bit multiplication boundaries before signed truncating division. Callback failure retains prior writes and poisons this one-shot entry; this is a NEW managed safety restriction, not original rollback/retry semantics.

Validation: 13,442 checks across threshold extremes, every branch, signed/overflow amounts, call ordering, flag retention and partial failure. BigInteger supplies an independent low-64-bit arithmetic oracle. Original 304 instruction bytes were freshly compared with the statically unpacked ELF. Original GS was not executed. The unchanged 120-second / 1024-MiB aggregate / 768-MiB process guard completed in 3.01 seconds without triggering.

Boundary: callbacks are explicit original dependency results, not fabricated NPCs or a recovered live RNG owner. This starts at the actual terminal entry with an explicitly observed processed amount. It does NOT connect Lua Z, record+44, or the early split-defense local270 subtotal directly here. The intervening amount transformations, later absorption/buckets and live NPC/Host integration remain separate. No frozen registration or chase files changed; no claim of complete 695 HP damage or network delivery.
