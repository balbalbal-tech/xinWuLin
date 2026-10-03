"""Mathematical transcriptions of bounded, statically verified GS fragments.

These are NOT a complete combat host or Unity-compatible formulas. This module
does not load, emulate or execute the original or unpacked server instructions.
Source: hash-pinned GS SO2GameSvrD, see GS_COMBAT_RECOVERY.md for addresses/limits.
"""
from dataclasses import dataclass
import math
import struct

def i32(x):
    x &= 0xffffffff
    return x - 0x100000000 if x & 0x80000000 else x

def i64(x):
    x &= 0xffffffffffffffff
    return x - 0x10000000000000000 if x & 0x8000000000000000 else x

def trunc_div(x, y):
    assert y > 0
    return (abs(x) // y) * (-1 if x < 0 else 1)

def f32(x):
    return struct.unpack('<f', struct.pack('<f', x))[0]

def cvtt_i32(x):
    # x86 CVTTSS2SI/CVTTSD2SI indefinite integer on invalid conversion.
    if not math.isfinite(x) or not -2147483648 <= math.trunc(x) <= 2147483647:
        return -2147483648
    return math.trunc(x)

def clamp(x, lo, hi):
    return min(max(x, lo), hi)

def rng_step(seed, modulus):
    """0xf628c6: modulo uses unsigned division; modulus0 does not advance."""
    assert 0 <= modulus <= 0xffffffff
    if modulus == 0:
        return seed & 0xffffffff, 0
    seed = (seed * 0xf25 + 0x7385) & 0xffffffff
    return seed, seed % modulus

def percentage_gate(seed, threshold):
    """0x4d4a00: next Random(100) < signed threshold. No extra clamp."""
    seed, draw = rng_step(seed, 100)
    return seed, draw < i32(threshold)

def hit_rate(hit, dodge, dodge_adjust=0, accuracy_adjust=0, *, pvp=False,
             a=None, b=None, minimum=5, maximum=95):
    """0x5cfd98/0x5d00dc. Inputs are derived slots0x1d9/0x1d8.
    Config defaults here are the pinned loose gblvar_cfg.ini, NOT Unity's.
    The two code paths have distinct float32/float64 operation order.
    """
    a = (5 if pvp else 10) if a is None else a
    b = (5 if pvp else 10) if b is None else b
    assert a >= 1
    h = f32(i32(hit))
    d = max(f32(i32(dodge)), 1.0)
    denom = f32(f32(a) * d)
    term = cvtt_i32(float(f32(h / denom)) * 100.0) if pvp else cvtt_i32(float(h) * 100.0 / float(denom))
    # Preserve the compiled intermediate arithmetic rather than cancel A/B.
    avoided = i32(i32(100 - i32(b * term)) + i32(dodge_adjust))
    hit_percent = i32(i32(100 - avoided) + i32(accuracy_adjust))
    return clamp(hit_percent, minimum, maximum)

def critical_rate(attacker_critical_points, defender_critical_resist,
                  attacker_adjust=0, *, base=0, minimum=0, maximum=50):
    """0x5cf79c, for two non-null actors."""
    raw = i32(i32(base + attacker_adjust) + i32(attacker_critical_points - defender_critical_resist))
    return clamp(raw, minimum, maximum)

def critical_extra_percent(attacker_damage_points, defender_damage_resist,
                           attacker_adjust=0, *, base=10, minimum=0, maximum=300):
    """0x5cf9be, for two non-null actors. This is an added percentage."""
    raw = i32(i32(base + attacker_adjust) + i32(attacker_damage_points - defender_damage_resist))
    return clamp(raw, minimum, maximum)

def apply_critical_stage(damage, extra_percent):
    """0x5cb819–0x5cb85a, after its critical gate has succeeded."""
    return trunc_div(i64(i64(damage) * i32(100 + extra_percent)), 100)

def destiny_permille(attacker_destiny, defender_destiny_armor, minimum=600, maximum=1150):
    """0x5cfc74, two actors; pinned PVP/PVE bounds coincide."""
    return clamp(i32(i32(1000 + attacker_destiny) - defender_destiny_armor), minimum, maximum)

def apply_destiny_stage(damage, permille):
    """0x5cb89e–0x5cb8e6. Later pipeline stages can still change this."""
    return max(1, trunc_div(i64(i64(damage) * i32(permille)), 1000))

def skill_modifier(value, flat=0, percent=0):
    """0xcc214e matched-record branch; no matching record is identity."""
    return i32(i32(flat) + trunc_div(i32(i32(100 + percent) * i32(value)), 100))

@dataclass(frozen=True)
class DamageFactors:
    a: int = 0
    b: int = 0
    c: int = 0
    d: int = 0
    e: int = 0
    f: int = 0
    m: int = 0
    x: int = 0
    y: int = 0
    z: int = 0

def raw_magic_value(ordinary_attack_input, weapon_attack_input, skill_level,
                    stats_abcde, factors, modifier=None):
    """0x5b581c–0x5b5b82. Caller supplies the selected stat owner.
    Some actor categories use their owner actor's stats; not modeled here.
    modifier is a caller-supplied pure transformation matching0xcc214e.
    """
    assert len(stats_abcde) == 5
    fs = (factors.a, factors.b, factors.c, factors.d, factors.e)
    stat_sum = 0
    for stat, factor in zip(stats_abcde, fs):
        stat_sum = i32(stat_sum + trunc_div(i32(stat * factor), 100))
    ordinary = trunc_div(i32(ordinary_attack_input * factors.x), 100)
    weapon = trunc_div(i32(weapon_attack_input * factors.f), 100)
    level_scale = 1.0 + float(skill_level) * float(factors.y) / 100.0
    floating = float(ordinary) + float(stat_sum) * level_scale
    floating = floating + float(weapon)
    floating = float(factors.z) + floating
    value = cvtt_i32(floating)
    if modifier is not None:
        value = modifier(value)
    # Crucial sentinel proven by jle at0x5b5af0: M <= 0 means skip cap.
    if factors.m > 0:
        cap = factors.m if modifier is None else modifier(factors.m)
        value = min(value, cap)
    return value

def ordinary_magic_probability(base_input, skill_level, own_level, target_level,
                               a=0, b=0, c=0, d=100, x=100, lower_level_grace=0):
    """0x5b5b82–0x5b5cc1 plus final max0; excludes actor-category13 override.
    B is directly multiplied by adjusted level difference, with NO /100.
    A uses the base_input argument, not computed final raw_magic_value.
    """
    delta = i32(own_level - target_level)
    if delta < 0:
        delta = min(i32(delta + lower_level_grace), 0)
    partial = i32(trunc_div(i32(a * base_input), 100) + i32(b * delta))
    partial = i32(partial + trunc_div(i32(c * skill_level), 100))
    return max(0, i32(trunc_div(i32(partial * d), 100) + x))

def single_component_defense_stage(incoming, flat_defense, percent_defense,
                                   ignore_flat_percent=0, ignore_defense_percent=0,
                                   *, pvp_flag_pair=False, actor_kind5_pair=False,
                                   attacker_level=1, defender_level=1):
    """0x5c97fc–0x5c9c02 normal one-component branch only.
    Excludes mixed-damage attr0x13a, ignore-defense procs and all later stages.
    Uses either physical slots0x1b/0x9e or internal slots0x1a/0x9d.
    incoming is the already modified positive value at local rbp-0x274.
    """
    assert incoming >= 1
    level_ignore = 0
    if pvp_flag_pair and attacker_level > defender_level and attacker_level >= 80 and defender_level >= 75:
        level_ignore = min(25, 3 * (attacker_level - defender_level) + 7)
    extra_ignore = ignore_defense_percent if pvp_flag_pair else 0
    flat_factor = i32(i32(i32(100 - ignore_flat_percent) - level_ignore) - extra_ignore)
    percent_factor = i32(i32(100 - level_ignore) - extra_ignore)
    reduction = trunc_div(i32(flat_defense * flat_factor), 100)
    reduction = i32(reduction + trunc_div(i32(i32(percent_defense * incoming) * percent_factor), 10000))
    cap = trunc_div(i32(85 * incoming), 100) if actor_kind5_pair else incoming
    reduction = clamp(reduction, 0, cap)
    return i32(incoming - reduction)
