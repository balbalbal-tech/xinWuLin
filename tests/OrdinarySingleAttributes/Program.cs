using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException || e is TargetInvocationException {InnerException:ProtocolException or InvalidDataException or InvalidOperationException}){Check(true,name);return;}throw new Exception(name);}
var hero=ObjGuid.Create(77,11);var remote=ObjGuid.Create(88,11);var npc=ObjGuid.Create(24849,10);var instance=InstGuid.Create(1,25,1);
Packet Single(ObjGuid guid,ushort op,ushort index,ulong raw){var w=new PacketWriter();w.Guid(guid);w.U16(index);if(op==86)w.U32(checked((uint)raw));else w.U64(raw);return new(op,w.ToArray());}
Packet Remote82(){var b=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(1,0,0)},Unit=new(){CharPrototypeId=900},Player=new(){Name="remote",CreateConfigId=1011,HasPlayerNavPath=true,PlayerNavPath=new(){TargetPosition=new(10,0,0),MovePathIndex=7,Points=[new(10,0,0)]}}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values64[3]=75;b.Values64[4]=100;return MobileWorldCodec.EncodeCreateObject(new(remote,b),hero);}
Packet Npc82(){var b=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(1,0,0),ModelId=4075,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=1116,Move=new(){IsMoving=true,MovePathIndex=2,TargetPosition=new(10,0,0),Points=[new(10,0,0)]}},Creature=new(){SpawnId=24849,NameOverride="野叟"}};b.Values32[4]=80;b.Values32[9]=BitConverter.SingleToInt32Bits(4);b.Values32[24]=3035;b.Values64[3]=75;b.Values64[4]=100;return MobileWorldCodec.EncodeCreateObject(new(npc,b),hero);}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
using var npcClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableNpcWalk:true);
const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;var t=typeof(MobileBootstrapClient);
void Set(string p,object v)=>t.GetProperty(p,flags)!.SetValue(client,v);
void ReceiveNpc(Packet p)=>t.GetMethod("HandleWorld",flags)!.Invoke(npcClient,[p]);
void Receive(Packet p){if(new PacketReader(p.Payload).Guid().TypeId==10)ReceiveNpc(p);else t.GetMethod("HandleWorld",flags)!.Invoke(client,[p]);}
var owner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",flags)!.SetValue(client,owner);t.GetField("_selectingCharacter",flags)!.SetValue(client,77u);Set("EnteredMap",new PlayerEnterMap(hero,instance,default,new(1,0,0)));Set("Phase",MobileBootstrapPhase.InMap);
var npcOwner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[npcClient.InstanceId,npcClient.ConnectionGeneration,npcClient.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",flags)!.SetValue(npcClient,npcOwner);t.GetField("_selectingCharacter",flags)!.SetValue(npcClient,77u);t.GetProperty("EnteredMap",flags)!.SetValue(npcClient,new PlayerEnterMap(hero,instance,default,new(1,0,0)));t.GetProperty("Phase",flags)!.SetValue(npcClient,MobileBootstrapPhase.InMap);
var rs=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);var ns=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.CanonicalCreatureV1,true);Set("RemotePlayerScope",rs);t.GetProperty("OrdinaryScope",flags)!.SetValue(npcClient,ns);rs.Receive(Remote82());ns.Receive(Npc82());var re=rs.Registry.FindController(remote)!;var ne=ns.Registry.FindController(npc)!;var ri=re.CreationIdentity;var ni=ne.CreationIdentity;
Receive(Single(remote,86,9,(uint)BitConverter.SingleToInt32Bits(8)));rs.AdvanceStopCorrections(.25f);Check(rs.Project(re).Position.X==2&&re.PathMoving&&re.PathCount==7,"remote86 changes actual next route frame without resetting cursor");
Receive(Single(npc,86,9,(uint)BitConverter.SingleToInt32Bits(8)));ns.AdvanceStopCorrections(.25f);Check(ns.Project(ne).Position.X==2&&ne.PathMoving&&ne.PathCount==2,"NPC86 changes next route frame on existing creation");
Receive(Single(remote,86,22,0x80000800));Check(re.Snapshot().Body.Values32[22]==unchecked((int)0x80000800)&&rs.Project(re).PlayerWalkMode,"remote86 preserves signed flag bits and existing walk presentation");
Receive(Single(remote,86,10,0x80000000));Receive(Single(npc,86,10,0x80000000));Check(re.Snapshot().Body.Values32[10]==int.MinValue&&ne.Snapshot().Body.Values32[10]==int.MinValue,"both86 retain negative-zero raw32 turn bits");
Receive(Single(remote,87,3,60));Receive(Single(remote,87,4,120));Check(rs.Project(re).Health64==60&&rs.Project(re).MaximumHealth64==120,"remote87 writes current raw HP projection");
Receive(Single(npc,87,3,42));Receive(Single(npc,87,4,125));Check(ne.Snapshot().Body.Values64[3]==42&&ne.Snapshot().Body.Values64[4]==125,"NPC87 writes existing raw64 overlays");
Check(ReferenceEquals(ri,re.CreationIdentity)&&ReferenceEquals(ni,ne.CreationIdentity)&&re.PathMoving&&ne.PathMoving,"single deltas do not recreate or stop either entity");
var remoteMask=new byte[5];remoteMask[1]=2;Receive(AttributeCodec.Encode(new(84,remote,ObjectPropertyType.Player,[new(9,(uint)BitConverter.SingleToInt32Bits(6))],remoteMask)));Check(re.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(6),"existing remote masked84 remains admitted");
var npcMask=new byte[3];npcMask[0]=8;Receive(AttributeCodec.Encode(new(85,npc,ObjectPropertyType.Creature,[new(3,43)],npcMask)));Check(ne.Snapshot().Body.Values64[3]==43,"existing NPC masked85 remains admitted");
foreach(var g in new[]{remote,npc}){
 Reject(()=>Receive(Single(g,86,8,1)),"unsupported single32 slot "+g.TypeId);
 Reject(()=>Receive(Single(g,87,5,1)),"unsupported single64 slot "+g.TypeId);
 Reject(()=>Receive(Single(g,86,9,0x7fc00000)),"nonfinite speed "+g.TypeId);
 Reject(()=>Receive(Single(g,87,3,ulong.MaxValue)),"unsupported raw signed health "+g.TypeId);
 var p=Single(g,87,3,1);Reject(()=>Receive(new(87,p.Payload[..^1])),"short87 "+g.TypeId);Reject(()=>Receive(new(87,p.Payload.Concat(new byte[]{0}).ToArray())),"trailing87 "+g.TypeId);
}
Reject(()=>Receive(Single(npc,87,24,0)),"NPC shape boundary stays24 not Hero80");Reject(()=>Receive(Single(npc,86,22,0x800)),"NPC has no invented Player flag meaning");
Check(re.Snapshot().Body.Values64[3]==60&&ne.Snapshot().Body.Values64[3]==43,"rejected writes are atomic");
Receive(Single(ObjGuid.Create(999,11),86,9,0));Receive(Single(ObjGuid.Create(999,10),87,3,1));Check(rs.Registry.Count==1&&ns.Registry.Count==1,"decoded unknown full GUIDs create no state");
rs.Receive(MobileWorldCodec.EncodeRemoveObject(remote));ns.Receive(MobileWorldCodec.EncodeRemoveObject(npc));Receive(Single(remote,87,3,1));Receive(Single(npc,86,9,0));Check(!re.Alive&&!ne.Alive&&rs.Registry.Count==0&&ns.Registry.Count==0,"83 then singles cannot revive removed actors");
rs.Receive(Remote82());ns.Receive(Npc82());var freshRemote=rs.Registry.FindController(remote)!;var freshNpc=ns.Registry.FindController(npc)!;Check(freshRemote.Snapshot().Body.Values64[3]==75&&freshNpc.Snapshot().Body.Values32[9]==BitConverter.SingleToInt32Bits(4),"new82 does not inherit old single overlays");
Receive(MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));ReceiveNpc(MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Receive(Single(remote,87,3,50));Receive(Single(npc,87,3,51));Check(freshRemote.Snapshot().Body.Values64[3]==50&&freshNpc.Snapshot().Body.Values64[3]==51,"43 retained ordinary scopes follow existing masked-delta policy");
Receive(MobileWorldCodec.EncodeLoadMap(new(hero,instance,default)));ReceiveNpc(MobileWorldCodec.EncodeLoadMap(new(hero,instance,default)));Receive(Single(remote,87,3,1));Receive(Single(npc,87,3,1));Check(!rs.Registry.Active&&!ns.Registry.Active&&client.RemotePlayerScope!.Registry.Count==0&&npcClient.OrdinaryScope!.Registry.Count==0,"44 old scopes retired and loading singles cannot seed cache");
Reject(()=>rs.ReceiveRemoteAttributes(Single(remote,87,3,1)),"retired remote scope rejects single delta");
Set("ConnectionGeneration",client.ConnectionGeneration+1);Reject(()=>Receive(Single(remote,87,3,1)),"old selected owner cannot write replacement connection");
Console.WriteLine($"PASS {checks} ordinary single attribute checks");
