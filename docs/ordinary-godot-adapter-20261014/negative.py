"""Run only after SDK slot authorization. Isolated compiled production negative controls."""
from pathlib import Path
import subprocess,shutil,os,json,hashlib
R=Path(__file__).resolve().parent; S=R/'source'; D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
rel='client/Networking/OrdinaryObjects/New_OrdinaryRenderProjection.cs'
cases=[
 ('admit_unknown_creature_model','loc.ModelId != 4075','false','unknown_asset'),
 ('admit_unknown_player_config','p.CreateConfigId != 1011','false','unknown_player_asset'),
 ('ignore_equipment','p.VisibleEquipment.Count != 0','false','equipment_without_asset_provider'),
 ('ignore_instance','loc.InstanceGuidConsumedDiscarded != instance','false','wrong_instance'),
 ('ignore_attachment','loc.AttachGuid != default','false','unsupported_attachment'),
]
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),TMPDIR=str(R/'tmp'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_USE_MSBUILD_SERVER='0',DOTNET_CLI_TELEMETRY_OPTOUT='1')
rows=[]
for name,before,after,label in cases:
 T=R/'negative-work'/name
 shutil.copytree(S,T,ignore=shutil.ignore_patterns('bin','obj'),dirs_exist_ok=True)
 p=T/rel;original=p.read_text();assert original.count(before)==1;p.write_text(original.replace(before,after))
 log=R/'logs'/('negative-'+name+'-build.log');run=R/'logs'/('negative-'+name+'-run.log')
 with log.open('w') as f:r=subprocess.run([D,'build',str(T/'tests/OrdinaryRenderProjection/OrdinaryRenderProjection.csproj'),'-c','Debug','--configfile',str(S/'NuGet.Config'),'-m:1','-nr:false','-p:UseSharedCompilation=false'],env=env,stdout=f,stderr=subprocess.STDOUT)
 assert r.returncode==0,name+' did not compile'
 with run.open('w') as f:r=subprocess.run([D,str(T/'tests/OrdinaryRenderProjection/bin/Debug/net8.0/OrdinaryRenderProjection.dll')],env=env,stdout=f,stderr=subprocess.STDOUT)
 assert r.returncode!=0 and 'Exception: '+label in run.read_text(),name+' did not hit target'
 rows.append(dict(name=name,target=label,sourceSha256=hashlib.sha256(p.read_bytes()).hexdigest(),exitCode=r.returncode,buildLog=str(log.relative_to(R)),runLog=str(run.relative_to(R))))
(R/'NEGATIVE_RESULTS.json').write_text(json.dumps(rows,indent=2)+'\n');print('PASS',len(rows),'compiled negatives')
