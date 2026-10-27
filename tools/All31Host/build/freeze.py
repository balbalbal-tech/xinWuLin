from pathlib import Path
import json,hashlib
W=Path.cwd();T=W/'new-world-all31-combat-host-20261026'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def latest(pattern):return sorted((T/'results').glob(pattern))[-1]
def result(path):return json.loads(path.read_text())
core_run=latest('tcp-all31-[0-9]*');quest_run=latest('tcp-all31-quests-*');move_run=latest('tcp-all31-movement-*');foreground=latest('tcp-all31-foreground-*');old1202=latest('tcp-compat1202-*');old1203=latest('tcp-guide1203-*');smoke=latest('tcp-profile-smoke-*')
fault=json.loads((T/'results/travel-fault-final.stdout').read_text().splitlines()[-1]);assert fault['status']=='PASS' and fault['assertions']==98
(T/'results/travel-fault-final.json').write_text(json.dumps(fault,indent=2)+'\n')
checks=[]
for name,p in [('all31MapsAndRestart',core_run/'result.json'),('all31Quest1201And1202',quest_run/'fresh/actual-prerequisite1201-1202/result.json'),('all31Guide1203',quest_run/'fresh/result.json'),('all31GuideRestart',quest_run/'reopened/result.json'),('all31Movement',move_run/'fresh/result.json'),('all31MovementRestart',move_run/'reopened/result.json'),('all31ForegroundCapabilities',foreground/'fresh/result.json'),('old1202',old1202/'fresh/result.json'),('old1202Restart',old1202/'reopened/result.json'),('oldGuidePrerequisites',old1203/'fresh/actual-prerequisite1201-1202/result.json'),('oldGuide1203',old1203/'fresh/result.json'),('oldGuideRestart',old1203/'reopened/result.json'),('profileStartupSmoke',smoke/'result.json')]:
 r=result(p);assert r['status'].startswith('PASS'),str(p)
 checks.append(dict(name=name,path=str(p.relative_to(T)),sha256=sha(p),status=r['status'],checks=len(r.get('checks',r.get('tests',[])))))
summary=dict(status='PASS',actualTcp=checks,travelFaults=dict(cases=14,assertions=98,actualHostServe=True,realDiskHooks=True,noAfterFrames=True,testOnlyReflection=True),compiled=dict(warnings=0,errors=0,hostSha256=sha(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),sharedSha256=sha(T/'build/server/bin/Release/net8.0/Jianxia2.Shared.dll')),sourceMonsterRows=6097,candidates=6088,readonlyEntities=9,nonRespawningCandidates=11,zeroCandidateMaps=12,maximumHpRows=930,maximumHealthPages=30,sourceRuntimeSemantics='NEW stationary one source row one entity, not original GS dynamic population',fullQuestExperience=920,engineExecuted=False,port9007Used=False,windowsExecution='NOT_RUN')
(T/'results/summary.json').write_text(json.dumps(summary,indent=2)+'\n')
# Freeze all selected source dependencies, not output directories or secrets.
deps=[]
for name,expected in [('new-world-quest1203-host-20261026','f1e0bf39df634e39991501f8e49d8240b32243af1bc6e7b0f22508ba98743e2a'),('new-world-all31-combat-registry-20261026','3a18f9e39b91ae3348e1fc7e163daf8a0cf3053b10c524d8b2ebeb1aa6ee7224'),('new-world-all31-combat-core-20261026','c4b4a020b402a2f0fb2c995bd6e37c5b539dbc16b4c0863343918ddb6eb0dd90'),('new-world-all31-combat-aggregate-20261026','97815c2dbe4c079822996616b9dcdee0ca8928ec359b47bb307eee680f509120'),('new-world-all31-host-independent-review-20261026','f0278325367404046548e753c79c2633826c43a821aae27e842e919a5a7ae4af')]:
 f=W/name/'manifest.json';assert sha(f)==expected,name;deps.append(dict(package=name,manifestSha256=expected))
for r in result(W/'new-world-all31-host-independent-review-20261026/source-pins.json'):assert sha(W/r['path'])==r['sha256']
(T/'dependency-pins.json').write_text(json.dumps(deps,indent=2)+'\n')
rows=[]
for f in sorted((T/'overlay').rglob('*')):
 if f.is_file():rows.append(dict(path=f.relative_to(T/'overlay').as_posix(),sourcePath=f.relative_to(W).as_posix(),bytes=f.stat().st_size,sha256=sha(f)))
runtime=[]
for f in sorted((T/'build/server/bin/Release/net8.0').rglob('*')):
 if f.is_file():runtime.append(dict(path='server-business/Online/bin/Release/net8.0/'+f.relative_to(T/'build/server/bin/Release/net8.0').as_posix(),sourcePath=f.relative_to(W).as_posix(),bytes=f.stat().st_size,sha256=sha(f)))
support=set([T/'README.md',T/'source-inputs.json',T/'dependency-pins.json',T/'verify.py',T/'results/summary.json',T/'results/server-build.log',T/'results/shared-build.log',T/'results/fault-build.log',T/'results/travel-fault-final.json'])
for f in (T/'build').rglob('*'):
 if f.is_file() and f.suffix in ('.py','.cs','.csproj','.Config','.json') and not any(x in ('obj','bin','__pycache__') for x in f.relative_to(T/'build').parts):support.add(f)
for f in (T/'results/client-fixtures').iterdir():
 if f.is_file():support.add(f)
for r in checks:
 p=T/r['path'];support.add(p)
for folder in [core_run,quest_run,move_run,foreground,old1202,old1203,smoke]:
 for f in folder.rglob('*.json'):
  if 'save' not in f.relative_to(folder).parts and 'fresh-save' not in f.relative_to(folder).parts and 'aggregate' not in f.relative_to(folder).parts and ('restart' in f.name or f.name=='process-receipt.json'):support.add(f)
# Failure history is safe summary only, no fresh-save content or token.
support.add(T/'results/tcp-first.stdout');support.add(T/'results/tcp-all31-145720/failure.json')
proofs=[dict(path=f.relative_to(T).as_posix(),bytes=f.stat().st_size,sha256=sha(f)) for f in sorted(support)]
m=dict(kind='NEW-all31-combat-host-v1',files=rows,runtime=runtime,supportFiles=proofs,dependencies=deps,productionRegistryTarget='config/new-configured-world/all31-monster-registry.v1.json',registrySha256='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990',mode='NEW-all31-source-gated-combat-quest1201-1203-v1',tokenFile='all31combat.access-token',markerFile='all31combat-world.profile.json',suggestedSave='runtime/saves-new-world-all31-combat-v1',startMapRestrictedTo1=False,oldReadonly31Preserved=True,oldQuest1201Preserved=True,oldCombat1202Preserved=True,oldGuide1203Preserved=True,summary=summary,engineAccepted=False,windowsExecution='NOT_RUN',newSaveOnly=True,originalGsRecovered=False)
(T/'manifest.json').write_text(json.dumps(m,indent=2)+'\n');print(json.dumps(dict(manifestSha256=sha(T/'manifest.json'),productionFiles=len(rows),runtimeFiles=len(runtime),supportFiles=len(proofs),hostSha256=summary['compiled']['hostSha256']),indent=2))
