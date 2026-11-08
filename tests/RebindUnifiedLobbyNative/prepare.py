import pathlib,subprocess,sys,hashlib,json,xml.etree.ElementTree as E
root=pathlib.Path(__file__).resolve().parents[2]; stage=pathlib.Path(sys.argv[1])
subprocess.run([sys.executable,str(root/'tests/RebindUnifiedPresentationNative/prepare.py'),str(stage),sys.argv[2]],check=True)
p=stage/'Probe.cs'; s=p.read_text()
a=s.index('var selecting=NewRebindTaskTlsSelection.AcceptAsync('); b=s.index('store=selection.Game.WorldSave.Aggregate;',a)
s=s[:a]+'''
async Task<(NewRebindTaskTlsSelection Selection,RebindUnifiedFrameRoute Route)> AcceptUnified()
{
 var selection=await NewRebindTaskTlsSelection.AcceptAsync(resumedTransport,directory,factory,stop.Token)??throw new Exception("real lobby selection refused");
 try{return(selection,await RebindUnifiedFrameRoute.AcceptAsync(resumedTransport,selection,catalog,population,binding,clock,stop.Token));}
 catch{selection.Dispose();throw;}
}
var acceptingUnified=AcceptUnified();
using var lobby=await NewRebindTaskTlsLobbyClient.OpenAsync(clientTls,factory.Identity,new string('a',64),()=>active,stop.Token);
var issued=lobby.Current;var row=issued.Rows.Single();
Check("production lobby lists exact prepared character",row.CharacterId==accepted.CharacterId);
async Task Stale(string name,NewRebindTaskTlsLobbyClient.Listing list,NewCharacterDirectoryRow character)
{
 try{await lobby.JoinUnifiedAsync(list,character,RebindUnifiedFrameRoute.Identity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,stop.Token);throw new Exception("stale handoff accepted");}
 catch(NewRebindTaskTlsLobbyClient.StaleListingException){Check(name,ReferenceEquals(lobby.Current,issued));}
}
await Stale("copied listing cannot send unified selection",issued with{},row);
await Stale("copied row cannot send unified selection",issued,row with{});
using var selected=await lobby.JoinUnifiedAsync(issued,row,RebindUnifiedFrameRoute.Identity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,stop.Token);
var acceptedUnified=await acceptingUnified;using var selection=acceptedUnified.Selection;using var route=acceptedUnified.Route;
Reject("handed-off lobby cannot read again",()=>{_=lobby.Current;});
lobby.Dispose();
Check("disposing handed-off lobby preserves sole receiver",selected.Current.Sequence==0&&selected.SelectedCharacterId==accepted.CharacterId);
'''+s[b:]
s=s.replace('ACTUAL_NATIVE_UNIFIED_PRESENTATION_AND_MOVEMENT','ACTUAL_PRODUCTION_LOBBY_NATIVE_UNIFIED_MOVEMENT')
p.write_text(s)
project=E.parse(stage/'NativeDialogue.csproj');group=E.SubElement(project.getroot(),'ItemGroup')
files=['client/Business/NewRebindTaskTlsLobbyClient.cs','client/Business/NewRebindTaskTlsLobbyClient.Unified.cs','shared/New_RebindTaskMapJoin.cs','shared/New_RebindTaskChannelOpen.cs']
for f in files:E.SubElement(group,'Compile',Include=str(root/f))
project.write(stage/'NativeDialogue.csproj',encoding='unicode')
p=stage/'manifest.json';m=json.loads(p.read_text());m['generated_probe_sha256']=hashlib.sha256(s.encode()).hexdigest();m['lobby_sources']={f:hashlib.sha256((root/f).read_bytes()).hexdigest() for f in files};p.write_text(json.dumps(m,indent=2)+'\n')
print('PREPARED_PRODUCTION_LOBBY_NATIVE_UNIFIED_HANDOFF')
