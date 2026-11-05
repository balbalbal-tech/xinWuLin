using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.SkillVisual;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
// Real facade receivers/codec/registry with synthetic admitted-owner inputs.
// The queue uses explicit lifecycle predicates; no Host battle or GUI claim.
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
void Field(MobileBootstrapClient c,string n,object? v)=>typeof(MobileBootstrapClient).GetField(n,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(c,v);
object? Call(MobileBootstrapClient c,string n,params object[] args)
{try{return typeof(MobileBootstrapClient).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(c,args);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
using var client=new MobileBootstrapClient(requireGodotPresentation:true, enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,
 enableRemoteCombatPreview:true,enableCombatBasicAttack:true,enableCombatWeituo:true);
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"transport connected");
using var peer=await accept;
var hero=ObjGuid.Create(42,11);var caster=ObjGuid.Create(43,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var ordinary=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
var remote=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:true,allowEquipment:true);
MobilePacket CreateNpc()
{
 var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(x=>x.SpawnId==npc.Uid);
 var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=new(-1,0,0),ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=d.Name}};
 body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;return MobileWorldCodec.EncodeCreateObject(new(npc,body),hero);
}
MobilePacket CreateRemote()
{
 var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="observer caster",CreateConfigId=1011}};
 body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(2);body.Values64[3]=body.Values64[4]=100;
 return MobileWorldCodec.EncodeCreateObject(new(caster,body),hero);
}
ordinary.Receive(CreateNpc());remote.Receive(CreateRemote());
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",ordinary);Field(client,"<RemotePlayerScope>k__BackingField",remote);
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
Field(client,"_starter261Accepted",true);Field(client,"_combatPracticeAccepted",true);

Field(client,"_presentation",new MobileBootstrapSnapshot(null,true,new MobileHeroPresentation(hero,map,default,1011,"fixture",1,100,100,0,false){Mp=100,MaxMp=100},new Dictionary<ObjGuid,MobileNpcPresentation>()));
Field(client,"_heroLife",MobileHeroLifeState.Alive);Field(client,"_heroLifeCreation",client.Presentation.Hero);
var target=ordinary.Registry.FindController(npc)!;
Field(client,"_combatLesson",new OrdinaryCombatState{Enabled=true,Saved=true,Learned=[new(35,1,1),new(38,1,1)]});
Field(client,"_combatTarget",target);Field(client,"_combatPendingRoot",35);Field(client,"_combatPendingDisplay",11069u);
Field(client,"_combatPendingSerial",1u);Field(client,"_combatInstance",77UL);
void Hurt(int result,long damage,uint display)=>Call(client,"ReceiveCombatPracticeWorld",MobileWorldCodec.EncodeUnitHurt(new(npc,hero,result,damage,100,display)));
Hurt(2,44,11069);Hurt(2,44,11069);Hurt(1,0,11069);Hurt(2,0,11069);
var receipts=client.CombatPracticeEvents.ToArray();
Check(receipts.Length==4&&receipts.Select(e=>e.Sequence).Distinct().Count()==4,"equal damage events keep separate sequence");
Check(receipts.Select(e=>e.AttackResult).SequenceEqual(new[]{2,2,1,2}),"actual ordinary176 retains hit/miss including hit zero");
Check(receipts.All(e=>e.TargetRefreshCount==target.RefreshCount),"actual owner receipts capture full82 boundary");
Field(client,"_combatWeituoAccepted",true);Field(client,"_combatPendingRoot",38);Field(client,"_combatPendingDisplay",11072u);
var impacts=(Queue<(OrdinaryCombatMissileImpact Item,New_OrdinaryObject Target,object Creation)>)typeof(MobileBootstrapClient).GetField("_combatMissileImpacts",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
impacts.Enqueue((new(1,6,1,npc.Uid,1,0,100,1),target,target.CreationIdentity));Hurt(1,0,11072);
Check(client.CombatPracticeEvents[^1] is{AttackResult:1,ImpactOrdinal:1},"actual area authorization176 preserves result");
Field(client,"_combatBasicAttackAccepted",true);Field(client,"_combatPendingRoot",1);Field(client,"_combatPendingDisplay",11001u);
Field(client,"_basicAttackStage",1);Field(client,"_basicAttackScope",ordinary);Field(client,"_basicAttackHeroCreation",client.Presentation.Hero);
Field(client,"_basicAttackTargetCreation",target.CreationIdentity);Field(client,"_basicAttackImpact",new OrdinaryCombatMissileImpact(1,6,1,npc.Uid,1,0,100,2));
Hurt(2,0,11001);Check(client.CombatPracticeEvents[^1] is{AttackResult:2,Damage:0,ImpactOrdinal:1},"actual basic authorization176 retains zero hit");
Field(client,"_remoteCombatPreviewAccepted",true);
void World(MobilePacket p)=>Call(client,"HandleWorld",p);
MobileSpellStage Stage(uint duration)=>new(caster,default,new(0,0,1),88,11069,1,npc,default,8,0,duration,0,1);
World(MobileWorldCodec.EncodeSpellStage(193,Stage(0)));World(MobileWorldCodec.EncodeSpellStage(194,Stage(166)));World(MobileWorldCodec.EncodeSpellStage(195,Stage(300)));
World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,1,0,100,11069)));World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,2,0,100,11069)));
Check(client.RemoteCombatEvents.Where(e=>e.Kind==MobileRemoteCombatEventKind.Hurt).Select(e=>e.AttackResult).SequenceEqual(new[]{1,2}),"actual remote176 preserves miss versus zero hit");
Check(MobileCombatNumberAdmission.Current(client,receipts[0])&&!MobileCombatNumberAdmission.Current(client,receipts[0] with{}),"owner presentation requires actual received reference");
var remoteReceipt=client.RemoteCombatEvents.Last(e=>e.Kind==MobileRemoteCombatEventKind.Hurt);
ordinary.ApplyDead(npc,true);
Check(MobileCombatNumberAdmission.Current(client,receipts[0])&&MobileCombatNumberAdmission.Current(client,remoteReceipt),"confirmed owner and remote text allow same-Pump target corpse");
ordinary.Receive(CreateNpc());
Check(!MobileCombatNumberAdmission.Current(client,receipts[0])&&!MobileCombatNumberAdmission.Current(client,remoteReceipt),"full82 invalidates earlier receipt even if registry reuses entry");
var removal=new PacketWriter();removal.Guid(npc);ordinary.Receive(new MobilePacket(83,removal.ToArray()));ordinary.Receive(CreateNpc());
Check(!MobileCombatNumberAdmission.Current(client,receipts[0])&&!ReferenceEquals(target.CreationIdentity,ordinary.Registry.FindController(npc)!.CreationIdentity),"83 and same GUID new82 cannot inherit old number");
var q=new MobileCombatNumberQueue();object owner=new(),scope=new(),actor=new();bool current=true;
bool Add(long sequence,int result,long damage)=>q.Observe(0,owner,scope,sequence,actor,result,damage,()=>current);
Check(Add(1,2,44)&&Add(2,2,44)&&q.Entries.Count==2,"equal values both enter production number queue");
Check(!Add(2,2,44)&&q.Entries.Count==2,"same event consumed once");
Check(Add(3,1,0)&&Add(4,2,0)&&q.Entries[^2].Style.Text=="闪避"&&q.Entries[^1].Style.Text=="0","explicit field distinguishes miss from zero");
Check(!Add(5,0,44)&&!Add(6,3,44)&&!Add(7,2,-1),"unknown result and invalid damage never guessed");
Check(q.Entries[0].Style.FontSize==48&&q.Entries[2].Style.FontSize==43&&MobileCombatNumberStyle.OutlineSize==2,"original sizes and outline");
Check(q.Entries[0].Style.Color=="ffffff"&&q.Entries[2].Style.Color=="000000"&&q.Entries[2].Style.Outline=="ffffff","source effective tint color and miss outline");
q.Advance(.1);Check(q.Entries.All(e=>e.Scheduled)&&!q.Entries.Any(e=>e.Visible),"original batch and per-target delay");
Check(q.Entries[0].X==-30&&q.Entries[1].X==30&&q.Entries[1].Y==30,"equal events retain separate source offsets");
q.Advance(.1);Check(q.Entries[0].Visible&&q.Entries[2].Visible,"first hit and dodge become visible");
Check(q.Entries[0].Style.Rise(.125)==50&&q.Entries[2].Style.Rise(.05)==50,"original linear rise timings");
q.Advance(.4);Check(q.Entries[0].Style.Rise(q.Entries[0].Age)==100,"rise clamps then holds");
q.Advance(.3);Check(q.Entries.Count==0,"original lifetime retires every entry");
Check(Add(8,2,144),"confirmed lethal amount accepted without live-target requirement");
current=false;q.Advance(0);Check(q.Entries.Count==0&&!Add(9,2,90),"retired creation removes old text and rejects queued late event");
current=true;Check(!Add(9,2,90),"late invalid event never replayed after readiness");
Add(10,2,54);scope=new();Check(Add(1,2,90)&&q.Entries.Count==1,"new scope clears old stream before new sequence");
Check(q.Observe(1,owner,scope,1,actor,2,70,()=>current)&&q.Entries.Count==2,"remote and owner sequences are independent");
for(int i=2;i<=31;i++)q.Observe(1,owner,scope,i,actor,2,70,()=>current);
Check(q.Entries.Count==32&&!q.Observe(1,owner,scope,32,actor,2,70,()=>current),"bounded32 entries consumes overflow once");
current=false;q.Advance(0);Check(q.Entries.Count==0,"scope predicate retires both streams");
Console.WriteLine("FINALPASS "+checks);
