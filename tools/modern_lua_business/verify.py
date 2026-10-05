#!/usr/bin/env python3
"""Serial, reproducible source/build/runtime/real-process acceptance runner."""
import argparse, hashlib, json, os, pathlib, subprocess

p=argparse.ArgumentParser()
p.add_argument('--archive',type=pathlib.Path,required=True)
p.add_argument('--output',type=pathlib.Path,required=True)
p.add_argument('--dotnet',required=True)
p.add_argument('--maps',type=pathlib.Path,required=True)
args=p.parse_args();root=pathlib.Path(__file__).resolve().parents[2];out=args.output.resolve()
if out.exists():raise SystemExit('fresh output directory required')
out.mkdir(parents=True);env=os.environ.copy()
env.update(DOTNET_CLI_HOME=str(out/'dotnet-home'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false')
def run(argv,name):
    result=subprocess.run([str(x) for x in argv],cwd=root,env=env,capture_output=True,text=True)
    (out/(name+'.log')).write_text(result.stdout+result.stderr)
    if result.returncode:raise SystemExit(f'{name} failed ({result.returncode}); see its log')
    return result.stdout
run(['python3',root/'tools/modern_lua_business/build_native.py','--archive',args.archive.resolve(),'--output',out/'native'],'native-build')
env['LD_LIBRARY_PATH']=str(out/'native')
for path,name in [('tests/BusinessScripts/Jianxia2.BusinessScripts.Tests.csproj','tests'),('tools/modern_lua_business/Jianxia2.BusinessScripts.Cli.csproj','cli')]:
    run([args.dotnet,'build',path,'-c','Release','-m:1','--nologo'],name+'-build')
data=root/'server-business/ModernLua/data'
run([args.dotnet,root/'tests/BusinessScripts/bin/Release/net8.0/Jianxia2.BusinessScripts.Tests.dll',data,out/'tests',args.maps.resolve()],'managed-tests')
cli=root/'tools/modern_lua_business/bin/Release/net8.0/Jianxia2.BusinessScripts.Cli.dll';save=out/'process-save';outputs=[]
for i,cmd in enumerate([['init',data,save,777,3,1,5],['replay',data,save,777,3],['inspect',data,save],['replay',data,save,777,3]]):
    outputs.append(json.loads(run([args.dotnet,cli,*cmd],f'process-{i+1}')))
assert outputs[0]['state']['Actors']['777']['Tasks']['149']==1
state=outputs[1]['state'];assert state['Actors']['777']['Tasks']['149']==2
assert len(state['Actors']['777']['Inventory'])==1 and state==outputs[2]['state']==outputs[3]['state']
assert [e['text'] for e in outputs[1]['messages']]==['抽取魔兽之精华']*2
run(['python3',root/'tools/modern_lua_business/verify_npc_processes.py','--dotnet',args.dotnet,'--library',out/'native','--output',out/'npc-processes'],'npc-processes')
run(['python3',root/'tools/modern_lua_business/verify_npc_economy_processes.py','--dotnet',args.dotnet,'--library',out/'native','--output',out/'economy-processes'],'economy-processes')
run(['python3',root/'tools/modern_lua_business/verify_npc_transfer_processes.py','--dotnet',args.dotnet,'--library',out/'native','--maps',args.maps.resolve(),'--output',out/'transfer-processes'],'transfer-processes')
native=json.loads((out/'native/build.json').read_text());command=native['command']
# Separate native Address/Undefined sanitizer pass. LeakSanitizer is not run:
# the managed execution environment uses tracing incompatible with its exit scan.
command.remove('-shared');command.remove('-fvisibility=hidden');command[command.index('-O2')]='-O1'
command[1:1]=['-g','-fno-omit-frame-pointer','-fsanitize=address,undefined']
command.insert(command.index('-lm'),str(root/'tests/BusinessScripts/native_bridge_test.c'));command[-1]=str(out/'native-sanitized-test')
run(command,'native-sanitizer-build');env['ASAN_OPTIONS']='detect_leaks=0';run([command[-1]],'native-sanitizer-test')
del env['ASAN_OPTIONS']
summary=dict(runtime='Lua 5.5.1',officialSourceSha256=native['sourceSha256'],managed=json.loads((out/'tests/report.json').read_text()),
             separateProcesses=4,persistedStateAndMessageEquality=True,nativeProtectedRuns=10000,nativeLifetimes=500,
             npcSeparateProcesses=4,npcLearningPersistedAndOldOptionsRejected=True,nativeDialogEntryCalls=4000,
             economySeparateProcesses=4,economyUpgradeForgetAndRelearnPersisted=True,
             nativeEconomicEntryCalls=2000,nativeTransferEntryCalls=3000,
             transferSeparateProcesses=4,transferWorldMembershipAndPartyPeacePersisted=True,
             mapsPackageSha256=hashlib.sha256(args.maps.read_bytes()).hexdigest(),
             addressAndUndefinedSanitizers='passed',leakSanitizer='not run: tracing-incompatible environment',
             sourceFiles={str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for folder in ['server-business/ModernLua','tools/modern_lua_business','tests/BusinessScripts'] for f in sorted((root/folder).rglob('*')) if f.is_file() and not {'obj','bin','__pycache__'}.intersection(f.parts)})
(out/'acceptance.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:v for k,v in summary.items() if k!='sourceFiles'},ensure_ascii=False,indent=2))
