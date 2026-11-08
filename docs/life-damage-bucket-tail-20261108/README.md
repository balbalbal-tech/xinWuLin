# Reached life bucket tail to finite HP writer

A real remaining distinction is recovered: the HP bucket is assigned, NOT added. For effect10(damage_life), or11 normalized to10, the tail compares the processed signed64 amount against current HP; if HP is smaller it rereads HP and caps to that value. It writes target+1248 from the separate raw local, assigns the low32 amount to bucket0, and adds low32 amount to another running total with int32 wrap.

`LifeDamageBucket` holds that bucket, total and target-field representation and is bound to the same finite HP owner used for the actual final write. It can stage successive reached effect tails. A separate explicit reached-writer call consumes only a positive bucket through the existing limited60abe0 implementation. Tests demonstrate staged30 then120 against HP100 produces bucket100/total130 and an actual HP100→0 write, not a130 subtraction.

## Boundary, not a fabricated end-to-end receiver

The processed amount is an explicit signed64 observation of rbp-270 at5cbaf5. It is NOT set from record+44. The damage_life jump-table entry leads to5c6b1d, followed by extensive unrecovered processing before this tail. The middle bridge remains missing. Likewise, the writer call is only permitted when the caller has genuinely reached5cc9b5 after intervening record-loop work. The API does not execute those earlier steps or assert eligibility.

The cap uses the same synchronous held HP owner for both original read positions; concurrency and real NPC identity are unsupported. Target1248 is a finite owned representation, not a write into live NPC memory. The no-replay lifecycle guard is NEW managed safety. A writer rejection leaves staged bucket/total intact and prevents automatic retry; it is not original rollback semantics. After a successful HP write the boundary is5cca0b, which still has following work, not the end of5c5d52.

## Verification

The original derived ELF hash, damage_life switch entry and two bounded byte slices are recorded in source-check.json. Full original5c5d52 evidence is maintained in the evidence lane's damage-channel-entry batch. Original GS was not executed. Tests cover signed64 values, low32 narrowing, capped/unclamped negative amounts, bucket replacement versus running total, same-owner lethal write, unsupported surviving hit, nonpositive skip and no replay. All processed amounts and target observations are clearly synthetic. No Host, complete damage chain, death/drop, or frozen registration change is claimed.

The prior Lua5.4 source-generation compatibility, synthetic modifier inputs and zero-coefficient restrictions remain unchanged. Original120s/1024MiB total/768MiB process guard retained.
