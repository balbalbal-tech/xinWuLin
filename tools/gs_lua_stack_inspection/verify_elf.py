#!/usr/bin/env python3
"""Static fixed-ELF verification. No native library or Lua is executed."""
import argparse, hashlib, json, re, struct, subprocess
from pathlib import Path

ELF_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SPANS = [(0xf84c0e, 0xf84c6c, 'luaA_indexAcceptable', []), (0xf84cce, 0xf84cf7, 'lua_stackspace', []),
         (0xf84cf7, 0xf84d20, 'lua_gettop', []), (0xf853d9, 0xf85413, 'lua_type', [0xf84c0e]),
         (0xf85413, 0xf85440, 'lua_typename', []), (0xf85440, 0xf85495, 'lua_iscfunction', [0xf84c0e]),
         (0xf854f9, 0xf85536, 'lua_isstring', [0xf853d9])]
NAMES = ['userdata', 'nil', 'number', 'string', 'table', 'function', '', 'lightuserdata']
POINTERS = [0x157f480, 0x157f489, 0x157f48d, 0x157f494, 0x157f49b, 0x157f4a1, 0x157f4aa, 0x157f4ab]

def verify(path):
    data = Path(path).read_bytes(); assert hashlib.sha256(data).hexdigest() == ELF_SHA, 'wrong original input'
    assert data[:6] == b'\x7fELF\x02\x01'
    off = struct.unpack_from('<Q', data, 32)[0]; size, count = struct.unpack_from('<HH', data, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', data, off + i * size) for i in range(count)]
    def take(address, length):
        for kind, flags, offset, virtual, physical, filesz, memsz, align in segments:
            if kind == 1 and virtual <= address and address + length <= virtual + filesz:
                return data[offset + address - virtual:offset + address - virtual + length]
        raise AssertionError('source address not file backed: ' + hex(address))
    frames = subprocess.check_output(['readelf', '--debug-dump=frames', str(path)], text=True)
    symbols = subprocess.check_output(['readelf', '--wide', '--dyn-syms', str(path)], text=True)
    relocations = subprocess.check_output(['readelf', '-rW', str(path)], text=True)
    functions = []
    for start, end, alias, expected_calls in SPANS:
        assert f'pc={start:016x}..{end:016x}' in frames, 'complete function FDE missing'
        dis = subprocess.check_output(['objdump', '-d', '-Mintel', '--start-address=' + hex(start), '--stop-address=' + hex(end), str(path)], text=True)
        calls = [int(m, 16) for m in re.findall(r'\bcall\s+([0-9a-f]+)\b', dis)]
        assert calls == expected_calls, 'unexpected dependency: ' + alias
        instructions = []
        for line in dis.splitlines():
            if not re.match(r'^\s*[0-9a-f]+:\s', line): continue
            instruction = line.split('\t')[-1].strip()
            if re.fullmatch(r'(?:[0-9a-f]{2}\s*)+', instruction): continue
            instructions.append(instruction)
        assert instructions[-1] == 'ret'
        # Memory stores are permitted only to compiler stack locals; the Lua receiver/data stay read-only.
        for instruction in instructions:
            if instruction.startswith('mov') and 'PTR [' in instruction.split(',')[0]:
                assert '[rbp-' in instruction.split(',')[0], 'nonlocal write in read-only API'
            assert not re.match(r'^(?:syscall|call\s+\*|jmp\s+\*)', instruction)
        raw = take(start, end - start)
        exact_symbols = [line.split()[-1] for line in symbols.splitlines() if re.match(r'^\s*\d+:', line) and int(line.split()[1], 16) == start]
        assert not exact_symbols, 'function name provenance changed; review instead of silently renaming'
        functions.append(dict(entry=hex(start), endExclusive=hex(end), completeSize=end-start, upstreamSemanticAlias=alias,
                              exactExportedFunctionName=None, bytesHex=raw.hex(), sha256=hashlib.sha256(raw).hexdigest(), calls=[hex(x) for x in calls]))
    # Additional source-semantic witnesses separate signed indexing, null and type/closure reads.
    assert take(0xf84c19, 6).hex() == '837de4007837' # index >=0 versus negative
    assert take(0xf84c47, 2).hex() == '7707' # unsigned top > candidate, equality returns null
    assert take(0xf85408, 2).hex() == '8b00' # exact DWORD type read
    assert take(0xf8540c, 5).hex() == 'b8ffffffff' # source absent value returns -1
    assert take(0xf8547e, 4).hex() == '0fb74018' # closure isC is a ushort
    assert take(0xf8551c, 3).hex() == '837dfc' and take(0xf8551f, 1) == b'\x03'
    assert take(0xf85522, 4).hex() == '837dfc02' # numbers accepted without conversion
    table_rows = [line.split() for line in symbols.splitlines() if line.split() and line.split()[-1] == 'luaO_typenames']
    assert len(table_rows) == 1 and int(table_rows[0][1],16) == 0x1c1dc60 and int(table_rows[0][2]) == 64 and table_rows[0][3:5] == ['OBJECT','GLOBAL']
    assert re.search(r'^0000000001e8d5b0\s+\S+\s+R_X86_64_GLOB_DAT\s+0000000001c1dc60\s+luaO_typenames \+ 0$', relocations, re.M), 'GOT name-table relocation mismatch'
    table = take(0x1c1dc60, 64); assert list(struct.unpack('<8Q',table)) == POINTERS
    for pointer, name in zip(POINTERS, NAMES): assert take(pointer, len(name)+1) == name.encode('ascii') + b'\0'
    assert take(0x157f0f6,9) == b'no value\0'
    return dict(originalElfSha256=ELF_SHA, completeFunctionBytes=sum(b-a for a,b,_,_ in SPANS),
                originalOrLuaExecuted=False, functionNamesAddressQualified=True, functions=functions,
                exportedTypeTable=dict(name='luaO_typenames', address='0x1c1dc60', size=64, bytesHex=table.hex(),
                    gotRelocation='0x1e8d5b0 R_X86_64_GLOB_DAT luaO_typenames + 0', names=NAMES, literalAddresses=[hex(x) for x in POINTERS]),
                noValueLiteral=dict(address='0x157f0f6', bytesHex=b'no value\0'.hex()), sourceReadOnly=True)

def main():
    p=argparse.ArgumentParser(); p.add_argument('--elf',required=True);p.add_argument('--expected');p.add_argument('--output',required=True)
    a=p.parse_args(); result=verify(a.elf)
    if a.expected: assert result == json.loads(Path(a.expected).read_text()), 'exact frozen original evidence differs'
    out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n')
    print('PASS: 7 complete FDE functions / 425 bytes / closed calls / original8-entry names and relocation')

if __name__ == '__main__': main()
