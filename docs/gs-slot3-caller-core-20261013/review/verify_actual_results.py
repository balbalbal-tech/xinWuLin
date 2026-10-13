#!/usr/bin/env python3
"""Read-only independent result review. No SDK, production execution, or expected rewriting."""
import argparse
import hashlib
import json
from pathlib import Path

R=Path(__file__).resolve().parent
SOURCE=R.parent/'gs-slot3-readiness-20261013'
FROZEN_MANIFEST_SHA='44f3ef3f78908f03000be38e7933f967d89180f9d47091e15a95bff4058c7532'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def load(p):return json.loads(p.read_text())
def verify_manifest():
    m=SOURCE/'oracle/ORACLE_MANIFEST.json';assert sha(m)==FROZEN_MANIFEST_SHA
    for row in load(m)['files']:
        p=SOURCE/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)

def compact(expected):
    result=[]
    for event in expected['observable_reads']:
        e=dict(event);e['state_before_checker_sha256']=e.pop('state_before')['checker_sha256']
        if 'state_after_injected_mutation' in e:e['state_after_injected_mutation_checker_sha256']=e.pop('state_after_injected_mutation')['checker_sha256']
        result.append(e)
    final=dict(expected['final_state']);del final['checker_hex']
    return {'observable_reads':result,'final_state':final,'consumed':expected['consumed']}

def check_case(frozen,actual):
    assert actual['id']==frozen['id'] and actual['result']=='PASS'
    assert {k:v for k,v in actual.items() if k not in ('id','result')}==compact(frozen['expected']),frozen['id']

def main():
    global SOURCE
    a=argparse.ArgumentParser();a.add_argument('--actual',required=True,type=Path);a.add_argument('--candidate',required=True,type=Path);a.add_argument('--source',type=Path,help='Frozen readiness source directory; defaults to original workspace sibling');args=a.parse_args()
    if args.source is not None: SOURCE=args.source
    verify_manifest()
    fp=SOURCE/'oracle/source_scenarios.json';lp=SOURCE/'oracle/linked_scenarios.json'
    fx=load(fp)['scenarios'];ln=load(lp)['scenarios'];act=load(args.actual)
    assert act['result']=='PASS' and act['fixture_sha256']==sha(fp) and act['linked_fixture_sha256']==sha(lp)
    assert act['source_scenarios']==len(fx)==1713 and act['linked_two_call_scenarios']==len(ln)==74
    assert len(act['scenarios'])==len(fx) and len(act['linked_scenarios'])==len(ln)
    for f,c in zip(fx,act['scenarios']):check_case(f,c)
    for f,c in zip(ln,act['linked_scenarios']):
        assert c['id']==f['id'] and c['result']=='PASS'
        check_case(f['first'],c['first']);check_case(f['second'],c['second'])
    assert act['static_il_checks']==11 and act['exhaustive_word_cases']==196608
    # Verify byte-identical existing dependencies, not merely REUSE_IDENTITY claims.
    reuse=load(args.candidate/'overlay/docs/gs-slot3-caller-core-20261013/REUSE_IDENTITY.json')
    for row in reuse['dependencies']:
        p=args.candidate/'verification-tree'/row['path'];up=R.parent/row['source_candidate_path']
        assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256']==sha(up)
    mainfile='server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs'
    testfile='tests/GsSlot3AttributeCaller/Program.cs'
    identities=[]
    for rel in (mainfile,testfile):
        p=args.candidate/'overlay'/rel;q=args.candidate/'verification-tree'/rel
        assert sha(p)==sha(q);identities.append({'path':rel,'sha256':sha(p),'bytes':p.stat().st_size})
    print(json.dumps({'result':'PASS','scope':'Independent frozen fixture identity, actual port traces/state hashes/final cache/pairs/count, linked results and actual dependency/source identity. Runtime executions are candidate-owned; this reviewer used no SDK. No native-internal trace claims.',
      'frozen_manifest_sha256':FROZEN_MANIFEST_SHA,'actual_results_sha256':sha(args.actual),
      'source_scenarios':len(fx),'linked_scenarios':len(ln),'matched_actual_calls':len(fx)+2*len(ln),
      'new_guard_cases':act['new_guard_cases'],'managed_il_checks':act['static_il_checks'],
      'candidate_reported_exhaustive_word_cases':act['exhaustive_word_cases'],
      'identity_files':identities,'unchanged_dependency_files':len(reuse['dependencies'])},indent=2))

if __name__=='__main__':main()
