"""Isolated finite-operation mutations; restore source in finally; no dependency edits."""
from pathlib import Path
import hashlib,json,os,subprocess
R=Path(__file__).resolve().parent
P=R/'source/server/GS/WorldSetTime24/Recovered_WorldSetTime24.cs';original=P.read_bytes()
mutations=[
 ('mask31','(frame & 15u)','(frame & 31u)','gate 00000010 uses low bits without signed positivity'),
 ('mask1','(frame & 15u)','(frame & 1u)','non-gate 00000002 performs no time call or store'),
 ('invert-gate','if ((frame & 15u) != 0)','if ((frame & 15u) == 0)','non-gate 00000001 performs no time call or store'),
 ('invent-positive-frame','if ((frame & 15u) != 0)','if (unchecked((int)frame) <= 0 || (frame & 15u) != 0)','gate 00000000 uses low bits without signed positivity'),
 ('time-before-gate','if ((frame & 15u) != 0) return null;\n\n        long sampledTime = time.CallTimeNull44b9d8();','long sampledTime = time.CallTimeNull44b9d8();\n        if ((frame & 15u) != 0) return null;','non-gate 00000001 performs no time call or store'),
 ('cache-global-base','ulong storeGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);','ulong storeGlobal = frameGlobal;','time provider changes global and fresh destination receives store'),
 ('wrong-frame-field','checked(frameGlobal + 0x1c)','checked(frameGlobal + 0x24)','gate 00000010 uses low bits without signed positivity'),
 ('wrong-store-field','checked(storeGlobal + 0x24)','checked(storeGlobal + 0x1c)','gate 00000010 uses low bits without signed positivity'),
 ('skip-store','memory.Write32(checked(storeGlobal + 0x24), unchecked((uint)sampledTime));','_ = storeGlobal;','gate 00000010 uses low bits without signed positivity'),
 ('checked-time-truncate','unchecked((uint)sampledTime)','checked((uint)sampledTime)','full time -1 is returned and only low32 stored'),
 ('truncate-full-return','return sampledTime;','return unchecked((uint)sampledTime);','full time -1 is returned and only low32 stored'),
 ('minus-one-is-skip','ulong storeGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);','if (sampledTime == -1) return null;\n        ulong storeGlobal = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);','full time -1 is returned and only low32 stored'),
 ('time-failure-is-skip','long sampledTime = time.CallTimeNull44b9d8();','long sampledTime; try { sampledTime = time.CallTimeNull44b9d8(); } catch { return null; }','time exception propagates before second global read and store'),
 ('write-failure-is-success','memory.Write32(checked(storeGlobal + 0x24), unchecked((uint)sampledTime));','try { memory.Write32(checked(storeGlobal + 0x24), unchecked((uint)sampledTime)); } catch { }','write failure cannot return success or reach continuation'),
 ('double-time-call','long sampledTime = time.CallTimeNull44b9d8();','_ = time.CallTimeNull44b9d8();\n        long sampledTime = time.CallTimeNull44b9d8();','gate 00000010 uses low bits without signed positivity'),
 ('fabricated-zero-time','long sampledTime = time.CallTimeNull44b9d8();','long sampledTime = 0;','gate 00000010 uses low bits without signed positivity'),
 ('clamp-negative-time','long sampledTime = time.CallTimeNull44b9d8();','long sampledTime = Math.Max(0, time.CallTimeNull44b9d8());','full time -1 is returned and only low32 stored'),
 ('null-after-store','return sampledTime;','return null;','gate 00000010 uses low bits without signed positivity'),
]
env=dict(os.environ,DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true')
D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,expected in mutations:
    text=original.decode();assert text.count(before)==1,(name,text.count(before));P.write_text(text.replace(before,after))
    with (R/f'logs/negative-{name}-build.log').open('w') as out:
        build=subprocess.run([D,'build','source/tests/GsWorldSetTime24/GsWorldSetTime24.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
    assert build.returncode==0,(name,'mutation must compile')
    with (R/f'logs/negative-{name}-run.log').open('w') as out:
        run=subprocess.run([D,'source/tests/GsWorldSetTime24/bin/Debug/net8.0/GsWorldSetTime24.dll'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT,timeout=30)
    log=(R/f'logs/negative-{name}-run.log').read_text();assert run.returncode==1 and 'FAIL '+expected+':' in log,(name,run.returncode,log)
    results.append(dict(mutation=name,buildExit=build.returncode,runExit=run.returncode,requiredFailure=expected,mutatedSha256=hashlib.sha256(P.read_bytes()).hexdigest(),failedTests=[x for x in log.splitlines() if x.startswith('FAIL ')]))
    print('REJECTED',name,flush=True)
finally:
 P.write_bytes(original)
 with (R/'logs/negative-shutdown.log').open('w') as out:subprocess.run([D,'build-server','shutdown'],cwd=R,env=env,stdout=out,stderr=subprocess.STDOUT)
 assert P.read_bytes()==original
(R/'logs/negatives.json').write_text(json.dumps({'originalSha256':hashlib.sha256(original).hexdigest(),'restoredSourceMatches':True,'mutations':results},indent=2)+'\n')
print('PASS',len(results),'negative controls; production source restored')
