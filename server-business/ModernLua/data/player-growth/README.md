# Finite growth callback source

Seven pinned original GBK files are identity checked by `VerifiedPlayerGrowthEntry`
using Git blob SHA1 and SHA256 before generating the 4,787-byte module. The
`manifest.json` records source URLs and emitted spans. `growth.module.lua` is a
reviewable copy; runtime reconstruction uses the original bytes and compiled
identity constants, then checks the complete derived SHA256.

The reached source logic is `OnLevelUp` → `levelTianMing`, and timer2024's
`OnTimer` → `onreadingbookapp`. The only executed-source substitution replaces
`SendScript2VM` with a direct same-player local call. The finite extraction omits
all Include/Import operations; it never substitutes successful no-op loaders.
The checked novice `head.lua` supplies provenance only: its callback calls remain
commented out. This is not original dispatcher, complete import graph or GS parity.

- Level87 reads task3510 and adds74 for the destiny CastState amount; it does not
  write task3510. The native EXP/potential arithmetic is a separate host operation.
- `gf_SetTaskByte` is the exact source wrapper, including default access0. It
  reads task1538, calls SetByte(value,1,0), then writes task1538 with access0.
- Timer2024 is the original time-table row49, type0/count1 and the pinned callback.
  Count1 does not establish one second. Timer timing is a versioned NEW host policy.
- Book slot11 is exact source line139 in `item_define.lua`. Timer invocation keeps
  original `GetPlayerEquipIndex(itempart_book)`, GetSubData call order, nil/false
  versus numeric-zero truthiness, speed9999999 and the second clock read.

The host must implement real authoritative effects and persist completed prefixes.
Native refresh formulas, CastState effects, SetByte native behavior, scheduling,
original dispatcher errors, persistence and rollback semantics remain unproved.
The first host profile preflights PK<=0; the positive source branch remains intact
and is tested with a stateful fixture. A future host may support its actual move
only after its map/position authority can perform it.
