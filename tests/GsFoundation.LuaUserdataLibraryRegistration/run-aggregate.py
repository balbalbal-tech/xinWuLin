#!/usr/bin/env python3
"""Source-only pinned dependencies, bounded affected suites, serial Release builds."""
from pathlib import Path
import json,os,subprocess,sys
from compatibility import EVIDENCE
repo=Path(__file__).resolve().parents[2];foundation=Path(os.environ.get('GS_FOUNDATION_REPO',repo)).resolve();elf=Path(os.environ['GS_ELF']).resolve();dotnet=os.environ.get('DOTNET','dotnet');work=repo/'runtime/gs-foundation/lua-userdata-library-registration';out=work/'acceptance';out.mkdir(parents=True,exist_ok=True);tests=repo/'tests/GsFoundation.LuaUserdataLibraryRegistration';py=[sys.executable,'-B'];builds=[]
def run(args,log=None):
 if log:
  with log.open('w')as f:subprocess.run(list(map(str,args)),check=True,stdout=f,stderr=subprocess.STDOUT)
 else:subprocess.run(list(map(str,args)),check=True)
def build(base,module,label,extra=()):
 log=out/(label+'.build.txt');run([dotnet,'build',base/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'-c','Release','-m:1','-p:UseSharedCompilation=false',*extra],log);text=log.read_text();assert '0 Warning(s)'in text and '0 Error(s)'in text;builds.append(label)
def test(base,module,folder,dest):
 dest.mkdir(parents=True,exist_ok=True);run([dotnet,base/'runtime/gs-foundation'/folder/'bin/tests/Release/net8.0'/('GsFoundation.'+module+'.Tests.dll'),dest],dest/'tests.txt');print(str(dest.relative_to(work))+': '+(dest/'tests.txt').read_text().strip(),flush=True)
run(py+[tests/'prepare-dependencies.py','--foundation',foundation,'--output',work]);before=work/'before';current=work/'current'
run(py+[tests/'prepare-dependencies.py','--foundation',current,'--output',work/'reimport-after'])
rows=json.loads((repo/EVIDENCE/'dependency-baseline.json').read_text())['files']
for row in rows:assert(before/row['path']).read_bytes()==(work/'reimport-after/before'/row['path']).read_bytes(),'reverse reconstruction differs'
extra=['-p:GsFreshTableProjectPath='+str(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(current/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]
build(repo,'LuaUserdataLibraryRegistration','new',extra);test(repo,'LuaUserdataLibraryRegistration','lua-userdata-library-registration',out/'new')
pairs=[('LuaStartupClosure','lua-startup-closure'),('LuaBaseCompatibility','lua-base-compatibility-loop'),('LuaHostLibraryRegistration','lua-host-library-registration'),('LuaUserdataInitialization','lua-userdata-initialization'),('LuaColdStartup','lua-cold-startup')]
compared=[];regressions=[]
for module,folder in pairs:
 for flavor,base in [('before',before),('current',current)]:build(base,module,flavor+'-'+folder);test(base,module,folder,out/flavor/folder)
 b=out/'before'/folder;a=out/'current'/folder;files=sorted(p.name for p in b.glob('*.json'));assert files==sorted(p.name for p in a.glob('*.json'))
 for name in files:assert(b/name).read_bytes()==(a/name).read_bytes(),'unchanged original behavior differs '+folder+'/'+name;compared.append(folder+'/'+name)
 regressions.append({'suite':folder,'before':json.loads((b/'results.json').read_text()),'current':json.loads((a/'results.json').read_text())})
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',current,'--vectors',out/'new/registration-vectors.json','--output',out/'original-evidence.json'])
run(py+[before/'tests/GsFoundation.LuaUserdataInitialization/verify-original.py','--elf',elf,'--foundation-repo',before,'--vectors',out/'before/lua-userdata-initialization/userdata-vectors.json','--output',out/'prior-userdata-original-evidence.json'])
run(py+[tests/'test-compatibility.py','--before',before,'--current',current,'--output-dir',out/'compatibility'])
run(py+[tests/'collect-evidence.py','--elf',elf,'--output-dir',out/'regenerated'])
for name in ['elf-witness.json','selected-instructions.asm']:assert(repo/EVIDENCE/name).read_bytes()==(out/'regenerated'/name).read_bytes(),'evidence regeneration differs'
for p in tests.glob('*'):
 if p.suffix in ['.cs','.csproj']:
  q=current/p.relative_to(repo);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
build(current,'LuaUserdataLibraryRegistration','default');test(current,'LuaUserdataLibraryRegistration','lua-userdata-library-registration',out/'default')
for name in ['results.json','registration-vectors.json','phase-vectors.json']:assert(out/'new'/name).read_bytes()==(out/'default'/name).read_bytes(),'default graph differs'
summary={'status':'USERDATA_LIBRARY_REGISTRATION_AGGREGATE_PASS','baselineFiles':len(rows),'newSuite':json.loads((out/'new/results.json').read_text()),'regressions':regressions,'identicalOriginalOutputs':compared,'releaseBuilds':builds,'warnings':0,'errors':0,'sharedFiles':3,'reversibleIncrements':3,'newProductionFiles':2,'sourceEvidence':json.loads((out/'original-evidence.json').read_text()),'priorUserdataSourceEvidence':json.loads((out/'prior-userdata-original-evidence.json').read_text()),'compatibility':json.loads((out/'compatibility/results.json').read_text()),'afterReimportExact':True,'defaultGraphOutputsIdentical':True,'staticEvidenceRegeneratedExact':True,'legacy31And35AndTailAndCompatibilityApisUnchanged':True,'historicalNestedMatricesRerun':False,'fullServerBuildRun':False,'nativeOrLuaExecution':False}
(out/'aggregate-results.json').write_text(json.dumps(summary,indent=2)+'\n');print('USERDATA_LIBRARY_REGISTRATION_AGGREGATE_PASS: '+str(len(builds))+' clean Release builds; '+str(len(compared))+' original JSON outputs identical',flush=True)
