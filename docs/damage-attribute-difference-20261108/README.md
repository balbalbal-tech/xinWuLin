# Contiguous counted scaling to attribute differences

The existing mutable DamageCountedScaling owner now continues directly from its proven 5ca2e9 endpoint through 5ca5fe. No new amount is injected between these phases. Only effect IDs 10/12/13 read the five ordered source/target attribute pairs 191/192 through 199/19A. All ten reads precede negative-difference normalization and DWORD summation. Other effect IDs skip all reads and preserve the amount.

Target kind is checked before conditional source kind. Both kind5 use multiplier300, otherwise2000; the wrapped signed quotient uses denominator wrap32(sum+100), then wrapped quotient+1000 scales the existing QWORD amount with signed truncation by1000. A sum of -100 triggers a NEW fail-closed unsupported boundary rather than executing the original divide-by-zero. Prior counted-stage writes are not rolled back. Attempted/faulted phases cannot replay.

Tests execute the actual prior counted owner and this continuation, using explicit synthetic attribute observations and a BigInteger low-word oracle. They cover effect gates, read ordering, conditional kind reads, overflowing sums/products, zero-denominator admission and non-replay. Original789 bytes were freshly matched against the original static GS image; GS was not executed.

The result is still before equipment modifiers at5ca5fe, RNG and terminal scaling. No shortcut from the early split subtotal or to HP was added. Real NPC/manager bindings, complete695 damage and Host entry remain unclosed; frozen code is untouched.

Validation: 5,475 checks passed in 3.01 seconds, original 120s / 1024-MiB aggregate / 768-MiB process guard, exit0 without guard activation.
