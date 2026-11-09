# Reached attack cache binding

Restores only the reached 5ad8b8..5ad9d2 operation sequence from the existing full `docs/reverse/gs-ai/phase1/evidence/5ad3f6.asm`. No native constructor, pool allocation, script, Host entry or frozen content is invoked or imported.

Template DWORD68 is read separately for the unsigned low WORD (attribute1E) and arithmetic signed high WORD (attribute1F). Getter1F is then copied to NPC1814, getter1E to1810. DWORD6C similarly writes20/21 and getters21/20 feed180C/1824. All attribute writes use mode0. Cached values are actual getter results, not assumed raw template copies. Intervening callbacks may change the second template read or effective attribute value; no snapshot or rollback is added.

Tests combine these caches on the same explicitly held object with the already recovered non-kind5 60877c arithmetic and stores. Inputs are marked synthetic boundary fixtures. This does not establish original template loader admission, live NPC construction, complete 60abe0 semantics, or a Host combat loop. The template DWORD producer remains a separate evidence requirement.

Evidence file SHA256: `92ef27edf1e4a933da498aaed0d9640ca8c2ad76d3f470f6db5009f39d0bff7a`. Full function ends at5ae3ec; the restored slice stops before the following template60/attribute2A operations at5ad9d8. No claim is made that stopping there constitutes successful construction.

Validation: 448 checks passed under the unchanged shared lock/resource guard, elapsed3.01s, exit0. Includes49 signed/low-word pair combinations, ordered read/write traces, actual refresh composition, mutable template/getter results and partial writes on a getter exception. No Host, engine, script or native construction was started.
