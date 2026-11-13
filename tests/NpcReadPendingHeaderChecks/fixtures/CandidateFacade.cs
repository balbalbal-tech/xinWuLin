// Explicit controller facade; only Issue's exact tail is extracted production code.
using Godot;
using Fixture;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private partial class HeaderStatusLabel:Label {}
 private readonly List<string> trace=new();
 private GameConnection connection;
 private ReadState npcClient;
 private ReadView npcView;
 private Position position=new();
 private HeaderStatusLabel status=new();
 private int generation=1;private bool ready=true,gracefulExitStarted,exiting;
 public NewConfiguredWorldMain(){connection=new(trace);npcClient=new(trace);npcView=new(trace);status.Text="original header";}
 private void CloseNpcStatus()=>trace.Add("CloseNpcStatus");
 public void Issue(string key="source:a",int page=0)
 {
  CloseNpcStatus();npcView.SetPending(true);
        var npcReadTransport=connection;int npcReadOwner=generation,npcReadReceiveGeneration=npcReadTransport.CaptureReceiveLease().Generation;
        var npcReadRequest=npcClient.Read(position,key,page);
        _=npcReadTransport.SendAsync(NewConfiguredNpcReadProtocol.Read,npcReadRequest);
        PresentNpcReadPending(npcReadRequest,npcReadOwner,npcReadTransport,npcReadReceiveGeneration);
 }
 public string Header {get=>status.Text;set=>status.Text=value;}
 public int HeaderWrites=>status.Writes;
 public Action? OnHeaderWrite {set=>status.OnWrite=value;}
 public bool ThrowRead {set=>npcClient.ThrowRead=value;}
 public int Sends=>connection.Sends;
 public object? LastSent=>connection.LastRequest;
 public NewConfiguredNpcReadRequest? Pending=>npcClient.Pending;
 public string[] Trace=>trace.ToArray();
 public bool ViewUnchanged=>npcView.Body=="confirmed body"&&npcView.Permission=="unsupported-read-only"&&npcView.CloseEnabled;
 public void Cancel()=>npcClient.Cancel();
 public void ReplacePending(){npcClient.Cancel();npcClient.Read(position!,"source:b",1);}
 public void ChangeMainOwner()=>generation++;
 public void ChangeMap()=>position=position! with{MapEpoch=position.MapEpoch+1};
 public void ChangeTransport()=>connection=new(trace);
 public void ChangeReceiveOwner()=>connection.ReceiveGeneration++;
 public void Disconnect()=>connection.Connected=false;
 public void ReplaceLabel(string text){status=new();status.Text=text;}
 public void InvalidateLabel()=>status.Valid=false;
 public void QueueLabel()=>status.Queued=true;
 public void Graceful()=>gracefulExitStarted=true;
 public void FailLike(){npcClient.Cancel();generation++;Header="new failure";}
 public bool HasNotice=>npcReadPendingNotice is not null;
 public void Tick()=>RefreshNpcReadPendingNotice();
 public void PresentAgain(){if(npcClient.Pending is{} q)PresentNpcReadPending(q,generation,connection,connection.CaptureReceiveLease().Generation);}
 public void Exit(){npcReadPendingNotice=null;exiting=true;}
}
