# Damage-tail target storage and original AI priority selection

The finite `BlueTargetPriority` owns exactly three fully observed entries corresponding to NPC1240+78/index,+84/score,+90/frame,+9C/signedWORD adjustment. No unknown live slots are assumed zero. This is not a generic top-three aggro list.

`ApplyDamageTail5e15ca` restores the actual damage writer's reached suffix. It accumulates the first matching nonzero index and compares signed oldWORD adjustment to the FULL signed incoming value before narrowing a replacement to lowWORD. With no match it chooses the LAST index-zero slot and writes index/score/frame without changing stale adjustment. Full storage leaves everything unchanged. This is not5e2136's script-shaped writer that overwrites slot0. Earlier5e0a46 attribution/contribution-map callbacks and receiver gates remain mandatory dependencies outside this reached API.

`Select5e1f5c` performs the native three-slot wrapping score multiplication and signed /100, accepts only positive index and strictly greater positive effective score, retains the earlier tie, and rereads the winning index. It adds no GUID, health, camp, distance or automatic cleanup filter.

`RunE09c58` restores the actual target update: RDX is the owner queried and mutated, RSI the fallback candidate. Only the maximum selected index is looked up; stale maximum falls back rather than trying second-best. OldEFC is read before selectedGUID; a change writes freshF60. Signed F20>F60 increments wrappingF68. Then F24 clears, selectedGUID is read again forEFC, selected index forF00 and fresh global frame forF20. Null owner returns0. Return1 is target bookkeeping, not casting success.

Tests feed the actual same storage through damage-tail production, selection and target update, then supply the selected object to the existing explicitly-reached attack request entry. This last seam does not claim the intervening AI scheduler/skill selection/4000 override has executed. A request whose downstream callback returns0 still has native return1, so no cast, hit or damage success is inferred.

## Provenance and limits

Fixed original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Complete5e1f5c197bytes SHA256 `5b50ca787de007f546eca2063bc20f042e6ed0b6187ffa269fae561d925abc08`; completee09c58313bytes SHA256 `4104dbaaa39a5e37f20146778ccb076b75774499c452cff7d33657e2f116d93e`. The reached mutation was read in the complete3317-byte5e0a46 original body (SHA256 `c2c203c45df28291d1e756484820e725535f17ff1da0e4f7bca46eafa6f1130b`), not reconstructed from the script writer.

Actual receiver calls5e0a46 only after its positive bucket0 gate and HP writer. Its adjustment local is normally0 and only effectID30 copies processedraw308, not the damage bucket. Those producers and earlier5e0a46 side effects are not bypassed or fabricated here. Test observations/callbacks are isolated fixtures, not live Host NPCs. Original constructors, frozen chase/701 paths and scripts were not executed or imported. No full Host/real combat loop claim is made.

## Validation

252checks passed, exit0 in2.76seconds. Cases include signed/wrapping weighted scores, full-width comparison before WORD narrowing, duplicate first-match, all27 empty/matching/full slot arrangements, last-empty insertion with retained9C, strict positive ties, missing maximum pool object using fallback without a second-best scan, repeated GUID reads, wrappingF68, and an actual reached action3 request that returns1 despite downstream request return0. The unchanged120-second/1024MiB/768MiB guard did not trigger; exact command and memory measurements are retained. No full-game execution was tested.
