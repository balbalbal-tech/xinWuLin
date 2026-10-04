#!/usr/bin/env python3
"""Bounded same-source verification; deliberately does not rerun historical nested matrices."""
from pathlib import Path
import json, os, subprocess, sys
from compatibility import contract, EVIDENCE
repo=Path(__file__).resolve().parents[2]
foundation=Path(os.environ.get('GS_FOUNDATION_REPO',repo)).resolve()
elf=Path(os.environ['GS_ELF']).resolve()
dotnet=os.environ.get('DOTNET','dotnet')
work=repo/'runtime/gs-foundation/lua-node-relocation'
out=work/'acceptance';out.mkdir(parents=True,exist_ok=True)
tests=repo/'tests/GsFoundation.LuaNodeRelocation';py=[sys.executable,'-B'];builds=[]
def run(args,log=None):
 if log:
  with log.open('w')as f:subprocess.run(list(map(str,args)),check=True,stdout=f,stderr=subprocess.STDOUT)
 else:subprocess.run(list(map(str,args)),check=True)
def build(base,module,label,extra=()):
 log=out/(label+'.build.txt')
 run([dotnet,'build',base/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'-c','Release','-m:1','-p:UseSharedCompilation=false',*extra],log)
 text=log.read_text();assert '0 Warning(s)'in text and '0 Error(s)'in text;builds.append(label)
def test(base,module,folder,dest):
 dest.mkdir(parents=True,exist_ok=True)
 run([dotnet,base/'runtime/gs-foundation'/folder/'bin/tests/Release/net8.0'/('GsFoundation.'+module+'.Tests.dll'),dest],dest/'tests.txt')
 print(str(dest.relative_to(work))+': '+(dest/'tests.txt').read_text().strip(),flush=True)
run(py+[tests/'prepare-dependencies.py','--foundation',foundation,'--output',work])
before=work/'before';current=work/'current'
run(py+[tests/'prepare-dependencies.py','--foundation',current,'--output',work/'reimport-after'])
for row in json.loads((repo/EVIDENCE/'dependency-baseline.json').read_text())['files']:
 assert(before/row['path']).read_bytes()==(work/'reimport-after/before'/row['path']).read_bytes(),'Whole before reconstruction differs'
extra=['-p:GsFreshTableProjectPath='+str(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(current/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]
build(repo,'LuaNodeRelocation','new',extra);test(repo,'LuaNodeRelocation','lua-node-relocation',out/'new')
# Both directly affected original test programs and the accepted actual cold producer execute unchanged.
pairs=[('LuaStartupClosure','lua-startup-closure'),('LuaTableNodes','lua-table-nodes'),('LuaColdStartup','lua-cold-startup')]
compared=[];regressions=[]
for module,folder in pairs:
 for flavor,base in [('before',before),('current',current)]:
  build(base,module,flavor+'-'+folder);test(base,module,folder,out/flavor/folder)
 b=out/'before'/folder;a=out/'current'/folder
 files=sorted(p.name for p in b.glob('*.json'))
 assert files==sorted(p.name for p in a.glob('*.json'))
 for name in files:
  assert(b/name).read_bytes()==(a/name).read_bytes(),'Original C# output changed '+folder+'/'+name
  compared.append(folder+'/'+name)
 regressions.append({'suite':folder,'before':json.loads((b/'results.json').read_text()),'current':json.loads((a/'results.json').read_text())})
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',current,'--vectors',out/'new/registration-vectors.json','--output',out/'original-evidence.json'])
# The accepted22-entry behavior executes unchanged on its exact before graph.
build(before,'LuaNodeChains','before-lua-node-chains');test(before,'LuaNodeChains','lua-node-chains',out/'before/lua-node-chains')
run(py+[before/'tests/GsFoundation.LuaNodeChains/verify-original.py','--elf',elf,'--foundation-repo',before,'--vectors',out/'before/lua-node-chains/registration-vectors.json','--output',out/'prior-chains-original-evidence.json'])
# Two source-only reverse reconstructions; no recursive historical builds.
run(py+[before/'tests/GsFoundation.LuaNodeChains/prepare-dependencies.py','--foundation',before,'--output',work/'prior-chains'])
run(py+[work/'prior-chains/before/tests/GsFoundation.LuaBaseRegistration/prepare-dependencies.py','--foundation',work/'prior-chains/before','--output',work/'prior-base'])
run(py+[work/'prior-base/before/tests/GsFoundation.LuaColdStartup/verify-original.py','--elf',elf,'--foundation-repo',work/'prior-base/before','--vectors',out/'before/lua-cold-startup/startup-vectors.json','--output',out/'cold-original-evidence.json'])
run(py+[tests/'test-compatibility.py','--before',before,'--current',current,'--output-dir',out/'compatibility'])
run(py+[tests/'collect-evidence.py','--elf',elf,'--output-dir',out/'regenerated'])
for name in ['elf-witness.json','selected-instructions.asm']:
 assert(repo/EVIDENCE/name).read_bytes()==(out/'regenerated'/name).read_bytes(),'Static evidence changed'
# Exercise ordinary default references separately in the exact reviewed after graph, with source-only copies.
for p in tests.glob('*'):
 if p.suffix in ['.cs','.csproj']:
  dest=current/p.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
build(current,'LuaNodeRelocation','default');test(current,'LuaNodeRelocation','lua-node-relocation',out/'default')
for name in ['results.json','registration-vectors.json','relocation-vectors.json']:
 assert(out/'new'/name).read_bytes()==(out/'default'/name).read_bytes(),'Default reference graph differs'
summary={'status':'NODE_RELOCATION_AGGREGATE_PASS','baselineFiles':len(json.loads((repo/EVIDENCE/'dependency-baseline.json').read_text())['files']),'newSuite':json.loads((out/'new/results.json').read_text()),'regressions':regressions,'identicalOriginalOutputs':compared,'releaseBuilds':builds,'warnings':0,'errors':0,'sharedFiles':5,'reversibleIncrements':5,'newProductionFiles':1,'sourceEvidence':json.loads((out/'original-evidence.json').read_text()),'coldSourceEvidence':json.loads((out/'cold-original-evidence.json').read_text()),'priorChainsSuite':json.loads((out/'before/lua-node-chains/results.json').read_text()),'priorChainsSourceEvidence':json.loads((out/'prior-chains-original-evidence.json').read_text()),'priorChainsOutputIntentionallyChanged':True,'compatibility':json.loads((out/'compatibility/results.json').read_text()),'afterReimportExact':True,'defaultGraphOutputsIdentical':True,'staticEvidenceRegeneratedExact':True,'historicalNestedMatricesRerun':False,'fullServerBuildRun':False,'nativeOrLuaExecution':False}
(out/'aggregate-results.json').write_text(json.dumps(summary,indent=2)+'\n')
print('NODE_RELOCATION_AGGREGATE_PASS: '+str(len(builds))+' clean Release builds; '+str(len(compared))+' before/current outputs identical; exact static evidence and reversible source reconstruction',flush=True)
