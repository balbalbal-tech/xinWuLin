using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewGuide1206ClientView defaultGuide1206View=null!;
 private NewGuide1206BindingInput? defaultGuide1206Binding;
 private NewGuide1206ClientContext? defaultGuide1206AdmittedOwner;
 private string? DefaultGenericOwnedIdentity=>defaultGuide1206Binding?.Identity??defaultComposite?.Composite.Identity;
 private NewGuide1206ClientContext? DefaultGuide1206Context=>DefaultGenericContext is{} c?new(c.Transport,c.TransportGeneration,c.CharacterId,c.ConnectionGeneration,c.Position,c.CanInteract){PlayerDisplayName=c.PlayerDisplayName}:null;
 private void CreateDefaultGuide1206(CanvasLayer canvas)
 {defaultGuide1206View=new();canvas.AddChild(defaultGuide1206View);defaultGuide1206View.Configure(request=>GuardBusinessSend(()=>SendDefaultGuide1206(request)),()=>DefaultGuide1206Context,id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),message=>status.Text=message);}
 private void BindDefaultGuide1206(NewGuide1206BindingInput? source)
 {
  // Input parsing is not authentication. In particular it cannot clear an old
  // unresolved mutation while the replacement connection has no owner yet.
  defaultGuide1206View?.Invalidate(false);defaultGuide1206Binding=source;defaultGuide1206AdmittedOwner=null;
 }
 private static bool SameGuideOwner(NewGuide1206ClientContext a,NewGuide1206ClientContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.TransportGeneration==b.TransportGeneration&&a.CharacterId==b.CharacterId&&a.ConnectionGeneration==b.ConnectionGeneration;
 private void AdmitDefaultGuide1206Owner()
 {
  if(!defaultGenericNegotiated||defaultGuide1206Binding is null||DefaultGuide1206Context is not{} current)return;
  if(defaultGuide1206AdmittedOwner is{} old&&SameGuideOwner(old,current))return;
  // A positive authenticated replacement is required before enabling/rebinding.
  defaultGuide1206View.Bind(defaultGuide1206Binding,true,DefaultGenericOwnedIdentity);defaultGuide1206AdmittedOwner=current;
 }
 private async Task SendDefaultGuide1206(NewGuide1206Request request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  if(!defaultGenericNegotiated||defaultGuide1206Binding is null||request.BindingIdentity!=defaultGuide1206Binding.Identity||DefaultGuide1206Context is not{} current||defaultGuide1206AdmittedOwner is not{} admitted||!SameGuideOwner(admitted,current))throw new InvalidOperationException("default_guide1206_not_admitted");
  var transport=connection;var lease=transport.CaptureReceiveLease();int own=generation,outcome=-1;
  await transport.SendPacketObservedAsync(new Packet(NewConfiguredGuide1206.Request,WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||own!=generation||!ReferenceEquals(transport,connection)||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)throw new IOException("default_guide1206_write_outcome_not_confirmed");
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendDefaultGuide1206_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void ReceiveDefaultGuide1206(Packet packet)
 {
  if(!defaultGenericNegotiated||defaultGuide1206Binding is null)throw new InvalidDataException("default_guide1206_not_negotiated");
  // Main's receive dispatcher already fences the transport receive generation.
  // The typed reducer independently validates current actor/owner/root/page.
  defaultGuide1206View.Receive(NewConfiguredGuide1206.DecodeReply(packet.Payload));manualLevel.RequestRefresh();
 }
 private bool TryOpenDefaultGuide1206Choice(string key,NewConfiguredNpcReadResult menu)
 {
  if(defaultGuide1206Binding is null)return false;var matches=defaultGuide1206Binding.GuideDefinitions.Where(x=>key==$"quest:{x.QuestId}:publisher"||key==$"quest:{x.QuestId}:verifier").ToArray();if(matches.Length!=1)return false;var d=matches[0];
  if(NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,d.QuestId,d.SourceSha256) is null)return false;bool publisher=key==$"quest:{d.QuestId}:publisher";
  AdmitDefaultGuide1206Owner();if(BlockDefaultGenericUnknown())return true;
  var source=publisher?d.Publisher:d.Verifier;var target=roster.SingleOrDefault(x=>x.Entity.EntityId==menu.EntityId&&x.Alive&&x.Entity.IsNpc);
  if(target is null||target.Entity.EntityId!=source.EntityId){status.Text="来源Guide任务/NPC不匹配；未发送任务请求。";return true;}
  if(defaultGuide1206AdmittedOwner is null||!OrdinaryLifeWorldCurrent||!ordinaryLife.CanAct||manualLevel.AuthenticatedCharacterId is null){manualLevel.RequestRefresh();status.Text="等待真实角色、生命与完整入场；未发送Guide请求。";return true;}
  CloseNpc();worldMap.Close();defaultGuide1206View.Activate(d.QuestId,target);return true;
 }
}
