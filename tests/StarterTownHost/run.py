#!/usr/bin/env python3
"""Fresh reconstruction verification; run against an idle isolated test project."""
from pathlib import Path
import json,os,subprocess,sys,hashlib,datetime
root=Path(__file__).resolve().parents[2];os.chdir(root)
mode=sys.argv[1];out=Path(sys.argv[2]).resolve();out.mkdir(parents=True,exist_ok=False)
tools=json.loads((root/'tests/StarterTownClient/reconstructed-tools.json').read_text());tools['mapsSha256']='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585';env=dict(os.environ);env.update(tools['environment']);env['DOTNET_CLI_TELEMETRY_OPTOUT']='1'
for key in ['native','maps']:
 p=Path(tools[key]);assert hashlib.sha256(p.read_bytes()).hexdigest()==tools[key+'Sha256'],key
cmd=[tools['dotnet'],'build','tests/StarterTownHost/StarterTownHost.Tests.csproj','-m:1','-p:BuildInParallel=false','-p:UseSharedCompilation=false','-nodeReuse:false','--verbosity','minimal'] if mode=='build' else [tools['dotnet'],'tests/StarterTownHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll',str(root),tools['maps'],str(out/'suite')]
manifest=[]
for folder in ['server-business/Online','shared','tests/StarterTownHost','client/Business']:
 for p in (root/folder).rglob('*'):
  if p.is_file() and p.suffix in {'.cs','.csproj','.py'} and not any(part in {'bin','obj','.godot','__pycache__'} for part in p.parts):manifest.append({'path':str(p.relative_to(root)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(out/'sources.json').write_text(json.dumps(manifest,indent=2)+'\n')
with (out/'run.log').open('w') as log:rc=subprocess.call(cmd,env=env,stdout=log,stderr=subprocess.STDOUT)
(out/'execution.json').write_text(json.dumps({'reconstruction':True,'mode':mode,'exit':rc,'completedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat()},indent=2)+'\n')
print('exit',rc);print((out/'run.log').read_text()[-5500:]);raise SystemExit(rc)
