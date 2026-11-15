# Mingjing 2367: movement evidence qualification

Source-only review, 2026-11-15; repository baseline `40ee42240f825696ecffc76c11fcf3a263ef068a`.

The existing `MobileMingjingRootContract.CanonicalRules` preserves an explicit NEW stationary/stop-before-cast and ordinary47-cancellation policy. Its contrasting phrase `source-movable-and-noCancel`, and the arithmetic module's similar source annotation, are **not independently established by the original inputs inspected in this review**. This qualification neither proves the original skill was stationary/cancelable nor invalidates earlier evidence that has not been re-examined. No definition digest, historical receipt interpretation or runtime rule is changed here.

## What the inspected evidence establishes

- Original `CombatSkills/Resources/native/skills.txt`, decoded as GB18030 and located by unique ID2367 (physical line2062), has empty `MoveType` and `MissleStopWhenMove` cells. Its default attributes include `skill_cast_interval=1` and `skill_interrupt_rate=10`; there is no `noCancel` column. These facts do not establish permission to walk during a cast or an unconditional prohibition on cancellation. Projectile movement/termination, skill interruption probability and client action cancellation must not be conflated.
- Recovered `server/GS/NativeSkill701/Recovered_Skill701Bindings.cs` records `MoveType` at offset0x2c / call0x6a5c37 and `MissleStopWhenMove` at offset0x88 / call0x6a60c0, both with default0. This is recovered field-loading evidence, not a verified consumer meaning for those zero values or proof of a client movement flag.
- `MingjingSourceConfig` reads finite damage, cost and MISSLE records. It does not validate a movable/noCancel declaration. Its historical source digest is explicitly a compatibility/provenance identity, not proof of the current original bytes.
- The original2367 Lua script was not present among the recovered local inputs inspected in this pass; no claim about its absent contents follows. The original client flag and the corresponding runtime consumer were not independently verified. A skill ID, annotation or neighboring skill cannot supply that missing evidence.

## Fixed evidence identities

These are audit identities, not runtime resource gates. Table and recovered binding bytes were available and hashed; implementation blobs identify the exact inspected source snapshots.

| Evidence | Git blob | SHA256 |
|---|---|---|
| Original skills table | `965d2b04a914b5aa486dfa7ddb920beb4487b56d` | `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5` |
| Recovered integer bindings | `8bae5bdde444c18b1946fdfb31c1ffc7fa9c8c0d` | `55c9ec885e5f334ae60d6071adc3a4fbecfd140ff85f9c216da0160c2518d5c4` |
| MingjingSourceConfig | `92b1f836bbf128a3e8ed5636d10fd50084d2a33e` | `351d03d0ac2f2effb46290e35c48cd358a7771a390ab089c548096141c408a26` |
| MobileMingjingRootContract | `5d1d72f6a49a991696ce1cf10f02b852783545f5` | `f6088f4a572f51b07f49b4cd0aa286a65fa9b4710808b6b4a42287c4b538320c` |

Any future restoration claim needs the exact original flag input and the actual consumer/cancellation semantics. A separately chosen NEW policy would need an explicit versioned definition and compatible historical handling, not silent alteration of the current digest. This review did not run original code, the game, Host, Store or native rendering.
