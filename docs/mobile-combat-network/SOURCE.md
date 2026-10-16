# Mobile practice wire and consumer

Original jian2Code fixed28a9d045635b830e32b03ef55364de13c1c4f6d8:
- GameSession574 SendSpellCast flushes all path fragments then187: I32spellID,U32spellSN,GUID8,Vec3target,U32speedinstance,Vec3position,Vec3direction. LocatableController146 declares DirectionReal Vector3; NetBuffer339 serializes threeF32. Exact56-byte business payload, no RPC trailer.
- GameSessionHandler3789/4502:188 U32SN/U64spellinstance/I32error. Nonzero errors call ShowErrorCode and can require extra arguments. This finite sender only produces proven success0; refusals use existing75 notices, not guessed original error codes.
- Handler3884/4507 and SpellExhibitionMgr48:195 casterGUID,Vec3position,Vec3direction,U64instance,U32spellID,U32level,targetGUID,Vec3target,U32SN,I32flags,U32animationTime,I32subSkill,F32castSpeed.193 shares layout but is not enabled by this consumer. AnimationTime is milliseconds (SpellExhibitionMgr462..469). No arbitrary source chant phase is fabricated.
- Handler1288/4492:176 targetGUID,attackerGUID,I32attackResult,I64damage,I64finalHP,U32spellID. HealthComponent182..197 identifies2 normalhit,1 dodge.176 displays combat effects; it does not update original heldHP. Current heldHP remains existing85 absolute-field consumer.171 remains sole death producer, independent of HP.

NEW domain: explicitly accepted CombatPractice requires existingStarter261/manualGrowth/equipmentCrossMap. GS35 level1 to mobile11069 is a pinned display bridge; explicit level2 practice learning is not original273/level12 acquisition. Existing JSON2430/2432/2433 and2431/2434 carry actual lesson owner/learned state. No262 changes are included.

Native mobile cast only submits after current repeated movement is stationary and all existing movement writes complete. Exact56 speedinstance and current position/direction are used. This finite route has no collected moveproof fragments (the facade's collector is disabled); it does not claim full original MoveProver support.

Callbacks require accepted capability, current map/hero and captured target creation. Actual195/176/171 produce bounded immutable event receipts with monotonic local sequence.195 retains actual position/direction for presentation; no button-triggered animation is counted as source receipt. Map/role/connection retirement cancels pending writes and clears lesson/events. A NEW five-second wait warning marks Error but preserves serial, target and instance. Only actual2435 terminal state or owner retirement releases submission gating; timeout is not cancellation and does not invalidate a legal late188/195/176. Actual joint driver34305 naturally exited0 with Debug0/0 and52 real TCP checks, including naturalDeath=True and owner retirement. All four production bytes match BUILD_INPUTS_SIXTH and the executed source. Godot19661 compiled the same final timeout leaf with0/0; this is not a Windows native execution claim. The52 checks do not independently test a deliberately delayed188 beyond five seconds.

Original source SHA256 pins (all checked against fixed FULL_INDEX):
- GameSession.cs: 80f177109b33d109d0f5612ae21b22cd71a6fc1098a1e940906fd51a10ae30b8 (Git 25533ad17e459838ba20ece0c2b764f9ce6fb3c1)
- GameSessionHandler.cs: 2329071b5668f01793da473ec17d8ae3673cfa25af97af1aca419414ae96c1d7 (Git ef5b39ffab35c8c9971403ab4e5480fc86dd59b0)
- LocatableController.cs: 72a2060968fae9432dc1164d46cc10980194a5b02498aba0ba94e7e81ff17321 (Git bdef043e361d3e4ff89591176e7ec8520f0e5c48)
- NetBuffer.cs: 5abff502dc020ab65f53145f3f3dcf69fc392ae7bbeecab100bd3101e409e297 (Git 5066d1481a217826712b850f7ca2def92b40352d)
- SpellExhibitionMgr.cs: 293b76321e52eb632c287a03f189beb14993333a4e4a65b13cb75bf5eab6355d (Git 1b74cd49f6d628d10b0a4dbb772f0f69b52d6a5c)
- HealthComponent.cs: f6433a3c3d5e114e33559549de9e37eee4a561dc854724ca661051995ba23947 (Git 0cc33c42a9bad6f498bb74c7e5c49265f55f2c94)

176 positive damage magnitude and factor_miss→Dodge1 are explicit NEW presentation mappings; original server sign/producer equivalence is not claimed. The original188 error enums exist, but active error text and Gas mapping are not closed in this batch.
