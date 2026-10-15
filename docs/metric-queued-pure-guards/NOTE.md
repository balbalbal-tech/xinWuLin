# Queued mobile walk/stand: actual Player and pure source predicates

This batch extends the already-connected QueueMetric rejection prefix. It changes neither wire layouts nor command cadence. The fixed mobile47→sourcekind2 and49(false)→sourcekind1 mapping remains an explicitly NEW metric bridge; mobile input positions/directions do not become native GS coordinate authority.

## Actual reads, in source order

After existing5aca52 flag100000 and5acce2 action5/6 gates:

1.5acd4e→5d0566 reads actual NPC byte1360. The later command bitmask0x1402c000 does not select command1/2, so no notification callback is reached, regardless of that byte's value. Its read is nevertheless retained and must be known.
2.5acde1→4b9eee reads actual NPC138&200. If set,5ffb94 rechecks the flag, reads owner index13c and resolves the actual Player pool. Nonnull Player's actual8720c&1000 rejects at5ace20. The synchronous per-call provider reuses the existing exact Registry/pool/current-wrapper resolver; it does not read cached WalkState.Player flags, synthetic test observations or client-provided data. Positive owner without an actual provider refuses. Nonpositive indices have the original pool's null result.
3. Signed A8>>6==2 rejects at5ace66. C1&8 then rejects at5aceb7. Fresh A8>>6==1, then fresh A8>>6==3 reject at5acf0f. Unknown read bytes refuse where reached, never become zero. Earlier rejection does not read a later unknown attribute.
4. Fresh action140==20 rejects at5acf44. Fresh action==23 rejects kind1 at5acf7e; kind2 takes the original early true branch5acf74.
5. Normal kind1 takes5ad3e7 default true without a skill lookup. Only now does the caller's5acaed..5acb23 resolve Player again and check8720c&40000. The action23/kind2 early-return path also reaches that gate. Unknown Player state is not suppressed.
6. Normal kind2 reads type15c; type3 rejects at5ad2da. Other normal kind2 reaches the mandatory SkillManager lookup5ad2fc, which is still unavailable. The source restoration stops here. The existing NEW metric walk path continues; no native validation receipt or empty skill callback is emitted. In particular Player40000 is NOT moved ahead of this missing source lookup.

The subsequent native5aca52 callbacks, FIFO-reserve successful suffix, flags80000 clear,5cdf62 and frame18e4 stamp remain unimplemented by this bridge. Even the fully evaluated kind1 validation predicate does not claim that the rest of native5aca52 ran. Action23/kind2's later callback5bb940 is likewise not executed. Existing NEW Registry freeze/Host input-refusal policy is unchanged.

The normal initialized byte1360 and all A8/C1 bytes come from the existing actual NPC construction/current authority overlay. This patch adds no constructor zeros or fallback defaults, and does not alter NPC A8 maintenance behavior. Source state is reread under the existing authority FIFO gate; Player callback additionally requires the enclosing Registry/shared gate and exact handle/lease/owner.

## Evidence and tests

GS ELF SHA-256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Full5acce2 and exact5d0566/5ffb94 excerpts are retained;5aca52 evidence is in the preceding metric-queued-admission-prefix batch. No original executable runs.

Single console exercises real current root/Player backing using test-only reflection, without production debug setters. It verifies Player1000 before unknown A8/C1; A8 mode2 before unknown C1; signed mode handling; C1 bit8; missing attributes; action20/23; source type3 walk; actual stop-only Player40000 timing versus normal walk's documented skill boundary. Refusal leaves queue version, contents, token, ledger and C/S unchanged. Normal actual walk and stop run source heartbeats. No separate client changes, synthetic packet numbers or sender-only helper are introduced.

Final driver51291 naturally exited0; Debug0 warnings/0 errors;165 actual root/Player/FIFO checks passed. Normal walk and stop completed real heartbeats. Validation includes the frozen forced-stop-maintenance FiniteMaintenance.cs SHA-256 ce33a699a21672d4834e9c1fc9248916b5b4524ed38f7227b0819236a16da4de; this batch does not modify that dependency. The previous metric-queued-admission-prefix and companion-stop source files are retained as preimages.
