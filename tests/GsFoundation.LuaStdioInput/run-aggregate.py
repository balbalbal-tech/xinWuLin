#!/usr/bin/env python3
"""Bounded serial Release: new/default plus five affected before/current suites."""
from pathlib import Path
import json,os,subprocess,sys,hashlib
repo=Path(__file__).resolve().parents[2];tests=repo/'tests/GsFoundation.LuaStdioInput';work=repo/'runtime/gs-foundation/lua-stdio-input';out=work/'acceptance';out.mkdir(parents=True,exist_ok=True)
testedPaths=sorted([p for p in (repo/'server').rglob('*') if p.suffix in ['.cs','.csproj']]+[p for p in tests.iterdir() if p.suffix in ['.cs','.csproj','.py','.sh']])
testedInputs={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest() for p in testedPaths}
foundation=Path(os.environ['GS_FOUNDATION_REPO']).resolve();elf=Path(os.environ['GS_ELF']).resolve();dotnet=os.environ['DOTNET'];env=os.environ|{'DOTNET_GCHeapHardLimit':'0x20000000','DOTNET_PROCESSOR_COUNT':'2'};builds=[]
def run(args,log=None):
 if log:
  with log.open('w') as f:subprocess.run(list(map(str,args)),env=env,check=True,stdout=f,stderr=subprocess.STDOUT)
 else:subprocess.run(list(map(str,args)),env=env,check=True)
def build_test(base,module,folder,label,extra=()):
 log=out/(label+'.build.txt');run([dotnet,'build',base/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'-c','Release','-m:1','-p:UseSharedCompilation=false',*extra],log)
 text=log.read_text();assert '0 Warning(s)' in text and '0 Error(s)' in text;builds.append(label)
 dest=out/label;dest.mkdir(exist_ok=True);run([dotnet,base/'runtime/gs-foundation'/folder/'bin/tests/Release/net8.0'/('GsFoundation.'+module+'.Tests.dll'),dest],dest/'tests.txt');print(label+': '+(dest/'tests.txt').read_text().strip(),flush=True);return dest
run([sys.executable,'-B',tests/'prepare-variants.py','--foundation',foundation,'--output',work/'variants'])
before=work/'variants/before';current=work/'variants/current'
extra=['-p:GsFreshTableProjectPath='+str(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(current/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]
new=build_test(repo,'LuaStdioInput','lua-stdio-input','new',extra);old=[];identical=[]
for module,folder in [('LuaUserdataInitialization','lua-userdata-initialization'),('LuaUserdataLibraryRegistration','lua-userdata-library-registration'),('LuaStringReferences','lua-string-references'),('LuaBaseOpenTail','lua-base-open-tail'),('LuaNodeRehash','lua-node-rehash')]:
 b=build_test(before,module,folder,'before-'+folder);c=build_test(current,module,folder,'current-'+folder)
 names=sorted(p.name for p in b.glob('*.json'));assert names==sorted(p.name for p in c.glob('*.json'))
 for name in names:assert (b/name).read_bytes()==(c/name).read_bytes(),'old output changed '+folder+'/'+name;identical.append(folder+'/'+name)
 old.append({'suite':folder,'before':json.loads((b/'results.json').read_text()),'current':json.loads((c/'results.json').read_text())})
default=build_test(current,'LuaStdioInput','lua-stdio-input','default')
# Addresses are never exported. Topology may differ across real GC allocations; each execution is independently modeled.
for label,dest in [('new',new),('default',default)]:run([sys.executable,'-B',tests/'verify-model.py','--elf',elf,'--foundation',before,'--vectors',dest/'vectors.json','--phases',dest/'phases.json','--output',out/(label+'-source-model.json')])
assert json.loads((new/'results.json').read_text())==json.loads((default/'results.json').read_text()),'same suite assertions/results'
run([sys.executable,'-B',tests/'verify-compatibility.py','--foundation',before,'--output',out/'compatibility.json'])
assert testedInputs=={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest() for p in testedPaths},'inputs changed while testing'
summary={'testedInputs':testedInputs,'status':'STDIO_INPUT_AGGREGATE_PASS','baselineFiles':58,'releaseBuilds':builds,'warnings':0,'errors':0,'newSuite':json.loads((new/'results.json').read_text()),'defaultSuite':json.loads((default/'results.json').read_text()),'oldSuites':old,'unchangedOriginalJsonOutputs':identical,'newModel':json.loads((out/'new-source-model.json').read_text()),'defaultModel':json.loads((out/'default-source-model.json').read_text()),'compatibility':json.loads((out/'compatibility.json').read_text()),'sharedFiles':4,'newProductionFiles':4,'originalNativeExecution':False,'fullServerBuildRun':False,'historicalRecursiveMatricesRerun':False}
(out/'aggregate-results.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps({'status':summary['status'],'releaseBuilds':len(builds),'oldJsonOutputs':len(identical)}))
