"""Strict reader for the two real managed JSONL outputs; models do not execute C#."""
from pathlib import Path
import copy,json,sys
HERE=Path(__file__).resolve().parent
def expected(mode):return json.loads((HERE/('EXPECTED-'+mode+'.json')).read_text())
def compare(baseline,candidate):
 assert type(baseline)is list and type(candidate)is list
 assert baseline==expected('baseline'),'baseline matrix differs'
 assert candidate==expected('candidate'),'candidate matrix differs'
 changed=[a['Case'] for a,b in zip(baseline,candidate) if a!=b]
 return {'status':'EXACT_EXPECTED_MATCH','cases_each':len(baseline),'changed_cases':changed,'scope':'pure Catalog and destination filter only; no View, Main, Godot or network'}
def reject_duplicates(pairs):
 result={}
 for k,v in pairs:
  assert k not in result,'duplicate JSON key'
  result[k]=v
 return result
def read(p):
 b=Path(p).read_bytes()
 assert b.endswith(b'\n') and b.count(b'\n')==25 and b'\r' not in b
 return [json.loads(x,object_pairs_hook=reject_duplicates) for x in b.decode().splitlines()]
def models():
 b=expected('baseline');c=expected('candidate');compare(b,c);n=0
 def reject(bb,cc):
  nonlocal n
  try:compare(bb,cc)
  except AssertionError:n+=1;return
  raise AssertionError('mutated matrix accepted')
 reject(b[:-1],c);reject(b,c+[c[0]]);reject(b,list(reversed(c)))
 for field,value in [('VisibleKeys',['a']),('AvailableKeys',['a','b']),('DirectoryIds',[25,125]),('StateUnchanged',False),('SameRecords',False),('TotalRecords',0),('Query','wrong'),('Case','wrong')]:
  mutated=copy.deepcopy(c);mutated[6][field]=value;reject(b,mutated)
 mutated=copy.deepcopy(b);mutated[6]['VisibleKeys']=['a','b'];reject(mutated,c)
 try:reject_duplicates([('x',1),('x',2)])
 except AssertionError:n+=1
 else:raise AssertionError('duplicate keys accepted')
 return {'synthetic_negative_models':n,'new_CSharp_execution':False}
if __name__=='__main__':
 if sys.argv[1:]==['--models']:print(json.dumps(models(),indent=2))
 else:
  assert len(sys.argv)==3
  print(json.dumps(compare(read(sys.argv[1]),read(sys.argv[2])),ensure_ascii=False,indent=2))
