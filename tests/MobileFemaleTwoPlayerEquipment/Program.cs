using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root maps-s-pak fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;long ms=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception error)when(error is InvalidDataException or ArgumentException){denied=true;}Check(denied,label);}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save=Path.Combine(output,"save");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotFemaleEquipmentTwoPlayerMap25Admission);
var clock=new TestClock();
BusinessServer NewHost()=>new(new(business,save,args[1],0,AdventureNavigationPath:navPath,MobileBootstrap:options),clock);
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience);
MobileBootstrapClient NewClient()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,femaleProfile:true,femaleEquipment:true,femaleTwoPlayer:true);
using var owner=NewClient();using var observer=NewClient();
MobileBootstrapClient[] clients=[owner,observer];
var host=NewHost();
string[] usernames=["femalea"+Guid.NewGuid().ToString("N")[..10],"femaleb"+Guid.NewGuid().ToString("N")[..10]],passwords=[Guid.NewGuid().ToString("N"),Guid.NewGuid().ToString("N")];
uint[] characters=new uint[2];
void Until(Func<bool> done,string label)
{
 long end=Environment.TickCount64+20000;
 while(true)
 {
  clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();
  if(clients.Any(c=>c.Phase==MobileBootstrapPhase.Failed))throw new Exception(label+":"+string.Join(";",clients.Select(c=>c.Phase+":"+c.Failure+":"+c.FemaleEquipment.Error))+":"+host.MobileBootstrapDiagnostics);
  if(done())return;
  if(Environment.TickCount64>end)throw new Exception(label+":timeout:"+host.MobileBootstrapDiagnostics);Thread.Yield();
 }
}
T Call<T>(MobileBootstrapClient client,ushort opcode,Versioned request)where T:Versioned
{string id=client.SendControl(opcode,request);T? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var response))if(response.RequestId==id)reply=(T)response.Value;return reply is not null;},"control "+opcode);return reply!;}
void Fence()
{
 Until(()=>clients.Where(c=>c.Connection.Connected).All(c=>!c.NativeClock.Pending),"clock idle");
 var before=clients.Where(c=>c.Connection.Connected).Select(c=>(Client:c,Count:c.NativeClock.PongCount)).ToArray();ms+=1001;
 Until(()=>before.All(x=>x.Client.NativeClock.PongCount>x.Count),"native FIFO fence, not position ACK");
}
void Enter(int index)
{
 var client=clients[index];Check(Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=characters[index]}).Success,"actual female selection "+index);
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44 "+index);Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45 "+index);
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null&&client.RemotePlayerScope is not null,"82/56 pair scope "+index);
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(navPath));Fence();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual canonical elder82 "+index);
}
void WalkTo(float x,float z)
{
 // Reuse the previously tested female equipment approach. Each original47 is
 // a real clear segment and49 stops the actual metric; this is no position ACK.
 var path=owner.RepeatedPath!;var start=path.Motion.Position;var nav=NavigationMesh.Load(navPath);
 var route=nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("original nav route missing");
 foreach(var p in route)
 {
  var at=path.Motion.Position;if(Math.Abs(at.X-p.X)<.001&&Math.Abs(at.Z-p.Z)<.001)continue;
  Check(owner.RequestRepeatedPath(new(p.X,0,p.Z)),"real approach47 submitted");Until(()=>owner.MovementWritesCompleted,"47 writer");Fence();
  Until(()=>{owner.AdvanceRepeated(.056);return !path.Motion.Moving&&owner.MovementWritesCompleted;},"terminal49");Fence();
 }
}
void Gear(Func<bool> request,string label)
{Check(request(),label+" submitted");Until(()=>owner.FemaleEquipment.State is MobileFemaleEquipmentLoadState.Ready or MobileFemaleEquipmentLoadState.Error,label);Check(owner.FemaleEquipment is{State:MobileFemaleEquipmentLoadState.Ready,Value.Saved:true},label+" saved:"+owner.FemaleEquipment.Error);}
PlayerCreateBody RemoteBody(MobileBootstrapClient witness,uint id)=>
 (PlayerCreateBody)(witness.RemotePlayerScope?.Registry.FindController(ObjGuid.Create(id,11))??throw new Exception("remote root missing")).Snapshot().Body;
string PrivateLedger(uint id)=>JsonSerializer.Serialize(host.Store.State.MobileFemaleEquipments![id],BusinessStore.Json);
try
{
 var single=new OnlineState();MobileFemaleProfilePolicy.Open(single,true,false,true);
 string singleMarker=JsonSerializer.Serialize(single.MobileFemaleProfile,BusinessStore.Json);
 Reject(()=>MobileFemaleProfilePolicy.Open(single,true,true,true,true),"new pair rejects an existing single female equipment world");
 Check(JsonSerializer.Serialize(single.MobileFemaleProfile,BusinessStore.Json)==singleMarker,"single marker unchanged after rejection");
 var pair=new OnlineState();MobileFemaleProfilePolicy.Open(pair,true,false,true,true);
 Check(MobileFemaleProfilePolicy.TwoPlayerEquipmentWorld(pair)&&MobileFemaleProfilePolicy.EquipmentWorld(pair),"new fresh marker reuses the same equipment domain");
 Reject(()=>MobileFemaleProfilePolicy.Open(pair,true,true,true),"old single profile rejects the new pair marker");
 Reject(()=>MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission),"launcher marker also rejects old profile reuse");
 host.StartAsync().GetAwaiter().GetResult();
 for(int i=0;i<clients.Length;i++)
 {
  var client=clients[i];Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual female pair TCP "+i);
  var auth=Call<AuthResult>(client,Op.AuthRegister,new AuthRequest{Username=usernames[i],Password=passwords[i]});
  Check(auth.Success&&auth.FemaleProfileAccepted&&auth.FemaleEquipmentAccepted&&auth.RuntimeMode==MobileBootstrapLaunch.FemaleEquipmentTwoPlayerProfile,"existing auth fields and exact independent runtime "+i);
  var created=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=i==0?"女侠互看甲":"女侠互看乙",AppearanceId=10212,Gender="female",PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=2});
  Check(created.Accepted&&created.Saved,"real female creation "+i);characters[i]=created.CharacterId;Enter(i);
 }
 Until(()=>owner.RemotePlayerScope!.Registry.Count==1&&observer.RemotePlayerScope!.Registry.Count==1,"mutual current Player82");
 for(int i=0;i<2;i++)
 {
  var p=host.Store.State.AdventurePlayers[characters[i]];
  Check(p.AppearanceId==10212&&p.Gender=="female"&&p.PolicySha256==AdventureInitialPolicy.FemaleSha256&&AdventureInitialPolicy.SourceSex(p.Gender)==2,"persisted true female identity "+i);
  var body=RemoteBody(clients[1-i],characters[i]);
  Check(body.Player.CreateConfigId==10212&&body.Player.VisibleEquipment.Count==0&&clients[i].EquipmentState is{FemaleDomain:true,Items.Count:0},"remote10212 Player body and independent empty own bag "+i);
 }
 string untouched=PrivateLedger(characters[1]);int privateStart=observer.ObservedOpcodes.Count;
 WalkTo(77.8f,79.48f);WalkTo(74.4160003662f,79.4822998047f);
 Gear(owner.TryRequestFemaleEquipmentState,"current owner state");Gear(owner.TryOpenFemaleEquipment,"actual current known2m contact");Gear(()=>owner.TryClaimFemaleEquipment(1012),"single actual Qin claim");Fence();
 Check(PrivateLedger(characters[1])==untouched&&observer.EquipmentState!.Items.Count==0,"claim leaves observer private ledger and bag untouched");
 Check(!observer.ObservedOpcodes.Skip(privateStart).Any(x=>x is 102 or 106 or 99 or 101 or MobileFemaleEquipmentOp.State or MobileFemaleEquipmentOp.Reply),"no private claim/control/inventory publication to observer");
 var oldRemote=observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;var oldCreation=oldRemote.CreationIdentity;
 var inventory=owner.EquipmentState!;int ownerStart=owner.ObservedOpcodes.Count,observerStart=observer.ObservedOpcodes.Count;
 Check(owner.RequestEquipment(inventory,inventory.Items.Single(x=>x.TypeId==1012)),"actual98 equip Qin");Until(()=>!inventory.Busy&&RemoteBody(observer,characters[0]).Player.VisibleEquipment.Any(x=>x.Item.TypeId==1012),"committed observer417");Fence();
 Check(owner.ObservedOpcodes.Skip(ownerStart).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417}),"owner106 then99 then417");
 Check(observer.ObservedOpcodes.Skip(observerStart).Count(x=>x==417)==1&&!observer.ObservedOpcodes.Skip(observerStart).Any(x=>x is 106 or 99 or 101),"observer receives only one public417");
 Check(ReferenceEquals(oldCreation,oldRemote.CreationIdentity)&&MobileFemaleEquipmentPolicy.Equipped(host.Store.State,characters[0]).Single().Item.TypeId==1012,"417 updates the existing exact creation from the actual committed ledger");
 Check(Call<ActionResult>(owner,Op.CharacterLeave,new EmptyRequest()).Success,"actual owner leave");Until(()=>!oldRemote.Alive&&observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11)) is null,"actual83 retires old remote creation");
 Enter(0);Until(()=>observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"reentry current82");
 var replacement=observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11))!;
 Check(!ReferenceEquals(oldCreation,replacement.CreationIdentity)&&!oldRemote.Alive&&RemoteBody(observer,characters[0]).Player.VisibleEquipment.Single().Item.TypeId==1012,"new82 takes current equipment without reviving the old creation");
 inventory=owner.EquipmentState!;observerStart=observer.ObservedOpcodes.Count;
 Check(owner.RequestEquipment(inventory,inventory.Items.Single(x=>x.TypeId==1012)),"actual100 unequip Qin");Until(()=>!inventory.Busy&&RemoteBody(observer,characters[0]).Player.VisibleEquipment.Count==0,"observer417 clears held slot");Fence();
 Check(observer.ObservedOpcodes.Skip(observerStart).Count(x=>x==417)==1&&((PlayerCreateBody)oldRemote.Snapshot().Body).Player.VisibleEquipment.Single().Item.TypeId==1012,"retired old entry is unchanged by the new creation's417");
 Check(owner.RequestEquipment(inventory,inventory.Items.Single(x=>x.TypeId==1012)),"actual98 restore Qin for cold entry");Until(()=>!inventory.Busy&&RemoteBody(observer,characters[0]).Player.VisibleEquipment.Count==1,"restore observer417");Fence();
 string held=PrivateLedger(characters[0]);foreach(var client in clients)client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(PrivateLedger(characters[0])==held&&PrivateLedger(characters[1])==untouched,"cold open preserves each single canonical equipment ledger");
 host.StartAsync().GetAwaiter().GetResult();
 for(int i=0;i<2;i++){Check(clients[i].ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold TCP "+i);Check(Call<AuthResult>(clients[i],Op.AuthLogin,new AuthRequest{Username=usernames[i],Password=passwords[i]}).Success,"cold auth "+i);Enter(i);}
 Until(()=>observer.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(characters[0],11)) is not null,"cold remote82");
 Check(RemoteBody(observer,characters[0]).Player.VisibleEquipment.Single().Item.TypeId==1012&&observer.EquipmentState!.Items.Count==0,"cold82 public equipment and separate private bag");
 MobileFemaleProfilePolicy.Validate(host.Store.State);
 Console.WriteLine($"FINALPASS {checks} two-female equipment checks; actual82/417/83 and cold single ledger; no GUI or original GS AOI claim");
}
finally{foreach(var client in clients)client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
