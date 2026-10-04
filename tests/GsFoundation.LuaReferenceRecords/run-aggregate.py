#!/usr/bin/env python3
from pathlib import Path
import json,os,subprocess,sys
repo=Path(__file__).resolve().parents[2];foundation=Path(os.environ.get('GS_FOUNDATION_REPO',repo));elf=Path(os.environ['GS_ELF']);dotnet=os.environ.get('DOTNET','dotnet');work=repo/'runtime/gs-foundation/lua-reference-records';out=work/'acceptance';out.mkdir(parents=True,exist_ok=True);tests=repo/'tests/GsFoundation.LuaReferenceRecords';py=[sys.executable,'-B'];stem='lua-reference-records';name='LuaReferenceRecords';builds=[]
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
build(tests/'GsFoundation.LuaReferenceRecords.Tests.csproj','current',extra);test(repo,name,stem,out);print((out/'tests.txt').read_text(),end='',flush=True)
env=os.environ.copy();env['GS_FOUNDATION_REPO']=str(historical);run(['bash',historical/'tests/GsFoundation.LuaStackTablePush/run-tests.sh'],out/'historical-stack-push-run.txt',env);print((out/'historical-stack-push-run.txt').read_text(),end='',flush=True)
pairs=[('LuaContextSelection','lua-context-selection'),('LuaFreshTable','lua-fresh-table'),('LuaContextArray','lua-context-array'),('LuaContextArrayOwned','lua-context-array-owned'),('LuaTagTable','lua-tag-table'),('LuaStackStorage','lua-stack-storage'),('LuaBucketStorage','lua-bucket-storage'),('LuaStringHash','lua-string-hash'),('LuaStringStorage','lua-string-storage'),('LuaKeywordInitialization','lua-keyword-initialization'),('LuaStackTablePush','lua-stack-table-push')]
for module,folder in pairs:
 build(integrated/'tests'/('GsFoundation.'+module)/('GsFoundation.'+module+'.Tests.csproj'),'integrated-'+folder);test(integrated,module,folder,out/'integrated'/folder)
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',integrated,'--trace',out/'reference-trace.json','--failures',out/'failure-vectors.json','--output',out/'original-evidence.json'])
run(py+[tests/'test-compatibility.py','--historical',historical,'--output-dir',out/'compatibility'])
run(py+[tests/'collect-evidence.py','--elf',elf,'--output-dir',out/'regenerated'])
# Default project references use the same exact integrated dependency graph, entirely below runtime.
default=work/'default-project';c=json.loads((repo/'docs/gs-foundation/lua-reference-records/evidence/reference-records-compatibility.json').read_text());rows=json.loads((repo/'docs/gs-foundation/lua-reference-records/evidence/dependency-baseline.json').read_text())['files'];paths={r['path']for r in rows+c['requiredNewSources']+c['requiredEvidence']}|{'docs/gs-foundation/lua-reference-records/evidence/reference-records-compatibility.json'}
for path in paths:
 p=default/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes((integrated/path).read_bytes())
for p in tests.glob('*'):
 if p.suffix in ['.cs','.csproj']:
  dst=default/p.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(p.read_bytes())
build(default/'tests/GsFoundation.LuaReferenceRecords/GsFoundation.LuaReferenceRecords.Tests.csproj','default');test(default,name,stem,out/'default-project')
run(py+[tests/'verify-original.py','--elf',elf,'--foundation-repo',default,'--trace',out/'default-project/reference-trace.json','--failures',out/'default-project/failure-vectors.json','--output',out/'default-project/original-evidence.json'],out/'default-project/original-evidence.txt')
prior=historical/'runtime/gs-foundation/lua-stack-table-push/acceptance';compared=0
for module,folder in pairs:
 reference=prior if module=='LuaStackTablePush'else prior/'integrated'/folder
 for p in reference.glob('*.json'):
  if p.name=='original-evidence.json' or p.name not in [q.name for q in(out/'integrated'/folder).glob('*.json')]:continue
  assert p.read_bytes()==(out/'integrated'/folder/p.name).read_bytes(), 'Old C# behavior changed '+folder+'/'+p.name
  compared+=1
assert compared==28,compared
for file in ['results.json','reference-trace.json','failure-vectors.json','original-evidence.json']:assert(out/file).read_bytes()==(out/'default-project'/file).read_bytes(),'Default project graph differs '+file
for file in ['elf-witness.json','selected-instructions.asm']:assert(repo/'docs/gs-foundation/lua-reference-records/evidence'/file).read_bytes()==(out/'regenerated'/file).read_bytes(),'Original evidence regeneration differs'
for row in rows:assert(historical/row['path']).read_bytes()==(work/'reimport-after/historical'/row['path']).read_bytes(),'After variant unchanged snapshot differs'
# Frozen historical verifier must reject this new eighth assembly source, not broadly trust partial declarations.
cmd=py+[historical/'tests/GsFoundation.LuaStackTablePush/verify-original.py','--elf',elf,'--foundation-repo',integrated,'--vectors',out/'integrated/lua-stack-table-push/push-vectors.json','--output',out/'not-produced.json'];r=subprocess.run(list(map(str,cmd)),capture_output=True,text=True);assert r.returncode!=0 and 'Unreviewed assembly source set'in r.stderr
(out/'historical-stack-push-rejection.json').write_text(json.dumps({'unchangedStackPushVerifierRejectsNewReferenceSource':True},indent=2)+'\n')
text='\n'.join(builds).replace(str(repo),'<repo>');(out/'build.txt').write_text(text)
print(f'REFERENCE_AGGREGATE_PASS: {len(rows)} exact historical files; {compared} unchanged current C# JSON outputs; {len(builds)} current/default Release builds, all0 warnings/errors; historical aggregate separately verified; default4/evidence2 identical; old strict verifier rejects new source',flush=True)
