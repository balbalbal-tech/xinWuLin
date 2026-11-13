#!/usr/bin/env python3
"""Read only published source/log consistency, not a test rerun."""
from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET
import narrow_guard
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
r=json.loads((R/'RECORDED.json').read_bytes())
assert r['status']=='PASSED_CONTROLLED_10_GROUPS'
assert len(r['compiled_sources'])==13 and len({x['path'] for x in r['compiled_sources']})==13
for x in r['compiled_sources']:
 p=R/x['path'];b=p.read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'],x['path']
project=ET.fromstring((R/'RejectionOwnerRegression.csproj').read_bytes())
assert sorted(x.attrib['Include'] for x in project.findall('./ItemGroup/Compile'))==sorted(x['path'] for x in r['compiled_sources'])
for x in r['logs']:
 p=R/x['path'];b=p.read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'],x['path']
assert (R/'actual/regression.stdout.log').read_text().splitlines()==r['expected_lines']
assert len(r['expected_lines'])==11 and sum(x.startswith('CHECK ') for x in r['expected_lines'])==10
assert (R/'actual/compile.stderr.log').stat().st_size==(R/'actual/regression.stderr.log').stat().st_size==0
assert (R/'actual/compile.stdout.log').stat().st_size==129
c=json.loads((R/'PATCH.json').read_bytes())
assert (R/'fixtures/BeforeRejectDispatch.cs').read_text().count(c['before_prefix'])==1
assert (R/'fixtures/CandidateRejectDispatch.cs').read_text().count(c['candidate_prefix'])==1
assert c['candidate_prefix']==c['before_prefix'].replace(c['old_line'],c['new_line'],1)
assert all(x['exit_code']==0 and x['process_group_closed'] for x in r['stages'])
assert r['protected_inputs_unchanged'] and r['pinned_input_count']==444
assert r['old_fullclient_89156']=='UNKNOWN_AFTER_ENVIRONMENT_LOSS'
assert not r['full_Main_executed'] and not r['catalog_integration_tested']
for name in ['RECORDED.json','PATCH.json','README.md']:
 text=(R/name).read_text();assert ('/'+'workspace'+'/') not in text and ('/'+'home'+'/'+'agent'+'/') not in text
print(json.dumps({'status':'PUBLISHED_EVIDENCE_CONSISTENT_NOT_RERUN','sources':13,'recorded_groups':10,'guard_models':narrow_guard.selftest(),'scope':'literal prefixes + real State/navigation; doubles remain explicit'},sort_keys=True))
