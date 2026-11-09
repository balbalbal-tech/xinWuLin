# State7 emission layout and allocation boundary

Source gs 5988037fa7f800370581c30c23d3b12a37655a9c. SOURCE_PINS.json verifies three complete FDEs / 5346 bytes against the pinned derived ELF and exact PT_LOAD mappings. Existing 6a3714/6a4a92 files are referenced, not duplicated. New 6a3ef4 is complete; SHAPE_TABLE.json contains the 20 original bytes at13B4144. Static-only, no original execution or frozen code changes.

## 6a3714 is not a reliable spawn-success count

Entry calls skill vslot18(selector3F,level). Result<=0 returns **1** immediately. skill+84==1 also returns1 before resolving source or emitting anything. Thus the prior dispatcher's boolean cannot prove creation.

Source-kind argument0 (from state7) resolves the NPC, gets coordinates via5ffc8a and world/region from74/7C. Kind1 returns0. Kind2 obtains a stride120 object, verifies its4C NPC and50 GUID, and chooses NPC or object position based on skill7C; this is a distinct source mode, not interchangeable with kind0. Several original missing-pointer paths leave local coordinates uninitialized; no fallback zeros or invented safe success are justified.

Target handling may resolve A==-1's B as an NPC index (already transformed by the upstream dispatcher); mode skill30==1 can rewrite it to coordinates. Equal source/target coordinates use a fresh NPC lookup and signed byte94 direction. Unequal coordinates invoke516d81 then516edb(...,64). Missing source in the equal-coordinate branch does not define a direction value.

skill7C chooses the emission base:0/2/3 use source coordinates,1 uses target coordinates, others return0. Separately, skill78 indexes the five-entry shape table:
-0 ->6a3ef4
-1 ->6a40fa
-2 ->6a4252
-3 ->6a45dc
-4 ->6a4798
Unsigned values above4 return0. Return values from these shape calls are **not tested**. The function continues to re-resolve the caster and associated object, optionally iterates five level-record item pairs (indices35..39 and3A..3E), handles categories0B/0F through inventory callees, and finally returns1. That is neither rollback nor proof that any shape call emitted a live missile.

## Shape0:6a3ef4

It re-resolves caster NPC and calls **vslot20(selector3F,level,NPC)** for count. This is a different virtual slot and invocation from 6a3714's initial vslot18 gate; do not reuse that result. No explicit null-NPC rejection precedes the virtual call in this body.

Spacing is32 if the final byte flag is nonzero, otherwise DWORD(skill+1A0+160h*level). Orientation selector is DWORD(skill+1A4+160h*level):zero selects wrap32(direction+16), subtracting64 once only if signed result>63; nonzero keeps direction. This is not unrestricted modulo64.

Initial offset is wrap32(-spacing * truncSigned(count/2)). For each signed loop index<count:
- Calculate x/y using5d787e/5d7854(direction,64), wrap32 multiply by offset, arithmetic shift right10, and wrap32 base addition. Arithmetic shift is not truncation toward zero for negative products.
- If either resulting coordinate is negative, skip creation and increment loop index **without advancing offset**. Repeated iterations can therefore retry the same invalid position; don't compact or shift the remaining layout.
- For valid positions, final byte nonzero calls6a5590; zero calls6a4a92, passing source-object index, target index and current loop index as additional arguments. A signed result<=0 stops the loop immediately. Positive result advances offset by spacing, then increments index.
- The body has no explicit aggregate emitted-count assignment at return. Its caller ignores that return anyway. Do not expose an invented success count as source behavior.

## Ordinary spawn:6a4a92 selected boundaries

skill74 must be signed1..65535, then69ba20 obtains its template. Caster NPC must resolve. It invokes6b1606(manager,caster74,x,y,template20==1); result<=0 returns0. A positive index selects stride120 pool storage via5d78d2.

The full body then populates that actual slot from template data, dynamic skill virtual fields, caster/target references and callbacks. This is not merely a coordinate record. At6a5469 it writes slot60=0 and5C=-1, then calls e23b26. Template20==1 has further64ae3e/64b370/6b5190 work; skill type1C has additional6b5524 linkage. The normal return is the slot's **live reread2C**, not the earlier allocator local. Those intervening calls and ownership effects must remain explicit until recovered.

Next practical work: verify6b1606's allocation/region contract and e23b26's transition, plus shape-dependent actual parameters, before claiming the existing finite missile owner is the original state7 spawn path. Collision, receiver damage, death and experience remain downstream, unproven by these positive returns.
