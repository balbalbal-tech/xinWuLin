from pathlib import Path
import subprocess,json,hashlib
r=Path(__file__).resolve().parent
p=r/'source/server/GS/PlayerCallbackBinding/Recovered_PlayerCallbackBinding.cs';original=p.read_bytes()
mutations=[
 ('constructor-order','memory.Write32(checked(member+0x40008),0);\n        memory.Write64(checked(member+0x40010),0);','memory.Write64(checked(member+0x40010),0);\n        memory.Write32(checked(member+0x40008),0);','constructor timer-before-owner order'),
 ('bind-clock-before-owner','StoreOwnerAt51ed0e(member,suppliedOwner,memory);\n        ulong global=memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);\n        uint frame=memory.Read32(checked(global+0x1c));','ulong global=memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);\n        uint frame=memory.Read32(checked(global+0x1c));\n        StoreOwnerAt51ed0e(member,suppliedOwner,memory);','bind owner first then fresh frame'),
 ('skip-range-check','if(ranges.Any(r=>start<r.End&&r.Start<end))','if(ranges.Count<0)','partial projected Player range overlap rejected')]

results=[]
try:
 for name,before,after,failure in mutations:
  text=original.decode();assert text.count(before)==1;p.write_text(text.replace(before,after))
  cmd=f'''export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1; D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet; "$D" build source/tests/GsPlayerCallbackBinding/GsPlayerCallbackBinding.csproj -c Debug --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > logs/negative-{name}-build.log 2>&1 && "$D" source/tests/GsPlayerCallbackBinding/bin/Debug/net8.0/GsPlayerCallbackBinding.dll > logs/negative-{name}-run.log 2>&1'''
  code=subprocess.run(['bash','-c',cmd],cwd=r).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and failure in log,(name,code,log)
  results.append({'mutation':name,'exit':code,'expected':failure,'mutated_sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print(results)
