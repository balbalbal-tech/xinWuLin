# Qualified NPC sample → mobile216

Only `new-mobile-ordinary-creature-walk-demo-v1` gains authoritative path samples. In the existing qualified NPC sample callback, a known, currently moving Creature receives85 then216. Its current position, direction and current waypoint index come from the same canonical snapshot, under the existing Host gate and current selection/lease fence. Unknown objects retain the normal moving82 creation path. Idle and retired objects do not get216; no217 stop event or new timer is introduced.

Source timing: `6ce986 → 64a1ae` occurs before that NPC's update. `64a2ba` reads current position, `64a3e3` reads direction; the PC25 recipient modifier changes relationship flags rather than those fields. PC25 contains no waypoint index. The mobile216 position/direction/index payload is an explicit NEW bridge from the actual metric state, not a decoding or inversion of PC bytes. Current-region sample budgets and receiver gates are unchanged.

The existing client216 consumer adjusts subsequent path integration speed from its local and received positions. It does not directly snap the object. The focused TCP check deliberately leaves prediction behind, receives the actual qualified216, and checks the same Entry/creation follows that correction, followed by no idle/retired216. The check invokes production Breathe with a controlled clock; no engine/rendering claim.

Validation: Debug build 0 warnings/errors, 18 actual-TCP checks PASS; session30583 naturally exited0.
