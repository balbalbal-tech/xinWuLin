import subprocess,hashlib,json,pathlib
c='710af630ef354a3cf90cfd9ee37242e4e6072072'
paths=['server/GS/WalkStep/NewNativeTable5PairWorld.cs','server-business/Online/New_ConfiguredWorldHost.cs','server-business/Online/FieldAi/NewConfiguredMapScopedFieldCombatSession.cs','server-business/Online/FieldAi/NewMapScopedFieldAiController.cs','server-business/Online/FieldAi/NewMapScopedFieldSkillDispatch.cs','server-business/Online/FieldAi/NewFieldMonsterSkillDispatch.cs','server-business/Online/FieldAi/NewMapScopedPlayerHealthAuthority.cs']
sources=[]
for p in paths:
 b=subprocess.check_output(['git','show',c+':'+p]);sources.append(dict(path=p,sha256=hashlib.sha256(b).hexdigest()))
r=subprocess.run(['git','grep','-n','NewCreateNativeTable5Pair',c,'--','*.cs'],capture_output=True,text=True);assert r.returncode==0
refs=r.stdout.splitlines();assert all(':tests/' in s or ':server/GS/WalkStep/NewNativeTable5PairWorld.cs:' in s for s in refs)
r=subprocess.run(['git','grep','-n','-E','NewCreateNativeTable5Pair|EvaluateAcquisitionPostfilter|Recovered_Ef8DetachedBinding',c,'--','server-business/**/*.cs'],capture_output=True,text=True);assert r.returncode==1
out=dict(status='PASS',commit=c,scope='Static explicit C# references only; no build or runtime',sources=sources,factory_references=refs,business_explicit_references=[])
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n');print('PASS fixed sources and explicit factory/business reference boundary')
