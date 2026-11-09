using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
internal enum RebindNpcCapability { None,PublishersV1,RolesV2 }
internal sealed class RebindUnifiedFrameRoute:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 internal static string Identity(NewGuide1267SourceBinding source)=>G.Policy.Hash(new{Mode=NewRebindUnifiedProtocol.Mode,Task=NewRebindGuideFrameRoute.Identity(source),Movement=RebindMovementFrameRoute.IdentitySha256,Owner="one-map-one-lease-one-reader",TaskRequests="stop-path-before-task",Equipment=false,Upgrade=false});
 internal static string IdentityWithNpc(NewGuide1267SourceBinding source,NewConfiguredPopulationCatalog population)=>G.Policy.Hash(new{Base=Identity(source),Npc=RebindNpcCandidates.Identity(population,source)});
 internal static string IdentityWithRoles(NewGuide1267SourceBinding source,NewConfiguredPopulationCatalog population)=>G.Policy.Hash(new{Base=Identity(source),Npc=RebindNpcRoles.Identity(population,source)});
 internal static string LevelIdentity(NewGuide1267SourceBinding source)=>G.Policy.Hash(new{Mode=NewRebindUnifiedProtocol.LevelMode,Base=Identity(source),Level=RebindLevelFrameHandler.IdentitySha256});
 RebindLevelFrameHandler? level;
 readonly SslStream stream;readonly NewRebindTaskTlsSelection selection;readonly RebindMobileMapSession mobile;readonly NewRebindGuideFrameRoute tasks;readonly RebindMovementFrameRoute movement;int closed,reading;
 RebindUnifiedFrameRoute(SslStream stream,NewRebindTaskTlsSelection selection,RebindMobileMapSession mobile,NewRebindGuideFrameRoute tasks,RebindMovementFrameRoute movement){this.stream=stream;this.selection=selection;this.mobile=mobile;this.tasks=tasks;this.movement=movement;}
 internal static Task<RebindUnifiedFrameRoute> AcceptAsync(SslStream stream,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding source,G.IMonotonicClock clock,CancellationToken stop,bool enableNpcCandidates=false,bool enableLevel=false)
  =>AcceptAsync(stream,selection,catalog,population,source,clock,stop,enableNpcCandidates?RebindNpcCapability.PublishersV1:RebindNpcCapability.None,enableLevel);
 internal static async Task<RebindUnifiedFrameRoute> AcceptAsync(SslStream stream,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding source,G.IMonotonicClock clock,CancellationToken stop,RebindNpcCapability npcCapability,bool enableLevel=false)
 {
  lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("unified_reader_claimed");readers.Add(stream,new());}
  RebindMobileMapSession? mobile=null;NewRebindGuideFrameRoute? tasks=null;RebindMovementFrameRoute? movement=null;RebindLevelFrameHandler? levelHandler=null;
  try
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));var packet=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(!Enum.IsDefined(npcCapability))throw new InvalidOperationException("unified_npc_capability");
   if(enableLevel&&npcCapability!=RebindNpcCapability.None)throw new InvalidOperationException("unified_level_npc_combination_unsupported");
   if(packet?.Opcode!=(enableLevel?NewRebindUnifiedProtocol.LevelJoin:NewRebindUnifiedProtocol.Join))throw new InvalidDataException("unified_join_opcode");
   var join=NewRebindUnifiedProtocol.Decode(packet.Payload);
   if(enableLevel){if(join.Mode!=NewRebindUnifiedProtocol.LevelMode||join.NpcIdentity is not null||join.Identity!=LevelIdentity(source))throw new InvalidDataException("unified_join_identity");}
   else {
    if(join.Mode!=NewRebindUnifiedProtocol.Mode)throw new InvalidDataException("unified_join_identity");
    if(join.NpcIdentity is null){if(join.Identity!=Identity(source))throw new InvalidDataException("unified_join_identity");}
    else if(join.NpcIdentity==RebindNpcCandidates.Identity(population,source)){if(npcCapability==RebindNpcCapability.None||join.Identity!=IdentityWithNpc(source,population))throw new InvalidDataException("unified_npc_negotiation");}
    else if(npcCapability!=RebindNpcCapability.RolesV2||join.NpcIdentity!=RebindNpcRoles.Identity(population,source)||join.Identity!=IdentityWithRoles(source,population))throw new InvalidDataException("unified_npc_negotiation");
   }
   mobile=RebindMobileMapSession.Enter(stream,selection.Game.WorldSave,selection.Authorization,join.SelectionId,RebindMobileMapSession.IdentitySha256,catalog,population);
   tasks=mobile.AttachTaskDispatcher(stream,source,clock);movement=RebindMovementFrameRoute.AttachDispatcher(stream,selection,mobile);
   byte[]? npcs=join.NpcIdentity is null?null:join.NpcIdentity==RebindNpcRoles.Identity(population,source)?NewRebindNpcRolesProtocol.Encode(mobile.ReadNpcRoles(join.SelectionId,population,source)):NewRebindNpcCandidatesProtocol.Encode(mobile.ReadNpcCandidates(join.SelectionId,population,source));
   await tasks.StartAsync(deadline.Token);await movement.StartDispatcherAsync(deadline.Token);
   var result=new RebindUnifiedFrameRoute(stream,selection,mobile,tasks,movement);
   if(enableLevel){levelHandler=new(stream,mobile);result.level=levelHandler;await result.level.StartAsync(deadline.Token);}
   if(npcs is not null)await FrameCodec.WriteAsync(stream,NewRebindNpcCandidatesProtocol.Ready,npcs,deadline.Token);
   return result;
  }
  catch{try{levelHandler?.Dispose();}finally{try{tasks?.Dispose();}finally{try{movement?.Dispose();}finally{mobile?.Dispose();selection.Dispose();stream.Dispose();}}}throw;}
 }
 internal async Task<bool> ProcessNextAsync(CancellationToken stop)
 {
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("unified_concurrent_reader");
  try
  {
   ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);var packet=await FrameCodec.ReadAsync(stream,stop);if(packet is null){Dispose();return false;}
   bool live;
   if(packet.Opcode!=NewRebindLevelProtocol.Request)level?.CancelPending();
   if(packet.Opcode==NewRebindGuideProtocol.RequestOpcode){mobile.Stop();live=await tasks.ProcessFrameAsync(packet,stop);}
   else if(packet.Opcode==NewRebindMovementProtocol.Request)live=await movement.ProcessFrameAsync(packet,stop);
   else if(packet.Opcode==NewRebindLevelProtocol.Request&&level is not null){mobile.Stop();live=await level.ProcessAsync(packet,stop);}
   else throw new InvalidDataException("unified_opcode");
   if(!live)Dispose();return live;
  }
  catch{Dispose();throw;}finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)!=0)return;try{level?.Dispose();}finally{DisposeRest();}}
 void DisposeRest(){try{tasks.Dispose();}finally{try{movement.Dispose();}finally{mobile.Dispose();selection.Dispose();stream.Dispose();}}}
}
