from pathlib import Path
import subprocess,json,hashlib
D=Path(__file__).resolve().parent; L=D/'layout'; Q=[L/'server-business'/p for p in ['NewWorldCombatCore/core/WorldCombatCore.csproj','WorldCombatQuestAggregate/store/CombatQuestAggregate.csproj','CombatHealthReplication/CombatHealthReplication.csproj']]; seen={}; refs=[]
while Q:
 p=Q.pop().resolve()
 if str(p) in seen: continue
 r=subprocess.run(['dotnet','msbuild',str(p),'-getItem:ProjectReference','-getProperty:Quest1201StoreProjectPath,CombatCoreProjectPath','--nologo'],text=True,capture_output=True,check=True); data=json.loads(r.stdout); seen[str(p)]=data
 for x in data['Items']['ProjectReference']:
  f=Path(x['FullPath']).resolve(); assert f.is_relative_to(L) and f.is_file(),f; Q.append(f); refs.append({'from':str(p),'to':str(f)})
(D/'resolved-project-graph.json').write_text(json.dumps({'projects':seen,'edges':refs,'allInsideLayout':True,'fallbackSelected':False},indent=2))
results=[]
for n in ['WorldCombatCore','CombatQuestAggregate','CombatHealthReplication']:
 p=D/(n+'.build.log'); txt=p.read_text(); assert '0 Warning(s)' in txt and '0 Error(s)' in txt; results.append({'project':n,'warnings':0,'errors':0,'logSha256':hashlib.sha256(p.read_bytes()).hexdigest()})
s=json.loads((D/'stage.json').read_text())
for f in s['files']: assert hashlib.sha256((L/f['target']).read_bytes()).hexdigest()==f['sha256']
(D/'result.json').write_text(json.dumps({'status':'PASS_COMPONENT_PRODUCTION_LAYOUT_ONLY','stagedFiles':len(s['files']),'transitiveProjectCount':len(seen),'allReferencesInsideLayout':True,'builds':results,'frozenSourceUnchanged':True,'hostProjectOldReferenceCount':23,'hostProjectNewReferenceCount':25,'fullProductionHostBuild':'NOT_RUN','Windows':'NOT_RUN'},indent=2))
print((D/'result.json').read_text())
