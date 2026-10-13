#!/usr/bin/env python3
"""Check declared arithmetic goldens and input-plan integrity, not caller execution."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parent.parent/"source"
gold=json.loads((ROOT/'ARITHMETIC_GOLDENS.json').read_text())
for v in gold['vectors']:
    a,b=int(v['read_9e'],16),int(v['read_9d'],16)
    # Express the x86 32-bit left-shift + LEA result as integer multiplication
    # and residue, independently of any future implementation's operators.
    out=(a*256+b)%(2**32)
    assert out==int(v['computed_raw32'],16)
    low=out%65536; expanded=(low if low<32768 else low-65536)%(2**32)
    assert low==int(v['cache_wire16'],16)
    assert expanded==int(v['cache_sign_extended_raw32'],16)
    assert (out==expanded)==v['stable_after_success']
for low in range(65536):
    expanded=(low if low<32768 else low-65536)%(2**32)
    assert expanded%65536==low
    assert (expanded<=0x7fff or expanded>=0xffff8000)
p=json.loads((ROOT/'oracle'/'DESIGN_INPUT_PLAN.json').read_text())
assert p['count']==len(p['cases'])==215
assert len(set(x['id'] for x in p['cases']))==215
for x in p['cases']:
    if 'stage' in x:assert 1<=x['stage']<=9
    if 'count' in x:assert 0<=x['count']<=5
print(json.dumps(dict(result='PASS',scope='12 mathematical arithmetic goldens, 65536 sign-extension residues and integrity of 215 design inputs only. No caller oracle, GS execution/emulation or production test.',arithmetic_goldens=len(gold['vectors']),sign_extension_residues=65536,design_inputs=p['count']),indent=2))
