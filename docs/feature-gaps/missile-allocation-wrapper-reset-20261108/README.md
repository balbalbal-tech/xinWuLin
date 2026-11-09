# Allocation wrapper and exact field reset

Original gs5988037fa7f800370581c30c23d3b12a37655a9c; SOURCE_PINS.json freshly verifies three complete FDEs /884bytes using original ELF SHA, FDE bounds, PT_LOAD offsets and every instruction byte. Existing assembly files are referenced rather than copied. This clarifies the open boundary from section214, not a new claim of full creation.

## 6b1606: optional association key, not a successful-allocation counter

The wrapper receives manager, world, x, y and one byte flag. In 6a4a92 that flag is the result of template20==1.

For flag zero, call6954a6(manager,world,x,y,0) and return its result; manager70 is not read or updated by this wrapper.

For flag nonzero:
1. Read manager70 and pass that value as6954a6's fifth argument.
2. Preserve the returned result, including a negative failure.
3. **Re-read** manager70. If it is-1, write1; otherwise re-read70 again and write wrap32(value+1).
4. Return the preserved allocator result. No success test gates this update.

The original code neither skips zero pre-call keys nor guarantees a positive post-call value. For an unchanged field: -1 passes-1 then becomes1; 0 passes0 then becomes1; INT_MAX passesINT_MAX then becomesINT_MIN; -2 becomes-1. A failure after any of those still advances the field. Do not replace this with a checked positive ID generator, advance-only-on-success, or cached pre-call increment. Such safeguards would be NEW behavior and require explicit separation.

## Reconciled 6954a6 contract

The prior missile-pool-create evidence remains applicable:
- Negative world or nonpositive preview index returns-1. The preview uses69ba00/f61386(arg0), not committed allocation.
-6d9ade writes the previewed slot90..A0 before region validity and region+1F80 checks. A failure here need not leave slot scratch unchanged, though the activity boundary has not yet been committed.
- Success writes2C=index,3C=world, calls6cf16c region membership, thenf611be commits activity.
- Only nonzero fifth argument writes the two maps: manager10 keyed by association value gets index; manager40 keyed by index gets association value. This occurs after membership/activity calls. Passing zero skips both map writes.

Consequently template20==1 plus manager70==0 can successfully allocate without these two map writes, then wrapper70 becomes1. Conversely key-1 is nonzero and reaches the map operations if allocation succeeds. Original initialization and map collision semantics must be proved before promising stronger uniqueness guarantees. No new retry, rollback or exception-safety policy is inferred.

## e23b26 is only a field write

The complete FDE [e23b26,e23b3e) is24bytes. It stores DWORD0 to this+8C and returns. No other object write, virtual dispatch, pool operation, region registration or message production occurs. Its caller6a4a92 writes60=0 and5C=-1 first, and has later template/type-specific callbacks. Calling this helper is not independently activating a missile or completing the remainder of that caller.

## Actual integration boundary

This links state7's normal shape path to the same preview/region/commit mechanism already documented. It does not supply missing live world activation, actual template fields, allocator ownership, map initialization, or post-allocation callbacks. The finite NEW missile owner must not silently fill those gaps. Final collision/receiver, death and experience remain unproven by these wrappers. No original GS execution or frozen implementation changes.
