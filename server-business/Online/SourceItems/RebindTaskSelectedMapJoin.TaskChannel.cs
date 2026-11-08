using System.Net.Security;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
internal sealed partial class RebindTaskSelectedMapJoin
{
 // One-way ownership transfer: after this starts the Join owner cannot read root
 // state or accept another channel. This is not a second network receive loop.
 internal async Task<TaskChannel> AcceptTaskChannelAsync(NewConfiguredWorldCatalog catalog,NewGuide1267SourceBinding binding,G.IMonotonicClock clock,CancellationToken stop)
 {
  ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
  if(Interlocked.CompareExchange(ref taskTransfer,1,0)!=0)throw new InvalidOperationException("rebind_task_channel_already_transferred");
  NewRebindGuideFrameRoute? route=null;
  try
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(frame is null||frame.Opcode!=NewRebindTaskChannelOpenProtocol.Request)throw new InvalidDataException("rebind_task_channel_opcode");
   var request=NewRebindTaskChannelOpenProtocol.Decode(frame.Payload);
   if(request.Identity!=NewRebindGuideFrameRoute.Identity(binding))throw new InvalidDataException("rebind_task_channel_identity");
   route=new((SslStream)stream,map,catalog,binding,clock);
   await route.StartAsync(deadline.Token);
   return new(this,route);
  }
  catch{try{route?.Dispose();}finally{Dispose();}throw;}
 }
 internal sealed class TaskChannel:IDisposable
 {
  readonly RebindTaskSelectedMapJoin owner;readonly NewRebindGuideFrameRoute route;int closed;
  internal TaskChannel(RebindTaskSelectedMapJoin owner,NewRebindGuideFrameRoute route){this.owner=owner;this.route=route;}
  internal async Task<bool> ProcessNextAsync(CancellationToken stop)
  {
   ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
   try{bool next=await route.ProcessNextAsync(stop);if(!next)Dispose();return next;}
   catch{Dispose();throw;}
  }
  public void Dispose(){if(Interlocked.Exchange(ref closed,1)!=0)return;try{route.Dispose();}finally{owner.Dispose();}}
 }
}
