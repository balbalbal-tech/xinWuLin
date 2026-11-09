# Frame skill target conversion before typed execution

Original gs commit 5988037fa7f800370581c30c23d3b12a37655a9c. Three complete FDEs, 4315 bytes, verified against the pinned derived ELF. Existing 69c222 and 6a2804 evidence is referenced rather than duplicated. New 5d7ab4 completes one coordinate-conversion dependency. TYPE_TABLE.json pins the 204 original bytes at 13b4078 and all 51 signed-relative destinations. Static evidence only.

## Frame caller boundaries

69c818 holds ten 12-byte slots in the caller-provided structure (NPC13C4 in the state7 call). At 69ce52, byte0 false initializes slot0 ID to the original skill+8, tick0, active byte0C=1, bytes0D/0E=0, and byte0=1. This is not an instruction to clear all ten slots. The loop at 69cea7..69dac1 only considers active slots and executes when their tick equals the supplied tick. At 69da5d a strictly older tick clears that slot's active byte; future ticks do not run now.

In the non-special path at 69d9ba, target arguments are copied to locals. If the selected skill ID equals the original skill ID, 69c222 is skipped. Otherwise successful 69c222 is required before 6a2804(selectedSkill,NPCindex,level,convertedA,convertedB,0). The return from this call is not checked before continuing the slot loop. Other special replacement branches have their own calls; this is not a claim that every slot uses this one path.

## 69c222 mutates two target arguments

Use `mode=skill+30` and `flags=DWORD(skill+9C+160h*level)`. There is no level range check in this function itself.

- If both input arguments are nonnegative, mode1 returns true unchanged. Mode0 tests bit2 first and bit80000 second: bit2 writes A=-1 and the caster GUID from 4b9eca; otherwise bit80000 requires 5ce6fc nonnull and writes its GUID, else false. Mode2 uses exact equality with 2 or 80000, not bit inclusion. It rewrites when possible, but unrecognized flags or missing 80000-associated object still return true unchanged. Other modes return false.
- If either input is negative and A==-1, it first calls 64140a using caster74/7C and B, then resolves the returned NPC index. This lookup occurs even if flags later redirect to self. Mode0 and mode2 here both use exact flags==2 / flags==80000; self or associated GUID can replace the original pair. Missing associated object in the exact80000 branch fails. Other flags return true unchanged. Mode1 requires the resolved target NPC and calls 5ffc8a to write coordinates. Other modes fail.
- If either input is negative and A==-2, first resolve B with 5d78a8. Mode0 uses bit tests and requires a valid self/associated rewrite. Mode2 uses exact equality first; if neither rewrite succeeds, positive resolved index is required and coordinates are obtained from the indexed object. Crucially this mode2 fallthrough calls 5d78d2 and 5d7ab4 **twice** (69c776/69c7a3 then 69c7b8/69c7e5). Mode1 does this once. Preserve fresh reads and call order; do not deduplicate based on expected identical positions. Other negative encodings fail.

5d7ab4 uses object's signed world index3C to select global world strideC70, reads fields90/94/98/9C/A0, and delegates output coordinates to 6d99d0. The resolved object storage in this path has stride120. These are not already-pixel coordinates and not the NPC1370-style position layout. No new claim about object class or map ownership is made from stride alone.

## 6a2804 is a dispatcher, not a completed hit

Entry permits A=-1/-2 or both nonnegative; other negative pairs return zero. The state7 caller passes final argument0, selecting an NPC lookup; missing NPC or negative NPC74 returns zero. Further target resolution and callback branches precede the typed switch.

At 6a2db5, **skill+18**, not target-conversion mode+30, indexes the 51-entry table after unsigned <=32h check. Original mappings include types0/1/5/10/50 -> 6a2de5 -> 6a3714(...,stackArg0); type19 -> 6a2e17 -> 6a3714(...,stackArg1). Types3/25 require A==-1 and B==source index before 6a7b5c. Many types have different callees or no case. The raw table is the authority; the downstream bodies and success semantics are not inferred from type names.

Next useful dependency is 6a3714's actual spawning/effect work, not a blanket '6a2804 returned so hit occurred'. Resource consumption, coordinate conversion, dispatch, projectile registration, damage and death/experience are distinct boundaries. No Host changes or frozen-path edits are included.
