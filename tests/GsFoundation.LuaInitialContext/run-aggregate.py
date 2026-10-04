#!/usr/bin/env python3
from pathlib import Path
import json,os,subprocess,sys,hashlib
repo=Path(__file__).resolve().parents[2];foundation=Path(os.environ.get('GS_FOUNDATION_REPO',repo));elf=Path(os.environ['GS_ELF']);dotnet=os.environ.get('DOTNET','dotnet');work=repo/'runtime/gs-foundation/lua-initial-context';out=work/'acceptance';out.mkdir(parents=True,exist_ok=True);tests=repo/'tests/GsFoundation.LuaInitialContext';py=[sys.executable,'-B'];builds=[];sha=lambda b:hashlib.sha256(b).hexdigest()
def run(args,log=None,env=None):
 if log:
  with log.open('w')as f:subprocess.run(list(map(str,args)),check=True,stdout=f,stderr=subprocess.STDOUT,env=env)
 else:subprocess.run(list(map(str,args)),check=True,env=env)
def build(project,label,extra=[]):
 log=out/(label+'.build.raw.txt');run([dotnet,'build',project,'-c','Release','-m:1','-p:UseSharedCompilation=false']+extra,log);text=log.read_text();assert '0 Warning(s)'in text and '0 Error(s)'in text;builds.append(text)
def test(base,module,folder,dest):
 dest.mkdir(parents=True,exist_ok=True);run([dotnet,base/'runtime/gs-foundation'/folder/'bin/tests/Release/net8.0'/('GsFoundation.'+module+'.Tests.dll'),dest],dest/'tests.txt')
run(py+[tests/'prepare-dependencies.py','--foundation',foundation,'--output',work]);run(py+[tests/'prepare-dependencies.py','--foundation',work/'integrated','--output',work/'reimport-after'])
integrated=work/'integrated';historical=work/'historical';extra=['-p:GsFreshTableProjectPath='+str(integrated/'server/GS/LuaFreshTable/GsFoundation.LuaFreshTable.csproj'),'-p:GsContextArrayOwnedProjectPath='+str(integrated/'server/GS/LuaContextArrayOwned/GsFoundation.LuaContextArrayOwned.csproj')]
build(tests/'GsFoundation.LuaInitialContext.Tests.csproj','current',extra);test(repo,'LuaInitialContext','lua-initial-context',out);print((out/'tests.txt').read_text(),end='',flush=True)
pairs=[('LuaContextSelection','lua-context-selection'),('LuaFreshTable','lua-fresh-table'),('LuaContextArray','lua-context-array'),('LuaContextArrayOwned','lua-context-array-owned'),('LuaTagTable','lua-tag-table'),('LuaStackStorage','lua-stack-storage'),('LuaBucketStorage','lua-bucket-storage'),('LuaStringHash','lua-string-hash'),('LuaStringStorage','lua-string-storage'),('LuaKeywordInitialization','lua-keyword-initialization'),('LuaStackTablePush','lua-stack-table-push'),('LuaReferenceRecords','lua-reference-records'),('LuaStartupClosure','lua-startup-closure')]
for module,folder in pairs:
 build(integrated/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'integrated-'+folder);test(integrated,module,folder,out/'integrated'/folder)
# Reuse only documented, already executed historical build results. All current old C# behavior is really rerun above.
prior=json.loads((repo/'docs/gs-foundation/lua-initial-context/evidence/prior-behavior.json').read_text());compared=0
for row in prior['outputs']:
 assert sha((out/'integrated'/row['suite']/row['file']).read_bytes())==row['sha256'],'Old C# behavior changed '+row['suite']+'/'+row['file'];compared+=1
assert compared==33
# Execute unchanged strict prepare scripts to reconstruct all reviewed historical source variants; no recursive historical builds.
chain=[('LuaStartupClosure','lua-startup-closure'),('LuaReferenceRecords','lua-reference-records'),('LuaStackTablePush','lua-stack-table-push'),('LuaKeywordInitialization','lua-keyword-initialization'),('LuaStringStorage','lua-string-storage'),('LuaBucketStorage','lua-bucket-storage'),('LuaStackStorage','lua-stack-storage'),('LuaTagTable','lua-tag-table')]
roots={};snapshot=historical;historyLog=[]
for module,folder in chain:
 roots[module]=snapshot;dest=work/'history-proofs'/folder;log=out/('history-'+folder+'.txt');run(py+[snapshot/'tests'/('GsFoundation.'+module)/'prepare-dependencies.py','--foundation',snapshot,'--output',dest],log);historyLog.append(log.read_text());snapshot=dest/'historical'
for module in ['LuaContextArrayOwned','LuaContextArray','LuaFreshTable','LuaContextSelection']:roots[module]=snapshot
roots['LuaStringHash']=roots['LuaStringStorage']
# The single old enum-count assertion must still execute against its exact original8-member assembly.
enumRoot=snapshot;build(enumRoot/'tests/GsFoundation.LuaContextArray/GsFoundation.LuaContextArray.Tests.csproj','historical-original-enum-guard');test(enumRoot,'LuaContextArray','lua-context-array',out/'historical-original-enum-guard')
for name in ['results.json','word-vectors.json']:
 assert(out/'historical-original-enum-guard'/name).read_bytes()==(out/'integrated/lua-context-array'/name).read_bytes(),'Exact original enum8 and reviewed enum10 test behavior differs'

args={
 'LuaStartupClosure':{'vectors':'closure-vectors.json'},'LuaReferenceRecords':{'trace':'reference-trace.json','failures':'failure-vectors.json'},
 'LuaStackTablePush':{'vectors':'push-vectors.json'},'LuaKeywordInitialization':{'vectors':'keyword-vectors.json'},
 'LuaStringStorage':{'trace':'string-trace.json','failures':'failure-vectors.json','arithmetic':'arithmetic-vectors.json'},
 'LuaBucketStorage':{'vectors':'bucket-vectors.json'},'LuaStackStorage':{'vectors':'stack-vectors.json','arithmetic-vectors':'arithmetic-vectors.json'},
 'LuaTagTable':{'vectors':'tag-vectors.json','grow-vectors':'grow-vectors.json'},'LuaContextArrayOwned':{'vectors':'array-vectors.json','failures':'failure-vectors.json'},
 'LuaContextArray':{'vectors':'word-vectors.json'},'LuaFreshTable':{'vectors':'table-vectors.json'},'LuaContextSelection':{'vectors':'selection-vectors.json'},
 'LuaStringHash':{'vectors':'hash-vectors.json','probes':'index-probes.json'}}
proofs=out/'historical-source';proofs.mkdir(exist_ok=True)
for module,folder in pairs:
 snapshot=roots[module];cmd=py+[snapshot/'tests'/('GsFoundation.'+module)/'verify-original.py','--elf',elf,'--output',proofs/(folder+'.json')]
 if module!='LuaStringHash':cmd+=['--foundation-repo',snapshot]
 for key,name in args[module].items():cmd+=['--'+key,out/'integrated'/folder/name]
 run(cmd,proofs/(folder+'.txt'))
print('HISTORICAL_SOURCE_PASS: 8 strict recursive source reconstructions; 13 unchanged source/model verifiers, using current old-suite vectors; historical builds reused explicitly',flush=True)
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',integrated,'--vectors',out/'initial-context-vectors.json','--output',out/'original-evidence.json'])
run(py+[tests/'test-compatibility.py','--historical',historical,'--output-dir',out/'compatibility'])
run(py+[tests/'collect-evidence.py','--elf',elf,'--output-dir',out/'regenerated'])
# Default reference graph is entirely in runtime and uses these same exact current sources.
default=work/'default-project';c=json.loads((repo/'docs/gs-foundation/lua-initial-context/evidence/initial-context-compatibility.json').read_text());rows=json.loads((repo/'docs/gs-foundation/lua-initial-context/evidence/dependency-baseline.json').read_text())['files'];paths={r['path']for r in rows+c['requiredNewSources']+c['requiredEvidence']}|{'docs/gs-foundation/lua-initial-context/evidence/initial-context-compatibility.json'}
for path in paths:
 p=default/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes((integrated/path).read_bytes())
for p in tests.glob('*'):
 if p.suffix in ['.cs','.csproj']:
  dest=default/p.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes())
build(default/'tests/GsFoundation.LuaInitialContext/GsFoundation.LuaInitialContext.Tests.csproj','default');test(default,'LuaInitialContext','lua-initial-context',out/'default-project')
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',default,'--vectors',out/'default-project/initial-context-vectors.json','--output',out/'default-project/original-evidence.json'],out/'default-project/original-evidence.txt')
for file in ['results.json','initial-context-vectors.json','original-evidence.json']:assert(out/file).read_bytes()==(out/'default-project'/file).read_bytes(),'Default project graph differs '+file
for file in ['elf-witness.json','selected-instructions.asm']:assert(repo/'docs/gs-foundation/lua-initial-context/evidence'/file).read_bytes()==(out/'regenerated'/file).read_bytes(),'Evidence regeneration differs'
for row in rows:assert(historical/row['path']).read_bytes()==(work/'reimport-after/historical'/row['path']).read_bytes(),'Reviewed reverse variant differs'
cmd=py+[historical/'tests/GsFoundation.LuaStartupClosure/verify-original.py','--elf',elf,'--foundation-repo',integrated,'--vectors',out/'integrated/lua-startup-closure/closure-vectors.json','--output',out/'not-produced.json'];r=subprocess.run(list(map(str,cmd)),capture_output=True,text=True);assert r.returncode!=0 and 'Unreviewed assembly source set'in r.stderr
(out/'prior-strict-rejection.json').write_text(json.dumps({'unchangedPriorVerifierRejectsNewSourceSet':True},indent=2)+'\n');(out/'historical-source.txt').write_text(''.join(historyLog));(out/'build.txt').write_text('\n'.join(builds).replace(str(repo),'<repo>'))
print(f'INITIAL_CONTEXT_AGGREGATE_PASS: {len(rows)} exact baseline files; 8 historical source reconstructions/13 static verifiers; {compared} current old C# outputs identical to accepted prior; {len(builds)-1} current/default +1 original-enum-guard Release builds, all0 warnings/errors; default3/evidence2 identical; previous72 historical builds explicitly reused; only affected original enum guard rerun',flush=True)
