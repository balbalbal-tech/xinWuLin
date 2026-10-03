"""Bounded instruction transcriptions for the pinned GS sample.

These functions are analysis oracles. They are not a Unity compatibility layer,
native binary emulator, full cast implementation, or claim about live odds.
"""
from dataclasses import dataclass


def signed(value, bits):
    value = int(value) & ((1 << bits) - 1)
    return value - (1 << bits) if value & (1 << (bits - 1)) else value


def trunc_div(value, divisor):
    """Integer quotient toward zero, without a floating-point conversion."""
    return (-1 if value < 0 else 1) * (abs(value) // divisor)


def subskill_threshold(child_id, probability, factor, attr_9f,
                       own_rate, attr_e3, bonus_word, npc_13c0):
    """0x5c048f..0x5c06df: slot1 own_rate=attr105, slot2=attr106.

    Probability/factor are level indices 9/10 or 11/12. Unknown attribute
    meanings stay numeric. bonus_word is the raw little-endian 16-bit word
    at per-skill bonus offset 4 or 6; npc_13c0 is an unsigned byte.
    """
    if signed(child_id, 32) <= 0:
        return 0
    product = signed(signed(attr_9f, 32) * signed(factor, 32), 32)
    terms = (probability, trunc_div(product, 100), own_rate, attr_e3,
             signed(bonus_word, 16), int(npc_13c0) & 255)
    value = 0
    for term in terms:
        value = signed(value + signed(term, 32), 32)
    return max(0, min(100, value))


def remainder100_from_byte(value):
    """0x5d7667..0x5d768f reciprocal sequence, only a byte input."""
    value = int(value) & 255
    quotient = (value * 41) >> 12
    return (value - quotient * 100) & 255


@dataclass
class NpcChanceState:
    """0x5ce05a state at NPC+1440/1441/1442; seeding is unknown."""
    a: int
    b: int
    c: int
    draws: int = 0

    def next_byte(self):
        a, b, c = signed(self.a, 8), self.b & 255, self.c & 255
        value = ((a * b + 50) * c + b) & 255
        self.c = 1 if c == 255 else c + 1
        self.draws += 1
        return value

    def chance(self, threshold):
        # A zero/negative threshold still consumes a draw in the native helper.
        return remainder100_from_byte(self.next_byte()) < signed(threshold, 32)


def choose_subskill(chance, threshold1, threshold2):
    """0x5c06df..0x5c0779: 0=main, 1/2=chosen child slot.

    Takes an injected chance(threshold) function, preserving native draw order.
    The caller must compute clamped thresholds. This is not two additive hits.
    """
    order = ((1, threshold1), (2, threshold2)) if chance(50) else ((2, threshold2), (1, threshold1))
    for slot, threshold in order:
        if chance(threshold):
            return slot
    return 0


def unity_effect_script_id(effect_type, args):
    """Limited source transcription of SpellDef.GetSpellEffectScriptID.

    Only the three observed script effect types and well-formed inputs are
    covered. This extracts an ID; it does not resolve or execute that script.
    Unsupported types and malformed-input behavior are deliberately unspecified.
    """
    field = {200: 0, 201: 1, 202: 3}[effect_type]
    return int(args.split(',')[field])
