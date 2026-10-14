#!/usr/bin/env python3
"""Read-only static evidence verification. Never execute, load or emulate the target."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

ROOT = Path(__file__).resolve().parent

def require(ok, message):
    if not ok:
        raise ValueError(message)

def sha(data):
    return hashlib.sha256(data).hexdigest()

def disassembly_rows(text):
    return [re.sub(r' <[^>]+>', '', line) for line in text.splitlines()
            if re.match(r'^\s*[0-9a-f]+:\s*(?:[0-9a-f]{2}\s)', line)]

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', type=Path, help='Optional original ELF; readelf and objdump required for source verification')
    args = parser.parse_args()
    manifest = json.loads((ROOT / 'MANIFEST.json').read_text())
    actual = {p.name for p in ROOT.iterdir() if p.is_file() and p.name != 'MANIFEST.json'}
    require(actual == set(manifest), 'Unexpected or missing package files')
    for name, digest in manifest.items():
        require(Path(name).name == name, 'Manifest path must be a filename')
        require(sha((ROOT / name).read_bytes()) == digest, 'Package hash: ' + name)
    evidence = json.loads((ROOT / 'EVIDENCE.json').read_text())
    chunks = re.split(r'^# FUNCTION (0x[0-9a-f]+) (0x[0-9a-f]+)\n',
                      (ROOT / 'FUNCTIONS.asm').read_text(), flags=re.M)
    require(chunks[0] == '', 'Unexpected ASM preamble')
    sections = {int(chunks[i], 16): (int(chunks[i+1], 16), chunks[i+2])
                for i in range(1, len(chunks), 3)}
    require(len(sections) == len(evidence['functions']) == 26, 'Function count')
    blobs = {}
    for f in evidence['functions']:
        a, z = int(f['start'], 16), int(f['endExclusive'], 16)
        end, text = sections[a]
        require(end == z and sha(text.encode()) == f['asmSha256'], 'ASM section/hash')
        raw = bytearray()
        for line in text.splitlines():
            m = re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )*[0-9a-f]{2})\s*\t?(.*)$', line)
            require(m is not None, 'Malformed ASM row')
            require(int(m[1], 16) == a + len(raw), 'Non-contiguous ASM bytes')
            raw.extend(bytes.fromhex(m[2]))
        require(len(raw) == z-a == f['bytes'] and sha(raw) == f['sha256'], 'Function bytes/hash')
        blobs[a] = bytes(raw)
    require(sum(map(len, blobs.values())) == 29442, 'Total function byte count')
    result = {'packageVerified': True, 'functions': 26, 'rawBytes': 29442,
              'elfSourceVerified': False, 'behaviorTestsRun': False, 'originalGsExecuted': False}
    if args.elf:
        elf = args.elf.resolve()
        data = elf.read_bytes()
        require(sha(data) == evidence['elfSha256'], 'Wrong ELF SHA256')
        require(data[:6] == b'\x7fELF\x02\x01', 'Expected ELF64 little endian')
        phoff = struct.unpack_from('<Q', data, 32)[0]
        size, count = struct.unpack_from('<HH', data, 54)
        segments = [struct.unpack_from('<IIQQQQQQ', data, phoff+i*size) for i in range(count)]
        def read(a, z):
            matches = [s for s in segments if s[0] == 1 and s[3] <= a and z <= s[3]+s[5]]
            require(len(matches) == 1, 'Ambiguous or missing PT_LOAD')
            s = matches[0]
            offset = s[2]+a-s[3]
            return offset, data[offset:offset+z-a]
        frames = subprocess.check_output(['readelf', '--debug-dump=frames', str(elf)], text=True)
        fdes = {tuple(int(x,16) for x in m.groups()) for m in re.finditer(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)', frames)}
        for f in evidence['functions']:
            a, z = int(f['start'],16), int(f['endExclusive'],16)
            offset, raw = read(a,z)
            require((a,z) in fdes and offset == int(f['fileOffset'],16) and raw == blobs[a], 'ELF/FDE mismatch')
            output = subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)], text=True)
            require('\n'.join(disassembly_rows(output))+'\n' == sections[a][1], 'Fresh objdump mismatch')
        for item in evidence['data']:
            offset, raw = read(int(item['start'],16), int(item['endExclusive'],16))
            require(offset == int(item['fileOffset'],16) and raw.hex() == item['hex'] and sha(raw) == item['sha256'], 'Data mismatch')
            if 'targets' in item:
                a = int(item['start'],16)
                require([hex(a+x) for x in struct.unpack('<21i',raw)] == item['targets'], 'Jump table mismatch')
        for target, calls in evidence['directCalls'].items():
            for call in calls:
                a = int(call['site'],16)
                _, raw = read(a,a+5)
                require(raw.hex() == call['bytes'] and raw[0] == 0xe8 and a+5+struct.unpack('<i',raw[1:])[0] == int(target,16), 'Direct call mismatch')
                if call['callerFde']:
                    require(any(x == int(call['callerFde'],16) and x <= a < z for x,z in fdes), 'Caller FDE mismatch')
        relocations = subprocess.check_output(['readelf','-rW',str(elf)], text=True).splitlines()
        for line in evidence['relocations']:
            require(line in relocations, 'Relocation mismatch')
        result['elfSourceVerified'] = True
        result['directCallSitesVerified'] = sum(map(len,evidence['directCalls'].values()))
    print(json.dumps(result, sort_keys=True))

if __name__ == '__main__':
    main()
