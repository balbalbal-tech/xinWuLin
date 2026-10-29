# Original body roles and passive NPC source props

Default client presentation increment; no new launcher or user test mode. Server AI, damage, HP, drops, tasks and save formats are unchanged. These are Unity mobile internal resource bindings, not a claimed historic PC GS identity join.

## Product behavior
- A supported original skinned body with idle may keep its actual available role set instead of being replaced merely because hurt/run/death is absent. Original per-clip loop flags are applied before body ownership and checked afterward. One-shot consumers refuse a looping source combat role; they do not rewrite it or borrow a foreign clip.
- Missing hurt does not replace the body. Missing death clears the prior receipt handler/owner, hides an authoritative dead body, and lets existing authoritative new-life HP restore original idle. Missing animation requests may wake the existing idle path but do not play an invented action.
- Supported original NPC bodies can retain source-declared static weapon props. Paths derive from original resource IDs and typed export structure, not map/spawn allowlists. Full body/left/right closure, original socket ancestry, root scale and inner transforms remain verified. NPC owner grants idle only, never Monster combat. Missing or unsupported positive prop IDs cannot silently admit an unequipped NPC.
- The existing two-argument SetSourceProps API is preserved. A separate SetSourcePropsPreservingRootScale entry resets only position/rotation for this source contract.

## Actual validation
- Candidate Policy tests: 160 available-role assertions and 129 passive-props assertions passed. Tests use the actual production parser, full original prototype/resource/export inputs, and include identity and required-prop negatives. They test their separate source candidates, not a separately rebuilt final repository wrapper.
- The combined eleven product files were fully built once: Client `336bd48998d33a0fa3cff0369d7fc971b509c51f73c1ea9c6711d4465945695c`, Shared `021efd577c92036fc5077ffb1e3d43c136d183a4fc8d6030187ada511c3086e5`; 115.136 seconds, zero warnings/errors. Existing Bag, HUD, immutable original tracks and ordinary server-facing reaction are retained.
- Native 65: actual boss_10006, monster_10024 and monster_10337 loaded and owned with seven original role clips. Missing hurt retained the same body; cobra death reached actual AnimationFinished; missing-death bodies stayed hidden through same-life HP0 and returned to original idle on a new life. 8.852 seconds. Source populations represented are 1/135/43 current31 instances, not 179 individual native tests. Controlled visual HP is not a server combat grant for undead/read-only/herb entities.
- Native 48: actual NPC1667/model1536/right4410 and NPC1691/model4177/left3083/right3082, plus real zero-prop NPC1159. Original props/inner TRS/root scale, idle-only ownership and retirement negatives passed. 5.666 seconds.
- All runs used private copies, exact source/loaded-product evidence, bounded execution and terminated owned groups. Native probes are headless node/animation tests, not Windows/raster/full-map acceptance. Independent review is evidence postread, not a second native execution.

Earlier native fixture failures are retained: an ambiguous Environment symbol, then a first-frame timer that observed an active idle before animation progress. The final probe waits on real process frames within its existing action window; no direct animation Advance or weakened role/life assertions. Export duration summaries were not runtime locks: actual source key times can exceed the rounded extras duration.

## Exact routing, not asset loading
The final production Policy source was run against all 29,882 original-matched body identities (1,419 groups), excluding 295 portals. The configured 31 set has bodies on 29 maps.

| Set | Body instances | Original model routable | Fallback | No body |
|---|---:|---:|---:|---:|
| Configured 31 | 6,845 | 5,034 | 1,811 | 0 |
| All148 body maps | 29,882 | 15,129 | 14,753 | 0 |

Configured 31 gains 181 routable instances over the preceding 4,853; fallback remains 1,810 unsupported structures plus one original SFX/combined structure. Global gains 2,445 over 12,684. These numbers are configuration selection, not a promise that every asset has loaded or every map is playable. See the adjacent routing JSON and the two native QA notes.

## Reproduction scope
The two pure projects link repository production Policy plus the same three source resources. Native packages use explicit ProductBin and existing repository assets; they are not new user launch commands. Source probes are byte-identical to actual runs. Newly arranged relative/parameterized wrappers were not separately rebuilt; do not treat their packaging as another native pass. No DLLs or original assets are uploaded by this change.
