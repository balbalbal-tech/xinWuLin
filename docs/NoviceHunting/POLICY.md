# Ordinary novice279–282 and finite rabbit encounter

Scope: ordinary created male/female characters, preserving creation provenance, actual inventory, earned EXP, potential, cash and existing growth receipts. No story283, faction assignment, GS204/Shaolin scene, route302 or combat-skill unlock is exposed. Original GS is never executed. No NPC column16 parsing or stopped Lua4 rehash branch is used.

## Original source facts

Pinned GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`; exact task/dialogue/reward contract SHA256 `3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3`.

-279: after278, actual5×(2,1,2)兔尾; consume source condition295;300EXP. Source reward7003 has no admitted definition and is explicitly omitted. No usable805/native storage is claimed.
-280: storage→百晓生;500EXP and50铜钱.
-281: 百晓生→野叟;500EXP and actual unopened(2,96,79)新手头饰包. No invented quiz. Bag use is unsupported; the bag remains owned.
-282: actual completed-recipe-backed(1,1,1)窝头 consumed;500EXP, MainTask_New21B,3359=20. Story acceptance/completion source dialogue retained, including original F5/生活/江湖技艺 wording. Current life UI names source family 家传技艺. Cross-version naming is not silently normalized.

279 uses3016 bit31 (mask1<<30).280–282 use3017 bits1–3. Adoption only from actual278 completion adds3017 under a distinct version1 NoviceHunting owner; unchanged old task dictionaries remain valid. Admission cannot add arbitrary task keys.

## Explicit NEW compatibility policy

The finite first encounter creates ten owned passive小白兔 when279 is accepted. Placement is a declared Quanzhou walkable strip around client X64–68,Z75–76, checked against admitted original navigation. This is not a recovered GS spawn.

White-rabbit source named scalar inputs are rawHP50, rawEXP1/2=2, source level2. This adapter deliberately uses50 effectiveHP,2EXP per committed death, player attack10 damage every700ms, no retaliation and no respawn. It does not infer native scaling, hit/defence, player skill damage, or NPC16 attack values. It does not reset character HP, resources, level or inventory.

A server-side cryptographic shuffle assigns exactly five tail-bearing cards among ten rabbits once at adoption. The persisted deck is never rerolled on failure, relog or cold load after successful adoption. This finite quota deck is NEW: source drop136 supplies item(2,1,2), weight500000/range1000000, but does not establish a native independent50% Bernoulli schedule. The quota prevents unlucky RNG permanently blocking a finite novice quest.

Death commits HP0,2EXP and the existing card result atomically. A separate range-bound pickup creates one actual owned singleton tail instance. Tail stack maximum9999 and headgear stack maximum9999 are source metadata; this finite adapter intentionally stores singleton instances. No tail can be picked twice or consumed without its death→pickup receipt. The ground corpse's UI label exposes pickup; a native ground-tail resource mapping is not claimed.

Original Unity display3719/model4099→monster_10025 is used through a NEW cross-source GS小白兔 display adapter. The source idle/hurt/attack/death/run animations are original recovered files, each102 glTF channels (Godot import optimizes static/combined channels into fewer tracks); no woodpost/enemy placeholder. Exact verified glTF/bin/texture source identities are retained in asset manifest. Normal avatar attack selection is the existing explicitly NEW cosmetic attack adapter using original character clips; it is synchronized only after a committed server hit.

百晓生 uses original Unity24870/1467→model4252→npc_10132 at X64.1633,Z39.2458. Pairing to GS100 search hint1415,3057 is NEW semantic adaptation, not original server-spawn proof.

## Persistence and failure model

All effects run on one private full snapshot, validate before and after, then publish exactly once after durable replacement. Private admission failures and pre-replace I/O failure do not award anything; the same intent can be retried. Skipped/double publication or an exception after durable handoff latches the story fault into global save/store/lifecycle/shutdown barriers, preventing any other owner from overwriting the durable proposal with stale live state. Cold reload resolves the committed whole snapshot.

Revision/generation, current selected connection, stopped movement session, exact intent schema, opaque short-lived mutation token, actual contact/range and capacity are rechecked. Old requests cannot respawn, damage dead animals, reacquire picked loot or repeat completed task rewards. Cached replies refresh current state without repeating animation or effects.

282 requires the independently verified OrdinaryCrafting completed receipt matching the exact consumed loaf instance both before deletion and during cold-load validation of the consumed-item snapshot. Metadata/hash alone is not authority. The independently defined crafting stamina/timing policy is documented by that module; hunting never writes it.

With the actual source261–282 quest chain and all ten NEW rabbit kills, total earnedEXP is2930 and cash900. Nine real manual level purchases1→10 cost2572, leaving358EXP and28earned potential. These are test expectations, never initialization values. Existing100HP and actual inventory remain unchanged by those purchases.

## Verified ordinary item icons

The original `UI_Item` atlas remains byte-identical (SHA256 `d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3`). The independently source-joined display mappings add only:
-窝头(1,1,1) → Unity34546/icon30405/`food_001a0`, rect1316,1798,70,76 plus original padding0,0,10,4.
-兔尾(2,1,2) → Unity31509/icon30003/`coll_002a0`, rect460,1876,76,76 plus original padding0,0,4,4.

These are display-only joins. Real GS item ownership and receipt metadata remain authoritative.新手头饰包 has no verified Unity mapping in this pinned item-prototype set, so its existing truthful owned-name display remains; no placeholder icon is substituted.

## Cross-module client corrections

Cosmetic training playback now has explicit actor ownership. Old completed273 refresh/cancellation/timer expiry cannot stop newer novice combat playback or restore a female model owned by the newer module. Rabbit lethal synchronization retires its hurt playback before starting death. Movement and scene cleanup still cancel current playback.

During a durable ordinary craft timer, only the three story/training/hunting StateRequest reads were added to the global read-only whitelist. Attack, pickup and story mutations remain blocked. Error-triggered automatic training/hunting refreshes have a one-second monotonic backoff. The real TCP regression checks all three reads against an unchanged serialized player snapshot and verifies all four mutation classes stay blocked, then exercises exactly-once output and interrupted epoch refund.

The original F5 recipe icon is a child of the original production button. Its parent stays visible but its unsupported button interaction is disabled. Acceptance checks include the entire visibility chain, effective alpha, exact source atlas rectangle and padded80×80 logical size, followed by pixel review.

## Proposed NEW repeat training (2026-11-15; not implemented)

The existing ten local IDs and navigable X64–68/Z75–76 strip are NEW placements, not recovered GS spawn coordinates. A future ordinary training loop may reuse that admitted placement domain and existing owner/admission/source identities; it must not manufacture an original birth group. Current `StoredRabbit` has one death/EXP/pickup record per local ID and typed targets use generation1. Simply resetting HP or reusing that kill receipt is not a repeatable reward model: each new life needs distinct generation and exactly-once death/reward identity, with old casts, delayed impacts and stale requests fenced out and all applicable EXP histories preserved.

Keep the first encounter’s frozen five-tail deck, pickup identities and279 consumption evidence separate from any later training reward policy. Later lives must not silently reroll task tails, repeat quest rewards or reset player costs/resources. Reward value, scheduling, life/history capacity and retention are not decided by this note. They require an explicit NEW implementation and validation, not a claim of original equivalence.

The recovered ordinary-death prefix uses a frame-domain deadline, then stops at `0x5bf215` before unsupported birth-group/template/script continuation. Neither raw540 nor that prefix proves30 seconds, original rabbit revival or repeated rewards. [Mobile practice root replacement](../mobile-practice-rebuild/HOST.md) is a separate NEW mechanism, not ordinary-rabbit authority.

Finite261–282 plus ten kills totals2930EXP; adding283’s500 and293–295’s20 each gives3490, an ideal upper bound including295, not a currently demonstrated reachable route. The known294/295 four-NPC world-budget limitation remains separate. Cumulative level11 purchases cost3874, so even this upper bound falls384 short before optional spending. Growth48 is therefore a capability ceiling, not evidence of sufficient earned EXP or an original reward omission. No repeat-training feature or native/end-to-end acceptance is claimed here.
