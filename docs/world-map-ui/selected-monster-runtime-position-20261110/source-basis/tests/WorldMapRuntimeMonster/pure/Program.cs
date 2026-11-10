using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
string instance=new('a',32),checkpoint=new('b',64);
var owner=new NewOrdinaryMonsterPoseOwner(new object(),1,1,"hero",1,2,1000002,1,instance);
var source=new WorldMapCatalogNpc(2,100,"Monster",10,20,Monster:true,EntityId:1,PrototypeId:9,SourceRecordSha256:new string('c',64));
var catalog=new WorldMapCatalog("pure",[new(2,"成都")],[],[source]);
NewConfiguredAll31HealthRow Health(long generation=1,long revision=1,int hp=100)=>new(1,generation,$"{instance}:1:{generation}",revision,hp,100);
NewOrdinaryMonsterPoseRow Pose(long generation=1,long revision=1,bool moving=true)=>new(1,generation,$"{instance}:1:{generation}",revision,45,0,55,0,moving);
NewOrdinaryMonsterPosePage Full(long poseRevision=1,long combat=0,string? root=null,NewOrdinaryMonsterPoseRow? row=null)=>new(1,NewConfiguredOrdinaryPoseProtocol.Mode,"hero",1,2,1000002,1,1,instance,combat,root??checkpoint,poseRevision,0,true,0,1,1,[row??Pose()]);
NewOrdinaryMonsterPoseClientState Create(){var s=new NewOrdinaryMonsterPoseClientState();s.Bind(owner,[1]);Check(s.ObserveHealth(owner,1,0,checkpoint,[Health()]),"health admitted");Check(s.Accept(owner,1,Full(),100)?.Count==1,"actual full pose admitted");return s;}
var state=Create();var liveOwner=owner;var hp=Health();bool sourceCurrent=true;double now=100;
Func<WorldMapRuntimeMonsterPosition?>? Capture()=>NewWorldMapRuntimeMonsterReader.Capture(catalog,source,1,owner,state,()=>liveOwner,()=>hp,()=>sourceCurrent,()=>now);
var read=Capture();Check(read is not null,"reader captured");Check(read!()?.X==45&&source.X==10,"runtime separate from immutable spawn");
now=1099;Check(read()?.PoseRevision==1,"moving999ms valid");now=1100;Check(read() is null,"moving1000ms hidden");
Check(state.Accept(owner,1,Full(),1101) is null,"duplicate full ignored");now=1101;Check(read() is null,"duplicate cannot renew lease");
var delta=Full(2,row:Pose() with{X=46}) with{Full=false,BasePoseRevision=1};Check(state.Accept(owner,1,delta,1200)?.Count==1,"real contiguous delta admitted");now=1200;Check(read()?.X==46,"same owner latest delta shown");
hp=Health(revision:2,hp:90);string cp2=new('d',64);Check(state.ObserveHealth(owner,1,1,cp2,[hp]),"new health checkpoint");Check(read() is null,"old target revision hidden pending pose");
Check(state.Accept(owner,1,Full(3,1,cp2,Pose(revision:2)),1210)?.Count==1,"same life new pose checkpoint");now=1210;Check(read() is not null,"same life may recover from incomplete freshness");
hp=Health(hp:0);Check(read() is null,"dead hides without waiting next pose");hp=Health(revision:2,hp:90);Check(read() is null,"retired reader cannot revive after death");
foreach(var wrong in new[]{owner with{Transport=new object()},owner with{LocalGeneration=2},owner with{ReceiveGeneration=2},owner with{CharacterId="other"},owner with{ConnectionGeneration=2},owner with{MapId=25},owner with{RuntimeMapId=1000025},owner with{MapEpoch=2},owner with{InstanceId=new string('e',32)}})
{
 state=Create();hp=Health();now=100;liveOwner=owner;sourceCurrent=true;var r=Capture();Check(r!() is not null,"owner baseline");liveOwner=wrong;Check(r() is null,"full owner mismatch hides");liveOwner=owner;Check(r() is null,"old selection permanently retired");
}
state=Create();hp=Health();now=100;liveOwner=owner;sourceCurrent=true;read=Capture();sourceCurrent=false;Check(read!() is null,"catalog or source identity changed hides");sourceCurrent=true;Check(read() is null,"catalog/source replacement cannot revive reader");
read=Capture();hp=Health(generation:2);Check(read!() is null,"sameowner respawn generation retired");hp=Health();Check(read() is null,"old life cannot revive");
Check(NewWorldMapRuntimeMonsterReader.Capture(catalog,source with{},1,owner,state,()=>owner,()=>hp,()=>true,()=>100) is null,"copied catalog member rejected");
Check(NewWorldMapRuntimeMonsterReader.Capture(catalog,source,2,owner,state,()=>owner,()=>hp,()=>true,()=>100) is null,"UI epoch mismatch rejected");
var partial=new NewOrdinaryMonsterPoseClientState();partial.Bind(owner,Enumerable.Range(1,33).Select(x=>(uint)x));
var health=Enumerable.Range(1,33).Select(x=>new NewConfiguredAll31HealthRow((uint)x,1,$"{instance}:{x}:1",1,100,100)).ToArray();Check(partial.ObserveHealth(owner,1,0,checkpoint,health),"33 member health");
var page=Full() with{Pages=2,Total=33,Rows=Enumerable.Range(1,32).Select(x=>new NewOrdinaryMonsterPoseRow((uint)x,1,$"{instance}:{x}:1",1,45,0,55,0,true)).ToArray()};
Check(partial.Accept(owner,1,page,100) is null,"partial actual page not published");var pr=NewWorldMapRuntimeMonsterReader.Capture(catalog,source,1,owner,partial,()=>owner,()=>health[0],()=>true,()=>101);Check(pr!() is null,"no partial map snapshot");Check(partial.Accept(owner,1,page with{Page=1,Rows=[new(33,1,$"{instance}:33:1",1,45,0,55,0,true)]},101)?.Count==33,"full actual page closure");Check(pr() is not null,"closed full frame visible");
File.WriteAllText("PASS.json",JsonSerializer.Serialize(new{checks,scope="real pose state and protocol, exact extracted health/Finite, reader only; no Main/UI claim"})+"\n");Console.WriteLine($"PASS {checks}");
