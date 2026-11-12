"""Prepare a fresh offline build; never invoke SDK, game or network."""
import argparse,json,hashlib,shutil,html
from pathlib import Path
P=Path(__file__).resolve().parent
h=lambda f:hashlib.sha256(f.read_bytes()).hexdigest()
def main():
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path,required=True);a.add_argument('--sdk',type=Path,required=True);a.add_argument('--feed',type=Path,required=True);a.add_argument('--out',type=Path,required=True);a=a.parse_args()
 root=a.repo.resolve();out=a.out.resolve();sdk=a.sdk.resolve();feed=a.feed.resolve();assert not out.exists()
 rows=json.loads((P/'COMPILE-INPUTS.json').read_text());checked=[]
 for row in rows:
  if row['path']=='NuGet.Config':continue # machine-local feed config is deliberately regenerated
  f=root/row['path'];assert f.is_relative_to(root) and f.stat().st_size==row['bytes'] and h(f)==row['sha256'],row['path'];checked.append((f,row['path']))
 for name in ['Godot.NET.Sdk','Godot.SourceGenerators','GodotSharp','GodotSharpEditor']:assert (feed/(name+'.4.6.3.nupkg')).is_file()
 out.mkdir();project=out/'project'
 for f,rel in checked:d=project/rel;d.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,d)
 (project/'NuGet.Config').write_text('<configuration><packageSources><clear/><add key="offline" value="'+html.escape(str(feed),quote=True)+'"/></packageSources></configuration>\n')
 for n in ['Directory.Build.props','Directory.Build.targets']:shutil.copyfile(P/'build'/n,project/n)
 shutil.copyfile(P/'build/global.json',out/'global.json')
 commands=[[str(sdk/'dotnet'),'restore',str(project/'client/Jianxia2.Client.csproj'),'--configfile',str(project/'NuGet.Config'),'--packages',str(out/'packages'),'--disable-parallel','-p:NuGetAudit=false','-p:UseSharedCompilation=false','-m:1','-nr:false'],[str(sdk/'dotnet'),'build',str(project/'client/Jianxia2.Client.csproj'),'--no-restore','-c','Debug','-p:UseSharedCompilation=false','-p:NuGetAudit=false','-m:1','-nr:false']]
 (out/'PREPARED-COMMANDS.json').write_text(json.dumps({'status':'PREPARED_NOT_RUN','commands':commands,'source_files_verified':len(checked),'nuget_config':'regenerated local feed; original hash retained as historical identity'},indent=2)+'\n');print('PREPARED_NOT_RUN')
if __name__=='__main__':main()
