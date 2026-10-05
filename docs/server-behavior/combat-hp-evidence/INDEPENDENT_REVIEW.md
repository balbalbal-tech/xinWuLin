# Independent review: finite ordinary HP and death-action evidence

Review date: 2026-10-05 UTC. Verdict: the selected arithmetic, mutation, and conditional command-8/state-5 prefix are supported as **finite static evidence**, subject to the precision corrections below. This is not approval of a combat implementation, a complete ordinary-hit golden vector, or a complete death lifecycle.

No original GS execution, installation, build, runtime test, repository write, or external write was performed. Only this new review note was created. The paused NPC/parser and old Lua branches were not inspected. Function identifiers are addresses, except the independently checked exact dynamic export `g_SeriesArrib`.

## Identity and coverage

- ELF: 26,589,960 bytes; SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, independently recalculated.
- Original selected bundle: all 26 ranges / 4,518 bytes match ELF offsets, supplied raw bytes, and individual SHA256 values.
- Frozen documentation candidate subsequently supplied by the parent: all 48 ranges / 9,844 bytes match independently. All 8 local source files match their recorded byte counts, SHA256 values, and Git blob hashes. This verifies the supplied bytes, not remote commit provenance or semantic completeness by hash alone.
- All nine slot-2 assembly extracts and the three critical/destiny extracts were checked byte-for-byte against the ELF. FDE metadata independently gives 545 / 545 / 292 bytes for `0x5cf79c`, `0x5cf9be`, `0x5cfc74`.
- Only selected arithmetic blocks and their nearby source-linked guards were read from group 0. The 32,422-byte group function and 7,182-byte death-action function were not reviewed in full.

## Precision corrections required before a general claim

1. **Series7 is not an unconditional table multiplication.** `0x5c5e5f..0x5c5f00` supports the Series7 override and branch marker when the attacker random-Series modifier is not positive; `A[0x139]==0` is a sufficient restricted premise. However, enclosing target-Series6 conditions precede the table:
   - At `0x5cb2f0..0x5cb396`, `T[0x9b]==6 && A[0x143]>0` uses `T0(D*A[0x143]/100)` and jumps to the critical stage, bypassing the table.
   - Otherwise, at `0x5cb39b..0x5cb3ef`, magic10 with `T[0x9b]==6 && A[0x102]!=0` skips the table.
   - After those gates, Series7's marker selects `0x5cb402..0x5cb486`; valid attacker/target indices must be explicit in `0..6`. For an explicitly selected target Series0, the two Series6 gates are naturally absent.
2. **Preserve the real owner indirection.** At `0x60af3b/0x60af42`, the callback gate is `*(int32*)(*(pointer*)(B+0xa90)+0x1104)`, with `B=T+0x1c0`. Do not abbreviate it to `T+0x1104` until the ownership relation is separately proved. The owner must remain valid; setting it null is not an empty-callback proof. Similarly, use `T[0x11b]` and `T[0x11c]` consistently, not attacker `A`, when describing the protection slots.
3. **min1 is an intermediate rule.** `0x5cb8dc..0x5cb8f1` precedes target-Series6 addition at `0x5cb8fa..0x5cb93a`, shields, and HP capping. It cannot support an unconditional final-damage-at-least-1 rule. The formal candidate already improves the worked example accordingly.

## Supported finite arithmetic and order

- `0x5c8dc6..0x5c8e0e`: `F=max(T0(value*(100+groupPct-callerPct)/100)-callerFlat,1)` in the specified no-overflow domain. The pre-defense product and subtraction are 32-bit operations; this is not permission to widen or reassociate arbitrary overflow cases.
- `0x5c8e24..0x5c8e68`: `A[0x13a]<=0` bypasses the mixed branch. `0x5c97fc..0x5c9971` leaves the relevant level/extra-penetration terms zero when the flag-0x200 test is not true for both actors.
- `0x5c9971..0x5c9a43`: for DamageType0, `def=T0(T[0x1b]*(100-A[0xd1])/100)+T0(T[0x9e]*F*100/10000)`. Preserve the 32-bit intermediate multiplication order. `0x5c9bb3..0x5c9c02` applies `min(max(def,0),F)` when the actors are not both kind5, then sign-extends `F-def` to the 64-bit damage local.
- Source rows independently show skill IDs 1/3/701 have Series7, DamageType0, and missile IDs 74/71/199 respectively. The three missile rows have the reported Type/LifeTime/Speed/range values; no caller-percent/caller-flat columns exist in that table. These are source configuration bindings, not proof of actual runtime skill ownership or legal impact.
- `nm -D` identifies `g_SeriesArrib` exactly at `0x1e958c0`. Its 49 initial bytes match. For the gated Series7 route, `0x5cb402..0x5cb47a` uses an unsigned byte coefficient and signed64 multiplication/division by 100. The alternative marker-zero/effective-Series0 branch enters at `0x5cb6ac`; it must not substitute for the selected Series7 route. Initial bytes do not prove absence of later writers.
- Critical chance, optional critical bonus, destiny multiplier, intermediate min1, optional target-Series6/shield modifications, current-HP cap, positive-only mutation call occur in that order at `0x5cb7c1`, `0x5cb801`, `0x5cb886`, `0x5cb8dc`, `0x5cb8f1..0x5cbaf5`, `0x5cbb2a..0x5cbb91`, `0x5cca06`.
- The chance and bonus attribute formulas/clamps in the candidate match the two 545-byte helpers. Probability helper `0x4d4a00` calls `0xf628c6(100)` even when chance is zero, so one LCG update still occurs. No assertion is made about the complete attack RNG sequence.
- Destiny helper `0x5cfc74` uses indices 28/29 for nonboth-0x200 and 30/31 otherwise. Loader addresses `0xd28d4e/0xd28d84/0xd28dba/0xd28df0` bind those indices to strings at `0x150ba28/0x150ba50/0x150ba78/0x150baa0`, independently read as Min_PVE/Max_PVE/Min_PVP/Max_PVP keys. The supplied source has 600/1150 for both pairs.
- The worked arithmetic `18+30=48`, `100-48=52`, `T0(52*1050/1000)=54`, `80-54=26` is correct only under its explicit input, intervening-modifier, callback, and write assumptions. It is not an original monster profile or a complete attack golden vector.

## Caller and HP-write limits

- Initial stores `0xe243d9/0xe243e7` write missile corrections 0/0. `0xe26669..0xe266d2` clamps `+e8` to 0..100 and `+ec` to at least 0. `0xe268ae..0xe26903` computes and clamps the observed absolute-offset correction in the no-overflow domain; `abs(INT32_MIN)` and overflow are outside that premise.
- Additional narrow source supplied during review, `0xe25efa..0xe25f38`, independently confirms the skill pointer at missile+0x30, virtual slot+0x18, index0x45, signed byte missile+0x38, and returned value into local[-0x8c]. `0xe266d2..0xe2670d` clamps that local to 0..100 and makes missile+0x6c==0 select the offset-correction branch. The intervening actor0xe5 modification is retained as parent-derived evidence and was not expanded by this reviewer; no business name/default value for index0x45 is inferred.
- Four supplied call excerpts (`0xe267d4`, `0xe26882`, `0xe269b6`, `0xe26a59`) confirm `+ec` into stack+0x18 and either `+e8` or local[-0x54] into r9d. The two short callers `0x6a7b5c` and `0x6a7bee` explicitly pass 0/0, but that does not bind skill1/missile74 to them.
- Slot2 mapping/cap and direct mutation are supported by `0x5c6083`, `0x5cbb2a..0x5cbb91`, `0x5cbbe3`, `0x5cc9b5..0x5cca0b`, and `0x60acdc`. With positive initial HP and no intervening change/special effects, the local result is `H-min(D,H)`; the helper has no generic zero floor.
- The slot2 restrictions in the independent earlier audit are supported: shifted state0xa8, slots0x188/0x189, ordered lethal protections0x11b/0x11c, nonlethal event0, and the owner-indirected0x1104 callback. Cleanup helper calls cannot be treated as direct raw-attribute clearing.
- A genuine empty event list short-circuits through `0xb1ead6` and `0xb17ed2 -> 0xb18356`. The `0x6c2ae6` shortcut is specifically first-actor+0xb84==0 at `0x6c2b1f/0x6c2b27`; this is not a blanket assertion that all passive hooks are no-ops.
- Later `0x5b61a7..0x5b6267` checks target and attacker signed HP<=0 separately and emits event4/5 into the opposite actor's event container. It is not itself the death-state transition.

## Conditional command8/state5 prefix and revival

- `0x5aa96e..0x5aaa37` tests HP<=0 and requests command8. Its action parameter is the clamped ratio of target+0x1248 to target+0x1808+1, then scaled to 0..8. Valid integer multiplication/division, including nonzero denominator, remains a premise.
- `0x5aca7c..0x5acab1` has the bit0x100000 admission gate. For command8, `0x5acd03..0x5acd42` rejects current5/6 and otherwise accepts. The intermediate region flag check exempts commands8/9; command2-specific work is bypassed.
- Command8 clears the old queue at `0x5acbd5`, writes the command when a valid FIFO slot is obtained, and later `0x5aaa6a -> 0x5af3cc` consumes it. `0x5ae9ee` makes the pre-dispatch notification; its side effects are not declared inert.
- Jump-table base `0x1387714` plus signed32 slot8 at `0x1387734` resolves exactly to `0x5ae673`. That case temporarily sets bit0x4000000, calls `0x5b6bfe`, clears the bit, and returns1 independently of the death-action result.
- With nonnegative region+0x7c, T[0x164]==0, non-kind13, and the stated state-writer restrictions, `0x5b6ee6 -> 0x5aaec6` reaches `0x5ab0ce`, installs state5 and its member-action fields, and sets +0x158. This proves only the prefix, not its persistence or full lifecycle completion.
- The bounded extra branch `0x5b73a7..0x5b73e4` confirms bit8 conditionally requests mode0 slot2=1 at `0x5b73da` and jumps to rollback `0x5b87ae`.
- The `OnDeath` name and conditional call at `0x5b7e7d` are supported. A successful call plus +0x1110==1 conditionally requests HP1 if needed and takes rollback. The endpoint calls the state setter with the old state at `0x5b87f2`. This does not establish the VM implementation, all incoming paths, or every effect of the callback and attribute helper.

## Remaining Unknown / explicitly not accepted

- A complete skill1/missile74 initialization-to-legal-impact chain, all intermediate correction writers, collision-coordinate meaning, actual center-hit status, and full caller correction propagation/domain.
- Complete no-special-state exclusion list for the full ordinary attack; runtime target/attacker initial and equipment-derived attributes; absence of passive/event effects; complete RNG consumption order.
- Actual legal noncity target/spawn/map qualification and original player/avatar/model/animation profile. An explicit test profile cannot masquerade as original account equipment or original combat defaults.
- Full death callback ownership, event effects, kill credit, tasks, drops, loot, AI, deletion, and respawn. No task149 or fish-script deployment binding is established.
- No new C# combat behavior or Lua host implementation is certified. Existing arithmetic evidence and existing published functionality are not re-counted as new HP/death acceptance.

The finite documentation can be backed up after its general Series and owner-pointer wording is corrected. The next product-domain selection must remain pending; do not turn this review into permission to implement a guessed legal-target/default-profile runtime.
