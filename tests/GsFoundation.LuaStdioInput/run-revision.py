#!/usr/bin/env python3
"""Revision2: new/default and independent checks; shared deltas unchanged, old matrix retained as prior evidence."""
from pathlib import Path
import hashlib,json,os,subprocess,sys
repo=Path(__file__).resolve().parents[2];tests=repo/'tests/GsFoundation.LuaStdioInput';work=repo/'runtime/gs-foundation/lua-stdio-input';out=work/'revision2';out.mkdir(parents=True,exist_ok=True)
foundation=Path(os.environ['GS_FOUNDATION_REPO']).resolve();elf=Path(os.environ['GS_ELF']).resolve();dotnet=os.environ['DOTNET'];env=os.environ|{'DOTNET_GCHeapHardLimit':'0x20000000','DOTNET_PROCESSOR_COUNT':'2'}
paths=sorted([p for p in (repo/'server').rglob('*') if p.suffix in ['.cs','.csproj']]+[p for p in tests.iterdir() if p.suffix in ['.cs','.csproj','.py','.sh']]);inputs={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest() for p in paths}
def run(args,log=None):
 if log:
  with log.open('w') as f:subprocess.run(list(map(str,args)),check=True,env=env,stdout=f,stderr=subprocess.STDOUT)
 else:subprocess.run(list(map(str,args)),check=True,env=env)
run([sys.executable,'-B',tests/'prepare-variants.py','--foundation',foundation,'--output',work/'variants'])
before=work/'variants/before';current=work/'variants/current';builds=[]
for label,base,extra in [('new',repo,['-p:GsFreshTableProjectPath='+str(current/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(current/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]),('default',current,[])]:
 log=out/(label+'.build.txt');run([dotnet,'build',base/'tests/GsFoundation.LuaStdioInput/GsFoundation.LuaStdioInput.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false',*extra],log);text=log.read_text();assert '0 Warning(s)'in text and '0 Error(s)'in text;builds.append(label)
 dest=out/label;dest.mkdir(exist_ok=True);run([dotnet,base/'runtime/gs-foundation/lua-stdio-input/bin/tests/Release/net8.0/GsFoundation.LuaStdioInput.Tests.dll',dest],dest/'tests.txt');print(label+': '+(dest/'tests.txt').read_text().strip(),flush=True)
 run([sys.executable,'-B',tests/'verify-model.py','--elf',elf,'--foundation',before,'--vectors',dest/'vectors.json','--phases',dest/'phases.json','--output',out/(label+'-source-model.json')])
run([sys.executable,'-B',tests/'verify-compatibility.py','--foundation',before,'--output',out/'compatibility.json'])
assert inputs=={str(p.relative_to(repo)):hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},'tested inputs changed'
new=json.loads((out/'new/results.json').read_text());default=json.loads((out/'default/results.json').read_text());assert new==default
summary={'status':'STDIO_INPUT_REVISION2_PASS','revision':2,'testedInputs':inputs,'newSuite':new,'defaultSuite':default,'newModel':json.loads((out/'new-source-model.json').read_text()),'defaultModel':json.loads((out/'default-source-model.json').read_text()),'compatibility':json.loads((out/'compatibility.json').read_text()),'releaseBuilds':builds,'warnings':0,'errors':0,'sharedFilesChangedInRevision':0,'oldMatrixRerun':False,'originalNativeExecution':False}
(out/'revision-results.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps({'status':summary['status'],'releaseBuilds':len(builds)}))
