using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;
public sealed partial class GameConnection
{
 int? multiPartDispatchGeneration;
 internal bool TryClaimMultiPartDispatch(int generation)
 {
  lock(_lifecycleGate)
  {
   if(generation!=_generation||multiPartDispatchGeneration==generation||!Connected)return false;
   multiPartDispatchGeneration=generation;return true;
  }
 }
 internal bool WasReceivedInGeneration(Packet packet,int generation)
 {
  lock(_lifecycleGate)return generation==_generation&&_receiveStamps.TryGetValue(packet,out var stamp)&&stamp.Generation==generation;
 }
 // Check AND write admission share the reconnect gate. An old adapter cannot
 // accidentally queue a command on a newly connected socket.
 internal Task SendPacketForGenerationAsync(int generation,Packet packet,CancellationToken stop,Action<BinaryWriteOutcome> observed)
 {
  lock(_lifecycleGate)
  {
   if(generation!=_generation){ObserveBinaryWrite(observed,BinaryWriteOutcome.NotConnected);return Task.CompletedTask;}
   return SendPacketObservedAsync(packet,stop,observed);
  }
 }
}
