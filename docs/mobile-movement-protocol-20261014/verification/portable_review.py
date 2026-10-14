#!/usr/bin/env python3
"""Path-only harness around preserved independent reviewer scripts. No SDK calls."""
import argparse,json,sys
from pathlib import Path

def replace_once(code, old, new):
    if code.count(old)!=1:raise RuntimeError('Portable relocation anchor changed: '+old)
    return code.replace(old,new)

def run(repo,actual,out):
    doc=Path(__file__).resolve().parents[1];review=doc/'independent-review';out.mkdir(parents=True,exist_ok=True)
    for name in ['debug-decoded.json','release-decoded.json','debug-decoded.json.arithmetic.json','release-decoded.json.arithmetic.json']:
        if not (actual/name).is_file():raise FileNotFoundError(actual/name)
    rootline="P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-movement-codec-candidate-20261014');S=Path('/tmp/jianxia-mobile-movement-contract-20261014')"
    code=(review/'review_movement.py').read_text()
    code=replace_once(code,rootline,f'P=Path({str(out)!r});C=Path({str(repo)!r});S=Path({str(doc)!r})')
    code=replace_once(code,"f=C/'tests/MobileMovementProtocol.SourceFixtures/source-fixtures.json'",f"f=Path({str(doc/'fixtures/source-fixtures.json')!r})")
    code=replace_once(code,"p=C/'artifacts'/name",f'p=Path({str(actual)!r})/name')
    context={'__file__':str(review/'review_movement.py'),'__name__':'portable_independent_movement'}
    exec(compile(code,str(review/'review_movement.py'),'exec'),context)
    guard=(review/'review_guard_boundary.py').read_text()
    guard=replace_once(guard,"P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-movement-codec-candidate-20261014');MAX=(1<<32)-1",f'P=Path({str(out)!r});C=Path({str(repo)!r});MAX=(1<<32)-1')
    guard=replace_once(guard,"p=C/'artifacts/debug-decoded.json.arithmetic.json'",f'p=Path({str(actual/"debug-decoded.json.arithmetic.json")!r})')
    guard=replace_once(guard,"(C/'artifacts/release-decoded.json.arithmetic.json')",f'Path({str(actual/"release-decoded.json.arithmetic.json")!r})')
    exec(compile(guard,str(review/'review_guard_boundary.py'),'exec'),{'__file__':str(review/'review_guard_boundary.py'),'__name__':'portable_guard_boundary'})
    selftest=(review/'selftest_comparison.py').read_text()
    selftest=replace_once(selftest,"P=Path(__file__).parent;v=runpy.run_path(str(P/'review_movement.py'));base=v['expected'];compare=v['compare'];rows=[]",f"P=Path({str(out)!r});v=INDEPENDENT_REVIEW_CONTEXT;base=v['expected'];compare=v['compare'];rows=[]")
    exec(compile(selftest,str(review/'selftest_comparison.py'),'exec'),{'__file__':str(review/'selftest_comparison.py'),'__name__':'portable_comparator_selftest','INDEPENDENT_REVIEW_CONTEXT':context})
    static=(doc/'verification/original_verify_contract.py').read_text()
    static=replace_once(static,'P=Path(__file__).resolve().parent',f'P=Path({str(doc)!r})')
    staticout=out/'source-contract';staticout.mkdir(exist_ok=True)
    for name in ['SYNTHETIC_LE_GOLDENS.json','VERIFICATION.json']:
        static=replace_once(static,f"(P/'{name}')",f'Path({str(staticout/name)!r})')
    exec(compile(static,str(doc/'verification/original_verify_contract.py'),'exec'),{'__file__':str(doc/'verification/original_verify_contract.py'),'__name__':'portable_source_contract'})
    result={name:json.loads((out/name).read_text())for name in ['REVIEW_RESULT.json','GUARD_BOUNDARY_REVIEW.json','COMPARATOR_SELFTEST.json']}
    if not all(r['pass'] for r in result.values()):raise AssertionError('Independent review failed')
    return result

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--repo',required=True,type=Path);p.add_argument('--actual',required=True,type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();run(a.repo.resolve(),a.actual.resolve(),a.output.resolve())
