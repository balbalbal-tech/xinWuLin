# View cleanup followed by an observed AF8 key projection

A normal-completion finite AF8 projection now deletes ALL equal uint32 keys, including duplicate keys. It reports the size-before minus size-after result of618180. Original45d3a8 uses unsigned comparison;619ee6 locates an equal range, so neither signed ordering nor unique-key assumptions are introduced. A complete explicit observed key collection is mandatory. Actual AF8 insertion/ownership production is still unknown.

The reached nonnull-target sequence first executes the existing live B28 ten-slot4D clear logic, then erases the held skill's uint32 bit-pattern in this projection. It stops at60c8ea, before associated cleanup. A packet callback failure preserves AF8 and earlier view clears, and the managed wrapper rejects replay. No view match still proceeds to AF8 erase.

This is deliberately a key/count SUCCESS-STATE projection, not a recovered red-black-tree implementation or native memory lifecycle. It does not expose native node ordering, simulate allocator exceptions, or claim allocator/tree failure equivalence. Original per-node erasure advances the iterator before rebalancing, destroys the embedded value, frees the node, then decrements count; whole-tree clearing has a different traversal/count reset. Those memory-level details are not replaced with invented callbacks here. The verified embedded KCustomStateNode destructor changes vptrs only and does not invoke effect revocation or association cleanup. Deleting AF8 keys therefore does not stand in for removing a held effect.

The prior Type25 text branch must already have completed with its real runtime format. No method here bypasses the existing target-present rejection in the held mutex-removal owner. Recursion, actual NPC data, notification delivery and Host integration remain outside this component. No frozen file is changed. Original executable is never run.

Tests cover empty/duplicate/full key sets across uint32 boundaries, all-equal range removal, all ten packet-before-erase observations, negative-int bit-pattern conversion, missing views and send failure retention. They do not claim original695 DAMAGE becomes STATE.

Validation:9,947 checks passed in3.01 seconds under the unchanged120s/1024MiB/768MiB guard; no protection fired. Four complete original functions were freshly byte-hash verified. No native tree allocator, full Host build or live NPC acceptance claimed.
