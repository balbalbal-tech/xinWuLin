# Reached ActiveAttack2 attack-request tail

Implements e09e1c from e0a0a2 through its return, using the complete original 1217-byte body verified against the fixed ELF (see SOURCE_PINS). The selected skill/level are explicit reached inputs. The preceding 58b442 selection and flag4000/935066 override have NOT been implemented by this component.

Order preserved: positive selected skill; current skill/conditional level reads; optional 5c115e synchronization; target index then source index; pool-based distance dependency; range read and signed strict comparison; 6c0140 lookup; selector4 type exclusions; conditional flag7 check; selector1(level) bit2; current self/target UID; action3 request with -1 and four zero arguments. Packed data uses wrapping addition, not OR or a masked level.

Distance -1 is not silently filtered: this original caller only compares signed distance < range. Null definition and excluded types return 1 without requesting an action. The 5aca52 return is ignored. Therefore return 1 proves neither queue acceptance, cast execution, damage nor network delivery.

All NPC/skill/distance/request interfaces remain required observed dependencies. Tests use explicitly synthetic mutable owners, not live NPCs. This is not e09052 behavior recovery, target acquisition, actual 58b442 selection, action3 consumer/state7 execution or Host integration. No frozen source/entry was modified.

Validation: original bounded guard (120 seconds, total1024MiB/process768MiB), 3.01 seconds, exit0. Tests cover exact call order, zero skill, equal range, negative distance, lookup absence, type3/25/0 gates, self/target UID, mismatched skill short-circuit, signed/overflow packed levels, ignored request failure and propagated exception. See build.txt for actual check count.
