using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business
{
internal partial class NewConfiguredWorldMain
{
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
 private async Task RefreshInventoryRequest()
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  if(!InventoryOpen||InventoryOwner is not{} owner)return;
  var request=inventoryState.Refresh(owner);if(request is null)return;
  var transport=connection;var receive=transport.CaptureReceiveLease();int own=generation,outcome=-1;long window=inventoryWindowGeneration;
  try
  {
   await transport.SendPacketObservedAsync(new Packet(NewConfiguredInventoryRead.Request,NewConfiguredInventoryRead.EncodeRequest(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(!ReferenceEquals(transport,connection)||own!=generation||window!=inventoryWindowGeneration||inventoryState.PendingRequestId!=request.RequestId||!InventoryOpen||!transport.IsReceiveGeneration(receive.Generation))return;
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.Connected)throw new IOException("inventory_read_write_not_confirmed");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_inventory_send_failed:"+e.GetType().Name);if(ReferenceEquals(transport,connection)&&own==generation&&window==inventoryWindowGeneration&&inventoryState.PendingRequestId==request.RequestId&&InventoryOpen){RetireInventory();status.Text="库存读取未完成，请显式重新打开："+e.Message;}}
  finally{if(ReferenceEquals(transport,connection)&&own==generation&&window==inventoryWindowGeneration&&inventoryState.PendingRequestId==request.RequestId&&InventoryOpen)inventoryView?.Render();}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_RefreshInventoryRequest_failed:"+gracefulError.GetType().Name);throw;}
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
internal partial class FakeInventoryView
{
 internal void ProductionRenderPrefix()
 {
  var owner=current();var snapshot=state.Display(owner);
  Visible=state.IsOpen;if(!Visible){ClearInventoryFilterProjection();ReleaseIcons();ClearDetailRows();return;}
 }
}
