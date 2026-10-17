# Mobile 韦陀拳 source module (38 → 182, level 1)

This first batch supplies a bounded source module and focused consumer. It does
not enable mobile learning/casting, change CombatTest, send 195/176, or claim a
visual test. The subsequent mobile wiring must preserve independent GS38 and
Unity11072 IDs, actual target creation/position proofs and capability admission.

## Original inputs

Pinned `balbalbal-tech/gs` commit
`5988037fa7f800370581c30c23d3b12a37655a9c`. Exact original GBK Git blobs and static
function hashes are in `mobile-weituo-source-evidence.json`.

- 38 actually uses `韦陀拳.lua`: L1 burst13, nextwait10, missile count2,
  damage X80/B20/P100, fetter Z1/P10, effect persist raw1. Table defaults burst36
  and nextwait15 are overridden by that script. Gas point2 remains the table value.
- 182 uses `韦陀拳(子).lua`: L1 X80/B20/P100, fetter Z1/P10, persist1,
  sub probability/factor0. Its table count1 remains effective.
- **183 uses the root `韦陀拳.lua` according to `LvlSetScript`.** The same-name
  `韦陀拳(招).lua` X150 must not be substituted. 183 and levels above1 are rejected
  in this bounded implementation. With all sub modifiers0, 182 keeps itself after
  all three original byte-RNG draws, including zero-probability checks.
- Both source missiles46/47 are stationary, base life2, collision/damage widths3.
  Source generation order2 multiplies GenerateData5/6 by the missile ordinal.

## Original formulas and explicit compatibility inputs

The unpacked source binary was read, never executed. EH-frame function ranges and
all disassembled bytes were checked against its SHA-pinned ELF bytes.

- `6B14F2`: ordinary caster factor = attribute1398 /100; NPC kind14 uses1.
- `6A7766`, `6A4A92`: delay = trunc((wait+order-extra)/factor), subtract1 if >1;
  positive base lifetime adds the corrected delay and4 after lifetime modifier.
- `69D04B`: Next dispatch uses resolved NextWait/factor. It does not substitute
  the table BurstSpeed133 into that denominator.
- `E236AE`: one missile state per visit; activation and collision cannot occur in
  the same visit. Expiry precedes an active collision probe.

The compatibility domain explicitly supplies **NEW caster speed100, lifetime
modifier0, and accepted-Core frames in place of native per-missile visit clocks**.
Resulting (prototype,width,delay,life) allocations are (46,3,2,8), (46,3,7,13),
(47,3,0,6), and Next182 is due rootframe+10. A tick decision is not damage
permission; later production wiring must provide current world/creation/rectangle
proof, not trust persisted cell snapshots or a stale selected position.

Damage reuses recovered Type1 arithmetic with the existing **NEW mobile-practice
profile**: attack/hit100, dodge0, fixed defense4, percentage defense3,
penetration10, effective level difference0, target HP≤144, all sub modifiers and
fetter immunity0. These are compatibility inputs, not recovered final NPC/player
recalculation. Nonzero modifiers and other profiles fail closed. State duration,
all original buffs, collision selection, durable replay, wire admission and full
native action timing are not implemented by this source-only batch.

## Focused validation

Entry: `tests/MobileWeituoSource/MobileWeituoSource.csproj`; pass the source checkout
root to the executable. It verifies actual pinned `skills.txt`, the real script
bindings, source rows, rejected domains, RNG draws, finite hit/miss/damage and
allocation/tick boundaries. On 2026-10-17, the focused project and its real Host
dependency compiled with **0 warnings / 0 errors**; the executable exited
naturally with **48 passing checks**.
No Godot resource or visual playback claim is made.
