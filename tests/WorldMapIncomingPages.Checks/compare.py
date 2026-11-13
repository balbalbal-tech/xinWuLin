"""Strict recorded-output reader; expected matrices are assertions, not observations."""
from pathlib import Path
import json,copy,sys
S=Path(__file__).resolve().parent
def same(a,b):
 assert type(a)is type(b),'JSON type'
 if isinstance(a,dict):
  assert a.keys()==b.keys(),'keys'
  for k in a:same(a[k],b[k])
 elif isinstance(a,list):
  assert len(a)==len(b),'count'
  for x,y in zip(a,b):same(x,y)
 else:assert a==b,'value'
def no_duplicates(pairs):
 d={}
 for k,v in pairs:assert k not in d,'duplicate key';d[k]=v
 return d
def expected(group):return json.loads((S/'fixture'/group/'EXPECTED.json').read_text())
def compare(group,rows):
 same(rows,expected(group))
 return dict(status='EXPECTED_MATRIX_MATCH',group=group,rows=len(rows),legacy_Describe_assertions=29 if group=='pure'else 0,full_View_or_native=False)
def read(group,path):
 b=Path(path).read_bytes();assert b.endswith(b'\n')and b'\r'not in b
 lines=b.decode().splitlines()
 if group=='pure':assert len(lines)==17 and lines.pop(0)=='PASS 29 assertions'
 else:assert group=='controlled'and len(lines)==33
 return [json.loads(line,object_pairs_hook=no_duplicates)for line in lines]
def models():
 result={}
 for group in ['pure','controlled']:
  good=expected(group);compare(group,good);n=0
  def reject(bad):
   nonlocal n
   try:compare(group,bad)
   except AssertionError:n+=1;return
   raise AssertionError('bad matrix accepted')
  reject(good[:-1]);reject(good+[good[0]]);reject(list(reversed(good)))
  fields={'Keys':['k5'],'Total':8,'Available':[],'Text':'wrong','ReadOnlyEntries':1}if group=='pure'else{'TextSha256':'0'*64,'StateUnchanged':False,'OldTextUnchanged':False,'NextDisabled':1,'Lines':0,'QueuedFlag':True}
  for key,value in fields.items():
   bad=copy.deepcopy(good);bad[0][key]=value;reject(bad)
  try:no_duplicates([('a',1),('a',2)])
  except AssertionError:n+=1
  else:raise AssertionError('duplicate accepted')
  result[group]=n
 return dict(synthetic_negative_models=result,CSharp_executed=False)
if __name__=='__main__':
 if sys.argv[1:]==['--models']:r=models()
 else:
  assert len(sys.argv)==3 and sys.argv[1]in ['pure','controlled'];r=compare(sys.argv[1],read(sys.argv[1],sys.argv[2]))
 print(json.dumps(r,ensure_ascii=False,indent=2))
