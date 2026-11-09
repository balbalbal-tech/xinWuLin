import subprocess,json,hashlib,pathlib
c='d943c4d212e232150720ee5fe2d7991fe6e2e98c';base='docs/field-windup-feedback-20261109/'
def read(p):return subprocess.check_output(['git','show',c+':'+p])
r=json.loads(read(base+'results.json'));sources=[]
for p,h in r['productionSha256'].items():
 assert hashlib.sha256(read(p)).hexdigest()==h,p
 sources.append(dict(path=p,sha256=h))
for name,stage in r['stages'].items():
 assert json.loads(read(base+name+'.result.json'))==stage['guard'],name
summaries='\n'.join(s for stage in r['stages'].values() for s in stage['summary'])
for n in [947,4,5,14,41]:assert f'PASS {n} ' in summaries,n
layout=[json.loads(s) for s in r['stages']['label-concise.log']['summary'] if s.startswith('{') and 'measurements' in s][0]
assert layout['passed'] and len(layout['measurements'])==9 and all(x['complete'] and x['inside'] for x in layout['measurements'])
static=[json.loads(s) for s in r['stages']['static-wiring.log']['summary'] if s.startswith('{')][0];assert static['checks']==8
assert not r['rawLogsPublished'] and 'positive-damage feedback through TCP' in r['notRun']
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(dict(status='PASS',commit=c,scope='Fixed published Git blobs/guard summaries only; no tests rerun',counts_by_scope=[947,4,5,14,41,9,8],single_aggregate_run=False,sources=sources,notRun=r['notRun']),indent=2)+'\n');print('PASS production hashes, published guard records and scoped counts')
