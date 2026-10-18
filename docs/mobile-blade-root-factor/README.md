# Typed blade-root factor prefix

This independent source-only module accepts the original GS level-1 roots 2359 (mobile display 1038, 屠魔刀法) and 2360 (display 11027, 无怖刀法). It calls the already accepted bounded Lua5.5 configuration reader and parses the exact `damage_life_monster` row into its 15 typed integer fields. This does not execute that named magic or its children.

## Exact supported data and arithmetic

Field order: A,B,C,D,E,F,M,X,Y,Z,PA,PB,PC,PD,PX. The GS root vectors are respectively five 400s or five 320s followed by 0,0,0,0,0,0,20,0,100,100. Mobile script coefficients differ (1611 / 2227 for the roots); they are not used as server values.

The caller must supply individually Known Strength, Vitality, Dexterity, Energy, Observe and effective level difference. Default/unknown inputs stop explicitly. This module does not manufacture a character's attributes, infer target level or read a live actor. The finite accepted stat range 0..10050 and difference -65535..65535 are NEW admission bounds, not original birth statistics or general GS limits.

It directly calls the existing production `TrainingArithmetic.Factor` and `Probability`. Factor A..E map to source slots 0x12,0x15,0x13,0x14,0x16; every term is truncated before addition. The asymmetric known vector 11,13,17,19,23 gives 332 and 263, not a Wubu lump-sum 265. PB multiplies the already-known effective level difference without dividing by 100. Probability has a zero lower clamp and no invented 100 upper clamp. Exact parsed X/F/PA=0 make attack/weapon contributions zero here; this is not proof of a zero live attack or permission to skip an original RNG call.

## Deliberate stop

The result is RawFactor plus FactorProbability. It stops before adjustment-table lookup, magic-index-12 dispatch, Series0 settlement, hit/critical draws, HP and packets. Original M=0 is retained; this prefix does not turn it into a zero-damage cap. It does not call the finite magic10/Series7 settlement as if that were the missing magic12 implementation. No 176, damage_life_monster callback, child 2363/2364, state 2362, missile620, persistence or original GS executable is involved. Current v2 action demonstration remains unchanged.

## Validation scope

One tiny project was evaluated with 5 real Compile inputs, 3 exact original Lua files and its project file; existing approved Lua native is an external byte-locked prerequisite. Eight actual checks cover actual Lua outputs, independent truncation, probability bounds, unknown values, root/level/cost admission, canonical field shape, finite ranges and repeatable immutable output. First actual build completed with 0 warnings / 0 errors in 2.35 seconds; all 8 checks and the runner exited naturally with code 0. No source or fixture repair was needed. The 9 evaluated inputs, 5 candidate leaves, reported imports and existing native bytes matched after the run. Evidence: mobile-blade-root-factor/validation/PRE_BUILD_INPUTS.json, POST_RUN_INPUTS.json, build-first.log/.exit and run-first.log/.exit. The small staging tree is integration/mobile-blade-root-factor-inputs; no full Host or Godot build was run. This is not a live combat or renderer test.
