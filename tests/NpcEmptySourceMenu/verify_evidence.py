"""Read-only recorded evidence and exact-source checks; never runs C#."""
from pathlib import Path
import json,hashlib,copy,ast
T=Path(__file__).resolve().parent;R=T.parents[1]
get=lambda p:json.loads(p.read_bytes());sha=lambda b:hashlib.sha256(b).hexdigest()
def checked(x):
 b=(R/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path'];return b
r=get(T/'evidence/controlled.json');s=get(T/'evidence/source-binding.json')
assert sha((T/'evidence/controlled.json').read_bytes())=='818027cbb214cbd3f145f3dbffe365ce87eb5c00319aff15954dba884e4c0200'
assert sha((T/'evidence/source-binding.json').read_bytes())=='41323a07c030d3163275d7bded74407a3f94717a2a20d6bf5069cc28ef27eccf'
def gate(a):
 assert a['status']=='CONTROLLED_MODEL6_PASSED' and a['groups']==6 and a['pins']==431 and len(a['source_files'])==6
 assert a['scope_flags']=={'View':False,'native':False,'catalog':False,'Main':False,'network':False}
 assert a['before_namespace_only'] is True and a['source_base']=='4a58e6a3d03f4e07eba09ee023925611363aeff3'
 assert a['model_before_verified_at']=='80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d'
 assert 0<a['seconds']<=90 and a['historical_89156']=='UNKNOWN_AFTER_ENVIRONMENT_LOSS'
 assert [x['name'] for x in a['commands']]==['compile','model']
 for x,limit in zip(a['commands'],[30,15]):
  assert type(x['exit_code'])is int and x['exit_code']==0 and x['termination_reason'] is None and x['process_group_closed'] is True and 0<=x['seconds']<=limit
 assert len(a['artifacts'])==2 and all(x['bytes']>0 and len(x['sha256'])==64 for x in a['artifacts'])
 assert a['commands'][1]['executed_input_sha256']==a['artifacts'][0]['sha256']
gate(r)
for x in r['source_files']:checked(x)
model=checked(s['production']).decode();old,new=s['replacement']
assert model.count(new)==1
before=model.replace(new,old,1).encode()
assert len(before)==s['before']['bytes'] and sha(before)==s['before']['sha256']
assert hashlib.sha1(b'blob '+str(len(before)).encode()+b'\0'+before).hexdigest()==s['before']['git_blob']
ref=checked(next(x for x in r['source_files'] if x['path'].endswith('/BeforeModel.cs'))).decode()
assert ref==before.decode().replace('namespace Jianxia2.Client.UI;','namespace Jianxia2.Client.UI.Reference;',1)
assert new.endswith(old)
inserted=new[:-len(old)]
assert 'result.Kind == "Menu" && result.Choices.Length == 0' in inserted
assert all(x not in inserted for x in ['Rows =','Pending =','Generation++','TryRead(','Close('])
full=checked(s['constant_provenance']).decode()
assert full.splitlines(keepends=True)[11]==s['constant_line']
assert s['constant_line'] in checked(next(x for x in r['source_files'] if x['path'].endswith('/TalkFamilyLimitSlice.cs'))).decode()
logs={x['stage']+'.'+x['stream']:checked(x) for x in r['logs']}
assert len(logs)==4 and len(logs['compile.stdout'])==129 and logs['compile.stderr']==logs['model.stderr']==b''
assert b'Microsoft (R) Visual C# Compiler version 4.11.0-3.25569.22' in logs['compile.stdout']
assert logs['model.stdout']==('\n'.join(r['expected_lines'])+'\n').encode() and len(logs['model.stdout'])==412
assert len(r['expected_lines'])==7 and all(x.startswith('CHECK ') for x in r['expected_lines'][:6]) and r['expected_lines'][-1].startswith('PASS 6 ')
bad=[]
for key,value in [('groups',5),('seconds',91),('before_namespace_only',False)]:
 x=copy.deepcopy(r);x[key]=value;bad.append(x)
x=copy.deepcopy(r);x['scope_flags']['native']=True;bad.append(x)
x=copy.deepcopy(r);x['commands'][0]['exit_code']=False;bad.append(x)
x=copy.deepcopy(r);x['commands'][1]['process_group_closed']=False;bad.append(x)
for x in bad:
 try:gate(x)
 except AssertionError:pass
 else:raise AssertionError('invalid recorded scope/result accepted')
for name in ['prepare.py','verify_evidence.py']:
 tree=ast.parse((T/name).read_text())
 assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(a.name.split('.')[0] in ['subprocess','os','socket'] for a in n.names) for n in ast.walk(tree))
for p in [*T.rglob('*.json'),*T.rglob('*.md'),*T.rglob('*.log')]:assert (b'/' + b'workspace/') not in p.read_bytes()
print(json.dumps({'status':'PUBLIC_MODEL6_EVIDENCE_CONSISTENT','sources':6,'production_files':1,'groups':6,'record_negative_models':len(bad),'runtime_executed_by_reader':False,'before_namespace_only':True},sort_keys=True))
