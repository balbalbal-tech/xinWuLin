import argparse,hashlib,json,pathlib,shutil
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=pathlib.Path,required=True);p.add_argument('--assemblies',type=pathlib.Path,required=True);a=p.parse_args()
if a.stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(a.stage.parent).free<2*1024**3+128*1024**2:raise ValueError('disk_reserve')
files=['Jianxia2.Client.dll','Jianxia2.Client.pdb','Jianxia2.Shared.dll','Jianxia2.Shared.pdb','MobileAttributeProtocol.dll','MobileWorldProtocol.dll']
for n in files:
 if not(a.assemblies/n).is_file():raise ValueError('missing_assembly '+n)
a.stage.mkdir();(a.stage/'assemblies').mkdir()
for n in files:shutil.copyfile(a.assemblies/n,a.stage/'assemblies'/n)
for n in ['Map518RealLoader.csproj','project.godot','Probe.tscn','Probe.cs']:shutil.copyfile(HERE/n,a.stage/n)
for n in ['user-data','user-config','user-cache']:
 (a.stage/n).mkdir();(a.stage/n/'.gdignore').touch()
mp=json.loads((ROOT/'tests/Map518ClientRendering/resources/map.json').read_text());texture_root=a.stage/'assets/maps/textures';texture_root.mkdir(parents=True)
for v in mp['textures'].values():
 src=ROOT/v['path'].removeprefix('res://');dst=texture_root/src.name
 shutil.copyfile(src,dst);v['path']='res://assets/maps/textures/'+src.name
out=a.stage/'assets/maps/10518_tianlao';out.mkdir()
(out/'map.json').write_text(json.dumps(mp,ensure_ascii=False,sort_keys=True)+'\n')
for source,name in [('Map518ClientRendering','rendering'),('Map518ClientNavigation','navigation'),('Map518ClientGround','ground')]:shutil.copyfile(ROOT/f'tests/{source}/resources/{name}.json.gz',out/f'{name}.json.gz')
source_files=list((ROOT/'client/World').glob('MapLoader*.cs'))+[ROOT/f'client/World/{n}.cs' for n in ['SourceMaterials','SourceRenderOrder','SourceGroundSampler']]+[ROOT/f'shared/{n}.cs' for n in ['NavigationMesh','New_MapBundleIdentityContract','New_ConfiguredJsonInput','New_ConfiguredWorldAssetBudget']]
manifest=dict(status='ISOLATED_REAL_LOADER_NOT_OPEN',assemblies={n:hashlib.sha256((a.stage/'assemblies'/n).read_bytes()).hexdigest() for n in files},sourceChecksums={str(f.relative_to(ROOT)):hashlib.sha256(f.read_bytes()).hexdigest() for f in source_files},resourceHashes={str(f.relative_to(a.stage)):hashlib.sha256(f.read_bytes()).hexdigest() for f in (a.stage/'assets').rglob('*') if f.is_file()},mapOpened=False)
(a.stage/'receipt.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps(dict(stage=str(a.stage),sourceFiles=len(source_files),resourceFiles=len(manifest['resourceHashes']))))
