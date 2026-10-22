Current acceptance and scope are in CURRENT_RESULTS.md. This document retains earlier design/status evidence; superseded compatibility requirements are not current gates.

# NEW trusted source binding, proposed implementation boundary

This is a plan, not a passed feature. The original-source actual TCP path now resolves GS3 using configured instance 10 and never owner.Item/1001 fallback. Original-source TCP and a configuration-only source change are separate gates.

## Immutable identities and authority

The original complete GS weapon table and 261 mappings/receipts remain pinned and interpretable. A separate deployed registry may register complete additional GBK tables by full SHA-256 with the same strict 30-column parser. Each registered mapping binds a template key, actual source SHA, actual row SHA, and actual definition SHA. Source entries remain readable when grant-disabled; previously referenced archives must not disappear. Registry growth or grant-enabled changes must not rewrite old receipt identities. NEW sources must not claim the original GS commit as their own provenance.

The first variation is only row (0,3,10005), physical cell 9: 20;40 -> 200;400. All other raw bytes/cells remain unchanged. Source identity and original known visual aliases are checked against the immutable original source, not against a possibly altered alias row in the new table. All existing set/script/unknown-mechanism rejection remains. Inventory name/weight/level limits and GS3 L1 qualification bounds remain explicit. Loading/registering a table does not grant any item or eligibility.

## Concrete cross-layer boundary

- Online/ConfiguredEquipment: separate trusted registry and immutable binding; extend catalog resolution per receipt/approval without weakening the old pinned Parse/Shipping entry point.
- ConfiguredWeaponReceiptV2: optional versioned source binding, omitted for old receipts; old digest/serialization unchanged. Grant approval must bind the allowed source explicitly as well as existing key/character/quota. Claim limits stay keyed by template, not reset by source variants.
- ConfiguredWeaponPolicy: resolve source per receipt; rebuild actual packed properties and validate inventory source identity against that source. First NEW-source grant atomically sets owner5 with ledger/inventory. Original-source equip-only stays owner4; subsequent transactions preserve owner5.
- ConfiguredWeaponCombatPolicy: source/row/definition binding follows the actual equipped receipt through accepted snapshot, collision reconstruction, durable publication and cold read. Owner5 history is valid for first new-source grant OR new combat, never an empty marker.
- Shared/ConfiguredWeaponProtocol and validation: optional source binding for V3 items; original V2 payload/hash/definition remains unchanged. Mixed old/new items use a V3 view and individually correct definitions, not an old static hash for new source data.
- Existing NEW configured-combat capability will explicitly cover V3 source-view rules in its trusted rules identity. This is still an unreleased 262 capability. Do not consume another skill catalog or change the already released 261 equipment capability.
- Client strict CharacterSelect decoder: extend only the negotiated NEW capability path; preserve selecting/request/character matching, byte/depth/member caps, duplicate/unknown-field rejection, full preflight and atomic membership publication. V2 decoding remains exact. Current view/hero/UI retain real source definition and instance identity.
- Server CharacterSelect: reject an observer without V3 support before scope/account/token/disk mutation when NEW-source history is present. Authentication is still pure preflight followed by all-feature commit.

## Verification gates

1. Original-source positive TCP and unchanged V2 behavior.
2. Two isolated deployments of identical compiled binaries: baseline registry/table and modified complete source table plus registry only. Actual grant, strict TCP selection, real cast/collision damage, persisted identity, and cold re-open must change coherently; no C# pin recompilation is allowed as a substitute.
3. Old original-source receipt remains resolvable beside a new-source receipt; no quota reset, automatic item creation or broad eligibility expansion.
4. Forged/missing source/row/definition, path escape/symlink, duplicate registry identity, disabled new grants, missing archive and unsupported mechanism reject before mutation.
5. First new-source grant marks owner5 before combat; old261 rejects both full save and new-fields-stripped save without writing. Original-source grant without combat remains owner4.
6. Strict V3 client negative tests: bad hashes, mixed/duplicate identities, unnegotiated/late/nonselect payloads leave no partial view; accepted same-identity ordinary updates remain valid.
7. Replay, cancellation, pre-replace failure, live/disk publication, and actual cold login retain the correct owner/source history and never replay damage.

Root owns final shared-file integration. Other lanes' allocator, medicine, task and skill changes must be merged as exact hooks rather than overwritten. Full builds remain serialized by the parent. No GUI gameplay or independently recovered original machine code is claimed.

## Current scope correction (2026-10-22 02:46 UTC)
The user explicitly removed development-time old-save/client compatibility requirements.
No further legacy compatibility layer, old-reader test, or archived-version policy is a gate.
Existing 261 code and earlier evidence remain untouched. Current acceptance is identical DLLs
with two current trusted full-source configurations, authorized grant/equip/real GS3 damage,
current cold login, no repeated consumption, and atomic failure behavior.
The current authenticated source offer is bounded to 64 descriptors and 32768 encoded bytes.
It is pure preflight followed by the existing all-feature authentication commit, cleared on
session failure/disconnect/logout. It conveys interpretation support, not grant/cast authority.
A structurally self-consistent view outside that source set is rejected. Shared catalog
acceptance resolves the current ActionCatalogVersion; the actual ordinary GS3 shape remains
checked. Catalog 46 integration with current medicine is not yet independently tested here.
