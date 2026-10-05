#!/usr/bin/env python3
"""Finite invalid-input checks for the static verifier; source tree stays read-only."""
import argparse
import importlib.util
import json
import shutil
import sys
import tempfile
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location('stderr_static', Path(__file__).with_name('verify-static.py'))
MODEL = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODEL)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--elf', required=True)
    parser.add_argument('--foundation', required=True)
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    foundation, output = Path(args.foundation).resolve(), Path(args.output).resolve()
    if output == foundation or foundation in output.parents:
        raise ValueError('Output must be outside the read-only foundation tree')
    rows = []

    def reject(name, elf, source, contract_root, expected):
        checks = MODEL.Checks()
        try:
            MODEL.verify(elf, source, contract_root, checks)
        except AssertionError as error:
            if expected not in str(error):
                raise AssertionError(name + ' rejected for an unrelated reason: ' + str(error)) from error
            rows.append({'case': name, 'rejected': True, 'reason': str(error), 'checksBeforeRejection': checks.count})
        else:
            raise AssertionError(name + ' was incorrectly accepted')

    with tempfile.TemporaryDirectory(prefix='jianxia2-stderr-static-negative-') as temporary:
        temp = Path(temporary)
        bad_elf = temp / 'invalid.elf'
        bad_elf.write_bytes(b'not the pinned ELF\n')
        reject('bad ELF hash', bad_elf, foundation, ROOT, 'fixed ELF SHA256')

        ev = ROOT / 'docs/gs-foundation/lua-stdio-stderr-contract/evidence'
        pins = json.loads((ev / 'baseline-sources.json').read_text())
        bad_source = temp / 'source'
        for row in pins['files']:
            destination = bad_source / row['path']
            destination.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(foundation / row['path'], destination)
        selected = bad_source / 'server/GS/LuaFreshTable/New_TemporaryInputOwner.cs'
        selected.write_bytes(selected.read_bytes() + b'\n// invalid source-pin fixture\n')
        reject('bad production source pin', args.elf, bad_source, ROOT, 'source pin server/GS/LuaFreshTable/New_TemporaryInputOwner.cs')

        contract_root = temp / 'contract'
        docs = contract_root / 'docs/gs-foundation/lua-stdio-stderr-contract'
        (docs / 'evidence').mkdir(parents=True)
        shutil.copyfile(ROOT / 'docs/gs-foundation/lua-stdio-stderr-contract/contract.json', docs / 'contract.json')
        for name in ('baseline-sources.json', 'elf-witness.json', 'prior-string-corpus.json', 'symbolic-bucket-cases.json'):
            shutil.copyfile(ev / name, docs / 'evidence' / name)
        projection = json.loads((ev / 'global-rehash-projection.json').read_text())
        mutations = [
            ('wrong old userdata identity', lambda p: p['finalNodes'][70].update(value='userdata:error')),
            ('lost old string identity', lambda p: p['finalNodes'][75].update(value='closure:57')),
            ('unknown padding promoted', lambda p: p['finalNodes'][58].update(knownness='1' * 40)),
            ('wrong final firstfree', lambda p: p['retry'].update(firstfreeAfter=111)),
        ]
        for name, mutate in mutations:
            invalid = json.loads(json.dumps(projection))
            mutate(invalid)
            (docs / 'evidence/global-rehash-projection.json').write_text(json.dumps(invalid))
            reject(name, args.elf, foundation, contract_root, 'entire source model matches recorded projection')
    result = {'status': 'STDIO_STDERR_STATIC_NEGATIVE_PASS', 'cases': len(rows), 'results': rows,
              'baselineModified': False, 'resourceOpened': False, 'dotnetRun': False, 'originalNativeExecution': False}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result))


if __name__ == '__main__':
    main()
