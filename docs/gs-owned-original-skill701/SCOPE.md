# Finite original KSkill 701 ownership and level-2 loading prefix

## Recovered operation

`NewOwnedOriginalSkill701.NewAllocateUnpublished()` owns a private 98,576-byte (`0x18110`) KSkill layout. This is the allocation size requested at `0x6c0594`, followed by constructor `0x69c01c`. Its lifetime and synchronization are NEW managed safety mechanisms. Original vtable identities are metadata; no native code or native virtual address is executed.

The constructor writes the ISkill address point `0x1c22910`, then KSkill `0x1c228b0`. Their vtable symbol starts are `0x1c22900` and `0x1c228a0`; these differ from the address points by `0x10`. The owned tree at `+0x180e0` follows `0x6b1aec -> 0x6b21f4`: color 0, null root, count 0 and both end links to its own header `+8`. Allocator constructor `0x6b2792` has no body. Nine exact constructor memset ranges cover `+8..+0x180df`. Map padding and native pointer bytes are never exposed as known zero merely because CLR allocation zeroes memory.

`RecoveredLoadOriginal701Level2Prefix()` follows virtual `+0x28` (`0x6aa77e`) with static-loaded flag 0. The actual existing original `skills.gbk.base64` resource is decoded and its entire 470,245 bytes hash-verified. Only original ID 701, physical one-based row 663, level 2 is admitted. Header/name reads use the recovered KTabFile parser. No caller supplies replacement table values.

- `0x6a59b6`: 35 ordered static integer-name reads into the owned bytes, including original defaults for absent columns, Type -1 handling, signed quotient/remainder by 100, and `SpecialStateLimit & 0x3870`.
- `0x6a6200`: 11 level integer-name reads at `level * 0x160 + field offset`; real values include ValidObject 456, UseRange 96, BurstTime 17, BurstSpeed 100, MissleNum 1 and MissleWaitTime 6. CastInCity uses offset `+0xb8`, including the original pre-shift `+1`.
- EffectRadius is the actual single token `1`: original first-token branch writes `+0xa8=1`, keeps `+0xac=0`. The four original defaults at `+0x108/+0x10c/+0x110/+0x118` become -1. The original loop reads DefaultAttrib1..20 (`0x6a6be1` compares 0x14): the five present columns are empty and the remaining absent columns use the empty default. All twenty take the original skip branch.
- The original 38-byte GBK LvlSetScript path is copied defensively and retained as the pending input.

All these fields live in this held object's storage. The header getter is the actual `0x6b13e4` layout (`+8 + selector*4`), restricted to its 36 header words. Existing Host 701 damage projections are not substituted for the object.

## Exact suspended boundary

The operation returns a NEW explicit `UnsupportedOriginalLuaScriptLookup` stop before `0x6a6c8e -> 0x6f648c`. It has not returned from the original loader. In particular, `0x6aa828` has NOT written level-loaded=1 and `0x6c0645` has NOT admitted the object into the global SkillManager cache. The original function would continue; the reconstructed operation deliberately suspends at the first unresolved call. Replay is rejected.

The SkillManager row-to-cache lookup/ownership contract, Lua script lookup and execution, nonempty tree operations, other skills/levels, and NPC skill child installation remain unsupported. No root `+0x14d8`, AI skill IDs `F2C`, levels `F3C`, weights `F4C`, command 3, or live scene is changed. This batch does not enable original active AI in any Host/preset.

For next work, original template producer `0x5adcbb` first calls `0x6b2e4c(NPC+0x14d8,701,2,1,0)` and only later writes its three AI fields. That call itself requests the real object through `0x6c0140`. Thus constructor-zero skill weights cannot be described as a fully configured original NPC having no skills. A separately observed original NPC effective-level path uses `min(-1,2)` then casts to byte `0xff`; it must not be casually replaced with 2. Neither path is installed here.

## Release

`Dispose()` executes the recovered empty-map destruction shape: KSkill address point, null-root tree erase (zero nodes), no-op allocator destructor `0x6b1b78`, ISkill base transition, then drops the exclusively held allocation once. The NEW managed API invalidates subsequent reads/load attempts and makes repeated Dispose idempotent. There is no public mutation/insertion path, so nonempty destruction cannot be silently claimed. No original ELF is executed.

## Validation status

The new focused fixture contains eight grouped checks of actual allocation, constructor-known reads, canonical static/level writes, suspended Lua and unchanged loaded flags, separate owner identity, replay refusal, and release invalidation. The first isolated build completed with 0 warnings / 0 errors in 6.33 seconds; the first actual run completed all eight checks and exited naturally with 0. No source or fixture repairs were needed. No previous pass count is reused. The compile closure is the new module/test plus existing Configuration sources, its embedded chatctrl.ini and the original skills resource; it does not require or exercise Host, Godot, the whole GS root, or live AI.

## Exact validation and dependency identity

The 21 actual source/project/resource inputs were SHA-verified against the complete integrated tree before compilation and rechecked afterward. They comprise Configuration 14 leaves, the original skills resource, and six new module/test code/project leaves. `validation/build-first.log`, `run-first.log` and both `.exit` records retain the first natural result. Only the two documents change after this validation; the six compiled new leaves and fifteen existing dependencies remain byte-identical.

The preceding Chase settings batch is officially published as `af25b64e79680d40f6c6094a32c3c3765d1c8020` (tree `ca0a9a73a24448e6918f167ff5aade119ac44aaf`), with freeze manifest SHA256 `d9cedc49f9681be91bea41f8236682b07610b0ee7cc7bf90b57d39ca9f3946c4`. This new KSkill module does not reference WalkStep as a compiled project; it only embeds the exact existing skills resource.
