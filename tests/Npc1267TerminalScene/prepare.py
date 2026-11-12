"""Materialize an isolated recipe; never starts SDK/Godot, installs or downloads."""
from pathlib import Path
import argparse,base64,hashlib,json,shutil,zipfile
D=Path(__file__).resolve().parent

def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def checked(p,row):
 assert p.is_file()and p.stat().st_size==row['bytes']and sha(p)==row['sha256'],str(p)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--godot',type=Path,required=True,help='Official4.6.3 mono distribution directory');ap.add_argument('--shared',type=Path,required=True,help='Directory containing pinned Jianxia2.Shared DLL/PDB');ap.add_argument('--font',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args()
 for k,v in vars(a).items():setattr(a,k,v.resolve())
 assert not a.out.exists(),'fresh output required'
 spec=json.loads((D/'source-contract.json').read_text());sources=[]
 for row in spec['sources']:
  p=(a.repo/row['repo_path'])if row['source']=='repository'else D/row['project_path'];checked(p,row);sources.append((p,row))
 deps={r['name']:r for r in spec['dependencies']};api=a.godot/'GodotSharp/Api/Debug';paths={n:(a.shared/n)for n in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']};paths.update({n:api/n for n in ['GodotSharp.dll','GodotSharpEditor.dll']});paths['simhei.ttf']=a.font;paths['SourcePages.json']=D/'fixture-data/SourcePages.json'
 for n,p in paths.items():checked(p,deps[n])
 for name,p in [('GodotPlugins',api/'GodotPlugins.dll'),('System.Private.CoreLib',a.sdk/'shared/Microsoft.NETCore.App/8.0.34/System.Private.CoreLib.dll')]:checked(p,{k.lower():v for k,v in next(m for m in spec['observed_modules']if m['Name']==name)['Disk'].items()})
 archive=a.godot/'GodotSharp/Tools/nupkgs/Godot.SourceGenerators.4.6.3.nupkg';assert sha(archive)=='491c0b9f12582b5044af9034a3bff7e6d9d3fa7f9902f9ad50e55c0483bf5d3d'
 refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 csc=a.sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll';assert csc.is_file()
 a.out.mkdir();project=a.out/'project';project.mkdir();binary=project/'.godot/mono/temp/bin/Debug';binary.mkdir(parents=True)
 for p,row in sources:
  dest=project/row['project_path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
 for n,p in paths.items():
  dest=project/('assets/fonts/simhei.ttf'if n=='simhei.ttf'else 'fixture-data/SourcePages.json')if n in ['simhei.ttf','SourcePages.json']else binary/n;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,dest)
 for n in ['Bootstrap.tscn','project.godot']:shutil.copyfile(D/n,project/n)
 for n in ['Npc1267ReadingScene.deps.json','Npc1267ReadingScene.runtimeconfig.json']:shutil.copyfile(D/n,binary/n)
 with zipfile.ZipFile(archive)as z:
  names=[n for n in z.namelist()if n.endswith('/Godot.SourceGenerators.dll')];assert len(names)==1;(a.out/'Godot.SourceGenerators.dll').write_bytes(z.read(names[0]))
 (a.out/'generated').mkdir();(a.out/'ref').mkdir();(a.out/'runtime').mkdir()
 identity=dict(version=1,assembly='Npc1267ReadingScene',sources=spec['sources'],portable_packaging=True);(a.out/'input-identity.json').write_text(json.dumps(identity,separators=(',',':'))+'\n')
 root=str(project)+'/';config='is_global = true\nbuild_property.TargetFramework = net8.0\nbuild_property.RootNamespace = Npc1267ReadingScene\n'+''.join('build_property.'+k+' = '+v+'\n'for k,v in [('GodotProjectDir',root),('ProjectDir',root),('GodotProjectDirBase64',base64.b64encode(root.encode()).decode()),('GodotDisabledSourceGenerators',''),('GodotSourceGenerators',''),('IsGodotToolsProject','')]);(a.out/'generator.editorconfig').write_text(config)
 def q(p):return '"'+str(p)+'"'
 args=['-target:library','-nologo','-nostdlib+','-langversion:12','-nullable:enable','-checked+','-unsafe-','-warnaserror+','-warn:8','-platform:anycpu','-checksumalgorithm:SHA256','-deterministic+','-optimize-','-debug:portable','-embed','-out:'+q(binary/'Npc1267ReadingScene.dll'),'-pdb:'+q(binary/'Npc1267ReadingScene.pdb'),'-refout:'+q(a.out/'ref/Npc1267ReadingScene.dll')]+['-r:'+q(p)for p in refs+[api/'GodotSharp.dll',a.shared/'Jianxia2.Shared.dll']]+['-analyzer:'+q(a.out/'Godot.SourceGenerators.dll'),'-analyzerconfig:'+q(a.out/'generator.editorconfig'),'-generatedfilesout:'+q(a.out/'generated'),'-resource:'+q(a.out/'input-identity.json')+',Npc1267ReadingScene.InputIdentity,private']+[q(project/r['project_path'])for _,r in sources]
 (a.out/'compile.rsp').write_text('\n'.join(args)+'\n');(a.out/'recipe.json').write_text(json.dumps({k:str(v)for k,v in vars(a).items()},indent=2)+'\n');print('PREPARED_ONLY: 16 fixed sources; no compiler or engine started')
if __name__=='__main__':main()
