#!/usr/bin/env python3
"""Read-only exact payload/acceptance verifier. No GS execution or SDK invocation."""
from pathlib import Path
import argparse,gzip,hashlib,json,subprocess
D=Path(__file__).resolve().parent;O=D.parents[1]
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repository-root',type=Path);p.add_argument('--elf',type=Path);p.add_argument('--allow-pending-sdk',action='store_true');a=p.parse_args()
transport=json.loads((D/'TRANSPORT_VERIFICATION.json').read_text())
assert transport['python_checks']=='PASS'
assert a.allow_pending_sdk or transport['sdk_revalidation']=='PASS', 'Repacked candidate SDK/portable revalidation is pending'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
if transport['sdk_revalidation']=='PASS':
 assert transport['result']=='PASS' and transport['sdk_version']=='8.0.425'
 assert (transport['caller_invocations'],transport['raw_reads'],transport['caller_assertions'])==(1115,57587,348237)
 assert (transport['same_repository_portable_builds'],transport['offline_assets'],transport['packages'])==(5,10,0)
 assert transport['package_sources']=={} and transport['warnings']==transport['errors']==0
 assert (transport['compiled_semantic_mutants'],transport['original_bad_fixture_cases'],transport['additional_transport_fail_closed_cases'])==(56,6,16)
 for r in transport['evidence']:
  f=D/r['path'];assert f.stat().st_size==r['bytes'] and sha(f)==r['sha256'],r['path']
 for r in transport['unchanged_production_test_project_files']:
  f=O/r['path'];assert f.stat().st_size==r['bytes'] and sha(f)==r['sha256'],r['path']
 r=transport['actual_result_transport'];b=(D/r['file']).read_bytes();raw=gzip.decompress(b)
 assert len(b)==r['gzip_bytes'] and hashlib.sha256(b).hexdigest()==r['gzip_sha256']
 assert len(raw)==r['decoded_bytes'] and hashlib.sha256(raw).hexdigest()==r['decoded_sha256']
 fresh=json.loads(raw);assert fresh['result']=='PASS' and (fresh['caller_invocations'],fresh['source_reads'],fresh['assertions'])==(1115,57587,348237)
 freshneg=json.loads((D/'evidence/repacked-negative-test-results.json').read_text());assert freshneg['result']=='PASS' and freshneg['all_mutants_compiled'] and freshneg['semantic_mutations']==56
 assert len(freshneg['results'])==62 and all(r.get('build_exit',0)==0 and r['test_exit']!=0 for r in freshneg['results'])
manifest=D/'PAYLOAD_MANIFEST.json';m=json.loads(manifest.read_text())
actual={p.relative_to(O).as_posix() for p in O.rglob('*') if p.is_file() and p != manifest and '__pycache__' not in p.parts}
assert actual=={r['path'] for r in m['files']},'exact payload path set'
for r in m['files']:
 f=O/r['path'];assert f.stat().st_size==r['bytes'] and sha(f)==r['sha256'],r['path']
v=json.loads((D/'VERIFICATION_RESULT.json').read_text());assert v['result']=='PASS' and v['sdk_version']=='8.0.425'
assert v['fixture_caller_invocations']==1115 and v['actual_raw_port_reads']==57587 and v['caller_assertions']==348237
assert v['offline_asset_files']==10 and v['packages']==0 and v['sources']=={}
assert v['compiled_semantic_mutations_rejected']>=50 and v['missing_fixture_rejections']==v['empty_fixture_rejections']==v['truncated_fixture_rejections']==2
n=json.loads((D/'evidence/negative-test-results.json').read_text());assert n['result']=='PASS' and n['all_mutants_compiled']
assert all(r.get('build_exit',0)==0 and r['test_exit']!=0 for r in n['results'])
for row in json.loads((D/'TESTED_INPUT_IDENTITY.json').read_text())['files']:
 f=O/row['path'];assert f.stat().st_size==row['bytes'] and sha(f)==row['sha256']
if a.repository_root:
 for row in json.loads((D/'REUSE_IDENTITY.json').read_text())['files']:
  f=a.repository_root/row['repository_path'];assert f.stat().st_size==row['bytes'] and sha(f)==row['sha256'],str(f)
q=subprocess.run(['python3',str(D/'verify_oracle.py')],text=True,capture_output=True);assert q.returncode==0,q.stderr
if a.elf:
 q=subprocess.run(['python3',str(D/'source/verify_static.py'),'--elf',str(a.elf)],text=True,capture_output=True);assert q.returncode==0,q.stderr
print(json.dumps({'result':'PASS' if transport['sdk_revalidation']=='PASS' else 'PACKAGING_CHECKS_PASS_SDK_PENDING','payload_files':len(m['files'])+1,'fixture_caller_invocations':1115,'complete_checker_bytes':448,'actual_raw_port_reads':57587,'compiled_mutations_rejected':n['semantic_mutations'],'original_gs_executed_or_emulated':False},indent=2))
