using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
int n=0;void Check(bool value,string name){if(!value)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
var hero=ObjGuid.Create(77,11);var other=ObjGuid.Create(88,11);var npc=ObjGuid.Create(24849,10);var instance=InstGuid.Create(1,25,1);
var full=MobileWorldCodec.EncodeRename(new(hero,"新名字"));Check(full.Payload.Length==19&&MobileWorldCodec.DecodeRename(full)==new RenameMessage(hero,"新名字"),"69 GUID plus U16 UTF8 string");
Check(MobileWorldCodec.DecodeRename(MobileWorldCodec.EncodeRename(new(hero,""))).Name is null,"zero length preserves original null semantics");
try{MobileWorldCodec.DecodeRename(new(69,[..full.Payload,1]));throw new Exception("accepted");}catch(ProtocolException){Check(true,"trailing bytes rejected before any write");}
try{MobileWorldCodec.DecodeRename(new(69,full.Payload[..^1]));throw new Exception("accepted");}catch(ProtocolException){Check(true,"truncation rejected");}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableTwoPlayer:true);
const BindingFlags all=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;var t=typeof(MobileBootstrapClient);
void Set(string key,object? value)=>t.GetProperty(key)!.SetValue(client,value);
var owner=Activator.CreateInstance(t.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,all,null,[client.InstanceId,client.ConnectionGeneration,client.AuthenticationGeneration,hero],null)!;
t.GetField("_worldOwner",all)!.SetValue(client,owner);Set("EnteredMap",new PlayerEnterMap(hero,instance,default,new(1,0,0)));Set("Phase",MobileBootstrapPhase.InMap);
var map=new MobileMapPresentation(client.InstanceId,client.ConnectionGeneration,client.ScopeEpoch,hero,instance,default);
Set("Presentation",new MobileBootstrapSnapshot(map,true,null,new Dictionary<ObjGuid,MobileNpcPresentation>()));
var handle=t.GetMethod("HandleWorld",all)!;void Receive(Packet packet)=>handle.Invoke(client,[packet]);
var body=new HeroCreateBody { Locatable=new(){InstanceGuidConsumedDiscarded=instance},Unit=new(){CharPrototypeId=900},Player=new(){Name="本人",CreateConfigId=1011}};body.Values32[4]=1;body.Values64[3]=10;body.Values64[4]=20;
Receive(MobileWorldCodec.EncodeCreateObject(new(hero,body),hero));var creation=client.Presentation.Hero!;var attributes=client.HeroAttributes!;var oldSnapshot=client.Presentation;
Receive(full);Check(ReferenceEquals(client.Presentation.Hero,creation)&&client.Presentation.CurrentName(hero)=="新名字"&&creation.Name=="本人","self rename preserves exact immutable creation");
Check(oldSnapshot.CurrentName(hero)=="本人"&&client.HeroAttributes==attributes&&client.Presentation.CurrentHp==10,"published snapshot immutable and HP owner unchanged");
var mask=new byte[10];mask[0]=8;Receive(AttributeCodec.Encode(new(85,hero,ObjectPropertyType.Hero,[new AttributeValue(3,7)],mask)));Check(client.Presentation.CurrentName(hero)=="新名字"&&client.Presentation.CurrentHp==7,"later85 retains name overlay");
Receive(MobileWorldCodec.EncodeRename(new(hero,null)));Check(client.Presentation.CurrentName(hero)=="","null rename clears visible name");
string longName=new('名',40);Receive(MobileWorldCodec.EncodeRename(new(hero,longName)));Check(client.Presentation.CurrentName(hero)==longName,"69 does not invent82 name length restriction");
try{Receive(new(69,[..full.Payload,1]));throw new Exception("accepted");}catch(TargetInvocationException e)when(e.InnerException is ProtocolException){Check(client.Presentation.CurrentName(hero)==longName,"malformed rename atomic");}
var remote=new New_OrdinaryRenderScope(hero,instance,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true);Set("RemotePlayerScope",remote);
Packet Remote82(){var b=new PlayerCreateBody {Locatable=new(){InstanceGuidConsumedDiscarded=instance,Position=new(1,0,2),Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="远端",CreateConfigId=1011}};b.Values32[4]=1;b.Values32[9]=BitConverter.SingleToInt32Bits(4);return MobileWorldCodec.EncodeCreateObject(new(other,b),hero);}
Receive(Remote82());var entry=remote.Registry.FindController(other)!;var identity=entry.CreationIdentity;
Receive(MobileWorldCodec.EncodeRename(new(other,"远端新名")));Check(ReferenceEquals(identity,entry.CreationIdentity)&&remote.Project(entry).Name=="远端新名"&&remote.Project(entry).Position==new Vector3f(1,0,2),"remote name updates same entry and position");
Receive(MobileWorldCodec.EncodeRename(new(other,null)));Check(remote.Project(entry).Name=="","remote null draws empty label");
Receive(Remote82());Check(!entry.HasRename&&remote.Project(entry).Name=="远端"&&ReferenceEquals(identity,entry.CreationIdentity),"full82 resets rename on same entry");
Receive(MobileWorldCodec.EncodeRename(new(ObjGuid.Create(999,11),"unknown")));Check(remote.Registry.Count==1,"unknown69 creates no entry");
var ordinary=new New_OrdinaryRenderScope(hero,instance,1);Set("OrdinaryScope",ordinary);
var creature=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,ModelId=4075},Unit=new(){CharPrototypeId=1116},Creature=new(){SpawnId=24849,NameOverride="野叟"}};creature.Values32[4]=80;ordinary.Receive(MobileWorldCodec.EncodeCreateObject(new(npc,creature),hero));var npcEntry=ordinary.Registry.FindController(npc)!;
Receive(MobileWorldCodec.EncodeRename(new(npc,"老人")));Check(ordinary.Project(npcEntry).Name=="老人"&&npcEntry.ConfigureCount==1,"creature rename does not reconfigure/recreate");
Receive(MobileWorldCodec.EncodeLeaveMap(new(hero,instance)));Receive(MobileWorldCodec.EncodeRename(new(hero,"late")));Receive(MobileWorldCodec.EncodeRename(new(other,"late")));Check(client.Presentation.CurrentName(hero)==longName&&remote.Project(entry).Name=="远端","43 transition decodes but does not apply late names");
client.Disconnect();Check(!remote.Current(entry)&&!npcEntry.Alive&&client.Presentation.Hero is null,"connection retirement releases names with owners");
var stale=new Dictionary<ObjGuid,MobileObjectName>{{hero,new(creation,"old")}};var fresh=creation with{Name="fresh"};var replacement=new MobileBootstrapSnapshot(map,true,fresh,new Dictionary<ObjGuid,MobileNpcPresentation>(),names:stale);Check(replacement.CurrentName(hero)=="fresh","old creation cannot rename replacement with same GUID");
Console.WriteLine($"PASS {n} rename checks");
