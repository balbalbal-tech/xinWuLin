# Held absorption record registration/removal tails

This finite owner makes record membership, active byte36 and managerBB8 marking observable. At reached60c3e9 it appends FIRST; when ownerCD4 and argument4 are nonzero, sets active36 BEFORE the required70f8ae callback; only after callback return writes BB8[skill18]=1. It stops at60c4e8 before subsequent skill-family lookup/notification. A registered record with CD4=0 is not automatically active.

Removal begins at reached60c90c, AFTER60eb36 and match/state handling. If active36 is nonzero, it clears that flag BEFORE the required710bfe callback. It then unlinks and invokes the required virtual release callback. Earlier bookkeeping, including any BB8 mutation, is not invented. Nodes are actual managed held records, not native addresses or reconstructed NPC instances.

Callbacks are explicit unresolved dispatch boundaries, not proof that full70f8ae/710bfe executes. Tests supply a clearly labelled harness connecting those callbacks to separately reached, already verified172/173 reserve handlers. They validate finalization decision→held append→handler→absorption→handler removal→unlink ordering. Registration preconditions, effect construction and dispatch's additional side effects remain outside this slice; this is not automatic liveNPC/Host activation.

NEW safeguards reject reentry and replay after a callback throws. A throw does not roll back prior append, active flag, reserve side effects or unlink; the owner is marked faulted and must not be retried. Native exception semantics are not claimed. Tests check both active and inactive records, noncanonical nonzero gates, partial activation/removal failure, and exact callback-visible state.

Original full source evidence: effect-registration-dispatch-20261108/60b7d0.asm (companion41b00ed970a80bd635aa8c3e6ff69f477f517af5), modifier-effect-removal-20261108/60c60c.asm (428ae48854f0b20eec09f116ff94f25697daa86f). Local pins identify the reached tails; complete dispatch bodies remain unresolved. No frozen runtime or Host registration is changed.

Validation:123 checks passed in3.26 seconds, unchanged120s/1024MiB/768MiB guard. Callback harness and synthetic NPC values are recorded explicitly in the test output; no full dispatch/Host claim.
