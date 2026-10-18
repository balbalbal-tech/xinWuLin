using System.Reflection;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException or System.Text.Json.JsonException){rejected=true;}Check(rejected,label);}
object? Invoke(MobileBootstrapClient c,string name,params object?[] args)
{
 try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(c,args);}
 catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
var flags=new[]{"--mobile-repeated-v1",MobileFemaleProfileLaunchOptions.Flag,MobileFemaleProfileLaunchOptions.EquipmentFlag};
Check(MobileFemaleProfileLaunchOptions.Parse(flags,true,true)&&MobileFemaleProfileLaunchOptions.Equipment(flags,true),"exact isolated female equipment flags");
Reject(()=>MobileFemaleProfileLaunchOptions.Parse([MobileFemaleProfileLaunchOptions.EquipmentFlag],true,true),"child flag requires female parent");
Reject(()=>MobileFemaleProfileLaunchOptions.Parse(flags.Append("--mobile-combat-practice").ToArray(),true,true),"equipment profile cannot enable combat");
Reject(()=>MobileFemaleProfileLaunchOptions.Parse(flags.Append(MobileFemaleProfileLaunchOptions.EquipmentFlag).ToArray(),true,true),"duplicate child flag rejected");
foreach(var value in new Versioned[]{new AuthRequest(),new ResumeRequest(),new AuthResult()})
 Check(!Encoding.UTF8.GetString(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),WireJson.Options)).Contains("femaleEquipment",StringComparison.OrdinalIgnoreCase),"false equipment capability omitted in old JSON");
Reject(()=>WireJson.Decode<AuthRequest>(Encoding.UTF8.GetBytes("{\"femaleEquipment\":\"true\"}")),"wire equipment capability requires bool");
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleEquipment:true),"ctor child requires real female profile");
Reject(()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true,enableEquipmentPreview:true),"cannot merge male six-item inventory");
using var female=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true);
using var basic=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true);
Check(!female.CanUseFemaleEquipment&&!female.FemaleEquipmentAccepted&&!basic.EnableFemaleEquipment,"configured is not accepted or playable");
Check(Invoke(female,"PrepareFemaleEquipmentAuthentication",Op.AuthLogin,new AuthRequest()) is AuthRequest{FemaleEquipment:true},"actual login helper requests child capability");
Check(Invoke(female,"PrepareFemaleEquipmentAuthentication",Op.AuthResume,new ResumeRequest()) is ResumeRequest{FemaleEquipment:true},"actual resume helper requests child capability");
Reject(()=>Invoke(basic,"PrepareFemaleEquipmentAuthentication",Op.AuthLogin,new AuthRequest{FemaleEquipment=true}),"base female facade cannot inject child capability");
Reject(()=>Invoke(female,"AcceptFemaleEquipmentAuthentication",new AuthResult{FemaleProfileAccepted=true}),"missing server child acceptance rejected");
Invoke(female,"AcceptFemaleProfileAuthentication",new AuthResult{FemaleProfileAccepted=true});Invoke(female,"AcceptFemaleEquipmentAuthentication",new AuthResult{FemaleProfileAccepted=true,FemaleEquipmentAccepted=true});
Check(female.FemaleEquipmentAccepted&&!female.CanUseFemaleEquipment,"accepted child still needs current scope and real inventory");
var hero=ObjGuid.Create(41,11);var map=InstGuid.Create(1,25,1);var pos=new Vector3f(1,0,2);var entered=new PlayerEnterMap(hero,map,pos,new(0,0,1));
HeroCreateBody Body()=>new(){Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=pos,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=10212,Name="女侠原型"}};
var body=Body();body.Values32[4]=1;body.Values64[3]=body.Values64[4]=100;body.Hero.Inventory.BagCapacity=64;
var state=new MobileEquipmentState(hero,body,femaleEquipment:true);
Check(state.FemaleDomain&&state.Items.Count==0&&state.HasEquippedWeapon==false,"female domain starts actual 64 empty slots");
Reject(()=>new MobileEquipmentState(hero,body),"male old six-item count remains required");
Reject(()=>new MobileEquipmentState(hero,body,femaleEquipment:true,allowIronSpear:true),"female domain rejects male domain options");
ItemInSlot Item(int ordinal,uint slot)
{
 var entry=MobileFemaleEquipmentCatalog.FindOrdinal(ordinal)!;uint id=MobileFemaleEquipmentCatalog.WireGuid(hero.Uid,ordinal);
 return new(){Slot=slot,Item=new(){TypeId=entry.Type,Count=1,Guid=id,SerialNumber=id,Owner=hero.Uid,Creator=hero.Uid}};
}
foreach(int ordinal in new[]{3,1,2})
{
 var packet=MobileWorldCodec.EncodeInventoryCreate(new(1,Item(ordinal,(uint)(ordinal-1))));state.ApplyCreate(MobileWorldCodec.DecodeInventoryCreate(packet));
}
Check(state.Items.Count==3&&state.Items.Select(x=>x.Guid).Distinct().Count()==3&&state.Items.Select(x=>x.Name).Order().SequenceEqual(new[]{"玉韵琴","短笛","白羽"}.Order()),"real102 creates only three exact independent identities");
Reject(()=>state.ApplyCreate(new(1,Item(1,5))),"duplicate102 cannot grant again");
var wrong=Item(1,4);wrong.Item.Guid++;Reject(()=>new MobileEquipmentState(hero,body,[wrong],femaleEquipment:true),"wrong GUID rejected");
var maleItem=Item(1,4);maleItem.Item.TypeId=1001;Reject(()=>new MobileEquipmentState(hero,body,[maleItem],femaleEquipment:true),"male weapon cannot enter female domain");
var first=state.Items.Single(x=>x.TypeId==1012);var request=state.Begin(first);Check(request.Opcode==98&&state.Busy&&state.AppearanceEquipment.Count==0,"original98 waits for server inventory and visible confirmation");
state.ApplySwap(MobileWorldCodec.DecodeInventorySwap(MobileWorldCodec.EncodeInventorySwap(new(1,first.Slot,0,10))));
Check(state.HasEquippedWeapon==true&&state.Busy&&state.AppearanceEquipment.Count==0,"106 updates inventory without optimistic rendered equipment");
Reject(()=>state.CheckVisible(state.Equipment),"417 cannot precede original99 acknowledgement");
state.Acknowledge(new MobilePacket(99,[]));state.CheckVisible(state.Equipment);
Check(!state.Busy&&state.AppearanceEquipment.Single().Item.TypeId==1012,"99 then417 confirms real weapon appearance");
var equipped=state.Items.Single(x=>x.Storage==0);var takeOff=state.Begin(equipped);Check(takeOff.Opcode==100,"original100 requests true unequip");
uint slot=Enumerable.Range(0,64).Select(i=>(uint)i).First(i=>!state.Items.Any(x=>x.Storage==1&&x.Slot==i));
state.ApplySwap(new(0,10,1,slot));state.Acknowledge(new MobilePacket(101,[]));state.CheckVisible(state.Equipment);
Check(state.Items.Count==3&&state.HasEquippedWeapon==false&&state.AppearanceEquipment.Count==0,"106/101/417 unequip preserves all three item identities");
body.Hero.Inventory.Bag.AddRange(state.Items.Select(x=>x.Wire()));
var decoded=MobileWorldCodec.DecodeCreateObject(MobileWorldCodec.EncodeCreateObject(new(hero,body),hero),hero);
Check(MobileBootstrapPresentation.ProjectHero(entered,decoded,allowEquipment:true,femaleProfile:true,femaleEquipment:true).AppearanceId==10212,"cold real82 projects female identity with independent inventory");
Reject(()=>MobileBootstrapPresentation.ProjectHero(entered,decoded,allowEquipment:true,femaleProfile:true),"base female profile still rejects equipment");
state.Retire();Check(!state.Active&&state.HasEquippedWeapon is null&&state.Items.Count==0,"retired domain is unknown and clears views");
// Synthetic lifecycle assembly exercises the same private consumer used before Pump dispatch.
// It supplies no socket, server authorization, grant, or live connection.
void Field(MobileBootstrapClient c,string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(c,value);
object? ReadField(MobileBootstrapClient c,string name)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(c);
Jianxia2.Shared.Packet Control(ushort opcode,Versioned value)=>new(opcode,WireJson.Encode((object)value));
Jianxia2.Shared.Packet Wire(MobilePacket packet)=>new(packet.Opcode,packet.Payload);
bool Drain(MobileBootstrapClient c,Jianxia2.Shared.Packet packet)=>Invoke(c,"TryDrainRetiredFemaleEquipmentPacket",packet) is true;
using var lifecycle=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true);
Invoke(lifecycle,"AcceptFemaleProfileAuthentication",new AuthResult{FemaleProfileAccepted=true});
Invoke(lifecycle,"AcceptFemaleEquipmentAuthentication",new AuthResult{FemaleProfileAccepted=true,FemaleEquipmentAccepted=true});
Field(lifecycle,"<ConnectionGeneration>k__BackingField",7L);Field(lifecycle,"<AuthenticationGeneration>k__BackingField",3L);Field(lifecycle,"<ScopeEpoch>k__BackingField",11L);
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(lifecycle,"_worldOwner",Activator.CreateInstance(ownerType,lifecycle.InstanceId,7L,3L,hero));
Field(lifecycle,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);
Field(lifecycle,"<EquipmentState>k__BackingField",new MobileEquipmentState(hero,body,femaleEquipment:true));
Field(lifecycle,"_femaleEquipmentPending","claim-old");Field(lifecycle,"_femaleEquipmentOpcode",MobileFemaleEquipmentOp.Claim);
var oldState=new MobileFemaleEquipmentState{CharacterId=hero.Uid};
var oldReply=new MobileFemaleEquipmentReply{RequestId="claim-old",RequestOpcode=MobileFemaleEquipmentOp.Claim,State=oldState};
Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"active scope cannot use retirement bypass");
var captured=Invoke(lifecycle,"CaptureFemaleEquipmentLeavingPrefix");Check(captured is not null,"capture requires actually accepted female owner and inventory");
Invoke(lifecycle,"PrepareFemaleProfileAuthentication",Op.Logout,new EmptyRequest());
Invoke(lifecycle,"PrepareFemaleEquipmentAuthentication",Op.Logout,new EmptyRequest());
Invoke(lifecycle,"RetireScope");Field(lifecycle,"<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field(lifecycle,"_femaleEquipmentRetiredPrefix",captured);
Check(!lifecycle.FemaleEquipmentAccepted&&lifecycle.EquipmentState is null&&Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"matched old2944 drains after logout clears capability without restoring inventory");
Check(Drain(lifecycle,Control(MobileFemaleEquipmentOp.State,oldState)),"optional initial2943 for the retired owner drains");
Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply with{RequestId="unknown"})),"unknown2944 ID cannot use retired prefix");
Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply with{State=oldState with{CharacterId=42}})),"another2944 owner cannot use retired prefix");
Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.State,oldState with{RequestId="other-query"})),"unmatched2943 request cannot use retired prefix");
// CharacterLeave retains authentication, but must use the same narrow prefix gate.
Invoke(lifecycle,"AcceptFemaleProfileAuthentication",new AuthResult{FemaleProfileAccepted=true});
Invoke(lifecycle,"AcceptFemaleEquipmentAuthentication",new AuthResult{FemaleProfileAccepted=true,FemaleEquipmentAccepted=true});
Reject(()=>Invoke(lifecycle,"ReceiveFemaleEquipmentControl",Control(MobileFemaleEquipmentOp.Reply,oldReply with{RequestId="unknown"})),"leave with retained auth still rejects unmatched2944");

foreach(var packet in new[]{Wire(MobileWorldCodec.EncodeInventoryCreate(new(1,Item(1,0)))),Wire(MobileWorldCodec.EncodeInventorySwap(new(1,0,0,10))),
 new Jianxia2.Shared.Packet(99,[]),new Jianxia2.Shared.Packet(101,[]),Wire(MobileWorldCodec.EncodeEquipmentReload(new(hero,[Item(1,10)])))})
 Check(Drain(lifecycle,packet)&&lifecycle.EquipmentState is null&&lifecycle.FemaleEquipment.Value is null,$"retired original{packet.Opcode} decoded without applying inventory");
Check(!Drain(lifecycle,Wire(MobileWorldCodec.EncodeEquipmentReload(new(ObjGuid.Create(42,11),[Item(1,10)])))),"another417 owner rejected by retirement gate");
var wrongPrefixItem=Item(1,0);wrongPrefixItem.Item.TypeId=1001;
Check(!Drain(lifecycle,Wire(MobileWorldCodec.EncodeInventoryCreate(new(1,wrongPrefixItem)))) ,"male item cannot pass female retired prefix");
Field(lifecycle,"<ConnectionGeneration>k__BackingField",8L);Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"new connection cannot reuse old acceptance");
Field(lifecycle,"<ConnectionGeneration>k__BackingField",7L);Field(lifecycle,"<ScopeEpoch>k__BackingField",13L);
Check(!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"later scope cannot reuse old acceptance");
Field(lifecycle,"<ScopeEpoch>k__BackingField",12L);
var repeatedLeave=Invoke(lifecycle,"CaptureFemaleEquipmentLeavingPrefix");
Invoke(lifecycle,"RetireScope");Field(lifecycle,"<Phase>k__BackingField",MobileBootstrapPhase.Leaving);Field(lifecycle,"_femaleEquipmentRetiredPrefix",repeatedLeave);
Check(Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"repeated logout preserves only the already admitted old prefix across another retirement");
Invoke(lifecycle,"RetireScope");
Check(ReadField(lifecycle,"_femaleEquipmentRetiredPrefix") is null&&!Drain(lifecycle,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"lifecycle completion retires the bounded prefix");
using var neverAccepted=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true);
Field(neverAccepted,"<Phase>k__BackingField",MobileBootstrapPhase.Leaving);
Check(Invoke(neverAccepted,"CaptureFemaleEquipmentLeavingPrefix") is null&&!Drain(neverAccepted,Control(MobileFemaleEquipmentOp.Reply,oldReply)),"enabled but never negotiated cannot create retirement acceptance");
Reject(()=>Invoke(neverAccepted,"ReceiveFemaleEquipmentControl",Control(MobileFemaleEquipmentOp.Reply,oldReply)),"never negotiated2944 remains fail closed");
// Actual HandleControl must correlate before the female operation can change state.
foreach(ushort op in new[]{MobileFemaleEquipmentOp.StateRequest,MobileFemaleEquipmentOp.Open,MobileFemaleEquipmentOp.Claim})
{
 string id="current-"+op;
 var pending=(Dictionary<string,ushort>)ReadField(female,"_pending")!;pending.Add(id,op);
 Field(female,"_femaleEquipmentPending",id);Field(female,"_femaleEquipmentOpcode",op);
 Field(female,"_femaleEquipmentState",MobileFemaleEquipmentLoadState.Loading);
 Field(female,"_femaleEquipmentValue",new MobileFemaleEquipmentState{CharacterId=hero.Uid,ContactToken="old-contact"});
 Field(female,"_femaleEquipmentContactCreation",new object());
 var failure=new ActionResult{RequestId=id,RequestOpcode=op,Success=false,Error="session_expired_or_revoked"};
 Invoke(female,"HandleControl",Control(Op.Result,failure with{RequestId="stale"}),0L);
 Check(female.FemaleEquipment.State==MobileFemaleEquipmentLoadState.Loading&&Equals(ReadField(female,"_femaleEquipmentPending"),id)&&pending.ContainsKey(id),$"old Result cannot clear current{op}");
 Invoke(female,"HandleControl",Control(Op.Result,failure),0L);
 Check(female.FemaleEquipment is {State:MobileFemaleEquipmentLoadState.Error,Value:null,Error:"session_expired_or_revoked"}&&
  ReadField(female,"_femaleEquipmentPending") is null&&ReadField(female,"_femaleEquipmentContactCreation") is null&&!pending.ContainsKey(id),$"correlated Result clears{op} pending and contact with real error");
}
// Actual masked85 from the known canonical elder sampler; no ordinary/combat capability.
using var healthClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,femaleProfile:true,femaleEquipment:true);
Invoke(healthClient,"AcceptFemaleProfileAuthentication",new AuthResult{FemaleProfileAccepted=true});
Invoke(healthClient,"AcceptFemaleEquipmentAuthentication",new AuthResult{FemaleProfileAccepted=true,FemaleEquipmentAccepted=true});
Field(healthClient,"_worldOwner",Activator.CreateInstance(ownerType,healthClient.InstanceId,0L,0L,hero));
Field(healthClient,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field(healthClient,"<EnteredMap>k__BackingField",entered);
var supplierScope=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.CanonicalCreatureV1);
Field(healthClient,"<OrdinaryScope>k__BackingField",supplierScope);
var definition=MobileOrdinaryDefinitions.ForMap(25,false).Single();var supplier=ObjGuid.Create(definition.SpawnId,10);
var supplierBody=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(definition.X,definition.Y,definition.Z),Direction=new(-1,0,0),ModelId=definition.ModelId,LifeTimeMilliseconds=-1},
 Unit=new(){CharPrototypeId=definition.PrototypeId},Creature=new(){SpawnId=definition.SpawnId,NameOverride=definition.Name}};
supplierBody.Values32[4]=1;supplierBody.Values32[23]=definition.LeftWeapon;supplierBody.Values32[24]=definition.RightWeapon;
supplierBody.Values64[3]=500;supplierBody.Values64[4]=1000;
MobilePacket Health(ObjGuid guid,params AttributeValue[] values)=>AttributeCodec.Encode(AttributeCodec.CreateMasked(85,guid,ObjectPropertyType.Creature,values));
var actualHealth=Health(supplier,new(3,432),new(4,900));
Reject(()=>Invoke(healthClient,"HandleWorld",actualHealth),"female85 requires an actually known current supplier creation");
supplierScope.Receive(MobileWorldCodec.EncodeCreateObject(new(supplier,supplierBody),hero));
var supplierEntry=supplierScope.Registry.FindController(supplier)!;
Invoke(healthClient,"HandleWorld",actualHealth);
Check(supplierEntry.Snapshot().Body.Values64[3]==432&&supplierEntry.Snapshot().Body.Values64[4]==900&&supplierEntry.AppliedHealthMessages==1&&!healthClient.EnableOrdinaryCreature,"actual85 updates only current supplier HP/MaxHP without ordinary capability");
Reject(()=>Invoke(healthClient,"HandleWorld",Health(ObjGuid.Create(24848,10),new(3,5),new(4,10))),"female85 rejects another NPC identity");
Reject(()=>Invoke(healthClient,"HandleWorld",Health(supplier,new(3,5),new(5,10))),"female85 rejects non-HP attribute");
Reject(()=>Invoke(basic,"HandleWorld",actualHealth),"base female profile still cannot admit supplier85");
supplierScope.Receive(MobileWorldCodec.EncodeRemoveObject(supplier));
Reject(()=>Invoke(healthClient,"HandleWorld",actualHealth),"83 retirement prevents stale85 application");
// After explicit leave the exact85 prefix is decoded but never applied to a new scope.
Field(lifecycle,"<ScopeEpoch>k__BackingField",13L);Field(lifecycle,"_femaleEquipmentRetiredPrefix",repeatedLeave);
Check(Drain(lifecycle,Wire(actualHealth))&&lifecycle.OrdinaryScope is null,"retired accepted supplier85 prefix does not recreate its actor");
Invoke(lifecycle,"RetireScope");
Invoke(female,"PrepareFemaleEquipmentAuthentication",Op.Logout,new EmptyRequest());Check(!female.FemaleEquipmentAccepted,"logout retires child capability");
Console.WriteLine($"FINALPASS {checks} female equipment client checks; synthetic input through actual codecs/consumer, no GUI");
