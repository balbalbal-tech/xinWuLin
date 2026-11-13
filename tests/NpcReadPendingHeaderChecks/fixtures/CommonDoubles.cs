// Explicit managed doubles. No native constructor, catalog, socket or Main execution.
using Jianxia2.Shared.ConfiguredWorld;
namespace Godot
{
 public class GodotObject {public bool Valid=true;public static bool IsInstanceValid(GodotObject o)=>o.Valid;}
 public class Label:GodotObject
 {
  private string text="";public int Writes;public Action? OnWrite;public bool Queued;
  public string Text {get=>text;set{text=value;Writes++;OnWrite?.Invoke();}}
  public bool IsQueuedForDeletion()=>Queued;
 }
}
namespace Fixture
{
 public sealed record Position(long MapEpoch=7,long Revision=11,uint ClientMapId=1);
 public sealed class ReadState
 {
  public NewConfiguredNpcReadRequest? Pending;public bool ThrowRead;private long sequence;
  public readonly List<string> Trace;
  public ReadState(List<string> trace)=>Trace=trace;
  public NewConfiguredNpcReadRequest Read(Position p,string key,int page)
  {
   Trace.Add("Read");if(ThrowRead||Pending is not null)throw new InvalidOperationException("controlled_read_rejected");
   return Pending=new(++sequence,p.MapEpoch,p.Revision,p.ClientMapId,2,3,4,5,"token",key,page);
  }
  public void Cancel()=>Pending=null;
 }
 public sealed class ReadView
 {
  public readonly List<string> Trace;public bool Pending;public string Body="confirmed body";public string Permission="unsupported-read-only";public bool CloseEnabled=true;
  public ReadView(List<string> trace)=>Trace=trace;
  public void SetPending(bool value){Trace.Add("SetPending");Pending=value;}
 }
}
namespace Jianxia2.Client.Networking
{
 public sealed class GameConnection
 {
  public bool Connected=true;public int ReceiveGeneration=2;public readonly List<string> Trace;public int Sends;public object? LastRequest;public Action? OnSend;
  public GameConnection(List<string> trace)=>Trace=trace;
  public readonly record struct Lease(int Generation);
  public Lease CaptureReceiveLease()=>new(ReceiveGeneration);
  public bool IsReceiveGeneration(int generation)=>ReceiveGeneration==generation;
  public Task SendAsync<T>(ushort opcode,T request)
  {if(opcode!=NewConfiguredNpcReadProtocol.Read)throw new Exception("opcode");Trace.Add("Send");Sends++;LastRequest=request;OnSend?.Invoke();return Task.CompletedTask;}
 }
}
