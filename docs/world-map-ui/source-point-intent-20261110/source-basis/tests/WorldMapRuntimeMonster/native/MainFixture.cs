using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
// Dependency shell only. CurrentOrdinaryPoseOwner, capture provider, source match and TryPose are production code.
public partial class NewConfiguredWorldMain
{
 public sealed class TransportFixture{public int Receive=1;public bool IsReceiveGeneration(int v)=>Receive==v;}
 public sealed class RegistryFixture{public uint MapId=2;public Dictionary<uint,MonsterRow> Candidates=[];}
 public sealed class ClientFixture{public bool HasPublished=true;public string InstanceId=new('a',32);public Dictionary<uint,NewConfiguredAll31HealthRow> Published=[];}
 public sealed record ScopeFixture(int ConnectionGeneration,long MapEpoch);
 private readonly NewOrdinaryMonsterPoseClientState ordinaryPose=new();
 private bool ordinaryPoseNegotiated=true,OrdinaryLifeOwnerCurrent=true,ready=true,combatJoined=true,travelSent=false;
 private object ordinaryPoseTransport;
 private int ordinaryPoseLocalGeneration=1,ordinaryPoseReceiveGeneration=1,generation=1;
 private string ordinaryLifeCharacter="hero";private long ordinaryLifeServerGeneration=1,mountedEpoch=1;
 private TransportFixture connection=new();private NewConfiguredWorldPosition? position=new(2,1000002,1,1,50,50);
 private ScopeFixture? all31Scope=new(1,1);private RegistryFixture? all31MapRegistry=new();private ClientFixture all31Client=new();
 private List<NewConfiguredEntityState> roster=[];private bool PlayerHealthAllowsAction=true;
 private double FieldAiNow=100;
 public NewConfiguredWorldMain(){ordinaryPoseTransport=connection;}
 public void Install(ConfiguredWorldMapView view,WorldMapCatalog catalog)
 {
  worldMapRuntimeCatalog=catalog;
  string hash=new('c',64);var entity=new NewConfiguredEntity(1,100,2,9,7,"Monster","Monster",10,0,20,0,"source",true,null,null,null,null,"creature_spawn",hash);
  roster=[new(entity,1,true)];all31MapRegistry!.Candidates[1]=System.Text.Json.JsonSerializer.Deserialize<MonsterRow>("{\"EntityId\":1,\"SpawnId\":100,\"MapId\":2,\"SourceMapType\":1,\"RuntimeMapId\":1000002,\"PrototypeId\":9,\"ModelId\":7,\"Role\":\"Monster\",\"SourceTable\":\"creature_spawn\",\"BinarySpawnRowSha256\":\""+hash+"\",\"X\":10,\"Y\":0,\"Z\":20,\"Respawn\":true}")!;
  all31Client.Published[1]=new(1,1,$"{all31Client.InstanceId}:1:1",1,100,100);
  var owner=CurrentOrdinaryPoseOwner!;ordinaryPose.Bind(owner,[1]);ordinaryPose.ObserveHealth(owner,1,0,new string('b',64),all31Client.Published.Values.ToArray());
  Full(1,45,55);view.ConfigureRuntimeMonsterPosition(CaptureWorldMapRuntimeMonster);
 }
 public bool Full(long revision,double x,double z)
 {
  var owner=CurrentOrdinaryPoseOwner;if(owner is null)return false;
  var hp=all31Client.Published[1];var row=new NewOrdinaryMonsterPoseRow(1,hp.Generation,hp.LifeId,hp.TargetRevision,x,0,z,0,true);
  return ordinaryPose.Accept(owner,1,new(1,NewConfiguredOrdinaryPoseProtocol.Mode,"hero",1,2,1000002,1,1,all31Client.InstanceId,0,new string('b',64),revision,0,true,0,1,1,[row]),FieldAiNow)?.Count==1;
 }
 public void Time(double now)=>FieldAiNow=now;
 public void Retire(string kind)
 {
  if(kind=="receive")connection.Receive++;
  if(kind=="transport")connection=new();
  if(kind=="death")all31Client.Published[1]=all31Client.Published[1] with{Hp=0};
  if(kind=="life")all31Client.Published[1]=all31Client.Published[1] with{Generation=2};
  if(kind=="catalog")worldMapRuntimeCatalog=null;
  if(kind=="source")roster[0]=roster[0] with{Entity=roster[0].Entity with{PrototypeId=999}};
  if(kind=="map")position=position! with{ClientMapId=25};
 }
}
