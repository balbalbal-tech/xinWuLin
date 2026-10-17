# Mobile 大须弥掌 source module (GS41 → Unity11075, L1)

This source-only batch closes the actual root formula and its one missile. It does
not admit mobile casts, change CombatTest, or report wire/visual validation.
The fixed GS commit is `5988037fa7f800370581c30c23d3b12a37655a9c`;
exact script bytes, data rows, binary hashes and addressed instruction fragments
are in `mobile-daxumi-source-evidence.json`. The original GS was never executed.

## Actual source

- Root41 uses `大须弥掌.lua`, with L1 damage X200/B20/P100 and
  `damage_attack_enemy_def_add` Z2. The two branch probabilities/factors are0.
  186/187 have distinct actual scripts and remain unadmitted, as do higher levels.
- The root table has former38, no Next, one stationary missile48, wait10,
  range96, UseAR1, Type1, burst11, gas2. It does not inherit Weituo's182 stage.
- `skillfunctions.lua` fills omitted probability D/X with100. Magic sorting at
  `5C6118` orders by ID, so ID4 executes before ID10 despite their Lua order.
  `5C62F7` independently draws each record probability.
- **Newly recovered operator `5C68BC..5C692E`:** positive Z multiplies the
  target's external percentage-defense slot `0x9e`; negative Z multiplies
  internal slot `0x9d` by -Z. The product adds to the damage-percentage accumulator.
  There is no division by100 at this operator, no direct defense mutation and no
  flat-damage addition. Its name is index4 in the original 32-byte name table;
  switch-table entry4 resolves to the stated instruction address.
- `5C8DC6` applies that accumulator before ordinary Type1 defense:
  `max(1, trunc(value*(100+accumulator-callerPercent)/100)-callerFlat)`.
  Type1 subsequently uses fixed slot `0x1a` and percentage slot `0x9d`.
  `damage_life2` resets the accumulator, but this script uses `damage_life`.
- For the ordinary admitted case, draws are hit → ID4 probability → ID10
  probability → critical. There is no state/fetter record and no extra fetter draw.
  The independent sub-skill byte RNG still draws order and both zero-probability
  branches before retaining41. Second-branch slot106/record inputs are distinct
  from first-branch slot105/record inputs and explicitly required to be zero.

## Bounded compatibility domain

The existing **NEW** practice base inputs are attack/hit100, dodge0, inner fixed
defense4, inner percentage defense3, penetration10, effective level difference0,
current target HP1..144 and all sub/state/special modifiers0. External percentage
slot `0x9e` is an independent explicit input in0..100; it is never taken from the
existing inner-defense field. A later practice consumer may choose NEW external3,
but that is not recovered final NPC attribute recalculation.

For external3, Z2 adds6 percentage points: factor200 → pre-defense212 → ordinary
Type1 residual203 → HP-clipped damage. External0 gives pre-defense200/residual191
and still consumes the ID4 probability draw. The pure operator also preserves
negative signed defense values; the narrower practice resolver rejects them.
The port rejects signed32 overflow rather than claiming native overflow equivalence.
Reflect, absorption, all other native states and global RNG ownership remain outside
this finite compatibility model.

Missile allocation reuses the addressed `6A4A92` rule at **NEW speed100/life modifier0**:
wait10 → corrected delay9; positive base life2 + delay9 +4 → life15, width3.
`E236AE` separates activation from collision and checks expiry before collision.
The helper uses **NEW accepted-Core frames**, not native per-missile visit clocks.
A collision decision requires later live creation/world/rectangle evidence; it
never authorizes damage by itself.

## Mobile boundary and focused entry

Unity limitScript232 for11075 carries `11072,4,11075,3` and describes a preceding
Weituo activation. Its semantics are a separate wiring obligation. Having learned
38 alone must not be called the original cast condition. Existing mobile wiring
uses NEW zero castbar (188→195); original193/194 phases are not restored here.

Focused entry: `tests/MobileDaxumiSource/MobileDaxumiSource.csproj`, executable
argument = complete source checkout root. It checks actual source hashes/script
bindings, operator slot/sign/overflow semantics, RNG order, finite damage,
sub-branch rejection and single-missile tick boundaries. On2026-10-17, the focused
project and its real Host dependency compiled with **0 warnings / 0 errors**.
The executable exited naturally with **58 passing checks**; no source or test
changes were needed during this validation.
No Godot or original-model playback result is claimed.
