using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Shared;
using static Assertions;

if(args.Length!=3)throw new ArgumentException("repository maps-package report-directory");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh_output_required");Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroIdleAdmission));
var clock=new TestClock();
uint character;
NewMobileRuntimeHandle original;
NewMobileRuntimeRegistry registry;
Recovered_NpcFreshConstruction originalRoot;
using var first=new Wire();
await using(var host=new BusinessServer(options,clock))
{
 await host.StartAsync();await first.Connect(host);
 Check((await first.Authenticate()).Success,"actual authenticated register");
 var created=await first.Create("验收新客");Check(created.Accepted&&created.Saved,"actual creation durable");character=created.CharacterId;
 Check(host.Store.State.MobileRuntimeRecords.Count==0,"no admission at create");
 var selection=await first.Select(character);Check(selection.Success,"actual character selection:"+selection.Error);
 await first.Until(()=>first.Observed.Any(p=>p.Opcode==44));
 Check(first.Observed.All(p=>p.Opcode!=82),"no Hero before Ready");
 var diagnostics=host.MobileAdmissionDiagnostics;
 Check(diagnostics.Live&&diagnostics.Handle is not null,"published real owned runtime");original=diagnostics.Handle!;
 registry=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;
 var inspection=registry.Inspect(original);originalRoot=(Recovered_NpcFreshConstruction)inspection.RootLifetime;
 Check(inspection.Published&&inspection.RootPoolResolvesSame&&inspection.PlayerPoolResolvesSame,"actual pool references");
 Check(inspection.SameFifoConstruction&&inspection.FifoLifetime is not Recovered_RawNpcCommandQueue,"actual same FIFO private mutation surface");
 Check(inspection.AttributeOwnerIsSelf&&inspection.SameAttributeConstruction,"actual same root attr owner constructor");
 Check(inspection.ChildIndex==inspection.RootSlot&&inspection.RootSlot==1&&inspection.PlayerSlot==0,"root child player slots");
 Check(inspection.Template14D0==NewMobileRuntimeProfile.TemplateId&&inspection.PlayerActive==1,"typed template active");
 Check(inspection.Hp==100&&inspection.MaxHp==100&&host.Store.State.AdventurePlayers[character].Hp==100,"preserved live HP");
 Check(inspection.Mp==100&&inspection.MaxMp==100&&inspection.Third==100&&inspection.MaxThird==100,"new recorded resource defaults");
 Check(inspection.OccupancyCount==1&&inspection.SourceCounter18D4==2,"actual membership and source counter");
 Check(originalRoot.ReadKnownDword(0x4b8)==10,"source fresh ABE10 preserved");
 Check(originalRoot.CurrentIdentityAt08==original.SourceId&&originalRoot.CurrentIndexAt0c==inspection.RootSlot,"actual root identity readback");
 Check(ReferenceEquals(originalRoot.CurrentEf8.OwnerAtB8,originalRoot)&&ReferenceEquals(originalRoot.CurrentChild1240.OwnerAtA8,originalRoot),"actual child owner self references");
 var record=host.Store.State.MobileRuntimeRecords[character];
 Check(record.GlobalR==18&&NewMobileRuntimeProfile.GlobalR==18&&record.ProfileSha256==NewMobileRuntimeProfile.Hash&&record.ProfileVersion==1,"versioned profile R18");
 Check(record.Hp==100&&record.Mp==100&&record.ThirdResource==100,"durable resources");
 string saveFile=Path.Combine(options.SaveDirectory,"business-world.json");
 using(var durable=JsonDocument.Parse(File.ReadAllText(saveFile)))Check(durable.RootElement.GetProperty("MobileRuntimeRecords").GetProperty(character.ToString()).GetProperty("GlobalR").GetInt32()==18,"combined snapshot before ready");
 var snapshot=registry.Capture(original);Check(snapshot.Root.QueueCount==0&&snapshot.PendingCommands.Count==0,"actual constructor FIFO empty");
 Check(snapshot.World.CopyOverlay(0x1170).Count(v=>v==1)==1,"owned region occupancy readback");
 Group("authenticated create/save/select actual admission readback");
 await first.Ready();first.Pump();
 Check(first.Observed.Where(p=>p.Opcode<1000).Take(3).Select(p=>p.Opcode).SequenceEqual(new ushort[]{44,42,82}),"44 42 82 order");
 long readyCursor=host.MobileBootstrapDiagnostics.Cursor;int creates=first.Observed.Count(p=>p.Opcode==82);
 await first.Connection.SendPacketAsync(new(45,[]));await Task.Delay(30);first.Pump();
 Check(first.Observed.Count(p=>p.Opcode==82)==creates&&host.MobileBootstrapDiagnostics.Cursor==readyCursor,"duplicate ready no sampler reset or creates");
 Check(!host.MobileBootstrapDiagnostics.LegacyTickerActive,"no duplicate legacy ticker");
 // Every frame comes from the production host Breathe path. No constructed accepted-frame fixture.
 for(int frame=1;frame<=10800;frame++)
 {
   if(frame>1)clock.Advance(56);
   host.PollMobileBootstrapOnce();
   var d=host.MobileAdmissionDiagnostics;var i=registry.Inspect(original);var h=host.MobileLastHeartbeatResult;
   Check(d.Live&&d.Heartbeats==frame&&d.LastFrame==frame,"one owned heartbeat per actual Breathe "+frame);
   Check(h is not null&&h.Disposition==FiniteHeartbeatDisposition.SourceReturned&&h.BoundaryPc==0x5aaec4,"full source return "+frame);
   Check(i.Hp==100&&i.MaxHp==100&&i.Third==100&&i.OccupancyCount==1,"resources occupancy preserved "+frame);
   Check(i.SourceCounter18D4==2-frame/180,"source decrement never normalized "+frame);
   Check(originalRoot.CurrentFrameStampAt18e8==frame,"actual held root source stamp "+frame);
   Check(host.MobileLastSampleCounter18D4==2-(frame-1)/180,"sample before same-subject update "+frame);
   Check(d.SampleReads==frame&&d.LastSampleFrame==frame,"same subject sampled exactly once "+frame);
   Check(ReferenceEquals(i.FifoLifetime,inspection.FifoLifetime)&&ReferenceEquals(i.RootLifetime,originalRoot),"same owned constructor root FIFO "+frame);
   if(frame is 1 or 8 or 9 or 18 or 36 or 108 or 180 or 10800)
     File.WriteAllText(Path.Combine(output,$"frame-{frame}.json"),JsonSerializer.Serialize(new{frame,d.Heartbeats,d.SampleReads,i.SourceCounter18D4,h!.BoundaryPc,h.Disposition,h.TailTrace},new JsonSerializerOptions{WriteIndented=true}));
   first.Pump();
   // Exact gate time from the previous accepted frame may have accumulated slack
   // at 56ms; test rejected polls explicitly only at the first frame below.
   if(frame==1){var before=host.MobileBootstrapDiagnostics;host.PollMobileBootstrapOnce();Check(host.MobileBootstrapDiagnostics.Accepted==before.Accepted&&registry.Inspect(original).SourceCounter18D4==2,"same timestamp rejected no runtime mutation");}
 }
 first.Pump();Check(!first.Observed.Any(p=>p.Opcode is 47 or 48 or 49 or 56 or 57),"idle profile exposes no movement wire");
 Group("real host Breathe frames 1 through 10800");
 Check((await first.Leave()).Success,"actual leave accepted");Check(!registry.IsLive(original),"leave invalidates exact lifetime");
 bool disposed=false;try{originalRoot.ReadKnownDword(0x1c8);}catch(ObjectDisposedException){disposed=true;}Check(disposed,"leave disposes actual held root");
 bool stale=false;try{registry.Capture(original);}catch(InvalidOperationException){stale=true;}Check(stale,"stale lifetime refuses capture");
 long oldBeats=host.MobileAdmissionDiagnostics.Heartbeats;clock.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.Heartbeats==oldBeats,"retired subject not updated");
 Check((await first.Select(character)).Success,"reselect durable enrolled character");var renewed=host.MobileAdmissionDiagnostics.Handle!;
 Check(renewed.SlotGeneration>original.SlotGeneration&&renewed.Input.SelectionEpoch>original.Input.SelectionEpoch&&renewed.SourceId!=original.SourceId,"epoch generation source identity fresh");
 Check(!registry.IsLive(original)&&registry.IsLive(renewed),"old handle cannot become live by slot reuse");
 Check(!ReferenceEquals(registry.Inspect(renewed).FifoLifetime,inspection.FifoLifetime),"reselect new owned FIFO");
 await first.Ready();clock.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.LastFailure is null,"reselect live idle");
 Group("leave disposal reselect stale lifetimes");
 using var stranger=new Wire();await stranger.Connect(host);Check((await stranger.Authenticate()).Success,"second authenticated account");
 Check(!(await stranger.Select(character)).Success,"cross account character refused");
 var other=await stranger.Create("另一新客");Check(other.Accepted&&other.Saved,"second account actual creation");
 Check(!(await stranger.Select(other.CharacterId)).Success&&registry.IsLive(renewed),"single Hero capacity refuses other preserves owner");
 using var replacement=new Wire();await replacement.Connect(host);
 var resumed=(await replacement.Call(Op.AuthResume,new ResumeRequest{Token=first.Authentication!.Token})).Json<AuthResult>();
 Check(resumed.Success,"actual same-account ticket resume");
 Check((await replacement.Select(character)).Success,"replacement selection accepted");
 var replacementHandle=host.MobileAdmissionDiagnostics.Handle!;
 Check(!registry.IsLive(renewed)&&registry.IsLive(replacementHandle),"replacement invalidates previous exact lifetime");
 await first.Connection.SendPacketAsync(new(45,[]));await first.Until(()=>!first.Connection.Connected);
 Check(registry.IsLive(replacementHandle),"old peer late ready cannot disturb replacement");await replacement.Ready();
 Group("authenticated ownership capacity replacement late ready");
 string beforeFailure=Sha(saveFile);long beforeRevision=host.Store.State.MobileRuntimeRecords[character].Revision;
 host.Store.BeforeReplace=()=>throw new IOException("injected pre-replace admission save failure");
 var failed=await replacement.Select(character);host.Store.BeforeReplace=null;
 Check(!failed.Success&&!host.MobileAdmissionDiagnostics.Live&&!registry.IsLive(replacementHandle),"save failure publishes no lifetime");
 Check(Sha(saveFile)==beforeFailure&&host.Store.State.MobileRuntimeRecords[character].Revision==beforeRevision,"save failure no disk or held record rewrite");
 replacement.Pump();int loads=replacement.Observed.Count(p=>p.Opcode==44);clock.Advance(56);host.PollMobileBootstrapOnce();replacement.Pump();
 Check(replacement.Observed.Count(p=>p.Opcode==44)==loads,"save failure no late publication");
 Check((await replacement.Select(character)).Success,"retry after recovered persistence succeeds");
 Check(host.Store.State.MobileRuntimeRecords[character].Revision==beforeRevision+1,"retry advances durable revision once");
 Check((await replacement.Leave()).Success,"leave before profile rejection");
 // Incompatible live business state is rejected without normalizing any stats.
 var p=host.Store.State.AdventurePlayers[other.CharacterId];p.Hp=99;string heldBefore=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);string diskBefore=Sha(saveFile);
 Check(!(await stranger.Select(other.CharacterId)).Success,"noninitial HP profile rejected");
 Check(p.Hp==99&&JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==heldBefore&&Sha(saveFile)==diskBefore,"rejection does not normalize held or saved state");p.Hp=100;
 Group("save failure retry and incompatible profile no mutation");
}
Check(!registry.IsLive(original),"host disposal registry dead");
// Reopening uses the persisted account/character/runtime record, with new transient owners.
await using(var reopened=new BusinessServer(options,new TestClock()))
{
 await reopened.StartAsync();await first.Connect(reopened);Check((await first.Authenticate(false)).Success,"persisted account login");
 Check((await first.Select(character)).Success,"persisted profile readmitted");
 Check(reopened.Store.State.MobileRuntimeRecords[character].GlobalR==18&&reopened.MobileAdmissionDiagnostics.Live,"saved R18 profile and actual runtime");
 await first.Ready();reopened.PollMobileBootstrapOnce();Check(reopened.MobileLastHeartbeatResult?.BoundaryPc==0x5aaec4,"reloaded actual idle heartbeat");
}
Group("durable reopen login reselect");
// Existing unknown profile versions/hashes are rejected at load with byte-identical files.
foreach(string field in new[]{"ProfileVersion","ProfileSha256","GlobalR","MetricXMillionths"})
{
 string path=Path.Combine(output,"invalid-"+field);Directory.CreateDirectory(path);
 var json=JsonNode.Parse(File.ReadAllText(Path.Combine(options.SaveDirectory,"business-world.json")))!;
 var r=json["MobileRuntimeRecords"]![character.ToString()]!;
 if(field=="ProfileSha256")r[field]="unknown-profile";else r[field]=field=="ProfileVersion"?99:field=="GlobalR"?0:0;
 string file=Path.Combine(path,"business-world.json");File.WriteAllText(file,json.ToJsonString());string before=Sha(file);bool rejected=false;
 try{await using var invalid=new BusinessServer(options with{SaveDirectory=path},new TestClock());}catch(InvalidDataException){rejected=true;}
 Check(rejected&&Sha(file)==before,"old/incompatible save rejection without mutation "+field);
}
Group("incompatible saved versions hashes resources coordinates reject without mutation");
AdditionalTests.SamplerMutation();
AdditionalTests.RuntimeBoundaries();
await AdditionalTests.HostFailureBoundaries(options,output);
File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="PASS",assertions=Count,groups=Groups},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions=Count,groups=Groups.Count}));
