import subprocess,json,hashlib,pathlib
c='ff9cb58defe6715dafcc8ad3f86873bf86f8749c';base='docs/field-windup-hit-interrupt-20261109/'
def read(p):return subprocess.check_output(['git','show',c+':'+p])
r=json.loads(read(base+'results.json'));checks=[]
assert len(r['finalProductionSha256'])==6
for p,h in r['finalProductionSha256'].items():
 assert hashlib.sha256(read(p)).hexdigest()==h,p
 checks.append(dict(path=p,sha256=h))
for k,v in r.items():
 if isinstance(v,dict) and 'logSha256' in v:
  p=base+k+'.log.result.json';b=read(p);assert json.loads(b)==v['guard'],p
  checks.append(dict(path=p,sha256=hashlib.sha256(b).hexdigest(),raw_log_sha256_recorded_only=v['logSha256']))
for k,n in [('navigation-fixed',30),('remaining',294),('final-isolation',379),('final-binding',3)]:
 assert r[k]['guard']['exit']==0 and r[k]['guard']['bounded_failure'] is None
 assert any(f'PASS {n} ' in s for s in r[k]['passLines'])
p='server-business/Online/FieldAi/NewFieldProactiveConfiguration.cs';assert b'||health.HitInterruptEnabled)' in read(p)
p='scripts/Start-ConfiguredWorld.ps1';assert b"$timing.Value -cne 'NEW-source-policy-windup-current-contact-impact'" in read(p)
# Exact feature commit leaves checked-in launch scripts and configuration unchanged.
changed=subprocess.check_output(['git','diff-tree','--no-commit-id','--name-only','-r',c],text=True).splitlines()
assert not any(p.startswith(('config/','scripts/')) for p in changed)
assert subprocess.run(['git','merge-base','--is-ancestor',c,'b40e2c87871573553ad2340f415fc12a3b67d7a2']).returncode==1
out=dict(status='PASS',commit=c,scope='Fixed Git blobs and recorded stage evidence only; no tests rerun',stage_checks=[30,294,379,3],single_aggregate_run=False,sources=checks)
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(out,indent=2)+'\n');print('PASS six production hashes, published guard records, staged counts and launch/config isolation')
