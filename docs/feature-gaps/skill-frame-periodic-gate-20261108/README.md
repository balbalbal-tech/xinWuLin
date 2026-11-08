# State7 periodic skill resource gate

Source: gs `5988037fa7f800370581c30c23d3b12a37655a9c`, statically unpacked original GS ELF. `SOURCE_PINS.json` verifies three complete FDEs, 5645 bytes, against the pinned ELF and its PT_LOAD mapping. No GS execution. The caller is the complete `../blue-boss-cast-state7-20261108/69c818.asm` already pinned in section 211.

## Caller: the every-18-tick operation is not a pure admission check

At 69c8d9..69c901 the signed tick argument is divided by 18 with truncation toward zero; only remainder zero enters the periodic branch (including tick zero and negative multiples). This is a tick-input test, not a new clock read or a proven seconds interval.

6b15c8 reads **signed WORD NPC+1394**. 6b15de reads **unsigned BYTE NPC+1396**, unlike the signed current-level byte 138A used by 5bea98. If the alternate ID is positive, 6c0140(manager,ID,level,0,-1) is attempted. Only a nonnull result replaces the original skill pointer and level for this call. Failed lookup retains both originals.

69c9c3 invokes `69ea1c(selectedSkill,NPCindex,selectedLevel,0,1)`. Zero return invokes `5ab1b0(NPC,8,signExtend(originalSkill+8),1,0,1,0)`. This uses the **original** skill object's ID, not the optional replacement. Control then falls through 69ca0c to original skill+2C flags; there is no failure return at this point. Do not turn the action request into immediate death, completed cleanup, or an automatic stop of this same frame.

## Callee: complete body pinned, selected paths interpreted

69ea1c re-resolves the NPC index and returns zero for missing NPC or level<=0 / level greater than 5d71b8(manager,skill+8,1). It captures 5ffb94's associated object. Its fourth byte argument distinguishes check-only from mutation at many resource branches; the periodic caller supplies **zero**, so those mutation paths are enabled. Its fifth byte selects periodic versus initial costs; the periodic caller supplies one. These two arguments must not be conflated.

For this fifth-argument-one path:
- The associated-object mana calculation skips selector1A percentage and selects level record offset `110h + 160h*level` or virtual selector1B for the fixed part, through 5175e6 and signed-nonnegative raw-field selection. Additional attribute34 / associated skill metadata correction still applies when positive. The record base calculation includes the final +8 load: do not confuse 108h address addition with final110h field.
- The HP percentage selector22 is skipped (initialized zero), while virtual selector23 supplies the fixed HP cost. Positive cost is adjusted using attribute35. With an associated object, the B4/B3 and mana-availability conversion branch can change this HP cost before the HP writer; that arithmetic remains a required dependency.
- At 69f1db..69f27c, positive processed HP cost compares signed current attribute2. Insufficient HP in mutation mode writes attribute2=1 via 60abe0(mode0), marks the local result false, and continues. Sufficient HP uses 60abe0(attribute2,wrap32(-cost),mode1). Check-only insufficiency returns immediately instead. This is not a transaction and does not roll back earlier writes.
- At 69f27c..69f338, associated-object positive mana cost compares attributeF. Insufficiency in mutation mode writes zero, marks false, and continues; sufficient value is decremented in mode1. HP processing occurs first.
- The fifth-argument-one path skips both item-pair loops: 69fa41 jumps to 69fbf9, whose byte test jumps to 69ffeb. The zero-fifth-argument paths do contain 766042/76a31e inventory operations, but they must not be attributed to this periodic call. Other scalar costs above also have explicit fifth-argument guards; preserve those rather than executing every saved branch.

The source body also covers other argument combinations, scalar resources and script/item calls. Saving the full body does not claim all these dependencies are implemented. In particular no finite resource snapshot is proof that an actual NPC has no associated object or no configured costs.

## Integration boundary

Use the caller's exact tick and alternate-ID rules; preserve the callee's real side effects before subsequent movement/effect flags. A callback returning true with no resource work is not original behavior. Neither this gate nor its failure action proves projectile creation, damage delivery, death rewards or Host integration. Those remain separate work.
