"""Use an existing authorized display for the ordinary female UI probe, no build."""
from pathlib import Path
import hashlib,json,os,subprocess,sys,tempfile
root=Path(__file__).resolve().parents[2]
cfg=json.loads(Path(sys.argv[1]).read_text())
output=Path(sys.argv[2]).resolve();output.mkdir(parents=True,exist_ok=False)
env=os.environ.copy();env.update(cfg['environment'])
if not env.get('DISPLAY') and not env.get('WAYLAND_DISPLAY'):raise RuntimeError('existing_display_required')
inputs=[p for d in ['client','shared'] for p in (root/d).rglob('*') if p.is_file() and p.suffix in {'.cs','.csproj','.gltf','.bin','.png','.ttf','.json','.tscn'} and not {'bin','obj','.godot','results','connector'}.intersection(p.parts)]
binaries=list((root/'client/.godot/mono/temp/bin/Debug').glob('*.dll'))
def hashes():return {str(p.relative_to(root)):hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(set(inputs+binaries))}
before=hashes();(output/'inputs-before.json').write_text(json.dumps(before,indent=2)+'\n')
with tempfile.TemporaryDirectory(prefix='female-ui-probe-') as temp:
    for key,name in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:
        path=Path(temp)/name;path.mkdir();env[key]=str(path)
    env['FEMALE_UI_OUTPUT']=str(output)
    with (output/'engine.log').open('w') as log:
        p=subprocess.run([cfg['godot'],'--path',str(root/'client'),'--audio-driver','Dummy','res://QA/FemaleCharacterUiProbe.tscn'],env=env,stdout=log,stderr=subprocess.STDOUT,timeout=180)
after=hashes();(output/'inputs-after.json').write_text(json.dumps(after,indent=2)+'\n')
log=(output/'engine.log').read_text();success=p.returncode==0 and before==after and 'FEMALE_CHARACTER_UI_PROBE PASS' in log and 'ERROR:' not in log
(output/'report.json').write_text(json.dumps(dict(success=success,exit=p.returncode,stable=before==after,scope='Rendered original controls and model; synthetic account transport; separate from live TCP',captures={p.name:hashlib.sha256(p.read_bytes()).hexdigest() for p in output.glob('*.png')}),indent=2)+'\n')
print('FEMALE_UI_EXIT',0 if success else 1,flush=True);raise SystemExit(0 if success else 1)
