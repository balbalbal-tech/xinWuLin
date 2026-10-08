# Source audit notes for finite implementation

All addresses refer to ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Nearest exported objdump symbol names are not these function identities. No original process was loaded or executed.

## Level production

`cb5912` queries the skill-ID map at modifier-owner+0x30. Iterator==end returns0; found returns pair.value at+4. `6c3fbc` requires a real player, resolves skill configuration, selects the cap using the player byte+0x268, then adds the same modifier. `6bf210–6bf394` loads `MaxLevel`, `MaxExpandLevel`, `MaxLevelBeforeReborn`, and formatted `MaxLevel_Reborn_%d`; before-reborn falls back to MaxLevel and reborn values fall back to before-reborn. The pinned raw header lacks all optional cap columns, so all selector outcomes for1228 are8. `6b57ee` adds the modifier to the base byte with32-bit wrap, takes the signed min via `5d816b`, writes the low byte and returns the full signed result.

## Receiver and self path

`6a2804` mode−1/category0 resolves the actual actor, requires its region+0x74>=0, makes Type3 target=self and checks its index bounds/lookup. Before dispatch it calls trigger clearing `4e0456→86959e` and equipment proc `4e03b2`. The first supports only a valid empty trigger record owner: `8707f8` resets iterator, `870848→4a2746` returns0/null for an empty valid structure. The proc wrapper returns without its body when the native equipped-item type11 query returns0. Observed empty, source-produced structures are required; blank host inventory metadata alone is not this proof.

`5b4484` rejects kind11, restricted action5/6 with no0x30 bits, flags1448&0x200, and the known skill-filter result. Type3 bypasses80000/C1. `cd336a` is deny-match first, then positive allow-group requiring a match; group<=0 bypasses its list. The scalar skill property getter is exact `6b13e4`: object+8+4*parameter. Native loader bytes map Type→param4, Style1→param6, Style2→param7, DamageType→param8 and WeaponLimit→param11. Thus1228 is Type3/Style1=15/Style2=1/DamageType0/WeaponLimit4096.

`5b4682` calls probability helper even for Type3. Subsequent bit400/Type3 branching cannot reject this skill from that check. Source kind6/8 rejection follows that draw. Ordinary self/nonproxy path continues to proc event9 (empty type11 query), then `5b5e88` writes source actor unique ID into actor+0x1240.

## Evaluation and RNG

`4d4a00` always calls `f628c6(100)` and compares signed result<threshold. `f628c6` updates a global32-bit word using multiplier3877/addend29573 and performs unsigned modulo. Bound0 returns0 without updating. The actual current seed and global ownership are inputs; constructor/startup seeding is not asserted.

`5b5fd3→5c372a`, DamageType0/mode0, reads upper1f/lower1e. Nonpositive signed sum takes the zero-output early return. A positive unequal range uses libc rand(), which this profile excludes. Equal positive endpoints skip libc but still evaluate B6, then DB probability, then D8 probability if DB failed. The weapon query type2 is0 in the admitted profile, so its separate libc range branch is excluded. This preserves the LCG sequence even though1228's attack coefficients are0.

Pinned `skillfunctions.lua` supplies factors A…Y0, M0, Z from skill script, probability A/B/C0 and D/X100. `5b5670` therefore computes the exact original Z and chance100. It still calls `cc214e` through actor+0x1928; the profile requires no state-modifier entries for1228. `cc2040` indexes one of three type maps then skill ID then attribute ID; absence returns null, and `cc214e` preserves its input in that case. These are observed empty maps, not assumed missing members.

At `5c4904`, pinned Style1=15 excludes the special15f blocking ranges and the8…13 subtype additions. Equipment type2=0 excludes the weapon-specific amplification prefix. Source state history at actor+b20 must be empty, so no per-source stacking increment changes Z. IDs4/6 bypass all the special state-ID arithmetic. Type3 clears the extra subtraction argument; the ordinary64-bit `Z*(100−0)/100` remains Z. Each state uses its own100% probability draw in Lua order ID6 thenID4.

`710f22` receives target=source for this passive and skips the hostile first block. IDs4/6 take its default branch to the global attenuation map. The native loader `70ef04` reads the exact path `settings/skill/magic_attenuation.txt`; its name resolver `70f2d4` uses exact strcmp. The7 loaded state names resolve to100,101,102,103,104,68,75, so neither4 nor6 has a table entry. The value stays unchanged. The native persistent Type3 duration is then forced−1 at `5c58ee`.

## Post processing and finite exclusions

Positive current HP excludes zero-HP events after state processing. `6c2ae6` exits at its actual first count gate when actor+b84=0; the profile explicitly requires that observed value. Type3 self skips the receiver's nonself extra proc paths; type11=0 excludes event1 as well.

The Type3 wrapper `6a7be2` returns1 after calling the receiver without forwarding its boolean. Outer `6a3163→6c124a` therefore still processes event1. The pinned common script has no1228 ID-specific callback, registers Type3 effect, and defines an empty `do_skill_effect` body. The dispatch binds global script PlayerIndex, then at `6c17d9–6c17e9` writes the common script tag into player+0x875a8 before invoking the empty body. The adapter preserves both writes and their order after record processing. It represents the second field with the verified original script-path identity, an explicit NEW host representation rather than a claim of native numeric tag equality. Both setters also execute after a native receiver rejection. If either managed port throws, the prior owner/RNG/context prefix is retained; durable failure policy belongs to the host. It partially evaluates only the empty body. Source VM/cache mechanics are not reconstructed here. Type3 also skips source event6 and Style1=15 skips the0…7 client-cooldown notification.

Higher-level failed learned-setter ordering, teacher ownership/admission, original login serialization/dirty-hook lifecycle, nonempty equipment callbacks, libc randomness, modifier/stacking branches and other heartbeat effects are not silently folded into this finite adapter. Unknown inputs reject before the supported source branch begins; those refusals are NEW supported-domain choices. Native rejections after entry preserve their actual earlier iterator/RNG effects. Port exceptions are NEW managed failure boundaries and retain completed in-memory prefixes only.
