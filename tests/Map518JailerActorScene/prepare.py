"""Build an isolated real ActorView + original static scene fixture, not a map registration."""
from pathlib import Path
import argparse,subprocess,sys,json,hashlib,shutil
root=Path(__file__).resolve().parents[2];here=Path(__file__).parent
p=argparse.ArgumentParser();p.add_argument('--stage',type=Path,required=True);a=p.parse_args()
subprocess.run([sys.executable,str(root/'tests/Map518JailerActorView/prepare.py'),'--stage',str(a.stage)],check=True)
source=root/'tests/Map518EngineResources/resources';manifest=json.loads((source/'manifest.json').read_text())
binding=json.loads((root/'tests/Map518JailerSkin/resources/scene-binding.json').read_text())
assert binding['mapId']==518 and binding['spawnId']==46875 and binding['prototypeId']==4379
report=root/'docs/map518-jailer-source-boundary-20261108/source-report.json'
assert hashlib.sha256(report.read_bytes()).hexdigest()==binding['sourceReportSha256']
s=json.loads(report.read_text())['spawn'];assert binding['sourcePosition']==[s['x'],s['y'],s['z']]
assert binding['enginePosition']==[s['x'],s['y'],-s['z']]
assert all(binding[k] is False for k in ['headingApplied','combatEnabled','interactionEnabled','travelGranted','mapOpened','visualAccepted'])
scene=a.stage/'scene';scene.mkdir()
for path,digest in [('tianlao518.gltf',binding['sceneGltfSha256'])]+[(r['path'],r['sha256']) for r in manifest['textures']]:
 f=source/path;assert hashlib.sha256(f.read_bytes()).hexdigest()==digest
 target=scene/path;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,target)
(a.stage/'scene-binding.json').write_text(json.dumps(binding,indent=2)+'\n')
shutil.copyfile(here/'Probe.cs',a.stage/'Probe.cs')
print('Original scene/texture/source-position fixture verified; authority remains absent.')
