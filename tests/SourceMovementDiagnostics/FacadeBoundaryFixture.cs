#if CANDIDATE
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.Client.Networking.MobileBootstrap;
// Deliberate scope/property fixture ONLY. The queued send methods are generated
// verbatim from production, the diagnostic partial and GameConnection are linked.
public sealed partial class MobileBootstrapClient(GameConnection connection)
{
 public GameConnection Connection{get;}=connection;
 public bool EnableSourceWorld{get;}=true;
 public long ScopeEpoch{get;set;}=11;
 public PlayerLoadMap? LoadingMap{get;set;}
 public PlayerEnterMap? EnteredMap{get;set;}=new(default,InstGuid.Create(0,8,0),default,default);
 public string Failure{get;set;}="";
 private CancellationTokenSource _movementScope=new();
 private Task _movementTail=Task.CompletedTask;
 public Task QueueForTest(Packet packet){QueueMovement(packet);return _movementTail;}
 public void RetireForTest(){_movementScope.Cancel();_movementScope=new();ScopeEpoch++;}
 public long DiagnosticCounterForTest=>_sourceDiagnosticCommand;
}
#endif
