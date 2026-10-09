using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared;
internal sealed partial class Suite
{
    private void Guards()
    {
        using var doc=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[120,45,140,45,140,65,120,65],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]} """);
        var mesh=NavigationMesh.FromJson(doc.RootElement);long time=0;var sent=new List<PathWireMessage>();
        var seed=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session=new('a',32),GsMap=100,ClientMap=10025,
            Position=new(125.55599975585938f,0,52.40060043334961f),XQ16=1607L*65536,YQ16=2970L*65536,PositionRevision=1,Speed=4,Saved=true};
        PathMovementClientSession New()=>new(mesh,NavigationSemantics.Describe(doc.RootElement),sent.Add,()=>time,true);
        void Activate(PathMovementClientSession s,char epoch)
        {
            Require(s.Begin(seed),"guard_begin");var n=(PathNegotiate)sent[^1];
            Require(s.Receive(PathMovementCodec.Encode(new PathNegotiated{Version=1,RequestId=n.RequestId,Binding=n.Binding with{WorldEpoch=new(epoch,32)},Enabled=true,SelectedMode=PathMovementLimits.Mode,Code=""})),"guard_negotiated");
        }
        ActionResult Error(string id,ushort op,string code="business_cold_reload_required")=>new(){RequestId=id,RequestOpcode=op,Error=code};
        var first=New();Activate(first,'b');time=1000;first.Poll();var hb=(PathHeartbeat)sent[^1];
        Expect(!first.ReceiveFailure(Error(new('f',32),PathMovementOp.Heartbeat))&&first.Phase==PathClientPhase.Active,"guard foreign heartbeat id cannot fatal");
        Expect(!first.ReceiveFailure(Error(hb.RequestId,PathMovementOp.Intent))&&first.Phase==PathClientPhase.Active,"guard wrong heartbeat opcode cannot fatal");
        Expect(!first.ReceiveFailure(Error(hb.RequestId,PathMovementOp.Heartbeat) with{Success=true}),"guard success never fatal");
        Expect(!first.ReceiveFailure(Error(hb.RequestId,PathMovementOp.Heartbeat,"ordinary_denied"))&&first.Recovery==PathClientRecovery.None,"guard ordinary heartbeat error not fatal");
        Expect(first.ReceiveFailure(Error(hb.RequestId,PathMovementOp.Heartbeat))&&first.Recovery==PathClientRecovery.ConnectionRequired,"guard current correlated heartbeat cold becomes fatal");
        Expect(!first.ReceiveFailure(Error(hb.RequestId,PathMovementOp.Heartbeat)),"guard duplicate fatal cannot consume twice");
        int count=sent.Count;time=2200;first.Poll();Expect(sent.Count==count,"guard no heartbeat after known fatal");
        Expect(!first.Begin(seed)&&!first.Click(new(){X=129,Z=52.4})&&!first.Stop(),"guard no session or input resurrection after fatal");
        first.Invalidate("view_retired");Expect(first.Recovery==PathClientRecovery.ConnectionRequired&&!first.Begin(seed),"guard ordinary invalidation cannot downgrade fatal");
        var retired=New();Activate(retired,'c');time+=1000;retired.Poll();var old=(PathHeartbeat)sent[^1];
        retired.Invalidate("qa_epoch_replaced");Activate(retired,'d');time+=1000;retired.Poll();var live=(PathHeartbeat)sent[^1];
        Expect(!retired.ReceiveFailure(Error(old.RequestId,PathMovementOp.Heartbeat))&&retired.Phase==PathClientPhase.Active,"guard retired epoch heartbeat ignored");
        Require(retired.Receive(PathMovementCodec.Encode(new PathHeartbeatAck{Version=1,RequestId=live.RequestId,Binding=retired.Binding!,ServerSequence=1,LastInputSequence=0,LeaseMilliseconds=5000})),"guard live heartbeat ack");
        Expect(!retired.ReceiveFailure(Error(live.RequestId,PathMovementOp.Heartbeat))&&retired.Phase==PathClientPhase.Active,"guard already acknowledged heartbeat failure ignored");
        var ordinary=New();Activate(ordinary,'e');Require(ordinary.Click(new(){X=129,Z=52.4}),"guard ordinary intent");var intent=(PathIntent)sent[^1];
        Expect(ordinary.ReceiveFailure(Error(intent.RequestId,PathMovementOp.Intent,"world_save_pending"))&&ordinary.Recovery==PathClientRecovery.FreshAuthority,"guard ordinary command denial remains nonfatal");
        var negotiating=New();Require(negotiating.Begin(seed),"guard negotiation begin");var negotiation=(PathNegotiate)sent[^1];
        Expect(!negotiating.ReceiveFailure(Error(old.RequestId,PathMovementOp.Negotiate)),"guard old negotiation request ignored");
        Expect(negotiating.ReceiveFailure(Error(negotiation.RequestId,PathMovementOp.Negotiate))&&negotiating.Recovery==PathClientRecovery.ConnectionRequired,"guard exact negotiation cold fatal");
    }
}
