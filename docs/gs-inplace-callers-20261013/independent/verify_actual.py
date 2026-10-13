#!/usr/bin/env python3
"""Stream-compare independent full-view/raw-event expectations with real caller output."""
import argparse,gzip,hashlib,itertools,json,pathlib,sys
P=pathlib.Path(__file__).resolve().parent

def digest(p,raw=False):
 h=hashlib.sha256();n=0
 with (gzip.open(p,'rb') if raw else open(p,'rb')) as f:
  while b:=f.read(1024*1024):h.update(b);n+=len(b)
 return n,h.hexdigest()
def difference(a,b,path=''):
 if type(a)!=type(b):return path+': types differ'
 if isinstance(a,dict):
  if set(a)!=set(b):return path+': keys differ '+str((sorted(a),sorted(b)))
  for k in a:
   if x:=difference(a[k],b[k],path+'.'+k):return x
 elif isinstance(a,list):
  if len(a)!=len(b):return path+': lengths '+str((len(a),len(b)))
  for i,(x,y) in enumerate(zip(a,b)):
   if z:=difference(x,y,path+f'[{i}]'):return z
 elif a!=b:
  if isinstance(a,str) and len(a)>100 and len(b)==len(a):
   i=next(i for i,(x,y) in enumerate(zip(a,b)) if x!=y);return path+f': hex offset {i//2:#x}, expected {a[max(0,i-10):i+20]}, actual {b[max(0,i-10):i+20]}'
  return path+': '+repr((a,b))[:250]
 return None

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--suite',choices=['source','new_guards'],required=True);ap.add_argument('--actual',type=pathlib.Path,required=True);ap.add_argument('--output',type=pathlib.Path);args=ap.parse_args()
 outpath=args.output or P/(args.suite.upper()+'_ACTUAL_REVIEW.json')
 try:
  frozen=json.loads((P/'FREEZE.json').read_text());entries={x['path']:x for x in frozen['files']}
  for name in [args.suite+'.inputs.jsonl.gz',args.suite+'.expected.jsonl.gz']:
   p=P/name;want=entries[name];assert digest(p)==(want['bytes'],want['sha256']),name+' compressed identity'
   assert digest(p,True)==(want['raw_bytes'],want['raw_sha256']),name+' raw identity'
   assert p.read_bytes()[4:8]==bytes(4),'gzip mtime must be zero'
  actualhash=digest(args.actual);actualraw=digest(args.actual,True)
  cases=steps=reads=observed_bytes=0;faults=guards=0;errors=[];ids=set()
  with gzip.open(P/(args.suite+'.inputs.jsonl.gz'),'rt') as inf,gzip.open(P/(args.suite+'.expected.jsonl.gz'),'rt') as exf,gzip.open(args.actual,'rt') as af:
   for lines in itertools.zip_longest(inf,exf,af):
    assert all(x is not None for x in lines),'row count mismatch'
    inp,exp,act=map(json.loads,lines);assert inp['id']==exp['id'];assert inp['id'] not in ids;ids.add(inp['id'])
    assert len(inp['steps'])==len(exp['steps']);assert inp['before']==exp['steps'][0]['before']
    for call,e in zip(inp['steps'],exp['steps']):
     assert call['op']==e['op'];assert call.get('reads',[])==[{k:v for k,v in t.items() if k!='before'} for t in e['events']]
     steps+=1;reads+=len(e['events']);observed_bytes+=(len(e['before'])+len(e['after'])+sum(len(t['before']) for t in e['events']))//2
     faults+=e['exit']=='read_fault';guards+=e['exit']=='guard'
    assert exp['after']==exp['steps'][-1]['after']
    for x,y in zip(exp['steps'],exp['steps'][1:]):assert x['after']==y['before']
    if diff:=difference(exp,act):
     if len(errors)<20:errors.append(dict(id=inp['id'],difference=diff))
    cases+=1
  assert cases==entries[args.suite+'.inputs.jsonl.gz']['rows'];assert cases>0
  out=dict(result='FAIL' if errors else 'PASS',suite=args.suite,cases=cases,steps=steps,raw_reads=reads,full_snapshot_bytes_compared=observed_bytes,read_faults=faults,new_guards=guards,actual=dict(path=str(args.actual),bytes=actualhash[0],sha256=actualhash[1],raw_bytes=actualraw[0],raw_sha256=actualraw[1]),freeze_sha256=digest(P/'FREEZE.json')[1],mismatches=errors);rc=bool(errors)
 except Exception as e:out=dict(result='FAIL',suite=args.suite,error=repr(e));rc=1
 outpath.write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2));return int(rc)
if __name__=='__main__':sys.exit(main())
