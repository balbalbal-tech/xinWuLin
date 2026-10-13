#!/usr/bin/env python3
"""Portable wrapper for the unchanged source-first model and independent comparer.
Checks this package's frozen bytes, reruns its source model and verifies all actual
case fields plus real three-core composition. No external review directory needed.
"""
import argparse, gzip, hashlib, importlib.util, json, sys
from pathlib import Path
sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parent
def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path); module = importlib.util.module_from_spec(spec); spec.loader.exec_module(module); return module
prepare = load('packaged_fixture_loader', ROOT / 'prepare-fixtures.py')
p=argparse.ArgumentParser();p.add_argument('actual',type=Path);p.add_argument('--output',type=Path)
p.add_argument('--repository',type=Path,default=ROOT.parents[1]);a=p.parse_args()
repository=a.repository.resolve()
dependencies=json.loads((ROOT/'DEPENDENCIES.json').read_text())
for row in dependencies['files']:
    path=repository/row['path'];value=path.read_bytes()
    assert len(value)==row['bytes'] and hashlib.sha256(value).hexdigest()==row['sha256'], 'Formal prerequisite missing/changed: '+str(path)
values=prepare.verified_payloads()
reset_contract=json.loads(values['oracle/reset-source-contract.json'])
reset_source=json.loads((repository/'docs/gs-cache-reset-core-20261013/SOURCE_MAP.json').read_text())
assert all(reset_source[key] == value for key,value in reset_contract.items()), 'Reset oracle extraction differs from complete source map'
for row in reset_source['source_ranges']:
    original=bytes.fromhex(row['source_hex'])
    assert len(original)==row['size'] and hashlib.sha256(original).hexdigest()==row['source_sha256'], 'Reset original-byte source range changed'
# Validate the frozen model bytes before importing/executing that model.
model = load('packaged_source_model', ROOT / 'review/oracle/source_binding_model.py')
assert hashlib.sha256((ROOT/'review/verify_actual.py').read_bytes()).hexdigest() == '7e8927b9fa672a00745fb42eeef75237c52b4fc647a1a22aba974d80b0752e33', 'Independent comparer changed'
comparer = load('unchanged_independent_comparer', ROOT / 'review/verify_actual.py')
cases=json.loads(values['oracle/binding_cases.json']);expected=json.loads(values['oracle/binding_expected.json'])
assert [model.run(case) for case in cases] == expected, 'Packaged source model does not reproduce frozen expected'
legacy_path=repository/'docs/gs-slot7-caller-core-20261013/source/oracle/expected.json.gz'
legacy={row['id']:row['expected'] for row in json.loads(gzip.decompress(legacy_path.read_bytes()))['cases']}
for case,output in zip(cases[:219],expected[:219]):
    old=legacy[case['id'][7:]];begin=case['checkers'][0]['begin_token']
    for step,epoch in zip(output['steps'],old['epochs']):
        trace=[]
        for event in step['trace']:
            event=list(event)
            if event[0]=='read_vector_begin':event[1]=0
            elif event[0]=='read_vector_end':event[1]=(event[1]-begin)//132
            trace.append(event)
        assert trace==epoch['trace'] and step['packets']==epoch['packets'], 'Legacy source cross-check: '+case['id']
    assert output['steps'][-1]['overrides']==old['overrides_after'], 'Legacy override cross-check'
    arena=bytes.fromhex(output['steps'][-1]['checkers']['A']['arena_hex'])
    for i,row in enumerate(old['entries_after']):
        assert model.get(arena,132*i+128,4)==row['cache'] and arena[132*i:132*i+64].split(b'\0')[0]==model.cstr(row['left']) and arena[132*i+64:132*i+128].split(b'\0')[0]==model.cstr(row['right'])
raw=a.actual.read_bytes();raw=gzip.decompress(raw) if a.actual.suffix=='.gz' else raw
actual=json.loads(raw);failure=comparer.mismatch(expected,actual['cases'])
assert failure is None, failure
failure=comparer.mismatch(json.loads(values['oracle/composition_expected.json']),actual['composition'])
assert failure is None, failure
result={'result':'PASS','cases':len(cases),'steps':sum(len(c['steps']) for c in expected),'source_model_recomputed':True,
 'actual_full_fields_compared':True,'composition_compared':True,'actual_uncompressed_sha256':hashlib.sha256(raw).hexdigest(),
 'review_scratch_dependency':False,'original_frozen_hashes_preserved':True,'formal_prerequisite_files_verified':len(dependencies['files']),
 'legacy_source_cases_cross_checked':219,'reset_contract_reconciled_with_source_map':True}
if a.output:a.output.write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result,indent=2))
