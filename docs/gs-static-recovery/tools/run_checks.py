#!/usr/bin/env python3
"""Run analysis tests only. Never execute the target sample."""
import argparse
import os
from pathlib import Path
import subprocess
import sys

root = Path(__file__).resolve().parents[1]
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--elf', type=Path, help='Optional authorized same-hash derived ELF, read as bytes only')
args = parser.parse_args()
env = os.environ.copy()
env['PYTHONDONTWRITEBYTECODE'] = '1'
env.pop('GS_STATIC_ELF', None)
if args.elf:
    env['GS_STATIC_ELF'] = str(args.elf.resolve())
for relative in ['combat/test_recovered_formulas.py', 'tests/test_reference_contracts.py',
                 'tests/test_subskill_contracts.py', 'tests/test_network_bytes.py']:
    result = subprocess.run([sys.executable, '-B', str(root / relative), '-v'], env=env)
    if result.returncode:
        sys.exit(result.returncode)
