from pathlib import Path
import subprocess,json,hashlib
r=Path(__file__).resolve().parent
p=r/'source/server/GS/PlayerLifetime/New_PlayerLifetime.cs';original=p.read_bytes()
mutations=[('discard-time','new New_PlayerVisitContext(player,regionTimeSeconds)','new New_PlayerVisitContext(player,0)','same immutable visit identity and exact signed64 Region sample'),('omit-saved-npc','context.BindNpc(npc.Value);','/* intentionally omit saved local */','saved NPC absent before resolution then carried'),('prefix-zero-npc','savedNpc??throw new InvalidOperationException("NPC has not yet been resolved for this visit.")','savedNpc??0','prefix cannot read an invented NPC')]
results=[]
try:
 for name,before,after,failure in mutations:
  text=original.decode();assert text.count(before)==1;p.write_text(text.replace(before,after))
  cmd=f'''export DOTNET_CLI_HOME="$PWD/dotnet-home" NUGET_PACKAGES="$PWD/nuget-packages" MSBUILDDISABLENODEREUSE=1; D=/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet; "$D" build source/tests/GsPlayerLifetime/GsPlayerLifetime.csproj -c Debug --configfile source/NuGet.Config -m:1 -nr:false -p:UseSharedCompilation=false > logs/negative-{name}-build.log 2>&1 && "$D" source/tests/GsPlayerLifetime/bin/Debug/net8.0/GsPlayerLifetime.dll > logs/negative-{name}-run.log 2>&1'''
  code=subprocess.run(['bash','-c',cmd],cwd=r).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and failure in log,(name,code,log)
  results.append({'mutation':name,'exit':code,'expected':failure,'mutated_sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print(results)
