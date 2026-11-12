"""Verify published evidence; optionally prepare compile inputs. Never launches SDK/native."""
import argparse,base64,hashlib,json,shlex,shutil,zipfile
from pathlib import Path
P=Path(__file__).resolve().parent

def verify(repo=None):
 v=json.loads((P/'ACTUAL-VALIDATION.json').read_text());e=json.loads((P/'EXPECTED.json').read_text());r=json.loads((P/'ACTUAL-REPORT.json').read_text());loaded=json.loads((P/'ACTUAL-LOADED-PROJECTION.json').read_text());identity=json.loads((P/'SOURCE-IDENTITY.json').read_text())
 assert [v[k] for k in ['guard_exit','actual_engine_exit','outer_exit']]==[0,0,0]
 assert v['postflight_empty_scans']==2 and v['final_scans']==[[],[]]
 for name,pin in v['actual_files'].items():
  b=(P/name).read_bytes();assert len(b)==pin['bytes'] and hashlib.sha256(b).hexdigest()==pin['sha256']
 assert r==dict(scope='FINITE_REAL_MAP25_NATIVE_LOADER_ONLY',checks=e['labels'],draws=6965,textures=887,meshes=2322,materials=887,triangles=3067,tilemapDraws=1490,animationInstances=160,catalog=False,serverNegotiation=False,playerEntry=False,gpuRendering=False)
 labels=[s for s in (P/'ACTUAL-RUN.log').read_text().splitlines() if s.startswith(('LOADED ','CHECK ','PASS '))]
 assert labels==['LOADED FINITE MAP25 EXACT ASSEMBLIES']+['CHECK '+s for s in e['labels']]+['PASS FINITE REAL MAP25 LOADER']
 assert (P/'ACTUAL-RUN.log').read_bytes()==(P/'ACTUAL-ENGINE.log').read_bytes()
 assert not any(x.lstrip().startswith(('ERROR:','SCRIPT ERROR:')) for x in (P/'ACTUAL-RUN.log').read_text().splitlines())
 receipts=json.loads((P/'ACTUAL-RECEIPT-PROJECTIONS.json').read_text())['stages']
 for stage in receipts.values():
  calls=stage['projection']['tool_calls'];assert calls[-1]['result']['exit_code']==0
  output=''.join(c['result'].get('output','') for c in calls)
  assert json.loads(output)['result_sha256']==stage['original_result']['sha256']
  assert stage['result_projection']['failure'] is None
  assert all(x['exit_code']==0 for x in stage['result_projection']['stages'])
 assert v['independent_post_scans']==3 and v['original_identity_gone'] and v['lock_reacquired_released']
 assert len(loaded['assemblies'])==6 and len({x['name'] for x in loaded['assemblies']})==6
 assert loaded['memoryPeHashProven'] is False and loaded['actualBackingPathProvenForMappedModules'] is False
 for row in identity['sources']:
  f=P/Path(row['repo_path']).name if row['repo_path'].startswith('tests/') else (repo/row['repo_path'] if repo else None)
  if f:
   b=f.read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],str(f)
 if repo:
  i=json.loads((P/'INPUTS.json').read_text())
  for row in i['cores']+i['textures']+[i['configuration']]:
   b=(repo/row['repo_path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['repo_path']
 return identity,loaded

def prepare(a):
 identity,loaded=verify(a.repo);assert not a.out.exists();refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 api=a.engine_root/'GodotSharp/Api/Debug/GodotSharp.dll'
 for path,name in [(a.shared,'Jianxia2.Shared'),(api,'GodotSharp')]:assert hashlib.sha256(path.read_bytes()).hexdigest()==next(x for x in loaded['assemblies'] if x['name']==name)['deploymentSha256']
 a.out.mkdir(mode=0o700)
 pkg=a.engine_root/'GodotSharp/Tools/nupkgs/Godot.SourceGenerators.4.6.3.nupkg'
 with zipfile.ZipFile(pkg) as z:
  names=[n for n in z.namelist() if n.endswith('/Godot.SourceGenerators.dll')];assert len(names)==1;(a.out/'Godot.SourceGenerators.dll').write_bytes(z.read(names[0]))
 commands=[]
 for stage,name,files in [('loader','FiniteMap25Loader',identity['loader_sources']),('bootstrap','Map25IdentityBootstrap',identity['bootstrap_sources'])]:
  root=a.out/stage;project=root/'project';project.mkdir(parents=True);(root/'generated').mkdir();source=[]
  for rel in files:
   relative=Path('source')/rel if '/' in rel else Path(rel);src=a.repo/rel if '/' in rel else P/rel;dest=project/relative;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dest);source.append(dest)
  prefix=str(project)+'/'
  config=root/'generator.editorconfig';config.write_text('is_global = true\nbuild_property.ProjectDir = '+prefix+'\nbuild_property.GodotProjectDir = '+prefix+'\nbuild_property.GodotProjectDirBase64 = '+base64.b64encode(prefix.encode()).decode()+'\nbuild_property.GodotSourceGenerators = enabled\nbuild_property.IsGodotToolsProject = false\n')
  extra=[a.shared,api]+([a.out/'loader/FiniteMap25Loader.dll'] if stage=='bootstrap' else [])
  args=['/nologo','/nostdlib+','/langversion:12','/nullable:enable','/target:library','/deterministic+','/debug:portable','/checksumalgorithm:SHA256','/embed','/utf8output','/define:DEBUG;TRACE;GODOT;GODOT4;GODOT4_6;GODOT4_6_3','/out:'+str(root/(name+'.dll')),'/refout:'+str(root/(name+'.ref.dll')),'/pdb:'+str(root/(name+'.pdb')),'/generatedfilesout:'+str(root/'generated'),'/analyzer:'+str(a.out/'Godot.SourceGenerators.dll'),'/analyzerconfig:'+str(config)]+['/reference:'+str(p) for p in refs+extra]+list(map(str,source))
  rsp=root/'compile.rsp';rsp.write_text('\n'.join('"'+s+'"' for s in args)+'\n');commands.append(dict(stage=stage,command=shlex.join([str(a.sdk/'dotnet'),str(a.sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'@'+str(rsp)])))
 print(json.dumps(dict(commands=commands,executed=False,next='Use bounded compile supervision and raw PE/PDB/ScriptPath verification. Native requires a fresh actual-artifact contract and separate bounded deployment; see README.'),indent=2))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path);p.add_argument('--sdk',type=Path);p.add_argument('--engine-root',type=Path);p.add_argument('--shared',type=Path);p.add_argument('--out',type=Path);a=p.parse_args()
 for k in ['repo','sdk','engine_root','shared','out']:
  if getattr(a,k):setattr(a,k,getattr(a,k).resolve())
 verify(a.repo)
 if a.out:
  assert a.repo and a.sdk and a.engine_root and a.shared;prepare(a)
 else:print('STATIC EVIDENCE VERIFIED; no SDK/native execution')
