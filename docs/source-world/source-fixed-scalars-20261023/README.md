# Opt-in fixed NPC source HP and level

Base: `1ba866a6ba51dea43643485c78fa6fb3b33c2c0c`. Six production files are changed. This is an actual existing preparation → admission → Population → native root → canonical state → fixed create82 path, not a standalone selector session. No default launch or source configuration is switched on.

## Configuration

In an explicitly prepared plan-v2 fixed population, select initialization profile `NEW-fixed-source-hp-level-display-v1`, `internalLevel: 0`, `internalHp: 0`, explicit `acceptedSourceKinds` and a nonempty reason. The zeroes are unresolved source-mode markers, not runtime values, not fallback values and not source facts. Configuration with nonzero values under this profile rejects. The legacy `NEW-fixed-noncombat-display-v1` accepts exactly its former scalar domain and preserves its complete digest byte stream.

The source profile currently admits source kind3/6 only. It requires nonempty, positive source HP in 1..1000000 and level in 1..65535. The HP maximum is the existing managed-root safety budget, not an original GS limit. The level domain is a positive nonwrapping WORD subset: the original initializer loads the template's DWORD and stores its low WORD at NPC+d6. Zero, negative, empty and overflow values are deliberately unsupported rather than silently converted. Original HP<=0 fallback1 is evidenced but not enabled by this batch. GS100 missing values remain blocked, never inferred from defaults.

`SourceFixedAdmission.Require` resolves the policy against the complete validated `SourceFixedTemplate`. The resolved policy has no public scalar constructor and is bound to the exact template identity. Admission identity includes this effective-policy identity; the complete plan includes each admission and the unresolved configuration policy. The factory checks resolution again before any root allocation. A resolved policy cannot be reused for a different template.

The existing factory and canonical owner consume those effective values. Public-contract initialization is now selected from the actual per-template admissions, not one global pair of constants. Conflicting policies for a single template reject. The independent wire validator distinguishes the new profile and checks its effective HP/level against the nullable source facts; legacy validation is not relaxed. The wire source remains independent of the server-side policy class.

## What does not change

Kind0, idle action, recovery gate0, no AI/combat/drops/respawn, shared fixed-only occupancy, placeholder model policy and native source coordinates are unchanged. Source kind3/6 are still metadata, not recovered original behaviors. Model-unmapped records remain unmapped and use the existing verified client placeholder. Dynamic generation remains the explicit NEW anchor-cycle path. No RNG, experience reward, source selector, native initialization replay, game, listener, old-save update or deployment is executed.

The client fixed renderer already validates create82 HP/maxHP/level against the contract's initialization fields. It intentionally hides fixed noncombat HP in rendering (`Health64`/`MaximumHealth64` null) and uses source level. Thus this change is not a promise of a visible HP5 health bar or graphical acceptance. The actual pure client configuration/atomic roster consumer is tested without Godot.

## Source chain and unfinished RNG work

`SOURCE_EVIDENCE.json` pins the original ELF and exact code ranges, without including bytes. Column5 writes template+48 at5f71c4/5f71d3. Positive HP is copied at5ad727 to NPC+1808 and passed to attribute slots1/2 at5ad74e/5ad774. Column40 writes template+5c at5f788f/5f789e; non-kind5 initializer stores it at NPC+d6 at5ad5f0. This profile does not admit kind5.

The new research closes the experience field chain: columns41/42 (“经验值1/经验值2”) become template+e8/+ec;5adb6e consumes the global LCG only when signed32(upper−lower)>0. Result is lower+draw, otherwise upper;5e173c writes child1240+a4 (NPC+12e4). This does not close the entire initializer's transitive calls or startup/interleaving RNG. Static direct-call graph reachability is not an executed trace. In particular the attribute setter has a conditional negative-current-HP random path, but a positive initial HP write does not satisfy its negative-write predicate. No code treats all possible call-graph edges as executed or claims one known draw is the whole initializer.

## Verification and scope

Run `tests/SourceFixedSourceScalars` with the real GS105 herb preparation envelope, original pinned maps package, verified navigation and a fresh output directory. It generates both old and source-scalar bundles using the actual production preparation code, revalidates and constructs an actual retained shared Population. Ten herbs read back base/current/max HP5 and level1 in actual native roots; canonical state and fixed create82 carry the same numbers. Actual server instance rows pass the real client configuration and atomic roster consumer. Roots and shared ownership retire. Dynamic remains303 allocations under the unchanged NEW plan.

Tests also cover unresolved policy rejection, manually forged source-policy scalar rejection, invalid nullable/zero/negative/out-of-domain source values (isolated test copies only), wire inconsistency and policy/source identity separation. Negative source-field reflection is test-only, not a production bypass. An independent legacy preparation test recreates38 original fixed roots and runs199 checks with unchanged fixed identity.

The compilation closure is an isolated copy of the previously verified fixed-population shared-profile closure with six exact-main baseline files replaced by these candidates; it is not a complete checkout or a full repository build. Build/run logs are newly produced using the restored .NET8 SDK. Earlier failed/cancelled attempts are retained and are not reported as successful builds. See RESULT.json for final runs and scope. No original assets, package, saves, full logs or binaries are part of the candidate change.
