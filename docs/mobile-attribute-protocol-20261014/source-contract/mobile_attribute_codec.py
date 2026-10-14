"""NEW isolated executable contract for jian2Code mobile opcodes 84..87.

No GS execution, scheduling, socket, Unity execution, SDK, or runtime wiring.
Source uses host-native BitConverter; this is an EXPLICIT little-endian profile.
Raw float/long/double bits are never converted during serialization.
"""
from dataclasses import dataclass
import struct

# Actual ObjectProperty.InitBuffer type, not inferred from PC NPC ID.
SCHEMAS = {
    2: (4, 3), 3: (4, 3), 4: (4, 3),
    6: (23, 24), 7: (23, 21), 8: (23, 21),
    9: (24, 24), 10: (25, 24), 11: (38, 80),
    12: (39, 81), 13: (38, 80),
}

class ContractError(ValueError):
    """NEW malformed/out-of-supported-domain error, not source exception ABI."""

@dataclass(frozen=True)
class Guid8:
    raw: bytes

    def __post_init__(self):
        if not isinstance(self.raw, bytes) or len(self.raw) != 8:
            raise ContractError('GUID must be exactly eight owned bytes')

    @staticmethod
    def from_components(uid: int, tid: int, sid: int):
        if not 0 <= uid <= 0xffffffff or not 0 <= tid <= 0xffff or not 0 <= sid <= 0xffff:
            raise ContractError('GUID component out of range')
        return Guid8(struct.pack('<IHH', uid, tid, sid))

    @property
    def components(self):
        return struct.unpack('<IHH', self.raw)

    @property
    def raw_u64_le(self):
        return int.from_bytes(self.raw, 'little')

@dataclass(frozen=True)
class Value:
    index: int
    raw: int

    def signed(self, width):
        if width not in (32, 64) or not 0 <= self.raw < 1 << width:
            raise ContractError('raw value out of range')
        return self.raw - (1 << width) if self.raw & (1 << (width - 1)) else self.raw

@dataclass(frozen=True)
class Update:
    opcode: int
    guid: Guid8
    object_type: int
    values: tuple[Value, ...]
    # Exact source mask includes unused high padding bits; singles have None.
    mask: bytes | None = None

    @property
    def width(self):
        return _shape(self.opcode, self.object_type)[0]

    @property
    def callback_ids(self):
        if self.opcode not in (84, 85):
            return ()
        offset = 1000 if self.opcode == 85 else 0
        return tuple(offset + v.index for v in self.values)


def _shape(opcode, object_type):
    if opcode not in (84, 85, 86, 87):
        raise ContractError('unsupported attribute opcode')
    if object_type not in SCHEMAS:
        raise ContractError('unsupported ObjectProperty type')
    width = 32 if opcode in (84, 86) else 64
    count = SCHEMAS[object_type][0 if width == 32 else 1]
    return width, count


def signed_bits(value, width):
    if width not in (32, 64) or not -(1 << (width - 1)) <= value < 1 << (width - 1):
        raise ContractError('signed value out of range')
    return value & ((1 << width) - 1)


def make_bulk(opcode, guid, object_type, entries):
    width, count = _shape(opcode, object_type)
    if opcode not in (84, 85):
        raise ContractError('bulk needs opcode84 or85')
    pairs = tuple(Value(i, r) for i, r in entries)
    if len({v.index for v in pairs}) != len(pairs):
        raise ContractError('duplicate property index cannot be represented by one mask')
    values = tuple(sorted(pairs, key=lambda v: v.index))
    mask = bytearray((count + 7) // 8)
    for v in values:
        if not 0 <= v.index < count or not 0 <= v.raw < 1 << width:
            raise ContractError('index or raw width out of range')
        mask[v.index >> 3] |= 1 << (v.index & 7)
    return Update(opcode, guid, object_type, values, bytes(mask))


def make_single(opcode, guid, object_type, index, raw):
    if opcode not in (86, 87):
        raise ContractError('single needs opcode86 or87')
    result = Update(opcode, guid, object_type, (Value(index, raw),))
    encode_body(result)  # Validate width/schema immediately.
    return result


def encode_body(update):
    width, count = _shape(update.opcode, update.object_type)
    if not isinstance(update.guid, Guid8):
        raise ContractError('an exact Guid8 is required')
    indices = tuple(v.index for v in update.values)
    for v in update.values:
        if not 0 <= v.index < count or not 0 <= v.raw < 1 << width:
            raise ContractError('index or raw width out of range')
    if update.opcode in (84, 85):
        if not isinstance(update.mask, bytes) or len(update.mask) != (count + 7) // 8:
            raise ContractError('wrong fixed mask size')
        selected = tuple(i for i in range(count) if update.mask[i >> 3] & (1 << (i & 7)))
        if indices != selected:
            raise ContractError('values must exactly match ascending in-range mask bits')
        prefix = update.mask
    else:
        if update.mask is not None or len(update.values) != 1:
            raise ContractError('single needs one value and no mask')
        prefix = struct.pack('<H', indices[0])
    return update.guid.raw + prefix + b''.join(v.raw.to_bytes(width // 8, 'little') for v in update.values)


def decode_prefix(opcode, body, object_type):
    """Pure parser; returns (Update, consumed). The source can ignore trailing bytes.

    Source ignores padding bits >= property count; preserve them, consume no values
    for them. NEW bounds checks happen before taking bytes, no partial object write.
    """
    width, count = _shape(opcode, object_type)
    cursor = 0
    def take(n):
        nonlocal cursor
        if cursor + n > len(body):
            raise ContractError('truncated attribute body')
        b = bytes(body[cursor:cursor + n])
        cursor += n
        return b
    guid = Guid8(take(8))
    if opcode in (84, 85):
        mask = take((count + 7) // 8)
        indices = tuple(i for i in range(count) if mask[i >> 3] & (1 << (i & 7)))
    else:
        mask = None
        index = int.from_bytes(take(2), 'little')
        if index >= count:
            raise ContractError('property index outside known object schema')
        indices = (index,)
    values = tuple(Value(i, int.from_bytes(take(width // 8), 'little')) for i in indices)
    return Update(opcode, guid, object_type, values, mask), cursor


def decode_body(opcode, body, object_type):
    update, consumed = decode_prefix(opcode, body, object_type)
    if consumed != len(body):
        raise ContractError('NEW strict body guard: trailing bytes')
    return update


def encode_normal_frame(update):
    body = encode_body(update)
    length = 4 + len(body)
    if length > 65535:
        raise ContractError('normal mobile frame too large')
    return struct.pack('<HH', length, update.opcode) + body


def decode_normal_frame(frame, object_type):
    if len(frame) < 4:
        raise ContractError('truncated normal frame')
    length, opcode = struct.unpack_from('<HH', frame)
    if length != len(frame) or length < 4:
        raise ContractError('NEW strict frame guard: declared length mismatch')
    return decode_body(opcode, frame[4:], object_type)


@dataclass(frozen=True)
class HpProjection:
    # NEW pure proposal: ordered singleton-mask85 packets, no network action.
    updates: tuple[Update, ...]
    unmapped_pairs: tuple[tuple[int, int], ...]


def project_hp_pairs(guid, object_type, old_slot, route, pairs):
    """NEW explicit, partial semantic projection; NEVER a recovered PC/mobile bridge.

    Domain: already accepted normal GS drain pairs, source-self route, HP/maxHP
    unsigned raw bits <= INT_MAX. No getter, cache write, pair re-budgeting,
    scheduling, identity allocation, sending, retry or unknown-field guessing.
    Unmapped pairs remain visible and must block any claim of complete coverage.
    """
    if route != 'self' or old_slot not in (1, 2):
        raise ContractError('HP absolute projection only source-proven self slot1/2')
    pairs = tuple(pairs)
    if not 1 <= len(pairs) <= 5:
        raise ContractError('normal GS pending drain count must be1..5')
    if object_type not in (11, 12, 13):
        raise ContractError('NEW first-slice domain: player-family target')
    for t, v in pairs:
        if not 0 <= t <= 0xffff or not 0 <= v <= 0xffff:
            raise ContractError('GS pair needs raw ushort type/value')
    high, low, mobile_index = (0x12, 0x13, 3) if old_slot == 1 else (0x10, 0x11, 4)
    updates, unmapped, seen = [], [], False
    i = 0
    while i < len(pairs):
        t, v = pairs[i]
        if t == high:
            if seen or i + 1 >= len(pairs) or pairs[i + 1][0] != low:
                raise ContractError('incomplete, duplicated, or out-of-order HP pair group')
            raw32 = (v << 16) | pairs[i + 1][1]
            if raw32 > 0x7fffffff:
                raise ContractError('unresolved GS business signedness above INT_MAX')
            updates.append(make_bulk(85, guid, object_type, [(mobile_index, raw32)]))
            seen = True
            i += 2
        elif t == low:
            raise ContractError('low HP half without preceding high half')
        else:
            unmapped.append((t, v))
            i += 1
    return HpProjection(tuple(updates), tuple(unmapped))
