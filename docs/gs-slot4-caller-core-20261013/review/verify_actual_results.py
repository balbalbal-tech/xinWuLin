#!/usr/bin/env python3
"""Independent readonly recheck of slot4 candidate actual observations.
No SDK, candidate execution, original ELF execution, production mutation or upload.
"""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent;ORACLE=ROOT/'oracle'
PIN='8f1bc0256c6a9c777b3fd55915e87f21118e2b444615f547dad97a59c8817504'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def load(p):return json.loads(p.read_text())
def check(actual,case):
    exp=case['expected'];events=exp['observable_reads']
    assert actual['id']==case['id'] and actual['result']=='PASS'
    assert actual['observable_read_count']==len(events),case['id']
    # Exact emitted JSON key order is fixed by actual test recorder's construction.
    expected_events_sha=hashlib.sha256(json.dumps(events,separators=(',',':'),ensure_ascii=True).encode()).hexdigest()
    assert actual['observable_reads_sha256']==expected_events_sha,case['id']
    assert actual['final_checker_sha256']==exp['final_state']['checker_sha256'],case['id']
    assert actual['final_count']==exp['final_state']['count'] and actual['consumed']==exp['consumed'],case['id']
def main():
    global ORACLE
    p=argparse.ArgumentParser();p.add_argument('--candidate',type=Path,default=ROOT.parent/'gs-slot4-caller-core-candidate-20261013');p.add_argument('--oracle',type=Path,default=ORACLE);p.add_argument('--require-complete',action='store_true');a=p.parse_args();C=a.candidate;ORACLE=a.oracle
    manifest=ORACLE/'ORACLE_MANIFEST.json';assert sha(manifest)==PIN
    for item in load(manifest)['files']:
        f=ORACLE/item['path'];assert f.stat().st_size==item['bytes'] and sha(f)==item['sha256']
        copied=C/'overlay/docs/gs-slot4-caller-core-20261013/source/oracle'/item['path'];assert copied.read_bytes()==f.read_bytes()
    result=load(C/'logs/actual-slot4-results.json');assert result['result']=='PASS'
    singles=load(ORACLE/'source_scenarios.json')['scenarios'];links=load(ORACLE/'linked_scenarios.json')['scenarios'];chains=load(ORACLE/'chained_scenarios.json')['scenarios'];resets=load(ORACLE/'reset_scenarios.json')['scenarios']
    assert len(singles)==len(result['scenarios'])==355
    for x,y in zip(result['scenarios'],singles):check(x,y)
    assert len(links)==len(result['linked_scenarios'])==84
    for x,y in zip(result['linked_scenarios'],links):
        assert x['id']==y['id'] and x['result']=='PASS';check(x['first'],y['first']);check(x['second'],y['second'])
    assert len(chains)==len(result['chained_scenarios'])==2
    for x,y in zip(result['chained_scenarios'],chains):
        assert x['id']==y['id'] and x['result']=='PASS' and len(x['calls'])==len(y['calls'])==3
        for xx,yy in zip(x['calls'],y['calls']):check(xx,yy)
    assert len(resets)==len(result['reset_scenarios'])==8
    for x,y in zip(result['reset_scenarios'],resets):
        assert x['id']==y['id'] and x['result']=='PASS';check(x['first'],y['first']);check(x['second'],y['second'])
        assert x['actual_reset_checker_sha256']==y['between_calls']['expected_state']['checker_sha256']
    assert result['new_guard_cases']==20 and result['assertions']==9355
    for name,value in result['oracle_file_sha256'].items():assert sha(ORACLE/name)==value
    negative=C/'logs/negative-test-results.json';negsummary=None
    if negative.is_file():
        n=load(negative);assert n['result']=='PASS' and n['semantic_mutations']==23 and n['missing_fixtures']==4 and n['empty_fixtures']==4 and n['all_mutants_compiled'] is True
        assert len(n['results'])==31
        for v in n['results']:
            assert v['test_exit']!=0
            if v['kind']=='compiled-semantic-mutation':assert v['build_exit']==0
        prod=C/'overlay/server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs';staged=C/'verification-tree/server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs'
        assert sha(prod)==sha(staged)==n['source_restored_sha256']
        assert sha(C/'verification-tree/server/GS/CacheReset/Recovered_CheckerDataReset.cs')==n['reset_restored_sha256']
        extra=C/'logs/order-negative-test-results.json'
        if extra.is_file():
            more=load(extra);assert more['result']=='PASS' and more['semantic_mutations']==2 and more['all_mutants_compiled'] is True
            assert [v['name'] for v in more['results']]==['true-composite-read-order-swap','true-tail-read-order-swap']
            assert all(v['build_exit']==0 and v['test_exit']!=0 for v in more['results'])
            assert more['source_restored_sha256']==sha(prod)
            negsummary=dict(semantic_mutations=25,including_true_two_sided_swaps=2,missing_fixtures=4,empty_fixtures=4,all_builds_succeeded=True,all_negative_runs_failed=True,sources_restored=True)
        elif a.require_complete:raise AssertionError('True two-sided order supplements not complete')
        else:negsummary=dict(original_semantic_mutations=23,order_supplement_pending=True)
        reuse=load(C/'overlay/docs/gs-slot4-caller-core-20261013/REUSE_IDENTITY.json')['files']
        for item in reuse:
            original=C.parent/item['source'];staging=C/item['staged']
            assert original.stat().st_size==staging.stat().st_size==item['bytes']
            assert sha(original)==sha(staging)==item['sha256']
        negsummary['unchanged_reuse_files']=len(reuse)
    elif a.require_complete:raise AssertionError('negative tests not yet complete')
    identities=[]
    for f in [C/'overlay/server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs',C/'overlay/tests/GsSlot4AttributeCaller/Program.cs',C/'overlay/tests/GsSlot4AttributeCaller/FrozenInputs.cs',C/'logs/actual-slot4-results.json']:
        identities.append(dict(path=str(f.relative_to(C)),bytes=f.stat().st_size,sha256=sha(f)))
    print(json.dumps(dict(result='PASS',scope='Readonly source/recording review and independent actual trace-hash, full-state-hash, count/consumption checks. No SDK or executable rerun by reviewer. Not Host integration.',preproduction_oracle_manifest_sha256=PIN,caller_invocations_verified=545,actual_reset_boundaries_verified=8,new_guard_cases=20,negative_test_summary=negsummary,reviewed_inputs=identities),indent=2))
if __name__=='__main__':main()
