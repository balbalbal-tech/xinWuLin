"""Prepare only. Never start Godot, create a lock, or alter runtime assets."""
import argparse,hashlib,json,pathlib,shutil
p=argparse.ArgumentParser();p.add_argument('--stage',type=pathlib.Path,required=True);a=p.parse_args();here=pathlib.Path(__file__).resolve().parent
assert not a.stage.exists(),'stage must not exist'
assert shutil.disk_usage(a.stage.parent).free>=2*1024**3+256*1024**2,'preserve disk floor plus import reserve'
source=here/'resources';m=json.loads((source/'manifest.json').read_text())
assert hashlib.sha256((source/'tianlao518.gltf').read_bytes()).hexdigest()==m['gltfSha256']
for r in m['textures']:
 b=(source/r['path']).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
a.stage.mkdir();shutil.copytree(source,a.stage/'resources')
# Explicit importer settings preserve original RGBA bytes rather than bleeding
# RGB into transparent borders. Generated cache paths follow Godot's importer.
for relative in sorted({r['path'] for r in m['textures']} | {'tianlao518.gltf'}):
 uri='res://resources/'+relative
 is_scene=relative.endswith('.gltf')
 imported='res://.godot/imported/'+pathlib.Path(relative).name+'-'+hashlib.md5(uri.encode()).hexdigest()+('.scn' if is_scene else '.ctex')
 params='import_script/path="res://post_import.gd"' if is_scene else 'compress/mode=0\nmipmaps/generate=false\nprocess/fix_alpha_border=false\nprocess/premult_alpha=false'
 (a.stage/'resources'/(relative+'.import')).write_text('[remap]\nimporter="'+('scene' if is_scene else 'texture')+'"\ntype="'+('PackedScene' if is_scene else 'CompressedTexture2D')+'"\npath="'+imported+'"\n\n[deps]\nsource_file="'+uri+'"\ndest_files=["'+imported+'"]\n\n[params]\n'+params+'\n')
for name in ('user-data','user-config','user-cache'):
 (a.stage/name).mkdir()
 # Hide user data from the project resource scanner.
 (a.stage/name/'.gdignore').touch()
for f in (here/'engine').iterdir():shutil.copyfile(f,a.stage/f.name)
(a.stage/'PREPARED.json').write_text(json.dumps({'status':'PREPARED_NOT_RUN','sourceGltfSha256':m['gltfSha256'],'readiness':'Requires parent-verified current shared runtime lock, exclusive runtime window and unchanged existing guard before engine execution.','mapOpened':False},indent=2)+'\n')
print('PREPARED_NOT_RUN',a.stage)
