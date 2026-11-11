using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business
{
internal partial class NewConfiguredWorldMain
{
 private void CloseTrainingEquipment(bool notify=true)
 {
  trainingEquipmentNpcGeneration=null;var request=trainingEquipment.Close(TrainingEquipmentContext,notify);trainingEquipmentView?.Retire();if(request is not null)SendTrainingEquipment(request);
 }
 private void RefreshTrainingEquipment()
 {
  var c=TrainingEquipmentContext;
  if(trainingEquipmentNegotiated&&!trainingEquipmentAuthenticated&&c is not null){trainingEquipment.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);trainingEquipmentAuthenticated=true;}
  if(trainingEquipment.IsOpen&&trainingEquipmentNpcGeneration is{} npcGeneration&&!roster.Any(n=>n.Alive&&n.Generation==npcGeneration&&n.Entity.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity))CloseTrainingEquipment();
  trainingEquipment.Tick(c);RefreshTrainingEquipmentAppearance(c);
  if(trainingEquipment.OutcomeUnknown&&!trainingEquipmentUnknownNotified){trainingEquipmentUnknownNotified=true;status.Text="训练装备提交结果未知：本会话已锁定。请使用重新连接后读取最终存档，不要重复领取或装备。";}
  if(trainingEquipmentView is null)return;
  long own=trainingEquipment.ViewGeneration;
  bool Current()=>own==trainingEquipment.ViewGeneration&&trainingEquipment.IsOpen&&TrainingEquipmentContext is{} now&&now==c;
  trainingEquipmentView.Present(trainingEquipment.IsOpen,own,trainingEquipment.Status,trainingEquipment.Display(c),c is not null&&!trainingEquipment.Pending&&!trainingEquipment.OutcomeUnknown,
   trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Claim,TrainingClaimContact()),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Equip,false),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Unequip,false),trainingEquipment.CanConfirm(c),trainingEquipment.PromptAction,
   ()=>{if(Current()&&c is not null&&trainingEquipment.Read(c) is{} request)SendTrainingEquipment(request);},
   action=>{if(Current()&&c is not null&&trainingEquipment.Prepare(c,action,TrainingClaimContact(),NewTrainingEquipmentProtocol.TrainingNpcEntity) is{} request)SendTrainingEquipment(request);},
   ()=>{if(Current()&&c is not null&&trainingEquipment.Confirm(c,own) is{} request)SendTrainingEquipment(request);},()=>{if(Current())CloseTrainingEquipment();},CanReturnTrainingEquipmentToInventory(c),()=>{if(Current())ReturnTrainingEquipmentToInventory();});
 }
 private async void SendTrainingEquipment(NewTrainingEquipmentRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  var transport=connection;int local=generation;var receive=transport.CaptureReceiveLease();int outcome=-1;
  try
  {
   await transport.SendPacketObservedAsync(new Packet(NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(!ReferenceEquals(transport,connection)||local!=generation||!connection.IsReceiveGeneration(receive.Generation))return;
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.Connected)throw new IOException("training_equipment_write_unknown");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_trainingequipment_send_failed:"+e.GetType().Name);if(ReferenceEquals(transport,connection)&&local==generation){bool affected=trainingEquipment.TransportFailed(request.RequestId);if(affected&&connection.IsReceiveGeneration(receive.Generation)){trainingEquipmentView?.Retire();status.Text=NewTrainingSendFailureNotice.Describe(trainingEquipment.OutcomeUnknown);}}}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendTrainingEquipment_failed:"+gracefulError.GetType().Name);throw;}
 }
    private void RecordGracefulApplicationFault(string reason)
    {GracefulExitApplicationFault??=reason;}
    private bool RejectGracefulBusinessEntry()
    {
        if(!gracefulExitStarted)return false;
        RecordGracefulApplicationFault("business_request_after_graceful_fence");return true;
    }
    private static TaskCompletionSource<bool> CompletedGracefulCallbacks()
    {var done=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);done.SetResult(true);return done;}
    private sealed class GracefulCallbackScope(NewConfiguredWorldMain owner):IDisposable
    {
        private bool disposed;
        public void Dispose()
        {
            lock(owner.gracefulCallbackGate)
            {if(disposed)return;disposed=true;if(--owner.gracefulCallbackCount==0)owner.gracefulCallbacksEmpty.TrySetResult(true);}
        }
    }
    private sealed class RejectedGracefulCallbackScope:IDisposable
    {internal static readonly RejectedGracefulCallbackScope Instance=new();public void Dispose(){}}
    private IDisposable TrackGracefulBusinessCallback()
    {
        lock(gracefulCallbackGate)
        {
            // Closing entries may be rejected/logged, never added behind the
            // already captured barrier or admitted as new business work.
            if(gracefulExitStarted)return RejectedGracefulCallbackScope.Instance;
            if(gracefulCallbackCount++==0)gracefulCallbacksEmpty=new(TaskCreationOptions.RunContinuationsAsynchronously);
            return new GracefulCallbackScope(this);
        }
    }
}
internal static class NewConfiguredWorldClientInputs
{
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
}
}
namespace Jianxia2.Client.Networking
{
internal partial class GameConnection
{
    internal enum BinaryWriteOutcome { SocketWriteCompleted, NotConnected, CancelledBeforeWrite, WriteFailed, Closing }
}
}
