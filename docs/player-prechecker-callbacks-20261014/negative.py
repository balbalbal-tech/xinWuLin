from pathlib import Path
import subprocess,json,hashlib
r=Path(__file__).resolve().parent
p=r/'source/server/GS/PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs';original=p.read_bytes()
mutations=[('threshold-equality','if(unchecked(now-prior)<=0x3f48u)','if(unchecked(now-prior)<0x3f48u)','strict equality 16200 returns before owner'),('stale-frame','uint fresh=Frame4d4a8a();','uint fresh=now;','16201 actual enqueue and fresh post-queue frame'),('skip-unlink','node.Recovered_UnlinkAt4f2344();','/* intentionally omit unlink */','candidate must be a detached non-sentinel node')]
results=[]
try:
 for name,before,after,failure in mutations:
  text=original.decode();assert text.count(before)==1;p.write_text(text.replace(before,after))
  cmd=f'''export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1; D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet; "$D" build source/tests/GsPlayerPreCheckerCallbacks/GsPlayerPreCheckerCallbacks.csproj -c Debug --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > logs/negative-{name}-build.log 2>&1 && "$D" source/tests/GsPlayerPreCheckerCallbacks/bin/Debug/net8.0/GsPlayerPreCheckerCallbacks.dll > logs/negative-{name}-run.log 2>&1'''
  code=subprocess.run(['bash','-c',cmd],cwd=r).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and failure in log,(name,code,log)
  results.append({'mutation':name,'exit':code,'expected':failure,'mutated_sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print(results)
