# Active-AI event bridge and same-owner target selection

`BlueAiEvent.RunE08d96` restores the complete event bridge's normal control flow with explicit member-address dependencies. Both input objects resolve using v8 BEFORE v10, even when the first resolution fails. This intentionally differs from the upstream 58ba7e notification's v10-before-v8 priority. Once both actors resolve, owner+f20 receives the global frame, even for an unhandled event or null member token. Event0/1/2 select member+20/+30/+40. Zero returns0. Odd tokens resolve the adjusted receiver's vtable at token-1; even tokens resolve a direct member. Token/adjustment values are reread in original order, including the separate final receiver adjustment, and the actual member result is returned.

The test bridge connects the existing 58ba7e notification, this event function and existing e09c58 target selection on ONE observed target owner. It verifies a stored priority winner, reset fallback to the original event source, unchanged unused output4/output8, and the deliberately different representative priorities when both source predicates are true. It does not skip the event wrapper or replace the target selector.

## Evidence and NEW adapters

This branch already contains `docs/reverse/gs-ai/phase2/payload/evidence/e08d96.asm` and `phase3-ai-event-pins.json`. Read-only verification checks original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf and complete [e08d96,e09051), 699 bytes, SHA256 73ace4d1a41778a2358983925d6598ce3d9dead24d8a6b4949ceec0cdb69b965, with nine call instructions. Existing `phase3-native-map.json` documents class3 vslot8=e08d96, event0 member token49/adjustor0 and resolved vslot48=e09c58; the fixture uses that explicit observed domain. No constructor is executed or generalized to other classes.

NEW managed interfaces represent observed actor operations, pointer adjustment, vtable reads and direct-call resolution. They do not dereference arbitrary addresses, allocate native owners, emulate a VM or recover unknown members. Output pointers are omitted from this wrapper because the original does not use them; the notification bridge leaves them untouched. Synthetic callback exceptions verify retained F20 ordering, not native fault semantics. No original executable, Host, client, native memory or registry was run.

## Validation and remaining runtime mapping

The 314-head published snapshot scan excludes both quarantined branches. In component/server/Online/GS audit C# paths, 2095 unique blobs contain no e08d96 implementation address. This is scoped textual duplicate detection, not a claim about later/unpublished or arbitrarily renamed work.

Component, final composition, static SHA and duplicate checks use the existing shared lock and unchanged 120s/1024MiB group/768MiB process guard. Exact counts, resource peaks and outcomes are retained in their receipts; no guard is changed. These are isolated executable component checks, not full Client/Host acceptance. Initial free disk was2.5GiB, with expected new fixture storage below5MiB; no new tree or large staging area is used.

The smallest outstanding live integration boundary remains an authenticated mapping from Host connection/map/instance/life and target entity/generation/revision to the actual observed native actor/pool identities, valid AI/member installation and global-frame/distance observations. Host's two millisecond clocks cannot be treated as native frames. This patch does not invent those mappings or claim playable native AI is connected.

Final result: 591 checks passed, exit0 in2.76s, aggregate peak301512KiB/process153896KiB; no guard trigger. Final disk remains2.5GiB free, and the complete new fixture including bin/obj is372KiB.
