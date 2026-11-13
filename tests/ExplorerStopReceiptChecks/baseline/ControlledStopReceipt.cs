using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
// Explicit controlled host. Real methods below, inert UI/transport/contact dependencies.
// AcceptPosition here is ONLY its real command-clear/position/FlushMove closure, not Main.
public sealed class ControlledStopReceipt
{
 private NewConfiguredWorldPosition? position=new(1,1000001,7,20,0,0);
 private NewConfiguredPortalStatus[] portals=[
  new(new("B",1,1,1,"B",10,0,2,1,0,0,"controlled"),true,""),
  new(new("C",1,2,2,"C",20,0,2,1,0,0,"controlled"),true,"")];
 private string? pendingPortal;private bool travelSent=false;
 private (double X,double Z)? queuedMove;private long? commandRevision;private long commandEpoch;
 private bool ready=true;private long mountedEpoch=7;private int taskNavigationOwnCall=0;
 private bool FieldPortalTravelAllowed=true;private string ActiveFieldMapRestrictionNotice="controlled field block";
 private bool PlayerHealthAllowsAction=true;
 private sealed class Options{public bool CombatEnabled=false;}private Options? options=new();
 private sealed class MapView{public int CloseCalls,ClearCalls;public void Close()=>CloseCalls++;public void ClearPointWalkFeedback()=>ClearCalls++;}
 private MapView worldMap=new();
 private sealed class Status{public string Text="";}private Status status=new();
 public sealed record MoveObserved(ushort Opcode,NewConfiguredWorldMoveRequest Request);
 public sealed record StopObserved(ushort Opcode,NewConfiguredWorldStopRequest Request);
 private sealed class Connection
 {
  public readonly List<MoveObserved> Moves=new();public readonly List<StopObserved> Stops=new();
  public Task SendAsync(ushort opcode,NewConfiguredWorldMoveRequest r){Moves.Add(new(opcode,r));return Task.CompletedTask;}
  public Task SendAsync(ushort opcode,NewConfiguredWorldStopRequest r){Stops.Add(new(opcode,r));return Task.CompletedTask;}
 }
 private Connection connection=new();
 private int closeNpcCalls,cancelTaskCalls,cancelAttackCalls,cancelNpcCalls,contactCalls;
 private void CloseNpc()=>closeNpcCalls++;
 private void CancelRecordedTaskNavigation()=>cancelTaskCalls++;
 private void CancelClickAttack()=>cancelAttackCalls++;
 private void CancelNpcApproach()=>cancelNpcCalls++;
 private bool FieldPortalMemberAllowed(NewConfiguredPortal p)=>true;
 private bool PortalContactReady(NewConfiguredPortal p){contactCalls++;return false;}
 private int generation=1;
 private long explorerStopSequence;
 private (int Generation,long RequestId,long Epoch,long Revision)? explorerStopPending;
 private double explorerStopSeconds;
 private bool ExplorerStopAllowed=true;
 private int stopRetired,stopRefresh,positionCalls;
 // Controlled tuple retirement and refresh counters, not actual Godot Button methods.
 private void RetireExplorerStop(){stopRetired++;explorerStopPending=null;explorerStopSeconds=0;}
 private void RefreshExplorerStop(double delta){if(delta!=0)throw new Exception("fixture delta");stopRefresh++;}
 public void Begin()=>RequestExplorerStop();
 public void Ground()=>Move(30,0);
 public void Select(string key){var p=portals.Single(x=>x.Portal.Key==key).Portal;SelectPortal(new(key,p.SourceClientMapId,p.SpawnId,7));}
 public void Receipt(bool accepted=true,long id=1)=>AcceptExplorerStop(new(id,accepted,accepted?"Stopped":"controlled_rejection",new(1,1000001,7,accepted?21:20,0,0)));
 public void State(long revision)=>AcceptPosition(new(1,1000001,7,revision,0,0));
 private void AcceptPosition(NewConfiguredWorldPosition next)
 {
  positionCalls++;
        if(commandRevision is long revision&&commandEpoch==next.MapEpoch&&next.Revision>revision)commandRevision=null;
  position=next;
  // The original ready/map/hero guard is controlled true. No full admission or visuals.
  if(ready)FlushMove();
 }
 public object Capture(string id)=>new
 {
  Id=id,Pending=pendingPortal,Queued=queuedMove is{} q?new double[]{q.X,q.Z}:null,
  Command=commandRevision,CommandEpoch=commandEpoch,TravelSent=travelSent,Revision=position?.Revision,
  StopPending=explorerStopPending is{} s?new long[]{s.Generation,s.RequestId,s.Epoch,s.Revision}:null,StopSeconds=explorerStopSeconds,
  Stops=connection.Stops.ToArray(),Moves=connection.Moves.ToArray(),PositionCalls=positionCalls,
  MapClosed=worldMap.CloseCalls,PointFeedbackCleared=worldMap.ClearCalls,NpcClosed=closeNpcCalls,
  TaskCancel=cancelTaskCalls,AttackCancel=cancelAttackCalls,NpcApproachCancel=cancelNpcCalls,
  Contact=contactCalls,StopRetired=stopRetired,StopRefresh=stopRefresh,Status=status.Text
 };
    private void RequestExplorerStop()
    {
        if(!ExplorerStopAllowed||position is not{} current)return;
        if(explorerStopSequence==long.MaxValue){status.Text="停止请求序号耗尽；请退出后重新进入。";return;}
        CancelRecordedTaskNavigation();CancelNpcApproach();CancelClickAttack();CloseNpc();
        pendingPortal=null;queuedMove=null;worldMap.ClearPointWalkFeedback();
        long requestId=++explorerStopSequence;
        explorerStopPending=(generation,requestId,current.MapEpoch,current.Revision);explorerStopSeconds=0;
        commandRevision=current.Revision;commandEpoch=current.MapEpoch;
        status.Text="已请求停止步行，等待服务器确认。";
        _=connection.SendAsync(NewConfiguredWorldStopProtocol.Request,new NewConfiguredWorldStopRequest(requestId,current.MapEpoch,current.Revision));
        RefreshExplorerStop(0);
    }

    private void AcceptExplorerStop(NewConfiguredWorldStopResult result)
    {
        if(explorerStopPending is not{} pending||pending.Generation!=generation||result.RequestId!=pending.RequestId)return;
        if(result.Position is null||string.IsNullOrEmpty(result.Code)||result.Code.Length>128)throw new InvalidDataException("configured_world_stop_receipt_shape");
        NewConfiguredWorldContract.Validate(result.Position);
        if(result.Accepted&&(result.Code!="Stopped"||position is null||result.Position.ClientMapId!=position.ClientMapId||
            result.Position.MapEpoch!=pending.Epoch||result.Position.Revision!=checked(pending.Revision+1)))
            throw new InvalidDataException("configured_world_stop_receipt_scope");
        RetireExplorerStop();
        if(result.Accepted){AcceptPosition(result.Position);status.Text="服务器已确认停止步行；后续传送/NPC意图已取消。";}
        else{if(commandEpoch==pending.Epoch&&commandRevision==pending.Revision)commandRevision=null;status.Text="停止步行未完成："+result.Code;}
        RefreshExplorerStop(0);
    }

    private void SelectPortal(WorldMapPortalSelection selection)
    {
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        if(!PlayerHealthAllowsAction)return;
        CloseNpc();
        if(!FieldPortalTravelAllowed){status.Text=ActiveFieldMapRestrictionNotice;return;}
        if(options?.CombatEnabled==true){status.Text="NEW战斗实验固定地图1；跨图请使用原31图只读模式";return;}
        if(!ready||travelSent||position is null||selection.OwnerEpoch!=mountedEpoch||selection.SourceMapId!=position.ClientMapId)return;
        var portal=portals.FirstOrDefault(s=>s.Portal.Key==selection.Key&&s.Portal.SpawnId==selection.SpawnId);
        if(portal is null||!FieldPortalMemberAllowed(portal.Portal))return;
        if(!portal.Available){status.Text=NewConfiguredPortalFeedback.Blocked(portal.Code);return;}
        worldMap.Close();pendingPortal=portal.Portal.Key;travelSent=false;queuedMove=null;
        var p=portal.Portal;
        if(!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);
    }

    private void Move(double x,double z,bool preservePortal=false)
    {
        worldMap?.ClearPointWalkFeedback();
        if(taskNavigationOwnCall==0)CancelRecordedTaskNavigation();
        CancelClickAttack();
        if(!PlayerHealthAllowsAction)return;
        CloseNpc();
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null)return;
        if(!preservePortal)pendingPortal=null;
        queuedMove=(x,z);FlushMove();
    }

    private void FlushMove()
    {
        if(!PlayerHealthAllowsAction||!ready||travelSent||position is null||commandRevision is not null||queuedMove is not{ } target)return;
        queuedMove=null;commandRevision=position.Revision;commandEpoch=position.MapEpoch;
        _=connection.SendAsync(NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,target.X,target.Z));
    }
}
