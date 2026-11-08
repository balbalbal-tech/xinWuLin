import pathlib,sys,xml.etree.ElementTree as E,json,hashlib,shutil
root=pathlib.Path(__file__).resolve().parents[2];here=pathlib.Path(__file__).parent;stage=pathlib.Path(sys.argv[1])
if stage.exists():raise ValueError('fresh_stage_required')
if shutil.disk_usage(stage.parent).free<2*1024**3+256*1024**2:raise ValueError('disk_reserve')
stage.mkdir();source=root/'tests/RebindUnifiedPresentation/Program.cs';s=source.read_text();start=s.index('using var rsa=');end=s.index('sealed class Clock:')
s=s[:start]+(here/'Body.cs.txt').read_text()+'\n'+s[end:]+'\n'+(here/'FaultTls.cs.txt').read_text();(stage/'Program.cs').write_text(s)
project=E.parse(root/'tests/RebindUnifiedPresentation/Test.csproj')
for el in project.findall('.//Compile'):
 value=el.get('Include');el.set('Include','Program.cs' if value=='Program.cs' else str((source.parent/value).resolve()))
for el in project.findall('.//ProjectReference'):el.set('Include',str((source.parent/el.get('Include')).resolve()))
group=E.SubElement(project.getroot(),'ItemGroup')
files=['client/Business/NewRebindTaskTlsLobbyClient.cs','client/Business/NewRebindTaskTlsLobbyClient.QueuedUnified.cs','shared/New_RebindTaskMapJoin.cs','shared/New_RebindTaskChannelOpen.cs','client/Networking/GameConnection.cs','client/Networking/ConnectionGracefulClose.cs','client/Networking/ConnectionMultiPartFence.cs','client/Networking/ConnectionReceiveDispatcher.cs']
for f in files:E.SubElement(group,'Compile',Include=str(root/f))
project.write(stage/'Test.csproj',encoding='unicode');(stage/'manifest.json').write_text(json.dumps({'base_fixture_sha256':hashlib.sha256(source.read_bytes()).hexdigest(),'generated_program_sha256':hashlib.sha256(s.encode()).hexdigest(),'sources':{f:hashlib.sha256((root/f).read_bytes()).hexdigest() for f in files+['client/Business/NewRebindUnifiedSelectedClient.cs']}},indent=2)+'\n')
print('PREPARED_REAL_AUTHENTICATED_LOBBY_TO_ONE_GAMECONNECTION_READY')
