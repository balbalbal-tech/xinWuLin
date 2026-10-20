# 无影脚 GS42 / Unity11076

This additive candidate supplies the ordinary menu25 root's own arithmetic,
original male1011 action, channel sound and positive-damage sound. It is not an
unrestricted skill executor and it does not claim restoration of the original
three-hit/combo/missile chain.

## Exact original evidence

- GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`: original GBK
  `script/skill/少林武僧/无影脚.lua`, Git blob
  `7543e22c84e0bfffdc02dc86effe5abb3c07f76a`. Its byte SHA256 is
  `1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4`.
  The GitHub connector's UTF-8 text representation is not the original byte
  stream. Re-encoding that representation as GBK was accepted only after its
  computed Git blob exactly matched the pinned original.
- L1 damage: `damage_life,0,0,0,0,0,0,0,30,0,0,0,20,0,100,100`.
  Root42 has no state-magic attribute. Type1 / Series7 / UseAR1 / WeaponLimit1.
- The original skills table supplies Gas3 and no MP cost. FormerSkillID38951,
  Next188, table NextWait12, table Burst18, Missile55 and MissileWait5 remain
  distinct from the Lua L1 overrides Burst12 / NextWait6 / MissileCount3.
  No raw GS duration is silently treated as milliseconds.
- Unity commit `10997606fbcb870f23762487239e6a5fa9f7db72`: 11076 is a real
  Study root. Default stages are `0,0,566,133`, AutoCast goTime is separately700.
  Damage effects189/201/202 have effective delays0/300/600ms.
- Original `skill_sl_3013_m1` has123 tracks over41 paths,1027 keys,30Hz,
  no animation events, key tail0.70000005s and serialized stop1s.
  The exporter preserves all key values, tangents, interpolation modes and
  source paths without reduction or resampling.
- Channel sound is `wyjA`; the damage catalog is `wyjB`. Both supplied OGG
  files exactly match their original Git blobs. Ready, Hit and Missile are
  empty in the original cast entry. Go is not empty.

Exact source URLs, byte lengths and hashes are in `SOURCE_PINS.json`.
Hashes are QA/provenance facts, not blanket runtime resource gates.

## Explicit NEW gameplay

The current candidate permits direct selection of one L1 primary on the held,
known enemy creation, using the real1005 glove, Gas3 / MP0. It reuses the existing
source Type1 arithmetic operations but has its own closed42/X30 result identity.
It does not obtain a result by executing35/X95 and changing labels afterward.

The finite planned clock is0/0/566 with normal stop1000ms and cooldown4000ms.
These are NEW adapter choices. Parent acceptance charges Gas once; cancellation
does not refund it. Current root infrastructure owns the receipt ledger,
authority, persistence, random streams and target state.

The original three root damage effects, Next188→189, replacement190/191,
Missile55 and combo admission through Former38951 are not executed. The single
primary is deliberately not represented as the original multi-hit skill.
No local animation time or sound creates an authoritative impact.

## Honest visual boundary

Original Go addresses:

- `sfx_sl_skr3013_2sf|false|target`
- `sfx_sl_skr3013_1sf|false|target`

Both original prefabs were fetched and Git-blob verified. Each has two live
Shape19/Sprite emitters with null Sprite. The two `yun` renderers in2sf also
reference missing mesh `0000000deadbeef15deadf00d0000000`.
Their native null-Sprite emission semantics and missing mesh remain unresolved.
This candidate does not replace them with primitives, another skill's effect,
or a fabricated material. Its admitted195 reports the exact Go gap once.

The original action is sampled at1x through its full key tail and then held to
the separately serialized1s envelope. The matching actual197 may stop it first.
Actual193 starts the action,194 starts its original channel sound,195 does not
replay the action, and a verified positive176 can play one original damage sound.
Miss/zero/replayed or wrong-creation events cannot create a damage sound.
The existing receipt controller owns interruption, target/scope retirement,
caster death and animation leases.

## Verification

- Source audit:24 checks passed, including original GBK and both audio blobs,
  all three Unity damage delays, deterministic curve export, and both Go gaps.
- Arithmetic:23 checks passed, build0 warnings/0 errors. Covered deterministic
  replay, five probability/two external draws on hit, one draw/no sampling on
  miss, lethal clamp, old35/X95 preservation, and invalid item/profile/passive
  inputs. The first test build had a test-only property-name error, then passed
  after changing `RulesId` to the actual `Contract` property. Production code
  did not change to satisfy that test.
- `QA/WuyingSourceProbe.tscn` tests the original actor/sampler, bad source
  rejection, replacement/cancellation/death and OGG decode in Godot. Its result
  must be recorded after execution; source/arithmetic passes are not a graphics
  or187/188/176 network pass.
- The public catalog integration owns ordinary menu25/187 registration,
  accepted188/193/194/195/176/197 wiring, save compatibility and real TCP checks.
  This module by itself does not claim those integration tests have run.
