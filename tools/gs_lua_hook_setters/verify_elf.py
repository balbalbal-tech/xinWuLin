#!/usr/bin/env python3
"""Read the fixed ELF as bytes only. Never execute or load native code."""
import argparse, hashlib, json, re, struct, subprocess
from pathlib import Path

ELF_SHA256 = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SPECS = [('lua_setcallhook', 0xf870de, 0xb8, 0xf87101, 0xf8e6c6),
         ('lua_setlinehook', 0xf8710e, 0xc0, 0xf87131, 0xf8e6d5),
         ('lua_settraphook', 0xf8713e, 0xc8, 0xf87161, 0xf8e6e4)]

def verify(elf):
    data = Path(elf).read_bytes()
    assert hashlib.sha256(data).hexdigest() == ELF_SHA256, 'wrong original ELF'
    assert data[:6] == b'\x7fELF\x02\x01', 'requires original ELF64 little endian'
    phoff = struct.unpack_from('<Q', data, 32)[0]
    phsize, phnum = struct.unpack_from('<HH', data, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', data, phoff + i * phsize) for i in range(phnum)]
    def take(address, size):
        for kind, flags, offset, virtual, physical, filesz, memsz, align in segments:
            if kind == 1 and virtual <= address and address + size <= virtual + filesz:
                return data[offset + address - virtual: offset + address - virtual + size]
        raise AssertionError('unmapped fixed original bytes')
    symbols = subprocess.check_output(['readelf', '--wide', '--dyn-syms', str(elf)], text=True)
    functions = []
    for name, start, field, store, coldstore in SPECS:
        rows = [line.split() for line in symbols.splitlines() if line.split() and line.split()[-1] == name]
        assert len(rows) == 1, name + ': missing or ambiguous exported symbol'
        row = rows[0]
        assert int(row[1], 16) == start and int(row[2]) == 48 and row[3:6] == ['FUNC', 'GLOBAL', 'DEFAULT'], name + ': exact symbol mismatch'
        expected = bytes.fromhex('55 48 89 e5 48 89 7d e8 48 89 75 e0 48 8b 45 e8 48 8b 80') + struct.pack('<I', field)
        expected += bytes.fromhex('48 89 45 f8 48 8b 45 e8 48 8b 55 e0 48 89 90') + struct.pack('<I', field)
        expected += bytes.fromhex('48 8b 45 f8 c9 c3')
        actual = take(start, 48)
        assert actual == expected and len(expected) == 48, name + ': full leaf byte mismatch'
        assert store == start + 35, name + ': exact same-word store address'
        initial = take(coldstore, 11)
        assert initial == b'\x48\xc7\x80' + struct.pack('<I', field) + b'\0' * 4, name + ': accepted cold zero producer'
        disassembly = subprocess.check_output(['objdump', '-d', '-Mintel', '--start-address=' + hex(start), '--stop-address=' + hex(start + 48), str(elf)], text=True)
        ins = [line.split('\t')[-1].strip() for line in disassembly.splitlines() if re.match(r'^\s*[0-9a-f]+:\s', line)]
        assert len(ins) == 13 and not any(re.match(r'^(?:call|j\w+|syscall)\b', item) for item in ins), name + ': unexpected control transfer'
        assert ins[-1] == 'ret', name + ': no exact return'
        functions.append(dict(name=name, entry=hex(start), size=48, receiverOffset=hex(field), readAddress=hex(start + 16),
                              storeAddress=hex(store), coldZeroStore=hex(coldstore), bytesHex=actual.hex(), sha256=hashlib.sha256(actual).hexdigest(),
                              coldZeroBytes=initial.hex(), instructionCount=len(ins), hasCallsOrBranches=False))
    return dict(originalElfSha256=ELF_SHA256, exactExportedFunctions=3, completeFunctionBytes=144, coldStoreBytes=33,
                originalOrLuaExecuted=False, sourceReadOnly=True, functions=functions)

def main():
    parser = argparse.ArgumentParser(); parser.add_argument('--elf', required=True); parser.add_argument('--expected'); parser.add_argument('--output', required=True)
    args = parser.parse_args(); result = verify(args.elf)
    if args.expected: assert result == json.loads(Path(args.expected).read_text()), 'frozen full ELF evidence differs'
    path = Path(args.output); path.parent.mkdir(parents=True, exist_ok=True); path.write_text(json.dumps(result, indent=2) + '\n')
    print('PASS: 3 exact exports / 144 complete leaf bytes / 33 cold-store bytes; original unexecuted')

if __name__ == '__main__': main()
