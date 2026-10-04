#!/usr/bin/env python3
"""Exercise the portable verifier and optional recovery-provenance mode without modifying target."""
from pathlib import Path
import argparse, json, subprocess, sys

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--elf', required=True)
    parser.add_argument('--target', required=True)
    parser.add_argument('--output-dir', required=True)
    parser.add_argument('--recovery-index', help='optional original recovery index for the additional indexed-mode comparison')
    args = parser.parse_args()
    target = Path(args.target).resolve()
    output = Path(args.output_dir).resolve()
    if output == target or target in output.parents:
        raise ValueError('Output must remain outside the verified target tree')
    output.mkdir(parents=True, exist_ok=True)
    verify = Path(__file__).with_name('verify-static.py')
    common = [sys.executable, '-B', str(verify), '--elf', str(Path(args.elf).resolve()), '--target', str(target)]
    portable = output / 'portable'
    run = subprocess.run(common + ['--output-dir', str(portable)], check=True, text=True, capture_output=True)
    result = json.loads((portable / 'static-results.json').read_text())
    assert result['status'] == 'STDIO_INPUT_STATIC_CONTRACT_PASS' and result['recoveryIndexVerified'] is False
    record = dict(status='PORTABILITY_PASS', portable=result, indexed=None,
        sourceSymbolResultsIdentical=None, symbolicOutputBytesIdentical=None,
        targetModified=False, nativeOrResourceExecution=False)
    if args.recovery_index is not None:
        indexed = output / 'indexed'
        subprocess.run(common + ['--recovery-index', str(Path(args.recovery_index).resolve()), '--output-dir', str(indexed)], check=True, text=True, capture_output=True)
        actual = json.loads((indexed / 'static-results.json').read_text())
        assert actual['recoveryIndexVerified'] is True
        omitted = {'checks', 'recoveryIndexVerified'}
        assert {k: v for k, v in result.items() if k not in omitted} == {k: v for k, v in actual.items() if k not in omitted}
        assert (portable / 'symbolic-cases.json').read_bytes() == (indexed / 'symbolic-cases.json').read_bytes()
        record.update(indexed=actual, sourceSymbolResultsIdentical=True, symbolicOutputBytesIdentical=True)
    bad = output / 'bad-recovery-index.json'
    bad.write_text(json.dumps(dict(fixedCommit='10949494120078b8002107fa65d36751e01cf623', paths=1477,
        partialCheckout=True, gitClone=False, files=[])) + '\n')
    invalid_output = output / 'rejected-index'
    rejected = subprocess.run(common + ['--recovery-index', str(bad), '--output-dir', str(invalid_output)], text=True, capture_output=True)
    assert rejected.returncode != 0 and 'AssertionError: fixed recovery index' in rejected.stderr
    assert not (invalid_output / 'static-results.json').exists()
    record['badIndex'] = dict(rejected=True, returnCode=rejected.returncode, reason='fixed recovery index SHA-256 mismatch', successResultWritten=False)
    (output / 'portability-results.json').write_text(json.dumps(record, indent=2) + '\n')
    print(json.dumps(dict(status=record['status'], portableChecks=result['checks'],
        indexedChecks=record['indexed']['checks'] if record['indexed'] else None,
        sourceSymbolResultsIdentical=record['sourceSymbolResultsIdentical'], badIndexRejected=True), separators=(',', ':')))

if __name__ == '__main__':
    main()
