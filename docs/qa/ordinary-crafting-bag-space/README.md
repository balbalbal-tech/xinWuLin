# Crafting: last-confirmed free bag cells

NEW read-only observation from the same character/revision crafting snapshot. The server supplies BagSlots zero-ID count only while its own and other business state are saved. Null/omitted means unknown, not zero; the client admits null or 0..64 and displays a count only for a fresh, nonbusy crafting view. It never consults a storage snapshot. No changes to crafting eligibility, selected quantity, sequential queue, item issuance, request opcodes or permissions. Free cells are not a weight, reservation, future-product or eventual completion guarantee.

Four production sources were compared to the verified published 5d693a31 baseline. Independent source review covered same-owner saved projection, omitted-field compatibility and unchanged UI control flow.

Actual joint type compilation on 2026-11-15:
- Shared: 2026-11-15T08:52:48.599782+00:00, 8.902s, csc exit 0; input manifest `09837dca54db8497ee52b4703517ae443f105d461657b1cd3287a151e5d876f7` (458 pins); output `dae8fe59c3d81bc48525d57011872d1470f90228b554e6f3d8ab6987a018376e`.
- Online: 2026-11-15T08:54:01.426929+00:00, 34.355s, csc exit 0; input manifest `1f2d815b4e7a48a7a77d887dcfc701f2c841bda53a12cfae59465cc55c21911e` (1238 pins); output `ee9e8e7bd2da18b3971bf926edc03cd58099ae6ea29b13899db01eca6488b688`.
- Client: 2026-11-15T08:56:47.716571+00:00, 63.356s, csc exit 0; input manifest `02fca5902a1ed860dfbba240a7fcd7d3ca2bc363af25e4073402f0b3d2ca4dcf` (1854 pins); output `d914972af6ac7870583128a864c0375f0f752a62c003e198ec810009e1fa60b8`.

Exact four production hashes matched the relevant graph pins. Each run reported unchanged inputs and an empty remaining process group. Joint graphs also included independent sparring sources; this package contains only these four crafting files and this note. Generated application DLLs were not executed. This is type compilation/source review, not native layout, networking, Store, persistence or real-save acceptance.
