"""Run the real Godot controller against explicit synthetic branch fixtures."""
from pathlib import Path
import hashlib,json,os,subprocess,sys,tempfile
root=Path(__file__).resolve().parents[2]
config=json.loads(Path(sys.argv[1]).read_text());output=Path(sys.argv[2]).resolve();output.mkdir(parents=True,exist_ok=False)
env=os.environ.copy();env.update(config['environment'])
files=[p for directory in ['client','shared'] for p in (root/directory).rglob('*') if p.is_file() and p.suffix in {'.cs','.csproj','.tscn'} and not {'.godot','bin','obj'}.intersection(p.parts)]
files+=list((root/'client/.godot/mono/temp/bin/Debug').glob('*.dll'))
def hashes():return {str(p.relative_to(root)):hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(files)}
before=hashes();(output/'inputs-before.json').write_text(json.dumps(before,indent=2)+'\n')
with tempfile.TemporaryDirectory(prefix='female-controller-probe-') as temp:
    for key,name in [('XDG_DATA_HOME','data'),('XDG_CONFIG_HOME','config'),('XDG_CACHE_HOME','cache')]:
        path=Path(temp)/name;path.mkdir();env[key]=str(path)
    env['FEMALE_STORY_CONTROLLER_REPORT']=str(output/'controller-report.json')
    with (output/'engine.log').open('w') as log:
        result=subprocess.run([config['godot'],'--headless','--audio-driver','Dummy','--path',str(root/'client'),'res://QA/FemaleStoryControllerProbe.tscn'],env=env,stdout=log,stderr=subprocess.STDOUT,timeout=90)
after=hashes();(output/'inputs-after.json').write_text(json.dumps(after,indent=2)+'\n')
report=json.loads((output/'controller-report.json').read_text()) if (output/'controller-report.json').exists() else {}
success=result.returncode==0 and report.get('success') is True and before==after
(output/'runner-report.json').write_text(json.dumps(dict(success=success,exitCode=result.returncode,stableInputs=before==after,checks=report.get('count'),scope='Actual Godot production controller with explicit scripted peer/race fixtures, no real gameplay or rendered-pixel claim'),indent=2)+'\n')
print('FEMALE_CONTROLLER_EXIT',0 if success else 1,flush=True);raise SystemExit(0 if success else 1)
