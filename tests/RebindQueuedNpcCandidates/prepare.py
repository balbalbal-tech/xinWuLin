from pathlib import Path
import json,hashlib,shutil,sys,glob,xml.etree.ElementTree as E
repo=Path(__file__).resolve().parents[2];stage=Path(sys.argv[1]);here=Path(__file__).parent;h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();assert shutil.disk_usage(stage).free>=2415919104
old=json.loads((stage/'root-guide-pending-r2-manifest.json').read_text());assert h(stage/'Program.cs')==old['generated_program_sha256'];snap=stage/'before-npc-candidates-20261109';assert not snap.exists();snap.mkdir()
for n in ['Program.cs','Test.csproj','root-guide-pending-r2-manifest.json']:shutil.copy2(stage/n,snap/n)
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();program=base[:base.index('using var directory=')]+(here/'Body.cs.txt').read_text()+'\n'+base[base.index('sealed class Clock:'):]+(here/'NpcTls.cs.txt').read_text();(stage/'Program.cs').write_text(program)
tree=E.parse(stage/'Test.csproj');g=E.SubElement(tree.getroot(),'ItemGroup')
for p in ['shared/New_RebindNpcCandidates.cs','server-business/Online/SourceItems/RebindNpcCandidates.cs','server-business/Online/SourceItems/NewRebindUnifiedHostEntry.cs','client/Business/NewRebindTaskTlsLobbyClient.QueuedNpc.cs']:E.SubElement(g,'Compile',Include=str(repo/p))
tree.write(stage/'Test.csproj',encoding='unicode');sources={}
for e in tree.findall('.//Compile'):
 for n in glob.glob(str(stage/e.get('Include'))):sources[n]=h(Path(n))
(stage/'npc-candidates-manifest.json').write_text(json.dumps({'sources':sources,'generated_program_sha256':h(stage/'Program.cs'),'previous_snapshot_hashes':{p.name:h(p) for p in snap.iterdir()}},indent=2)+'\n');print('PREPARED_NPC_CANDIDATES')
