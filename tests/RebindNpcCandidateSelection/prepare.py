from pathlib import Path
import json,hashlib,shutil,sys
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);here=Path(__file__).parent;h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();assert shutil.disk_usage(stage).free>=2415919104
old=json.loads((stage/'npc-candidates-r3-manifest.json').read_text());assert h(stage/'Program.cs')==old['generated_program_sha256'];snap=stage/'before-npc-selection-20261109';assert not snap.exists();snap.mkdir()
for n in ['Program.cs','Test.csproj','npc-candidates-r3-manifest.json']:shutil.copy2(stage/n,snap/n)
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n');base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();program=base[:base.index('var pages=service.Begin1267')]+(here/'Body.cs.txt').read_text()+'\n'+base[base.index('sealed class Clock:'):]+(here/'CountingTls.cs.txt').read_text();program=program.replace('using var game=directory.OpenGameplay','var game=directory.OpenGameplay');(stage/'Program.cs').write_text(program)
old['sources']={p:h(Path(p)) for p in old['sources']};old['generated_program_sha256']=h(stage/'Program.cs');old['previous_snapshot_hashes']={p.name:h(p) for p in snap.iterdir()};(stage/'npc-selection-manifest.json').write_text(json.dumps(old,indent=2)+'\n');print('PREPARED_NPC_SELECTION_CONSOLE')
