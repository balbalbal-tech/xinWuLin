import pathlib,subprocess,sys,xml.etree.ElementTree as E,json,hashlib
root=pathlib.Path(__file__).resolve().parents[2];stage=pathlib.Path(sys.argv[1]);subprocess.run([sys.executable,str(root/'tests/RebindRestoreNative/prepare.py'),str(stage)],check=True)
p=stage/'Probe.cs';s=p.read_text()
a=s.index('listing=directory.List(manager);\nusing var resumedGame=');b=s.index('NewRebindGuideRequest Request(',a)
tlsa=s.index('using var rsa=',a);tlsb=s.index('var resumedAuthorization=',tlsa);tls=s[tlsa:tlsb]
replacement=tls+'''
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(80));
async Task<(NewRebindTaskTlsSelection Selection,RebindTaskSelectedMapJoin.TaskChannel Channel)> AcceptServer()
{
 var selection=await NewRebindTaskTlsSelection.AcceptAsync(resumedTransport,directory,factory,stop.Token)??throw new Exception("real TLS selection refused");
 try{var join=await RebindTaskSelectedMapJoin.AcceptAsync(resumedTransport,selection,catalog,population,stop.Token)??throw new Exception("real map Join refused");return(selection,await join.AcceptTaskChannelAsync(catalog,binding,clock,stop.Token));}
 catch{selection.Dispose();throw;}
}
var acceptedServer=AcceptServer();
using var lobby=await NewRebindTaskTlsLobbyClient.OpenAsync(clientTls,factory.Identity,new string('a',64),()=>active,stop.Token);
var coldListing=lobby.Current;
Check("production TLS authentication lists exact existing character",coldListing.Rows.Count==1&&coldListing.Rows.Single().CharacterId==accepted.CharacterId);
var opening=lobby.JoinAsync(coldListing,coldListing.Rows.Single(),RebindTaskSelectedMapJoin.IdentitySha256,NewRebindGuideFrameRoute.Identity(binding),stop.Token);
var serverSession=await acceptedServer;using var serverSelection=serverSession.Selection;using var route=serverSession.Channel;using var selected=await opening;
store=serverSelection.Game.WorldSave.Aggregate;var hello=selected.Current;
lobby.Dispose();
Check("production lobby hands off the sole live task client",selected.Current.RequestId==0&&hello.Code==NewRebindGuideCode.Ready&&hello.Version==7);
Check("production cold Join preserves business state without automatic restore",G.Policy.Hash(store.Read().ReviewedGuides1267!.Transactions)==business&&store.Read().ReviewedGuides1267!.OwnerBindings!.Value.IsEmpty);
p=serverSelection.Game.WorldSave.Position;
'''
s=s[:a]+replacement+s[b:]
a=s.index('// Actual server pose revision advances root');b=s.index('var sample=Request(',a)
s=s[:a]+'// The production Join owns a fixed saved pose. Do not mutate it from this fixture.\n'+s[b:]
a=s.index('var guide=binding.Require(1267);');b=s.index('Console.WriteLine($"PASS TOTAL',a)
s=s[:a]+'''
var recovered=store.Read();var recoveredBytes=store.ReadCommittedBytes();
var inspection=route.ProcessNextAsync(stop.Token);var snapshot=await selected.ReadTasksAsync(stop.Token);
Check("same production TLS reader inspects restored Active task",await inspection&&snapshot.Rows.Single(r=>r.QuestId==1267).Phase==NewRebindGuidePhase.Active);
Check("restore UI and inspection cannot award or move",store.Read().TotalExperience==70&&G.Policy.Hash(store.Read().ReviewedGuides1267!.Transactions)==business&&store.ReadCommittedBytes().SequenceEqual(recoveredBytes)&&store.Read().Position==recovered.Position&&G.Policy.Hash(store.Read().MultiEquipment)==equipment);
route.Dispose();
var finalManager=directory.Authenticate(new string('a',64));listing=directory.List(finalManager);
using var finalGame=directory.OpenGameplay(finalManager,directory.Select(finalManager,listing.Revision,listing.Rows.Single().SlotId));var finalStore=finalGame.WorldSave.Aggregate;
Check("production TLS teardown cold opens exact recovered root",finalStore.ReadCommittedBytes().SequenceEqual(recoveredBytes)&&finalStore.Read().ReviewedGuides1267!.OwnerBindings!.Value.Length==1&&finalStore.Read().TotalExperience==70);
finalStore.VerifyHistoryBytes();Check("actual original business and binding history verify",true);
'''+s[b:]
s=s.replace('ACTUAL_GODOT_RECOVERY_TLS','ACTUAL_PRODUCTION_LOBBY_GODOT_RECOVERY_TLS')
p.write_text(s)
project=E.parse(stage/'NativeDialogue.csproj');group=E.SubElement(project.getroot(),'ItemGroup')
files=['client/Business/NewRebindTaskTlsLobbyClient.cs','server-business/Online/CharacterDirectory/NewRebindTaskTlsSelection.cs','server-business/Online/SourceItems/RebindTaskSelectedMapJoin*.cs','shared/New_RebindTaskSessionIntent.cs','shared/New_RebindTaskMapJoin.cs','shared/New_RebindTaskChannelOpen.cs']
for pattern in files:
 matches=list(root.glob(pattern))
 if not matches:raise ValueError('missing source '+pattern)
 for f in matches:E.SubElement(group,'Compile',Include=str(f))
project.write(stage/'NativeDialogue.csproj',encoding='unicode')
manifest=json.loads((stage/'manifest.json').read_text());manifest['generated_probe_sha256']=hashlib.sha256(s.encode()).hexdigest();manifest['production_lobby_sources']={str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for pattern in files for f in root.glob(pattern)}
(stage/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
print('PREPARED_PRODUCTION_LOBBY_RESTORE_UI_NO_DEFAULT_ENTRY')
