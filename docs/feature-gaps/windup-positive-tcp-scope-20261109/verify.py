import subprocess,json,hashlib,pathlib
c='c878427aec185fb908e21c7e3956e9b82b001cc9';base='docs/field-windup-feedback-20261109/'
def read(p):return subprocess.check_output(['git','show',c+':'+p])
r=json.loads(read(base+'positive-results.json'));assert r['productionChanged'] is False
for p,h in r['sourceSha256'].items():assert hashlib.sha256(read(p)).hexdigest()==h,p
for n,s in r['stages'].items():assert json.loads(read(base+n+'.result.json'))==s['guard'],n
s=r['stages']['positive-tcp-owned-config.log'];assert s['guard']['exit']==0 and s['guard']['bounded_failure'] is None
assert any(isinstance(x,str) and x.startswith('PASS 64 ') for x in s['evidence'])
rows=[x for x in s['evidence'] if isinstance(x,dict) and x.get('kind')=='positive_tcp_receipt'];assert len(rows)==6
for enabled in [True,False]:
 a=[x for x in rows if x['negotiated']==enabled];assert [x['hp'] for x in a]==[75,50,25]
 if enabled:assert [x['feedback']['Outcome'] if x['feedback'] else None for x in a]==[None,'Interrupted','Protected']
 else:assert all(x['feedback'] is None for x in a)
changed=subprocess.check_output(['git','diff-tree','--no-commit-id','--name-only','-r',c],text=True).splitlines();assert all(p.startswith(('docs/','tests/')) for p in changed)
out=dict(status='PASS',commit=c,scope='Published source hashes, guard records and 64-check TCP summary only; no rerun',productionChanged=False,receipts=rows,remaining=['full Client/Main','animation synchronization','TLS','old server process','PowerShell execution'])
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(out,indent=2)+'\n');print('PASS fixed sources, 64-check stage and both three-hit TCP receipt sequences')
