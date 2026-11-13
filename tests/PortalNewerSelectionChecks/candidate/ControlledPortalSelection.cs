using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business.ConfiguredWorld;
// Exact production method slices inside an explicitly controlled BCL host.
// Contact, health, UI, delivered positions and transport are controlled inputs/sinks.
public sealed class ControlledPortalSelection
{
 private NewConfiguredWorldPosition? position=new(1,1000001,7,20,0,0);
 private NewConfiguredPortalStatus[] portals=[
  new(new("B",1,1,1,"B",0,0,2,1,0,0,"controlled"),true,""),
  new(new("C",1,2,2,"C",10,0,2,1,0,0,"controlled"),true,"")];
 private string? pendingPortal;private bool travelSent;
 private (double X,double Z)? queuedMove;private long? commandRevision;private long commandEpoch=7;
 private bool ready=true;private long mountedEpoch=7;private int taskNavigationOwnCall=0;
 private bool FieldPortalTravelAllowed=true;private string ActiveFieldMapRestrictionNotice="controlled field block";
 private bool PlayerHealthAllowsAction=true;private bool AllowMember=true;
 private sealed class Options{public bool CombatEnabled=false;public bool FieldAiV4Enabled=false;}
 private sealed class Manual{public bool CanEnterWorld=true;}
 private Options? options=new();private Manual manualLevel=new();
 private sealed class MapView{public int CloseCalls,ClearCalls;public void Close()=>CloseCalls++;public void ClearPointWalkFeedback()=>ClearCalls++;}
 private MapView worldMap=new();
 private sealed class Status{public string Text="";}private Status status=new();
 private sealed class Presentation{public int Calls;public void RefreshPortalFeedback(string? key,bool sent){if(key is not null||sent)throw new Exception("unexpected feedback");Calls++;}}
 private Presentation presentation=new();
 private sealed class Viewport{public int Handled;public void SetInputAsHandled()=>Handled++;}
 private Viewport viewport=new();private Viewport GetViewport()=>viewport;
 public sealed record MoveObserved(ushort Opcode,NewConfiguredWorldMoveRequest Request);
 private sealed class Connection
 {
  public readonly List<MoveObserved> Items=new();
  public Task SendAsync(ushort opcode,NewConfiguredWorldMoveRequest request){Items.Add(new(opcode,request));return Task.CompletedTask;}
 }
 private Connection connection=new();
 private readonly List<NewConfiguredWorldTravelRequest> sent=new();
 private readonly HashSet<string> contacts=new();
 private int closeNpcCalls,cancelTaskCalls,cancelAttackCalls,cancelNpcCalls,healthCalls,contactCalls,clearFieldCalls;
 private void CloseNpc()=>closeNpcCalls++;
 private void CancelRecordedTaskNavigation()=>cancelTaskCalls++;
 private void CancelClickAttack()=>cancelAttackCalls++;
 private void CancelNpcApproach()=>cancelNpcCalls++;
 private void ClearFieldAiMap()=>clearFieldCalls++;
 private bool FieldPortalMemberAllowed(NewConfiguredPortal p)=>AllowMember;
 private bool PortalContactReady(NewConfiguredPortal p){contactCalls++;return contacts.Contains(p.Key);}
 private bool BeginPlayerHealthTravel(NewConfiguredPortal p){healthCalls++;return PlayerHealthAllowsAction;}
 private Task SendWarningFencedTravel(NewConfiguredWorldTravelRequest r){sent.Add(r);return Task.CompletedTask;}
 public void Contact(params string[] keys){contacts.Clear();foreach(string key in keys)contacts.Add(key);}
 public void Outstanding(){commandRevision=20;commandEpoch=7;}
 public void Select(string key,long epoch=7){var p=portals.Single(x=>x.Portal.Key==key).Portal;SelectPortal(new(key,p.SourceClientMapId,p.SpawnId,epoch));}
 public void Tick()=>TickPortalTravel();
 public void SentSetup()=>travelSent=true;
 public void MemberDenied()=>AllowMember=false;
 public void HealthDenied()=>PlayerHealthAllowsAction=false;
 public void Unavailable(string key)=>portals=portals.Select(x=>x.Portal.Key==key?x with{Available=false,Code="target_not_navigable"}:x).ToArray();
 public void SupplyValidSameEpochPosition(long deliveredRevision,double x,params string[] contactKeys)
 {
  // Controlled delivery, NOT full AcceptPosition/navigation/server execution.
  if(position is null||deliveredRevision<=position.Revision)throw new Exception("fixture delivery order");
  var next=new NewConfiguredWorldPosition(1,1000001,7,deliveredRevision,x,0);
        if(commandRevision is long revision&&commandEpoch==next.MapEpoch&&next.Revision>revision)commandRevision=null;
  position=next;Contact(contactKeys);if(ready)FlushMove();
 }
 public void RetireControlled()
 {
  // Exact retirement assignment fragment only; not full epoch admission/cleanup.
  ready=false;pendingPortal=null;travelSent=false;queuedMove=null;commandRevision=null;
 }
 public object Capture(string id)=>new
 {
  Id=id,Pending=pendingPortal,Queued=queuedMove is{} q?new double[]{q.X,q.Z}:null,
  Command=commandRevision,CommandEpoch=commandEpoch,TravelSent=travelSent,Ready=ready,
  Revision=position?.Revision,Moves=connection.Items.ToArray(),Travels=sent.ToArray(),
  MapClosed=worldMap.CloseCalls,PointFeedbackCleared=worldMap.ClearCalls,NpcClosed=closeNpcCalls,
  TaskCancel=cancelTaskCalls,AttackCancel=cancelAttackCalls,NpcApproachCancel=cancelNpcCalls,
  Health=healthCalls,Contact=contactCalls,FieldClear=clearFieldCalls,
  EscapeHandled=viewport.Handled,Feedback= presentation.Calls,Status=status.Text
 };
 public void ControlledEscapeCancellation()
 {
  // Real predicate and branch, no InputEvent/modal dispatch.
  if(NewConfiguredPortalFeedback.CanCancelIntent(pendingPortal is not null,travelSent))
{pendingPortal=null;queuedMove=null;presentation.RefreshPortalFeedback(null,false);status.Text="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送";GetViewport().SetInputAsHandled();return;}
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
        if(commandRevision is not null||!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);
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

    private void TickPortalTravel()
    {
        if(position is null)return;
        if(FieldPortalTravelAllowed&&pendingPortal is{ } key&&!travelSent&&commandRevision is null&&queuedMove is null&&(options?.FieldAiV4Enabled!=true||manualLevel.CanEnterWorld))
        {
            var p=portals.FirstOrDefault(s=>s.Portal.Key==key&&s.Available)?.Portal;
            if(p is null||!FieldPortalMemberAllowed(p)){pendingPortal=null;return;}
            if(PortalContactReady(p))
            {if(!BeginPlayerHealthTravel(p))return;travelSent=true;CancelNpcApproach();if(options?.FieldAiV4Enabled==true)ClearFieldAiMap();_ =SendWarningFencedTravel(new NewConfiguredWorldTravelRequest(position.MapEpoch,position.Revision,key));}
        }
    }
}
