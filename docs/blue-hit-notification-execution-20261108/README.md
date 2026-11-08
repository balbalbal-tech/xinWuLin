# Current-AI candidate notification, 58ba7e

The complete normal 58ba7e wrapper is now executable against explicitly supplied dependencies. A nonnull source resolves its representative using v10 before v8; the latter uses the source's +178 pool index. Missing representative/current AI or context action5/6 exits before relation work. Relation queries read representative index before the freshly read context index. A 0x62001 mask match resolves a representative through 5ce6fc/4e3452 and repeats the query. Only exact relation 8 continues, not a bit-test for 8.

The wrapper clears holder+2c, captures vslot8 from a fresh current-AI read, obtains output addresses in +8/+4 order, rereads context and current receiver, and invokes event0 using the ORIGINAL source, not its relation representative. Managed ref outputs point at the holder's actual supplied fields rather than temporary copies. The callback can therefore mutate them directly. No success/damage return was invented.

## Evidence and boundaries

Evidence is this branch's existing full `docs/reverse/gs-ai/phase2/payload/evidence/58ba7e.asm` and `phase3-hit-feedback-pins.json`. Guarded read-only verification checks ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf and complete [58ba7e,58bcad), 559 bytes, SHA256 a9c3dcbd6d1513c54f07ae64bcfccd5145d94dbf224c3d303cd1bd48a594f7a0, including all 14 call instructions.

The upstream missile candidate path calls this notification BEFORE receiver/effect work. Notification is not evidence that HP changed. NEW interfaces, managed refs, synthetic objects and failure probes expose observed operations; they do not recover native pointer layout, VM behavior, relation calculation, source admission, event0 implementation or production actor binding. A callback exception leaves earlier writes in place; this tests managed port ordering, not native exception behavior. No Host, client, original executable or frozen construction/chase/701 path was run or changed.

## Duplicate and bounded verification

The supplied 314-head published snapshot, excluding its two quarantined branches, was scanned across component/server/Online/GS audit C# paths: 2095 unique blobs, no 58ba7e implementation address hit. This scoped check does not cover later/unpublished changes or arbitrary renamed equivalents. No isolated branch or denied payload was an input.

Final 759 checks pass under the existing shared runtime lock and unchanged 120s/1024MiB group/768MiB process guard: exit0, 2.76s, aggregate peak288444KiB/process148764KiB. They cover source resolution priority, missing dependencies, action5/6, relationship bit patterns, exact8, remapping, ordered query arguments, original-source identity, distinct method/receiver reads, live ref output mutation and retained writes after callback failure. Static hash and duplicate checks also pass under this guard. No guard fired.

Resource check: free disk was 2.7GiB before and 2.5GiB after, above the 2GiB floor. New test artifacts including bin/obj occupy about340KiB; no new worktree, full Host/Client build or large stage was created.
