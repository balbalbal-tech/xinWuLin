#!/usr/bin/env python3
"""Independent old-API replay proof against original frozen source oracles."""
import pathlib,json,gzip,hashlib,base64
R=pathlib.Path(__file__).resolve().parent.parent;P=pathlib.Path(__file__).resolve().parent;L=R/'gs-inplace-callers-candidate-20261013/local-build/logs'
def sha(b):return hashlib.sha256(b).hexdigest()
def load(p):return json.loads(gzip.decompress(p.read_bytes()) if p.suffix=='.gz' else p.read_bytes())
def fixtures(n,name):
 p=R/f'gs-slot{n}-readiness-20261013/oracle'/name;p=p if p.exists() else p.with_suffix(p.suffix+'.gz');return load(p)['scenarios']
summary=[]
for n in range(1,7):
 p=L/f'legacy-slot{n}.actual.json.gz';a=load(p);old=load(R/f'gs-slot{n}-caller-core-candidate-20261013/logs/actual-slot{n}-results.json')
 assert a==old,('old accepted observations differ',n)
 calls=reads=0
 def check(e,t):
  global calls,reads
  ex=e['expected'];assert t['id']==e['id'] and t['result']=='PASS';calls+=1;reads+=len(ex['observable_reads'])
  if n==2:
   assert {k:t[k] for k in ('observable_reads','final_state','consumed')}=={k:ex[k] for k in ('observable_reads','final_state','consumed')}
  elif n==3:
   events=[]
   for event in ex['observable_reads']:
    x=dict(event);x['state_before_checker_sha256']=x.pop('state_before')['checker_sha256']
    if 'state_after_injected_mutation' in x:x['state_after_injected_mutation_checker_sha256']=x.pop('state_after_injected_mutation')['checker_sha256']
    events.append(x)
   final=dict(ex['final_state']);final.pop('checker_hex');assert t['observable_reads']==events and t['final_state']==final and t['consumed']==ex['consumed']
  else:
   assert t['observable_read_count']==len(ex['observable_reads'])
   s=json.dumps(ex['observable_reads'],separators=(',',':'),sort_keys=n==6,ensure_ascii=n!=6).encode()
   assert t['observable_reads_sha256']==sha(s),(n,e['id'])
   assert t['final_checker_sha256']==ex['final_state']['checker_sha256'] and t['final_count']==ex['final_state']['count'] and t['consumed']==ex['consumed']
 if n==1:
  rows={x['name']:x for x in a['results'] if 'actual_observable_reads' in x};fs=fixtures(n,'source_scenarios.json');assert len(rows)==len(fs)==185
  for e in fs:
   t=rows[e['id']];ex=e['expected'];assert t['actual_final_checker_hex']==ex['final_state']['checker_hex'];assert t['actual_final_sha256']==ex['final_state']['checker_sha256'];assert t['actual_consumed']==ex['consumed']
   assert len(t['actual_observable_reads'])==len(ex['observable_reads']);calls+=1
   for ar,er in zip(t['actual_observable_reads'],ex['observable_reads']):
    for ak,ek in [('Port','port'),('Index','index'),('Ordinal','ordinal'),('Raw32','raw32_hex'),('Raw64','raw64_hex'),('Value','value'),('Present','present')]:assert ar[ak]==er.get(ek)
    assert base64.b64decode(ar['Before'],validate=True).hex()==er['state_before']['checker_hex']
    if 'state_after_injected_mutation' in er:assert base64.b64decode(ar['AfterMutation'],validate=True).hex()==er['state_after_injected_mutation']['checker_hex']
    else:assert ar['AfterMutation'] is None
    reads+=1
 elif n==5:
  o=R/'gs-slot5-readiness-20261013/oracle';fs=[json.loads(x) for x in (o/'fixtures.jsonl').read_text().splitlines()];links=[json.loads(x) for x in (o/'linked_fixtures.jsonl').read_text().splitlines()]
  def check5(ex,t,id):
   global calls,reads
   assert t['id']==id and t['result']=='PASS';assert t['state_sha256']==ex['state_sha256'] and t['count']==ex['count'] and t['source_count']==len(ex['sources'])
   ev=[{k:x[k] for k in ('source','ordinal','bits','value','state_before_sha256','arguments')} for x in ex['sources']]
   assert t['trace_sha256']==sha(json.dumps(ev,separators=(',',':')).encode());calls+=1;reads+=len(ev)
  assert len(fs)==len(a['actual_cases'])==309
  for e,t in zip(fs,a['actual_cases']):check5(e['expected'],t,e['case']['id'])
  assert len(links)==len(a['linked_results'])==9
  for e,t in zip(links,a['linked_results']):
   assert e['id']==t['id'] and len(e['calls'])==len(t['calls'])
   for i,(ec,tc) in enumerate(zip(e['calls'],t['calls']),1):check5(ec['expected'],tc,e['id']+'/call'+str(i))
 else:
  fs=fixtures(n,'source_scenarios.json');links=fixtures(n,'linked_scenarios.json');assert len(fs)==len(a['scenarios']);assert len(links)==len(a['linked_scenarios'])
  for e,t in zip(fs,a['scenarios']):check(e,t)
  for e,t in zip(links,a['linked_scenarios']):
   assert e['id']==t['id'];check(e['first'],t['first']);check(e['second'],t['second'])
  if n in (4,6):
   chains=fixtures(n,'chained_scenarios.json');resets=fixtures(n,'reset_scenarios.json');assert len(chains)==len(a['chained_scenarios']);assert len(resets)==len(a['reset_scenarios'])
   for e,t in zip(chains,a['chained_scenarios']):
    assert e['id']==t['id'] and len(e['calls'])==len(t['calls'])
    for ec,tc in zip(e['calls'],t['calls']):check(ec,tc)
   for e,t in zip(resets,a['reset_scenarios']):
    assert e['id']==t['id'];check(e['first'],t['first']);check(e['second'],t['second']);assert t['actual_reset_checker_sha256']==e['between_calls']['expected_state']['checker_sha256']
 summary.append(dict(slot=n,actual_sha256=sha(p.read_bytes()),actual_raw_sha256=sha(gzip.decompress(p.read_bytes())),source_calls=calls,raw_reads=reads,full_result_matches_previous_independently_accepted_actual=True))
result=dict(result='PASS',source_calls=sum(x['source_calls'] for x in summary),raw_reads=sum(x['raw_reads'] for x in summary),slots=summary,note='Legacy actual DTOs are unchanged. Slots1/2 retain full event states; slots3..6 compact hashes recomputed from complete frozen expected read events. All six complete reports also structurally equal previous independently accepted originals. New inplace full-view observations are checked separately.')
(P/'LEGACY_API_REVIEW.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
