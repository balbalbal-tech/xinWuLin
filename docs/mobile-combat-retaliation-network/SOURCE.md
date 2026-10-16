# Nonlethal practice retaliation receiver

Explicit NEW CombatRetaliation/Accepted defaults false and requires CombatPractice, independently of second skill or field density. Auth and Resume carry the actual request and require exact acceptance.

The original176 handler (fixed jian2Code28a9d045, GameSessionHandler1291..1327) reads targetGUID/attackerGUID/I32result/I64damage/I64finalHP/U32spell. An unknown spell prototype still reaches OnNetDamage with empty effects. This finite adaptation uses spell0 for actual GS701 damage without claiming an unproved mobile701 identity. No195 or invented spell is emitted.

Only the actual current Hero target and known/current/live admitted Creature1183 attacker in map8 are accepted. Damage must be nonnegative and bounded by real current maxHP; finalHP is1..maxHP, matching the explicit NEW nonlethal practice policy. Original85 remains the sole HP mutation consumer.176 only records a bounded128 receipt list with the same monotonic receive sequence as self-cast/hurt events, scope, actual attacker creation/death identities and current Hero presentation identity. Scope retirement clears receipts. UI validates these identities before rendering.

Original176 has no creation epoch or sequence. It cannot independently identify a stale packet from a retired generation with the same GUID after recreation. The actual Host must use its exact captured owner/known-creation send gate and FIFO retirement; the client only proves the controller current at receipt. Do not claim new wire-level anti-replay protection.

Verification: 6981 natural exit0, Debug0 warnings/0 errors, 62 actual TCP checks for real HP retaliation, cold load and old-peer isolation. Both production postimages exactly match actual source and BUILD_INPUTS_SECOND.json. Shared receive sequence419a was compiled in that run; a dedicated same-Pump ordering case is not separately claimed. Godot2661 compiled0/0. Windows runtime remains unverified. Before-images are the frozen Field29 two Client postimages; shared Auth DTO is supplied by the Host batch.
