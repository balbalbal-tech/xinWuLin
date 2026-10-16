# Player death and local practice revival

Base: `415bd48de7316603442350bdd584f23e3fe54d10`.

This batch adds an explicit, default-off CombatRevive capability, dependent on CombatRetaliation. Original mobile request 159 carries Default type 2. Its mapping to a GS command operand or original return-city destination is not established. This limited NEW practice policy revives in place at HP 50/100, preserving MP, AP, map, position and facing.

An accepted lethal retaliation is committed with an independent death ledger and cancellation of any remaining cast phase. An exact runtime capability then writes HP 0 and the dead flag, stops the actual movement queue and enters an explicitly NEW dead hold. It does not execute the unresolved original Player death prefix or the NPC corpse-HP-1 path. Cold login preserves the actual dead state. World mutation admission remains closed until a real revival transaction succeeds. Revival publishes actual 85 health followed by 172; the client requires both and subsequently requests a correlated combat state snapshot.

## Verified inputs and results

- Host production 34800 failed for a missing namespace import. The minimal correction is retained; production 9926 completed naturally with zero warnings and errors.
- Actual TCP 62728 completed naturally with zero warnings and errors and 147 checks. The run used real fresh character creation, task 261, level-up, learning, navigation, target selection, casts and original skill outcomes. HP and RNG were not injected.
- In this observed run, 13 roots and one actual return-to-NPC resource supply reached HP 0. This is not a guaranteed root count. Death was stationary, so nonempty-FIFO death was not exercised.
- The same run verified persisted HP 0, death action refusal, cold login still dead, real 159 revival to HP 50, preserved MP/AP/location, actual 85 before 172, correlated state refresh, and new movement/casting after revival.
- Godot 73541 failed on a missing attribute namespace. Corrected 95657 completed with two nullable warnings. Final 12696 completed naturally with zero warnings and errors, with 813 source/project inputs and original UI resources checked unchanged.
- The actual launcher function test passed 144 checks. Windows launch, rendered animation, sound and click acceptance remain user-machine checks.

The original RelifeForm control subtree, atlas dependencies and font are reused. The paid buttons are hidden and the visible button labels the NEW local practice policy. The original death animation is selected from real life state; revival returns to the existing idle animation.

This batch does not claim remote-player live death/revival delivery, save-failure injection, nonempty-FIFO death, arbitrary delayed-packet epoch identification, or complete original return-city behavior. Remote-player support is a separate subsequent change.
