"""Isolated production mutations; genuine pinned task dependencies remain untouched."""
from pathlib import Path
import hashlib,json,os,subprocess
R=Path(__file__).resolve().parent
P=R/'source/server/GS/PlayerPreCheckerLeaves/Recovered_PlayerPreCheckerLeaves.cs';original=P.read_bytes()
mutations=[
 ('extra-manager-dereference','=> memory.Read64(ChatControllerInstanceGot);','=> memory.Read64(memory.Read64(ChatControllerInstanceGot));','manager getter returns static object address with one GOT read'),
 ('positive-K1-gate','if (firstKey == 0) return;','if (firstKey <= 0) return;','K1 negative nonzero permits fresh valid K2'),
 ('cache-K2-from-K1','int getterKey = unchecked((int)memory.Read32(manager));','int getterKey = firstKey;','three independent keys use K2 source and K3 destination exact trace'),
 ('cache-K3-from-K2','int setterKey = unchecked((int)memory.Read32(manager));','int setterKey = getterKey;','three independent keys use K2 source and K3 destination exact trace'),
 ('invent-K2-zero-guard','ulong getterTask = checked(player + PlayerTaskMemberOffset);','if (getterKey == 0) return;\n        ulong getterTask = checked(player + PlayerTaskMemberOffset);','K2 zero is valid task0, not another manager guard'),
 ('invent-K3-zero-guard','ulong setterTask = checked(player + PlayerTaskMemberOffset);','if (setterKey == 0) return;\n        ulong setterTask = checked(player + PlayerTaskMemberOffset);','K3 zero is valid destination despite K1 nonzero'),
 ('positive-V-gate','if (capturedValue == 0) return;','if (capturedValue <= 0) return;','nonzero V -1 increments wrapping to 0'),
 ('checked-increment','unchecked(capturedValue + 1)','checked(capturedValue + 1)','nonzero V 2147483647 increments wrapping to -2147483648'),
 ('skip-incremented-zero','int setterKey = unchecked((int)memory.Read32(manager));','if (requested == 0) return;\n        int setterKey = unchecked((int)memory.Read32(manager));','nonzero V -1 increments wrapping to 0'),
 ('wrong-needSync','needSync: 0, accessCode: 0','needSync: 1, accessCode: 0','three independent keys use K2 source and K3 destination exact trace'),
 ('wrong-access-code','needSync: 0, accessCode: 0','needSync: 0, accessCode: 9','access0 mismatch uses genuine diagnostics, no store and normal caller continuation'),
 ('substitute-task-owner-for-P','ulong setterTask = checked(player + PlayerTaskMemberOffset);','ulong setterTask = checked(memory.Read64(getterTask + Recovered_PlayerTaskSetter.TaskOwnerOffset) + PlayerTaskMemberOffset);','saved input P determines both task members despite owner substitution'),
 ('bypass-real-setter','_ = tasks.SetSaveVal7e6212(setterTask, setterKey, requested, needSync: 0, accessCode: 0);','memory.Write32(checked(setterTask + (ulong)setterKey * 4), unchecked((uint)requested));','needSync0 still stores equal destination and invokes eligible mission'),
 ('swallow-setter-failure','_ = tasks.SetSaveVal7e6212(setterTask, setterKey, requested, needSync: 0, accessCode: 0);','try { _ = tasks.SetSaveVal7e6212(setterTask, setterKey, requested, needSync: 0, accessCode: 0); } catch { }','mission exception keeps store and callback prefix, no retry'),
 ('frame-instead-of-raw24','checked(global + 0x24)','checked(global + 0x1c)','raw subtraction 00000064-00000007 preserves low32'),
 ('checked-scalar-subtraction','unchecked(rawCounter - prior)','checked(rawCounter - prior)','raw subtraction 00000000-00000001 preserves low32'),
 ('invent-counter-seconds','unchecked(rawCounter - prior)','unchecked(rawCounter - prior) / 18u','raw subtraction 00000064-00000007 preserves low32'),
 ('prior-before-counter','uint rawCounter = memory.Read32(checked(global + 0x24));\n        uint prior = memory.Read32(checked(player + 0x300));','uint prior = memory.Read32(checked(player + 0x300));\n        uint rawCounter = memory.Read32(checked(global + 0x24));','scalar global identity and counter are captured once before prior read'),
]
env=dict(os.environ,DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true')
D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,expected in mutations:
    text=original.decode();assert text.count(before)==1,(name,text.count(before));P.write_text(text.replace(before,after))
    with (R/f'logs/negative-{name}-build.log').open('w') as out:
        build=subprocess.run([D,'build','source/tests/GsPlayerPreCheckerLeaves/GsPlayerPreCheckerLeaves.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
    assert build.returncode==0,(name,'mutation must compile')
    with (R/f'logs/negative-{name}-run.log').open('w') as out:
        run=subprocess.run([D,'source/tests/GsPlayerPreCheckerLeaves/bin/Debug/net8.0/GsPlayerPreCheckerLeaves.dll'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT,timeout=30)
    log=(R/f'logs/negative-{name}-run.log').read_text();assert run.returncode==1 and 'FAIL '+expected+':' in log,(name,run.returncode,log)
    results.append(dict(mutation=name,buildExit=build.returncode,runExit=run.returncode,requiredFailure=expected,mutatedSha256=hashlib.sha256(P.read_bytes()).hexdigest(),failedTests=[x for x in log.splitlines() if x.startswith('FAIL ')]))
    print('REJECTED',name,flush=True)
finally:
 P.write_bytes(original)
 with (R/'logs/negative-shutdown.log').open('w') as out:subprocess.run([D,'build-server','shutdown'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
 assert P.read_bytes()==original
(R/'logs/negatives.json').write_text(json.dumps({'originalSha256':hashlib.sha256(original).hexdigest(),'restoredSourceMatches':True,'mutations':results},indent=2)+'\n')
print('PASS',len(results),'negative controls; production source restored')
