# Original source-node props: default model presentation

This increment extends original-resource model presentation, not monster AI or combat balance. It adds no map, spawn or prototype enable list and requires no new launch flag.

## Change

A skinned original body with idle and valid original typed static left/right props can use the `body-source-props` capability. Prototype-specific scale and available original role/loop metadata remain authoritative. A missing or unsupported positive prop reference cannot silently become an unarmed body.

Original hand sockets may have a joint parent (existing branch), or an unambiguous non-joint source-node parent (new branch). Attached props preserve their original root scale and inner transforms. Body topology excludes only captured prop subtrees; each prop retains independent exact node, mesh, parent and transform checks. A corrupted generic prop owner clears its grant before stopping playback, and restoring the graph does not revive that grant. Current registry identity and presentation lifecycle checks remain in place.

The source-population audit identifies 392 + 288 = 680 currently fallback instances in the configured 31-map set for the two selected body resources, and 1,135 across all populated maps. These are source coverage candidates, **not a claim that every instance has been loaded or played**. Other original prototypes sharing these resources retain their own scale, including prototype 2503 at scale 2; its test is explicitly synthetic because the current population has no such row.

## Actual validation

- Production policy + original JSON socket parser: **113 checks PASS**, 3.772 s. Ten original prototype variants, original prop qualification, old partial/NPC controls and source socket rejection cases; no shadow parser or Godot claim.
- Complete Client compile: **PASS**, 116.567 s, zero errors/warnings, 1,265 compile items and 10 embedded resources. The six product files are byte-identical to the tested full source graph. The graph also contains the independently owned world-map UI fix.
- Actual Godot headless: **79 checks PASS**, 7.585 s. Two real map-36 source entities, actual body/prop loading, 30 original TRS-channel middle-key samples, ten roles progressing through real frames, independent original prop transforms, permanently retired parent corruption, explicit synthetic scale-2 variant and an existing joint-parent passive NPC control. Sampling with Seek and real-frame animation progress are separately tested. Constant original idle tracks are preserved, not fabricated.
- Independent reviewer checked the actual result, all 54 frozen pins, 22 private copies and complete ordered 79-check oracle. This is independent evidence review, not a second native execution.

Actual Client SHA-256: `90fc1c0deac8d17272a05cd68a71706f2ca4bd7429a9e7db505071a69417fc43`.
Actual Shared SHA-256: `72aa5913c9f57bfc5147ff8aceba352149e705feb1e8f42ed7944f5a66941180`.

The repository-relative policy test project is supplied for reproduction; that packaging was not separately rebuilt. Actual native test source and its ordered oracle are supplied separately. No original GS execution, whole-map playability, Windows raster output, chasing or retaliation is implied. Existing assets are referenced rather than re-uploaded.
