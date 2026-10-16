# GS39 finite stationary missile collision

Validation: combined Host driver49709 naturally exited0, Debug0 errors/0 warnings, FINALPASS89. The actual same-input consumer produced11 source-ledger events and3 impacts, natural target death, authorized176 delivery and cold ledger replay. Both production leaves exactly match BUILD_INPUTS_SECOND and the tested source tree. These leaves themselves do not write HP or install a timer. This proves the tested one-target path, not every multi-target cell configuration.

## Source identity

Fixed GS repository 5988037fa7f800370581c30c23d3b12a37655a9c. Static ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Original settings/skill/missles.txt Git blob d25c89285a1a86bfbe222ca75333d10b6f28d59d, SHA256 1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870. Exact original recovered from the completed recovery archive, not the connector's transcoded text projection.

Full byte-verified FDE studies: mobile-missile-generator-study (26 functions), mobile-missile-collision-study (14 functions). Original binary was only read/disassembled.

## Source behavior retained

- 6A3714 ReferenceFrame1 selects target coordinates; 6A40FA allocates individual missiles. Root39 level1 has two allocations of prototype76; Next184 has one prototype77. Next insertion occurs once before generation in69C818, not once per root missile. Counts are allocations, never damage-hit counts.
- E2525C and E25D96 enumerate X outer / Y inner rectangles. Width5 gives [-2,3), width7 [-3,4). 6D22AA collects at most four eligible members per cell in chain order and draws even when count is one. Direct collision stops at its first accepted cell; area damage enumerates again, consuming separate selection draws.
- Direct empty result does not trigger area damage. MoveKind0 with no reflection retains the missile origin for area enumeration; the randomly chosen direct candidate does not relocate the origin.
- E236AE dispatches one state per visit and then increments counter+88. E23CB4 activates when counter >= delay. Activation calls E24486 and changes state to1; it does not fall through to collision that visit. E249B3 retires active Type0 when counter >= lifespan, before collision. Successful collision sets state2 and invokes area once; E275A9 retires on the next state2 visit for resolved44=0, no reflection. Default interval0 does not invoke interval-1's five-UID exclusion history.
- The shared InspectTick helper encodes these comparisons. Host replaces native visits with explicit accepted-Core frame deltas, dispatch frame elapsed0. Its ordering of due stage dispatch before missile visits is NEW. Consequently delay0 Next can activate on dispatch frame, but cannot collide before a later frame.

## Explicit NEW finite profile

Only current alive, idle Player caster and exact live ordinary practice targets on loaded map8 are supported. Actual world, pool/root, creation, HP, revision, source coordinates and current known/capability are validated. Enemy relationship and absence of special immunities, reflection and skill filters are finite practice declarations, not recovered native C1/C2/1E6/1E7 values. Other kinds/actions are rejected. Loaded navigation at the origin substitutes for original terrain classification; special-cell lookup and Player chains are unsupported.

Caster missile speed is NEW100 and lifespan modifier NEW0. Actual fresh root1398=0 is not overwritten or claimed to contain100. Original single-precision formulas resolve allocations (prototype,width,delay,life): (76,5,1,7), (76,5,4,10), (77,7,0,6). Dispatch aim is the actual target source point within NEW3m; later visits retain the recorded origin.

Selection is NEW independent uint32 LCG (1664525*s+1013904223) modulo candidate count. It is not native libc rand/global RNG and does not consume damage RNG. One shared engine is used by real staging and cold replay.

The ordinary mirror preserves first-observed actual entry insertion order; rebuilt creations append and retired entries are removed. This is a NEW mirror, not native region registration. A root occupies exactly one source cell; the engine rejects duplicate TargetUid anywhere in a rectangle. Thus one area pass cannot hit the same root from two cells. Each later missile must prepare fresh HP/eligibility proofs. The visible candidate subset is actual scope entries intersected with exact known creation and negotiated Practice/Density/Field capability. No hidden Field target can be selected for an older caster.

## Transaction boundary

Preparation uses full live sender admission. The immutable world proof revalidates captured lease/scope/registry/current connection and root snapshots directly, without entering ordinary business authority during whole-store hold. The existing commit owner must validate the Player publication lease. All candidate health capabilities are prepared before staging. After durable whole commit, apply each selected target once using its individual capability; do not rerun the aggregate pre-mutation proof after applying the first target. No collision leaf writes HP, sends packets or reports a successful cast.
