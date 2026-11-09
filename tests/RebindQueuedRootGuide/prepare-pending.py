from pathlib import Path
import json,hashlib,shutil,sys
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2415919104
old=json.loads((stage/'queued-exchange-manifest.json').read_text());assert h(stage/'Program.cs')==old['generated_program_sha256']
snap=stage/'before-root-guide-pending-20261109';assert not snap.exists();snap.mkdir()
for n in ['Program.cs','Test.csproj','queued-exchange-manifest.json']:shutil.copy2(stage/n,snap/n)
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();body=(Path(__file__).parent/'PendingBody.cs.txt').read_text();(stage/'Program.cs').write_text(base[:base.index('var pages=service.Begin1267')]+body+'\n'+base[base.index('sealed class Clock:'):])
old['sources']={p:h(Path(p)) for p in old['sources']};old['generated_program_sha256']=h(stage/'Program.cs');old['preserved_previous']={p.name:h(p) for p in snap.iterdir()};(stage/'root-guide-pending-manifest.json').write_text(json.dumps(old,indent=2)+'\n')
