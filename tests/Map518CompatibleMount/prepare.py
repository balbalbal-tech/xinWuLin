import argparse,hashlib,json,subprocess,sys,shutil
from pathlib import Path
root=Path(__file__).resolve().parents[2];here=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);p.add_argument('--source',type=Path,required=True);a=p.parse_args()
subprocess.run([sys.executable,str(root/'tests/Map518ClientMountAdmission/prepare.py'),'--stage',str(a.stage)],check=True)
shutil.copyfile(here/'Probe.cs',a.stage/'Probe.cs')
shutil.copyfile(a.stage/'maps.json',a.stage/'full-maps.json')
cfg=json.loads((a.stage/'maps.json').read_text());cfg['maps']=[m for m in cfg['maps'] if m['clientMapId'] in [67,518]];(a.stage/'maps.json').write_text(json.dumps(cfg,ensure_ascii=False)+'\n')
files=set();mp=a.source/'client/assets/maps/10067_yurongfeng';j=json.loads((mp/'map.json').read_text());files.update(mp/n for n in ['map.json','navigation.json.gz','ground.json.gz','rendering.json.gz'])
for t in j['textures'].values():
 f=a.source/'client'/t['path'].removeprefix('res://');assert hashlib.sha256(f.read_bytes()).hexdigest()==t['sha256'];files.add(f)
chars=a.source/'client/assets/characters';g=json.loads((chars/'player_unity_1011.gltf').read_text());files.update([chars/'manifest.json',chars/'player_unity_1011.gltf'])
for v in g['buffers']+g.get('images',[]):
 uri=v['uri'];assert not uri.startswith('/') and '..' not in uri and ':' not in uri;files.add(chars/uri)
files.add(a.source/'client/assets/fonts/simhei.ttf');pins={}
for f in sorted(files):
 rel=f.relative_to(a.source/'client');dest=a.stage/rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,dest);pins[str(rel)]={'bytes':f.stat().st_size,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()}
pop=a.source/'config/new-configured-world/population.packed.v1.json';shutil.copyfile(pop,a.stage/'population.json');pins['population.json']={'bytes':pop.stat().st_size,'sha256':hashlib.sha256(pop.read_bytes()).hexdigest()}
(a.stage/'resource-pins.json').write_text(json.dumps(pins,indent=2)+'\n');print(json.dumps({'resourceFiles':len(pins),'resourceBytes':sum(v['bytes'] for v in pins.values()),'textureRgbaBytes':sum(t['width']*t['height']*4 for t in j['textures'].values())}))
