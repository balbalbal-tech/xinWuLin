#!/usr/bin/env python3
"""Read-only independent compact actual comparison; no SDK or ELF execution."""
import argparse,gzip,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parent
BASE=ROOT.parent
ORACLE=BASE/'source/oracle'
def hash_(raw):return hashlib.sha256(raw).hexdigest()
def data(name):return json.loads(gzip.decompress((ORACLE/name).read_bytes()))['scenarios']
def event_digest(events):return hash_(json.dumps(events,sort_keys=True,separators=(',',':'),ensure_ascii=False).encode())
def main():
    global ORACLE
    p=argparse.ArgumentParser();p.add_argument('--actual',type=Path,default=BASE/'evidence/actual-slot6-results.json');p.add_argument('--oracle',type=Path,default=ORACLE);args=p.parse_args();ORACLE=args.oracle
    frozen=json.loads((ORACLE/'ORACLE_MANIFEST.json').read_text())
    for row in frozen['files']:
        raw=(ORACLE/row['path']).read_bytes();assert len(raw)==row['bytes'] and hash_(raw)==row['sha256']
        if row['path'].endswith('.gz'):
            dec=gzip.decompress(raw);assert len(dec)==row['uncompressed_bytes'] and hash_(dec)==row['uncompressed_sha256']
    a=json.loads(args.actual.read_text());assert a['result']=='PASS'
    assert (a['source_scenarios'],a['linked_two_call_scenarios'],a['chained_four_call_scenarios'],a['reset_two_call_scenarios'])==(260,67,1,8)
    assert set(a['oracle_file_sha256'])=={'source_scenarios.json.gz','linked_scenarios.json.gz','chained_scenarios.json.gz','reset_scenarios.json.gz'}
    cases=0
    def check(source,actual):
        nonlocal cases
        cases+=1;exp=source['expected'];assert actual['id']==source['id'] and actual['result']=='PASS'
        assert actual['observable_read_count']==len(exp['observable_reads'])
        assert actual['observable_reads_sha256']==event_digest(exp['observable_reads']),source['id']
        assert actual['final_checker_sha256']==exp['final_state']['checker_sha256']
        assert actual['final_count']==exp['final_state']['count'] and actual['consumed']==exp['consumed']
    src=data('source_scenarios.json.gz');assert len(src)==len(a['scenarios'])==260
    probes=sum(s['source_equivalence_scope']=='synthetic_order_probe_outside_normal_alias_domain' for s in src);assert probes==18
    for s,t in zip(src,a['scenarios']):check(s,t)
    linked=data('linked_scenarios.json.gz');assert len(linked)==len(a['linked_scenarios'])==67
    for s,t in zip(linked,a['linked_scenarios']):
        assert s['id']==t['id'] and t['result']=='PASS';check(s['first'],t['first']);check(s['second'],t['second'])
    chains=data('chained_scenarios.json.gz');assert len(chains)==len(a['chained_scenarios'])==1
    for s,t in zip(chains,a['chained_scenarios']):
        assert s['id']==t['id'] and t['result']=='PASS' and len(s['calls'])==len(t['calls'])==4
        for sc,tc in zip(s['calls'],t['calls']):check(sc,tc)
    resets=data('reset_scenarios.json.gz');assert len(resets)==len(a['reset_scenarios'])==8
    for s,t in zip(resets,a['reset_scenarios']):
        assert s['id']==t['id'] and t['result']=='PASS';check(s['first'],t['first']);check(s['second'],t['second'])
        assert t['actual_reset_checker_sha256']==s['between_calls']['expected_state']['checker_sha256']
    assert cases==414
    assert a['new_guard_cases']==20
    for name,digest in a['oracle_file_sha256'].items():assert hash_((ORACLE/name).read_bytes())==digest
    print(json.dumps(dict(result='PASS',scope='Independent rehash of complete frozen expected read events against actual compact evidence; reviewed runner performs full structural actual comparisons before hashing',caller_invocations=cases,source_normal_caller_invocations=cases-probes,synthetic_order_probe_invocations=probes,new_guard_cases=a['new_guard_cases'],actual_path=str(args.actual),actual_sha256=hash_(args.actual.read_bytes()),oracle_manifest_sha256=hash_((ORACLE/'ORACLE_MANIFEST.json').read_bytes())),indent=2))
if __name__=='__main__':main()
