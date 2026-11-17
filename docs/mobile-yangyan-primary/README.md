# 阳炎刀 GS2458 / Unity11926: dedicated ordinary-player primary

## Delivery and acceptance status

This is an independent overlay for the ordinary menu25 player path. It adds a dedicated arithmetic provider, exact source files, the previously missing male action profile, a narrow arithmetic test, and an ordinary receipt/native probe. It does **not** modify the public extension registry, networking, public menu or common receipt presentation. Catalog integration must use the hooks below. The standalone arithmetic test passed33 with zero compiler warnings/errors. At handoff the full integrated Host/client/TCP and native receipt probe have **not** been run for this new2458 slot. This is not a claim that the ordinary player can already cast it.

It depends on the pending catalog extension architecture and source-built finite menu25 host, not official main. Prior Damo4/6 frozen16 is independent and unchanged.

## Source identity and exact data

Original GS repo `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `script/skill/明教圣战/`:
- `阳炎刀.lua`: blob8690779bcb17c7be9bbd8f7f973d39eca51c5054,1486 bytes; SHA256 b7fecbfea4843391fc5cc3abc50127c60cec52b2f41e84c8f981169f0b8be4b3.
- `阳炎刀(招).lua`: blobeaed5927b95841d05ec4863924ea2e23cfb38306,1273 bytes; SHA256 b9e49bc0de4693023269172df90288184971a2a8f578ff751b75f4d5c54bb6ee.
- `阳炎刀(子).lua`: blob912f292e2700b68bfc23e67d8b2c2b0ff65e39b5,977 bytes; SHA256 f747f3e8e535d57ca5a33144e0b5672755c3c82046a7880c4d0d9f2da838936a.
The connector had transcoded GBK text to UTF-8. Re-encoding the returned text to GBK reproduced these exact Git blobs; all runtime raw files are those original bytes, not normalized text. Source manifest records this explicitly.

The pinned native skills table maps2458 to Type1, GS weapon mask8, UseAR1, NPC validity128, NextSkill2481, SubSkill1=2465, Missile585. The source damage vector is `damage_life_monster,360,360,360,360,360,0,0,0,0,0,0,20,0,100,100`. L1 cost is MP1. This source cost intentionally takes precedence over Unity's display/export level row costMP0.

Recovered Unity export `unity_skills.json` SHA256 a155c0c712e12da40d23957fc6f25ee34e043792e04702dcb2302c3a9f905d9e identifies11926, level11944, cast11926, Mingjiao Shengzhan study slot1698/career16/fence98. Level stages are `[0,633,366,0]`, not cast-row presentation-default `[0,0,1000]`. Ready/Go/Hit/missile/sound are empty in this row; chant animation is `skill_mj_1003`, animIdGo is empty. Empty fields do not authorize borrowing another skill's trail, impact or audio.

Original Unity repo `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72`, `Assets/Resources/skill_mj_1003_m1.anim`: blob4c5ceeb36c651912cfd708741519ca36760da792,534804 bytes, SHA256 f4c26643579f066fba44bbafbeb84bc11332456c8223c37c130cfc76c58fd957. The exporter retains all123 tracks,41 bone paths and1128 keys including slopes, weights, tangent modes and settings. Key extent and serialized stop are both1.0s. It does not warp the clip to the999ms level-stage sum. Existing YangyanPresentationProfile and strict ZhanmoSourceData.ParseYangyan perform parsing. Only the current ordinary male1011 body is supplied; no female substitute or wider body support is claimed.

## Dedicated execution and NEW rules

YangyanRootCombatArithmetic captures the real item1001 blade snapshot using the shared blade item/attribute projection helper. It does not call any other skill's Resolve. It independently pins2458's exact primary coefficients, damage name, identity and hash. F/X are zero, so it does not consume attack-sampling draws or add weapon damage. With the current explicitly NEW fivebase10 level1/route0 attributes the raw factor is180. The original Level1 probability coefficients give100% factor admission at the current equal level.

Source loading now checks the exact2458 Lua SHA-256 before interpreting its rows; a same-size byte change is rejected as `yangyan_original2458_source_digest`. This enforces the hash already pinned above and does not assign new meaning to the child probability/factor.

The existing finite source-built Type0 settlement is reused with the existing NEW neutral-series target, defense4/percent3/penetration10 and private hit→factor→critical RNG schedule. Real equipment identity/packed attacks/projections, known health policies, player level/route and inventory revision are validated. These are finite current-project rules, not original global-RNG or whole-combat-engine claims. MP1 is original; NEW cooldown1500ms and normalstop1000ms are explicitly selected temporary rules. The single current NPC primary is receipt-authoritative; local animation never emits damage.

## Current client hit feedback addition

The recovered Unity row still has no Ready/Go/Hit effect or skill sound, and this change does not borrow another skill's art. In the current single-root combat client presentation, an admitted 2458/11926 receipt gets a short adjustable gold torus at the target only when the saved primary has a matching positive `Damage` plus `Hurt` event at the 633ms cast point. Misses, stale lives, mismatched operations, and invalid HP deltas do not create it. This is a clearly marked `NEW` compatibility placeholder, not recovered Yangyan art or original timing. Its duration, radii, scale, height and color are constants in `YangyanPrimaryImpactEffect`; no damage, resource, target, or safety decision depends on this node. The original chant, target reaction/death and damage number remain separate receipt-driven paths. Coverage text and result diagnostics preserve the original-versus-temporary distinction.

## Public integration contract (owned by catalog lane)

1. Add typed slot2458/11926, DirectAttack, GS weapon8, ItemType1001, costkind mp/cost1, stages0/633/366, stop1000, cooldown1500, PrimaryHitCount1, source hash above, DefinitionId `gs2458-mobile11926-l1-root-combat-v1`. Upgrade catalog policy/version/hash together, never silently widen an old definition.
2. PlayerRootExtensionDefinitions resolves source `yangyan/2458.lua` and calls YangyanRootCombatArithmetic.ValidateSource(). Maintain actual item, learned-root, requirement and named MP1 preparation checks.
3. Capture a BladePhysicalAttackSnapshot for2458 via YangyanRootCombatArithmetic.Capture. Add2458 to saved/replay physical-snapshot permitted identities. Validate with ValidateSnapshot(state,id,snapshot), then call its independent Resolve(snapshot,hp,probabilitySeed,externalSeed,health,grant). No old GS24/2359 Resolve alias. Preserve the exact trace and no external RNG consumption.
4. Common ordinary receipt Chant switch11926→YangyanPresentationProfile.Load(). Add11926 to ChannelSound's explicitly silent set. Original Hit/audio is empty, so do not route it to Wuchang or Zhanmo audio fallback. Keep existing authoritative176 hurt/number/death behavior. There is no Go animation or skill FX in this source row.
5. Run tests/YangyanRootArithmetic after merge and client scene QA/YangyanRootReceiptProbe.tscn. The latter checks the real ordinary TumoDemoReceiptPresentation, not legacy CombatTestVisualAdapter. Full integrated catalog/learning/187→188/MP/replay/TCP acceptance remains catalog-owned.

## Visible, non-optional coverage gaps and next interfaces

The primary is not the full original skill:
- Source NextSkill2481 has immediate `imme_agggas_point` Z1. This is aggregated qi, not the current Shaolin gas meter. An explicit persistent resource owner, cap/units and revisioned authoritative delta are needed. Do not add1 to a different meter or charge it from the client. Exact next-skill dispatch timing/units and failure/cancellation semantics also need a source-backed owner before issuing that child.
- Source subskill2465 has probability30 and factor20 in parent2458; its own damage_life_monster A..E450 is recovered. A typed secondary-resolution plan must preserve original dispatch/proc-factor semantics, RNG ownership, target eligibility/shape and parent-child identity, plus replay/deduplication and receipt witness ordinal. The current one-primary extension spec has no such interface. Do not reinterpret factor20 as damage20%, proc-level20 or a delay without source proof; do not silently copy the primary or fold extra damage into its176.
- Original missile585, area/burst target collection, multi-target and the full original child chain are not executed by this overlay.

These gaps must remain visible in catalog coverage even after primary acceptance. Their exact source files are included now to support the next source-backed closure, rather than treating missing interfaces as permanent omission.
