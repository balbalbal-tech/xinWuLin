"""Pure synthetic STORE AX + CWDE model; never loads/executes original GS."""
import struct

def instructions(value):
    word = (value & 0xffff).to_bytes(2, 'little')
    return struct.unpack('<h', word)[0]

def arithmetic(value):
    word = value % 65536
    return word if word < 32768 else word - 65536

count = 0
for low in range(65536):
    for value in (low, low + 65536, low - 65536, low ^ -2147483648):
        assert instructions(value) == arithmetic(value)
        count += 1
for value in (-2147483648, -2147483647, -65537, -65536, -32769, -32768, -1,
              0, 1, 32767, 32768, 65535, 65536, 65537, 2147483646, 2147483647):
    assert instructions(value) == arithmetic(value)
    count += 1
writes = tuple(zip((0x1b, 0x9e, 0x1a, 0x9d), map(instructions, (4, 3, 0, 4))))
assert writes == ((27, 4), (158, 3), (26, 0), (157, 4))
print(f'PASS {count} synthetic instruction vectors; four ordered mappings')
