# Female map25 three-weapon client

## Scope

This is a separate, default-off, fresh-only NEW test profile, `new-mobile-female-equipment-map25-v1`. It requires both `FemaleProfile` and `FemaleEquipment` to be requested and accepted. The original female basic profile and the male gameplay profiles retain their own admission. It does not enable training, combat, cross-map travel, a second player, the male six starting items, or original sect qualification.

Start the two endpoints with `scripts/Start-MobileRepeatedLocal.ps1 -Target Server -FemaleEquipmentMap25` and the corresponding `-Target Client`. The save is `runtime/saves-mobile-female-equipment-map25-v1`. Only the existing three resource paths are reused. Both endpoints must select this profile; existing saves are not migrated. This explicit entry does not alter the stable test menu or its default.

Create the actual female10212 character, then click the real map25 野叟 (24849 / prototype1116 / model4075). Existing NPC selection and finite approach bring the player within the contact range. The retained original NPC form offers 玉韵琴, 短笛, 白羽. Each can be claimed once; talk again after one successful claim to choose another. Open the original bag with I/F4 or its HUD button to equip or unequip. The original three Body2 appearance/locomotion bindings are documented separately in `docs/mobile-female-weapons/CLIENT.md`.

## Authority and lifecycle

- NEW2940 obtains state and revokes a previous contact. It cannot supply a usable token. NEW2941 binds the current known NPC creation, current player scope and idle position within 2m; only its successful reply provides the token. NEW2942 supplies that token, the exact type and the last confirmed inventory revision. There is one pending request and no automatic claim/retry.
- The UI captures owner, Hero creation, NPC scope/creation/death identity, view identity and the state object. Movement, retirement, replacement, logout and closing the view invalidate its callback. The server revalidates the authoritative contact; local proximity does not grant an item.
- The actual female inventory is 64 empty slots, with at most the three supported types. It is a separate domain, not a relaxed male six-item validator. The shared catalogue defines the independent GUID/serial range. Claimed source instance identities are stable, generation1 and contiguous in actual claim order, regardless of catalogue order.
- Original102 changes the bag before a Saved2944 confirms the claim. Original98/100 requests and 106/99-or-101/417 perform equip/unequip. Inventory106 alone does not change the rendered appearance. Actual82 on cold login must match the saved inventory and 417 must match the current inventory. Each item remains in true slot10 when equipped.
- On explicit leave/logout, the facade retains only the old accepted connection/scope and one pending control identity. The finite, decoded old packet prefix can drain before the lifecycle reply without reviving inventory or contact. Unknown control IDs, another owner, a new connection/scope and never-negotiated packets are not covered by this retirement gate.
- A generic failed Result for the current2940/2941/2942 request is consumed only after the standard request-ID/opcode correlation. It clears the dedicated pending state and contact, exposes the server error, and does not leave the UI permanently Loading. An older or differently correlated result cannot clear a newer operation.
- Initial unsolicited2943 is ignored for operations. The user-facing NPC interaction first requests a correlated fresh state. A state reply cannot create a contact. Malformed identity/domain data fail the connection; an ordinary server rejection retains its diagnostic code and does not claim success.
- The main actor and retained bag preview use the real female10212 identity. The bag's prior male-only check is replaced by an exact per-inventory-domain choice; it never substitutes a male avatar or accepts arbitrary appearances.

## Actual limited validation

The combined tree completed the following finite chain:

- Host/linked Networking builds: 0 warnings / 0 errors. Fresh real TCP: 72 checks, natural exit0. It covers true female creation, the independent empty64 bag, the actual canonical elder, real movement/contact, one-time source instances, duplicate-claim refusal, original inventory/equipment packet order and cold login. It does not exercise combat.
- Production networking/inventory consumer: build 0 warnings / 0 errors, 67 checks, natural exit0. Its synthetic inputs exercise actual codecs and consumers, including narrow retired-prefix ownership, repeated Logout, exact correlated generic Result failures, known-supplier85 and unknown/retired rejection. Reflection assembles the lifecycle fixture; these cases are not represented as a second live TCP matrix.
- Godot C# build: 0 warnings / 0 errors, natural exit0. The original female weapon node probe separately passed 55 checks, natural exit0. See `docs/mobile-female-weapons/CLIENT.md` for its actual node scope.
- Actual production PowerShell functions passed 31 checks, natural exit0, both before and after the precise menu19 merge. The check starts no SDK/game process and covers the isolated profile/save, paired client flags, strict option handling and the unchanged ordinary repeated default.

The first Host build passed, but the first TCP run exited134 after 14 checks at a movement FIFO fence. Its failure log did not print the incoming opcode. Static inspection identified the actual known-object sampler's masked85/Creature HP and MaxHP publication and the missing female consumer gate. The accepted repair permits only85 for the current known map25 supplier24849, exactly indices3/4, under the accepted female equipment scope; it does not enable other ordinary NPC behavior. The repeat TCP run passed72. Its fixture additionally retains the last observed opcodes on any later failure. All first logs remain retained.

Before that first build, the bounded Leave/Logout prefix and exact generic Result rejection fixes were incorporated following lifecycle review, with one additional repeated-Logout epoch reanchor. They retain the original accepted connection/owner/request identity. Original candidate manifests and revision receipts are preserved. The actual compiled inputs include the later supplier85 three-leaf repair; no actor/source-animation repair was needed during this chain.

No complete map25 GUI, NPC visual interaction, or user visual acceptance was performed. The node probe proves original actor/weapon nodes and bindings; its own presentation-only assignments do not grant inventory. New control opcodes, once-only grants, contact policy and isolated test eligibility are NEW adapters. Original resource identities, attachment transforms and action-table rows remain separately pinned.
