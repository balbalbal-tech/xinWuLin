"""Package original jailer glTF for unchanged real SourceModelLoader path policy."""
from pathlib import Path
import argparse,json,hashlib,shutil
root=Path(__file__).resolve().parents[2];here=Path(__file__).parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);a=p.parse_args();assert not a.stage.exists();assert shutil.disk_usage(a.stage.parent).free>2*1024**3+128*1024**2
a.stage.mkdir();source=root/'tests/Map518JailerSkin/resources';asset=a.stage/'assets';asset.mkdir();original=a.stage/'original';original.mkdir();mapping=[]
manifest={'models':[{'scene':'res://assets/characters/'+n+'.gltf'} for n in ['npc_10092','wea_npc_10081_stick']]}
for target in [asset,original]:(target/'manifest.json').write_text(json.dumps(manifest)+'\n');(target/'textures').mkdir()
for name in ['npc_10092','wea_npc_10081_stick']:
 raw=(source/(name+'.gltf')).read_bytes();g=json.loads(raw)
 (original/(name+'.gltf')).write_bytes(raw)
 for out in [asset,original]:shutil.copyfile(source/(name+'.bin'),out/(name+'.bin'))
 for image in g['images']:
  old=image['uri'];data=(source/old).read_bytes();digest=hashlib.sha256(data).hexdigest();new='textures/'+digest[:16]+'.png'
  if (asset/new).exists():assert (asset/new).read_bytes()==data,'prefix_collision'
  (asset/new).write_bytes(data);(original/old).write_bytes(data);image['uri']=new
  mapping.append({'model':name,'oldUri':old,'newUri':new,'bytes':len(data),'sha256':digest})
 (asset/(name+'.gltf')).write_text(json.dumps(g,separators=(',',':')))
 # URI rewrite only. All remaining glTF fields and binary bytes stay identical.
 for image,old in zip(g['images'],json.loads(raw)['images']):image['uri']=old['uri']
 assert g==json.loads(raw)
for name in ['Probe.cs','Probe.tscn','project.godot','Map518JailerClientLoader.csproj','NuGet.Config']:shutil.copyfile(here/name,a.stage/name)
(a.stage/'Source').mkdir();checksums={}
for name in ['SourceModelLoader.cs','AssetFile.cs']:
 b=(root/'client/World'/name).read_bytes();(a.stage/'Source'/name).write_bytes(b);checksums['Source/'+name]=hashlib.sha256(b).hexdigest()
r={'sourceChecksums':checksums,'imageUriMapping':mapping,'resourceHashes':{str(f.relative_to(a.stage)):hashlib.sha256(f.read_bytes()).hexdigest() for d in [asset,original] for f in d.rglob('*') if f.is_file()},'mapOpened':False,'productionAssetsChanged':False}
(a.stage/'receipt.json').write_text(json.dumps(r,indent=2)+'\n');print(json.dumps({'sources':len(checksums),'imagesRebound':len(mapping),'stage':str(a.stage)}))
