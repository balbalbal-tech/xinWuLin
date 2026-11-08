# Dynamic BE8 associated removal

A finite owned BE8 key-to-sequence component now implements the reached60eaf8 append and60eb36 traversal. Appends preserve duplicates and self references. Removal captures the existing sequence, re-reads its current length after every callback, skips only entries exactly equal to the root key, and calls the explicit60b5cc dependency for every other occurrence. Only after the traversal completes is the root entry erased. Missing keys do not synthesize entries.

Tests cover dynamic callback append, duplicate dependency calls, self skipping, finite nested chains, cycle failure, and retained partial effects. A concrete composition executes existing view/AF8 cleanup, then association processing that removes a real node from the finite HeldEffectActivation owner using its existing60c60c null-target implementation. A duplicate reference calls the removal dependency twice, while the actual node is revoked/unlinked only once. This is not a mock success return; a later owner activation sees no node.

NEW safety boundaries: an active-key cycle or depth beyond64 raises Unsupported and poisons this association owner. It does not pre-erase the key, skip cyclic edges and report success, or roll back prior callback effects. Actual native graph acyclicity is unproven. Full nested removal on the same non-reentrant held owner remains unsupported; the tested composition has a real dependent node with no deeper BE8 entry. The callback is an explicit finite adapter, not a claim that all60b5cc gates are recovered.

The initial association map is populated by explicit reached append calls, not a live NPC snapshot. Original868b00 combines rule fields into associated IDs and is not substituted by raw skill IDs here. The test values are synthetic. No original695 DAMAGE is relabelled STATE. Type25 text, true target/transport, and full recursive live NPC/Host cleanup remain outside this slice; frozen entries are untouched.

Source: complete60eaf8[60eaf8,60eb35) and60eb36[60eb36,60ec48), static original binary. No original executable runs. Existing native destructor/AF8 key deletion must not be confused with this business-level associated cleanup.

Validation:671 checks passed in3.01 seconds under unchanged120s/1024MiB/768MiB guard; no protection fired.335 original bytes matched the static binary. Actual finite dependent-node removal and duplicate callbacks verified, but no full Host/NPC receiver execution claimed.
