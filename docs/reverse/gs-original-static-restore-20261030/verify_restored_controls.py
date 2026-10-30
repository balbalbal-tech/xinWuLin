"""Fresh read-only checks against the restored ELF and unchanged published inputs.
Runs only Python/readelf/objdump; never loads, executes or emulates GS.
"""
from pathlib import Path
import argparse, hashlib, json, re, struct, subprocess, sys

ROOT = Path(__file__).resolve().parent.parent
sha = lambda b: hashlib.sha256(b).hexdigest()

def main():
    if not __debug__:
        raise RuntimeError('optimized Python unsupported: required verification assertions disabled')
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', type=Path, required=True)
    args = parser.parse_args()
    elf = args.elf.read_bytes()
    assert len(elf) == 26589960
    assert sha(elf) == 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
    phoff = struct.unpack_from('<Q', elf, 32)[0]
    phsize, count = struct.unpack_from('<HH', elf, 54)
    segments = [struct.unpack_from('<IIQQQQQQ', elf, phoff+i*phsize) for i in range(count)]
    def data(address, count):
        for kind, flags, offset, va, pa, filesize, memsize, align in segments:
            if kind == 1 and va <= address and address+count <= va+filesize:
                return elf[offset+address-va:offset+address-va+count]
        raise AssertionError(hex(address))
    companions = {}
    verified_inputs = []
    for name in ['command-producer-companion', 'command-validation-companion']:
        script = ROOT/'gs-ai'/name/'verify_source.py'
        completed = subprocess.run([sys.executable, str(script), '--elf', str(args.elf.resolve())],
            check=True, text=True, capture_output=True, timeout=45)
        companions[name] = json.loads(completed.stdout)
        verified_inputs.append(dict(path=str(script.relative_to(ROOT)), sha256=sha(script.read_bytes())))
    initdir = ROOT/'gs-ai/scheduler-position-escape-switch-20261029/evidence'
    initialized = json.loads((initdir/'initialized-original.json').read_text())
    chase_dir = ROOT/'gs-chase-disengage-boundaries-20261029'
    chase = json.loads((chase_dir/'original-evidence.json').read_text())
    spans = []
    for item in initialized['spans']:
        spans.append(dict(item, name='initialized-registry-'+item['start']))
    tables = []
    for package in chase:
        spans.extend(package['evidence']['spans'])
        tables.extend(package['evidence'].get('data', []))
    for item in spans:
        start, end = int(item['start'],16), int(item['endExclusive'],16)
        assert end-start == item['bytes']
        actual = data(start, end-start)
        assert sha(actual) == item['sha256']
        if 'hex' in item:
            assert actual.hex() == item['hex']
    for item in tables:
        actual = data(int(item['address'],16), item['bytes'])
        assert sha(actual) == item['sha256'] and actual.hex() == item['hex']
        for offset, target in item['slots'].items():
            assert struct.unpack_from('<Q', actual, int(offset,16))[0] == int(target,16)
    assembly_bytes = 0
    for path in [initdir/'initialized-original.asm', chase_dir/'original.asm']:
        covered = set()
        for line in path.read_text().splitlines():
            columns = line.split('\t')
            if len(columns) < 2 or not re.fullmatch(r'\s*[0-9a-f]+:', columns[0]):
                continue
            address = int(columns[0].strip()[:-1],16)
            code = bytes.fromhex(columns[1].strip())
            assert data(address,len(code)) == code
            covered.update(range(address,address+len(code)))
            assembly_bytes += len(code)
        expected = initialized['spans'] if path.parent == initdir else [s for p in chase for s in p['evidence']['spans']]
        for item in expected:
            assert set(range(int(item['start'],16),int(item['endExclusive'],16))) <= covered
        verified_inputs.append(dict(path=str(path.relative_to(ROOT)), sha256=sha(path.read_bytes())))
    print(json.dumps(dict(status='PASS_FRESH_STATIC_CONTROL_BYTES', originalElfSha256=sha(elf),
        companions=companions, additionalCodeSpans=len(spans), additionalCodeBytes=sum(x['bytes'] for x in spans),
        additionalAsmBytesCompared=assembly_bytes, dataTables=len(tables), dataBytes=sum(x['bytes'] for x in tables),
        initializedRegistryIdentityAndEscapeRequestIncluded=True, verifiedInputs=verified_inputs,
        originalExecuted=False, originalEmulated=False, productionAdapterProvided=False,
        nativeRuntimeReachabilityProved=False, fullEscapeTickImplemented=False), indent=2))

if __name__ == '__main__':
    main()
