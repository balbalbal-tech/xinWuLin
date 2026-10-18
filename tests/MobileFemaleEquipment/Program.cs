using System.Reflection;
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
int checks=0;long ms=0;uint character=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception error)when(error is InvalidDataException or ArgumentException){denied=true;}Check(denied,label);}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save=Path.Combine(output,"save");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotFemaleEquipmentMap25Admission);
var clock=new TestClock();
BusinessServer NewHost()=>new(new(business,save,args[1],0,AdventureNavigationPath:navPath,MobileBootstrap:options),clock);
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience);
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,femaleProfile:true,femaleEquipment:true);
var host=NewHost();
string username="femalegear"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label)
{
 long end=Environment.TickCount64+20000;
 while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;
  if(client.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>end)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.FemaleEquipment.Error+":opcodes="+string.Join(",",client.ObservedOpcodes.TakeLast(8))+":"+host.MobileBootstrapDiagnostics);Thread.Yield();}
}
T Call<T>(ushort opcode,Versioned request)where T:Versioned
{string id=client.SendControl(opcode,request);T? reply=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var response))if(response.RequestId==id)reply=(T)response.Value;return reply is not null;},"control "+opcode);return reply!;}
void Fence(){Until(()=>!client.NativeClock.Pending,"clock idle");long before=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>before,"native FIFO fence");}
void Enter()
{
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual female selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(navPath));Fence();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"canonical elder82");
}
void WalkTo(float x,float z)
{
 var path=client.RepeatedPath!;var start=path.Motion.Position;var nav=NavigationMesh.Load(navPath);
 var route=nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("original nav route missing");
 foreach(var p in route)
 {
  var at=path.Motion.Position;if(Math.Abs(at.X-p.X)<.001&&Math.Abs(at.Z-p.Z)<.001)continue;
  if(!client.RequestRepeatedPath(new(p.X,0,p.Z)))throw new Exception("real47 refused");Until(()=>client.MovementWritesCompleted,"writer");Fence();
  Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"terminal49");Fence();
 }
}
void Gear(Func<bool> request,string label)
{Check(request(),label+" submitted");Until(()=>client.FemaleEquipment.State is MobileFemaleEquipmentLoadState.Ready or MobileFemaleEquipmentLoadState.Error,label);Check(client.FemaleEquipment is{State:MobileFemaleEquipmentLoadState.Ready,Value.Saved:true},label+" saved:"+client.FemaleEquipment.Error);}
void Inject(ushort opcode,Versioned request,string reason)
{
 // Test-only entry into the actual sender/correlator, deliberately bypassing
 // the UI's earlier range/token guard to exercise a real hostile TCP request.
 var method=typeof(MobileBootstrapClient).GetMethod("SubmitFemaleEquipment",BindingFlags.Instance|BindingFlags.NonPublic)!;
 Check((bool)method.Invoke(client,[opcode,request])!,"negative request actually queued");
 Until(()=>client.FemaleEquipment.State is MobileFemaleEquipmentLoadState.Error or MobileFemaleEquipmentLoadState.Ready,"negative reply");
 Check(client.FemaleEquipment.State==MobileFemaleEquipmentLoadState.Error&&client.FemaleEquipment.Error==reason,"Host exact rejection "+reason);
}
string Owner()=>JsonSerializer.Serialize(host.Store.State.MobileFemaleEquipments,BusinessStore.Json);
try
{
 Check(MobileFemaleEquipmentCatalog.Version==1&&MobileFemaleEquipmentCatalog.StorageVersion==1&&MobileFemaleEquipmentCatalog.Entries.Count==3&&MobileWeaponSupplyCatalog.Version==6&&MobileWeaponSupplyCatalog.Entries.Count==8,"independent female wire1/storage1 and male wire6 unchanged");
 Check(MobileFemaleEquipmentCatalog.Entries.Select(x=>MobileFemaleEquipmentCatalog.WireGuid(1,x.Ordinal)).SequenceEqual(new[]{0x61000001u,0x62000001u,0x63000001u}),"independent exact three GUID partitions");
 Check(!MobileFemaleEquipmentPolicy.HasCapacity(0,0,100,20)&&!MobileFemaleEquipmentPolicy.HasCapacity(1,90,100,20)&&MobileFemaleEquipmentPolicy.HasCapacity(1,80,100,20),"actual capacity predicate no-cell overweight exact-weight boundaries; full bag unreachable in three-only live profile");
 Reject(()=>MobileFemaleEquipmentCatalog.WireGuid(0x01000000,1),"identity checked before arithmetic");
 host.StartAsync().GetAwaiter().GetResult();
 using(var legacy=new GameConnection())
 {
  Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"base female peer actual TCP");
  legacy.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="basefemale",Username=username,Password=password,FemaleProfile=true}).GetAwaiter().GetResult();AuthResult? denial=null;
  Until(()=>{while(legacy.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)denial=p.Json<AuthResult>();return denial is not null;},"base cap refusal");
  Check(denial is{Success:false,Error:"mobile_female_equipment_capability_mismatch"}&&host.Store.State.Accounts.Count==0,"base female peer cannot accidentally enter equipment world");
 }
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"new female equipment TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.FemaleProfileAccepted&&auth.FemaleEquipmentAccepted&&auth.RuntimeMode==MobileFemaleEquipmentCatalog.RuntimeMode,"actual bilateral dependent female equipment capability");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="女侠三武器",AppearanceId=10212,Gender="female",PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=2});
 Check(created.Accepted&&created.Saved,"actual original female creation saved");character=created.CharacterId;Enter();
 var player=host.Store.State.AdventurePlayers[character];
 Check(player.Gender=="female"&&player.AppearanceId==10212&&player.PolicySha256==AdventureInitialPolicy.FemaleSha256&&AdventureInitialPolicy.SourceSex(player.Gender)==2&&client.EquipmentState is{FemaleDomain:true,Items.Count:0},"true female identity and actual independent empty64 bag");
 Check(host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.MobileWeaponSupplies is null&&host.Store.State.Gameplay.Actors[character].Skills.Count==0,"no old six male receipt or learned skills");
 var npc=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24849,10))!.Snapshot();
 Check(npc.Body.Unit.CharPrototypeId==1116&&npc.Body.Locatable.ModelId==4075,"actual canonical elder identity1116/model4075");
 WalkTo(77.8f,79.48f);Gear(client.TryRequestFemaleEquipmentState,"remote state");
 var state=client.FemaleEquipment.Value!;Check(state.ContactToken==""&&state.Items.All(x=>!x.CanClaim),"state is readable and grants no contact");
 string before=Owner();Inject(MobileFemaleEquipmentOp.Open,new MobileFemaleEquipmentOpenRequest{Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision,TargetNpc=24849},"mobile_female_equipment_out_of_range");Check(Owner()==before,"range refusal cannot consume any once receipt");
 WalkTo(74.4160003662f,79.4822998047f);
 foreach(uint type in new uint[]{1004,1012,1014})
 {
  Gear(client.TryRequestFemaleEquipmentState,"current inventory");Gear(client.TryOpenFemaleEquipment,"actual known2m idle contact");
  state=client.FemaleEquipment.Value!;
  if(type==1004)
  {
   Inject(MobileFemaleEquipmentOp.Claim,new MobileFemaleEquipmentClaimRequest{Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision,TargetNpc=24849,RequestedType=type,ExpectedInventoryRevision=state.InventoryRevision,ContactToken="invalid"},"mobile_female_equipment_claim_stale");
   Check(Owner()==before,"invalid token preserves receipt inventory and instance inputs");Gear(client.TryRequestFemaleEquipmentState,"reset contact");Gear(client.TryOpenFemaleEquipment,"fresh actual contact");
  }
  int creates=client.ObservedOpcodes.Count(x=>x==102);Gear(()=>client.TryClaimFemaleEquipment(type),"once grant "+type);Fence();
  var owner=MobileFemaleEquipmentPolicy.Find(host.Store.State,character)!;var item=owner.Items.Single(x=>x.Type==type);
  Check(client.ObservedOpcodes.Count(x=>x==102)==creates+1&&item.SourceInstanceId==owner.Items.Count&&item.SourceGeneration==1&&client.FemaleEquipment.Value!.ContactToken=="","single original102 contiguous real instance and contact retired "+type);
  string held=Owner();Check(!client.TryClaimFemaleEquipment(type)&&Owner()==held,"already claimed UI cannot duplicate "+type);
  if(type==1004)
  {
   var claimed=client.FemaleEquipment.Value!;
   Inject(MobileFemaleEquipmentOp.Claim,new MobileFemaleEquipmentClaimRequest{Generation=claimed.Generation,MovementSession=claimed.MovementSession,PositionRevision=claimed.PositionRevision,TargetNpc=24849,RequestedType=type,ExpectedInventoryRevision=claimed.InventoryRevision,ContactToken=""},"mobile_female_equipment_already_owned");
   Check(Owner()==held&&client.ObservedOpcodes.Count(x=>x==102)==creates+1,"actual duplicate TCP request cannot emit102 or mutate the once receipt");
  }
 }
 MobileFemaleEquipmentPolicy.Validate(host.Store.State);Check(client.EquipmentState!.Items.Count==3&&player.Inventory.Items.Count==3&&MobileFemaleEquipmentPolicy.Find(host.Store.State,character)!.Items.Sum(x=>MobileFemaleEquipmentPolicy.Resolve(x.Type).Weight)==80,"three genuine source inventory items validated");
 string instances=JsonSerializer.Serialize(MobileFemaleEquipmentPolicy.Find(host.Store.State,character)!.Items,BusinessStore.Json);
 foreach(uint type in new uint[]{1012,1014,1004})
 {
  var bag=client.EquipmentState!;int count=client.ObservedOpcodes.Count;Check(client.RequestEquipment(bag,bag.Items.Single(x=>x.TypeId==type)),"actual98 "+type);Until(()=>!bag.Busy,"106/99/417");Fence();
  Check(bag.Items.Single(x=>x.TypeId==type) is{Storage:0,Slot:10}&&MobileFemaleEquipmentPolicy.Equipped(host.Store.State,character).Single().Item.TypeId==type&&client.ObservedOpcodes.Skip(count).Where(x=>x is 106 or 99 or 417).SequenceEqual(new ushort[]{106,99,417}),"real swap then ack then visible owner weapon "+type);
 }
 {
  var bag=client.EquipmentState!;int count=client.ObservedOpcodes.Count;
  Check(client.RequestEquipment(bag,bag.Items.Single(x=>x.TypeId==1004)),"actual100 unequip spirit branch");Until(()=>!bag.Busy,"106/101/417");Fence();
  Check(bag.Items.All(x=>x.Storage==1)&&MobileFemaleEquipmentPolicy.Equipped(host.Store.State,character).Count==0&&client.ObservedOpcodes.Skip(count).Where(x=>x is 106 or 101 or 417).SequenceEqual(new ushort[]{106,101,417}),"actual100 clears native slot2 and original visible wire10");
  Check(client.RequestEquipment(bag,bag.Items.Single(x=>x.TypeId==1004)),"actual98 re-equip for cold roundtrip");Until(()=>!bag.Busy,"re-equip417");Fence();
 }
 Check(JsonSerializer.Serialize(MobileFemaleEquipmentPolicy.Find(host.Store.State,character)!.Items,BusinessStore.Json)==instances,"equip never resamples instance seed time or once receipts");
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(MobileFemaleEquipmentPolicy.Find(host.Store.State,character)!.Items,BusinessStore.Json)==instances&&MobileFemaleEquipmentPolicy.Equipped(host.Store.State,character).Single().Item.TypeId==1004,"cold source instances and held spirit branch unchanged");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold TCP");Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Enter();Gear(client.TryRequestFemaleEquipmentState,"cold receipt state");
 Check(client.FemaleEquipment.Value!.Items.All(x=>x.Claimed)&&client.FemaleEquipment.Value.ContactToken==""&&client.EquipmentState!.Items.Single(x=>x.Storage==0).TypeId==1004,"cold82 real bag/equipment agrees with current2943 and no contact");
 Console.WriteLine($"FINALPASS {checks} female three-weapon focused checks; source instances and original packets, NEW test admission, no combat or GUI");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
