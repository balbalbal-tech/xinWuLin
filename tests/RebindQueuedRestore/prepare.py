from pathlib import Path
import json,hashlib,shutil,sys,xml.etree.ElementTree as E,glob
repo=Path(__file__).resolve().parents[2];here=Path(__file__).parent;stage=Path(sys.argv[1]);h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert shutil.disk_usage(stage).free>=2*1024**3+256*1024**2
old=json.loads((stage/'queued-accept-manifest.json').read_text());assert h(stage/'Program.cs')==old['generated_program_sha256']
snap=stage/'before-queued-restore-20261109';assert not snap.exists();snap.mkdir()
for name in ['Program.cs','Test.csproj','queued-accept-manifest.json']:shutil.copy2(stage/name,snap/name)
(snap/'hashes.json').write_text(json.dumps({p.name:h(p) for p in snap.iterdir()},indent=2)+'\n')
base=(repo/'tests/RebindUnifiedPresentation/Program.cs').read_text();program=base[:base.index('service.Dispose();entered.Dispose();game.Dispose();')]+(here/'Body.cs.txt').read_text()+'\n'+base[base.index('sealed class Clock:'):]+(here/'FaultTls.cs.txt').read_text();program=program.replace('using var game=directory.OpenGameplay','var game=directory.OpenGameplay');(stage/'Program.cs').write_text(program)
tree=E.parse(repo/'tests/RebindUnifiedPresentation/Test.csproj')
for el in tree.findall('.//Compile'):
 value=el.get('Include');el.set('Include','Program.cs' if value=='Program.cs' else str((repo/'tests/RebindUnifiedPresentation'/value).resolve()))
for el in tree.findall('.//ProjectReference'):el.set('Include',str((repo/'tests/RebindUnifiedPresentation'/el.get('Include')).resolve()))
g=E.SubElement(tree.getroot(),'ItemGroup')
for p in ['client/Business/INewRebindTaskPresentation.cs','client/Business/NewRebindTaskTlsLobbyClient.cs','client/Business/NewRebindTaskTlsLobbyClient.QueuedUnified.cs','client/Business/NewRebindTaskTlsLobbyClient.QueuedGuide.cs','shared/New_RebindTaskMapJoin.cs','shared/New_RebindTaskChannelOpen.cs','client/Networking/GameConnection.cs','client/Networking/ConnectionGracefulClose.cs','client/Networking/ConnectionMultiPartFence.cs','client/Networking/ConnectionReceiveDispatcher.cs']:E.SubElement(g,'Compile',Include=str(repo/p))
tree.write(stage/'Test.csproj',encoding='unicode');sources={}
for e in tree.findall('.//Compile'):
 for n in glob.glob(str(stage/e.get('Include'))):sources[n]=h(Path(n))
(stage/'queued-restore-manifest.json').write_text(json.dumps({'sources':sources,'generated_program_sha256':h(stage/'Program.cs'),'previous_snapshot_hashes':{p.name:h(p) for p in snap.iterdir()}},indent=2)+'\n');print('PREPARED_INDEPENDENT_QUEUED_RESTORE_TARGET')
