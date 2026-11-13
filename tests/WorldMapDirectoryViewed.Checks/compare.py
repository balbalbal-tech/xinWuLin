"""Strict before/candidate complete matrices; never launches runtime."""
from pathlib import Path
import json,copy,sys
S=Path(__file__).resolve().parent
def same(a,b):
 assert type(a)is type(b)
 if isinstance(a,dict):
  assert a.keys()==b.keys()
  for k in a:same(a[k],b[k])
 elif isinstance(a,list):
  assert len(a)==len(b)
  for x,y in zip(a,b):same(x,y)
 else:assert a==b
def no_dupes(pairs):
 d={}
 for k,v in pairs:assert k not in d;d[k]=v
 return d
def read(path):
 b=Path(path).read_bytes();assert b.endswith(b'\n')and b'\r'not in b
 lines=b.decode().splitlines();assert len(lines)==28
 return [json.loads(x,object_pairs_hook=no_dupes)for x in lines]
def expected(group):return json.loads((S/('EXPECTED-'+group+'.json')).read_text())
def compare(before,after):
 same(before,expected('baseline'));same(after,expected('candidate'))
 changes=[]
 for a,b in zip(before,after):
  x=copy.deepcopy(b)
  for i,(old,new)in enumerate(zip(a['Rows'],b['Rows'])):
   if old['Text']!=new['Text']:changes.append(dict(case=a['Case'],map=old['Id'],before=old['Text'],after=new['Text']));x['Rows'][i]['Text']=old['Text']
  same(a,x)
 assert len(changes)==13
 return dict(status='EXACT_EXPECTED_MATRICES_MATCH',rows_each=28,changed_texts=changes,only_changed_field='Rows.Text',controlled_methods_not_full_View=True,native=False)
def models():
 b=expected('baseline');a=expected('candidate');compare(b,a);bad=[]
 bad.append(a[:-1]);bad.append(list(reversed(a)))
 for row,key,value in [(2,'Selected',9),(4,'Selected',8),(13,'Open',True),(14,'Detail',True),(22,'ContextCaptures',9)]:
  x=copy.deepcopy(a);x[row][key]=value;bad.append(x)
 for row,key,value in [(1,'Text','[正在查看] Current  [25]'),(21,'Disabled',False),(2,'TooltipText','permission granted'),(0,'Text','● [正在查看] Current  [25]')]:
  x=copy.deepcopy(a);x[row]['Rows'][1 if key=='Disabled'else -1][key]=value;bad.append(x)
 x=copy.deepcopy(a);x[0]['Open']=1;bad.append(x)
 for x in bad:
  try:compare(b,x)
  except AssertionError:pass
  else:raise AssertionError('bad result accepted')
 try:no_dupes([('a',1),('a',2)])
 except AssertionError:pass
 else:raise AssertionError('duplicate accepted')
 return dict(synthetic_negative_models=len(bad)+1,CSharp_executed=False)
if __name__=='__main__':
 if sys.argv[1:]==['--models']:r=models()
 else:assert len(sys.argv)==3;r=compare(read(sys.argv[1]),read(sys.argv[2]))
 print(json.dumps(r,ensure_ascii=False,indent=2))
