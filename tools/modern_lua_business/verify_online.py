#!/usr/bin/env python3
"""Serial owned-session acceptance; no Godot/UI publication claim."""
import argparse,hashlib,json,os,pathlib,subprocess
p=argparse.ArgumentParser();p.add_argument('--archive',type=pathlib.Path,required=True);p.add_argument('--maps',type=pathlib.Path,required=True);p.add_argument('--dotnet',required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
root=pathlib.Path(__file__).resolve().parents[2];out=a.output.resolve()
if out.exists():raise SystemExit('fresh output required')
out.mkdir(parents=True);env={**os.environ,'DOTNET_CLI_HOME':str(out/'dotnet-home'),'DOTNET_SKIP_FIRST_TIME_EXPERIENCE':'1','DOTNET_CLI_TELEMETRY_OPTOUT':'1'};env.pop('BUSINESS_TEST_FILTER',None)
def run(cmd,name):
 r=subprocess.run([str(x) for x in cmd],cwd=root,env=env,capture_output=True,text=True);(out/(name+'.log')).write_text(r.stdout+r.stderr)
 if r.returncode:raise SystemExit(f'{name} failed; see log')
 return r.stdout
run(['python3',root/'tools/modern_lua_business/verify.py','--archive',a.archive.resolve(),'--maps',a.maps.resolve(),'--dotnet',a.dotnet,'--output',out/'modern-regressions'],'modern-regressions')
env['LD_LIBRARY_PATH']=str(out/'modern-regressions/native')
run([a.dotnet,'build',root/'tests/BusinessHost/Jianxia2.BusinessHost.Tests.csproj','-c','Release','-m:1','--nologo'],'online-build')
run([a.dotnet,root/'tests/BusinessHost/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll',root/'server-business/ModernLua/data/npc-learning',a.maps.resolve(),out/'online-tests'],'online-tests')
server=root/'server/bin/Release/net8.0/Jianxia2.Server.dll'
help_text=run([a.dotnet,server,'--help'],'legacy-help');assert help_text==(root/'tests/BusinessHost/legacy-help.golden.txt').read_text()
assert 'Loopback only' in run([a.dotnet,server,'--business-runtime','--help'],'business-help')
files=[*list((root/'server-business/Online').glob('*.cs')),*list((root/'server-business/Online').glob('*.csproj')),*list((root/'tests/BusinessHost').glob('*')),
 root/'server/Program.cs',root/'server/Storage.cs',root/'server/Jianxia2.Server.csproj',root/'shared/BusinessProtocol.cs',root/'shared/PasswordCredentials.cs',
 root/'server-business/ModernLua/NpcLearningService.cs',root/'server-business/ModernLua/Jianxia2.BusinessScripts.csproj',pathlib.Path(__file__).resolve()]
summary=dict(online=json.loads((out/'online-tests/report.json').read_text()),modern=json.loads((out/'modern-regressions/acceptance.json').read_text()),legacyDefaultHelpByteIdentical=True,
 mainServerBusinessModeBuilds=True,uiPublished=False,sourceFiles={str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for f in files if f.is_file()},
 boundary='Actual loopback account/owned-character/NPC sessions. Trusted offline initial state, no 3D mapping or public hosting assurance.')
(out/'acceptance.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in summary.items() if k not in ['sourceFiles','modern']},ensure_ascii=False,indent=2))
