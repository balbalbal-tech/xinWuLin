using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
namespace XinWuLin.ManualLevelGuide1203.Authority;
// Supplied by the authenticated Host under SAME monitor as movement/connection/NPC changes.
public sealed record GuideHostContext(string CharacterId,long ConnectionGeneration,bool Authenticated,bool Alive,uint MapType,QuestWorldPosition Position);
public sealed class GuideSession:IDisposable
{
    public const string PolicyId="NEW-quest1203-guide2-explicit-confirm-v1";
    public const string ExploreNotice="临时NEW规则：确认探索此地点即可完成本任务条件；尚未恢复原版剧情或战斗。到达、打开窗口不算完成。";
    public const string SubmitNotice="临时NEW规则：向武林盟精英护卫交付，获得650经验；奖励仅记入同一服务器存档一次。";
    public const string AcceptNotice="临时NEW任务：大破辽援。到指定地点后需再次点击确认探索；不代表原版剧情或战斗已恢复。";
    private readonly object gate;
    private readonly IGuideQuestAggregate store;
    private readonly AggregateLease lease;
    private readonly Func<GuideHostContext?> context;
    private readonly Func<uint,TrustedGuideNpc?> lookupNpc;
    private readonly string character;
    private readonly long connection;
    private Pending? pending;
    private bool disposed,faulted,busy;
    private long highest;
    private sealed record Pending(Guid Token,Quest1203Authorization Authorization,GuideHostContext Context,TrustedGuideNpc? Npc,CombatQuestSnapshot Snapshot,GuideAction Action,uint Target);
    public GuideSession(object hostGate,IGuideQuestAggregate store,AggregateLease lease,Func<GuideHostContext?> context,Func<uint,TrustedGuideNpc?> lookupNpc,string characterId,long connectionGeneration)
    {
        gate=hostGate??throw new ArgumentNullException(nameof(hostGate));this.store=store??throw new ArgumentNullException(nameof(store));this.lease=lease??throw new ArgumentNullException(nameof(lease));this.context=context??throw new ArgumentNullException(nameof(context));this.lookupNpc=lookupNpc??throw new ArgumentNullException(nameof(lookupNpc));
        if(string.IsNullOrWhiteSpace(characterId)||connectionGeneration<1)throw new ArgumentException("authenticated_identity");character=characterId;connection=connectionGeneration;
    }
    public GuideReply HandlePayload(ReadOnlySpan<byte> bytes)
    { lock(gate) { if(disposed||faulted||busy)return Reject(0,"session_closed"); if(!GuideWire.TryDecode(bytes,out var request)) {Retire();return Reject(0,"wire_shape");} return Handle(request!); } }
    public GuideReply Handle(GuideRequest request)
    {
        lock(gate)
        {
            if(disposed||faulted||busy)return Reject(request?.RequestId??0,"session_closed");
            if(!GuideWire.Shape(request)){Retire();return Reject(request?.RequestId??0,"wire_shape");}
            if(request.RequestId<=highest)return Reject(request.RequestId,"replayed_request");
            highest=request.RequestId;busy=true;
            try
            {
                var c=context();
                if(!Valid(c)||c!.Position.MapEpoch!=request.MapEpoch||c.Position.Revision!=request.WorldRevision){Retire();return Reject(request.RequestId,"world_or_owner");}
                var s=store.Read();
                // Read/Cancel observe committed quest state, not a movement commit. Current server
                // interpolation may have advanced beyond its last persisted command pose.
                if(request.Operation is GuideOperation.Read or GuideOperation.Cancel)
                {
                    if(!ValidReadSnapshot(s,c)){Retire();return Reject(request.RequestId,"aggregate_read_scope");}
                    if(request.Operation==GuideOperation.Cancel){Retire();return new(request.RequestId,!faulted,"cancelled",View(s),null);}
                    return new(request.RequestId,true,"state",View(s),null);
                }
                if(!ValidSnapshot(s,c)){Retire();return Reject(request.RequestId,"aggregate_scope");}
                var npc=request.Action==GuideAction.Explore?null:lookupNpc(request.TargetEntityId);
                if(!Scope(request.Action,c,npc)){Retire();return Reject(request.RequestId,"source_or_range");}
                if(request.Operation==GuideOperation.Open)
                {
                    Retire();if(faulted)return Reject(request.RequestId,"cancel_uncertain");
                    var auth=store.PrepareQuest1203Action(lease,s,request.Action,new(c.Position,c.ConnectionGeneration,c.Alive),npc);
                    if(!Valid(context())||context()!=c||(request.Action!=GuideAction.Explore&&lookupNpc(request.TargetEntityId)!=npc)||store.Read().AggregateSha256!=s.AggregateSha256||auth.Action!=request.Action||auth.ExpectedAggregateSha256!=s.AggregateSha256||auth.ExpectedStoreRevision!=s.StoreRevision){Retire();return Reject(request.RequestId,"changed_during_prepare");}
                    var token=Guid.NewGuid();pending=new(token,auth,c,npc,s,request.Action,request.TargetEntityId);
                    return new(request.RequestId,true,"prompt",View(s),new(token,request.Action,request.TargetEntityId,Notice(request.Action),Button(request.Action),10_000,request.Action==GuideAction.Explore?2u:npc!.SpawnId,request.Action==GuideAction.Explore?"8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682":npc!.BinarySpawnRowSha256,request.Action==GuideAction.Explore?"CanonicalDecodedLandmarkRowSha256":"BinarySpawnRowSha256",c.Position.MapEpoch,c.Position.Revision,c.ConnectionGeneration));
                }
                var p=pending;pending=null;
                if(p is null||p.Token!=request.Token||p.Action!=request.Action||p.Target!=request.TargetEntityId||p.Context!=c||p.Npc!=npc||p.Snapshot.AggregateSha256!=s.AggregateSha256||p.Snapshot.StoreRevision!=s.StoreRevision)
                {Retire();return Reject(request.RequestId,"stale_capability");}
                var after=store.ConfirmQuest1203(lease,s,p.Authorization,new(c.Position,c.ConnectionGeneration,c.Alive),npc);
                if(store.IsFaulted||context()!=c||!Valid(context())||(request.Action!=GuideAction.Explore&&lookupNpc(request.TargetEntityId)!=npc)||!ValidSnapshot(after,c)||after.StoreRevision!=s.StoreRevision+1||after.AggregateSha256==s.AggregateSha256||!ExpectedTransition(s,after,request.Action))
                {faulted=true;Retire();return Reject(request.RequestId,"commit_uncertain");}
                return new(request.RequestId,true,"committed",View(after),null,new(request.Action,request.Action==GuideAction.Accept?after.GuideQuest.QuestInstance:request.Action==GuideAction.Explore?after.GuideQuest.ExplorationEvent!.Value:after.GuideQuest.RewardReceipt!.EventId,request.Action==GuideAction.Submit?650:0,after.StoreRevision,after.AggregateSha256));
            }
            catch(QuestStoreConflictException){Retire();return Reject(request.RequestId,"rejected_or_stale");}
            catch {faulted=true;Retire();return Reject(request.RequestId,"authority_uncertain");}
            finally{busy=false;}
        }
    }
    // Call BEFORE accepted movement/another NPC/map UI/connection retirement, under the same Host gate.
    public void Invalidate(){lock(gate){if(busy)throw new InvalidOperationException("reentrant_invalidation");Retire();}}
    private void Retire(){pending=null;try{store.CancelQuest1203(lease);}catch{faulted=true;}}
    private bool Valid(GuideHostContext? c)=>!store.IsFaulted&&c is{Authenticated:true,Alive:true,MapType:1}&&c.CharacterId==character&&c.ConnectionGeneration==connection&&c.Position.MapId==1&&c.Position.MapEpoch>0&&c.Position.Revision>0;
    private bool ValidReadSnapshot(CombatQuestSnapshot s,GuideHostContext c)=>double.IsFinite(c.Position.X)&&double.IsFinite(c.Position.Y)&&double.IsFinite(c.Position.Z)&&s.CharacterId==character&&s.Position.MapId==c.Position.MapId&&s.Position.MapEpoch==c.Position.MapEpoch&&s.Position.Revision>0&&s.Position.Revision<=c.Position.Revision;
    private bool ValidSnapshot(CombatQuestSnapshot s,GuideHostContext c)=>s.CharacterId==character&&s.Position==c.Position;
    private static bool Scope(GuideAction a,GuideHostContext c,TrustedGuideNpc? n)
    {
        var p=c.Position;if(!double.IsFinite(p.X)||!double.IsFinite(p.Y)||!double.IsFinite(p.Z))return false;
        var(x,y,z)=a==GuideAction.Accept?(-26.689899444580078,0.0,-26.454599380493164):a==GuideAction.Explore?(-34.79999923706055,0.0,-10.699999809265137):(-27.14739990234375,0.0,0.3445959985256195);
        if((p.X-x)*(p.X-x)+(p.Y-y)*(p.Y-y)+(p.Z-z)*(p.Z-z)>2.25)return false;
        if(a==GuideAction.Explore)return n is null;
        var accept=a==GuideAction.Accept;
        return n is not null&&n.EntityId==(accept?100013420u:100013548u)&&n.SpawnId==(accept?13420u:13548u)&&n.PrototypeId==(accept?1002u:1067u)&&n.Role=="Npc"&&n.SourceTable=="creature_spawn"&&n.BinarySpawnRowSha256==(accept?"4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4":"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94")&&n.MapId==1&&n.MapEpoch==p.MapEpoch&&n.Generation>0&&n.Alive;
    }
    private static bool ExpectedTransition(CombatQuestSnapshot a,CombatQuestSnapshot b,GuideAction action)=>action switch
    {
        GuideAction.Accept=>a.GuideQuest.Phase==GuideQuestPhase.NotAccepted&&b.GuideQuest.Phase==GuideQuestPhase.Active&&b.GuideQuest.QuestInstance!=Guid.Empty&&b.TotalExperience==a.TotalExperience,
        GuideAction.Explore=>a.GuideQuest.Phase==GuideQuestPhase.Active&&b.GuideQuest.Phase==GuideQuestPhase.Ready&&b.GuideQuest.QuestInstance==a.GuideQuest.QuestInstance&&b.GuideQuest.ExplorationEvent is{} e&&e!=Guid.Empty&&b.TotalExperience==a.TotalExperience,
        GuideAction.Submit=>a.GuideQuest.Phase==GuideQuestPhase.Ready&&b.GuideQuest.Phase==GuideQuestPhase.Completed&&b.GuideQuest.QuestInstance==a.GuideQuest.QuestInstance&&b.GuideQuest.ExplorationEvent==a.GuideQuest.ExplorationEvent&&b.GuideQuest.RewardReceipt is{ExperienceDelta:650}&&b.TotalExperience==checked(a.TotalExperience+650),
        _=>false
    };
    private static GuideView View(CombatQuestSnapshot s)=>new(s.GuideQuest.Phase,s.GuideQuest.QuestInstance,s.StoreRevision,s.AggregateSha256,s.TotalExperience,s.GuideQuest.ExplorationEvent,s.GuideQuest.RewardReceipt?.EventId);
    private static string Notice(GuideAction a)=>a==GuideAction.Accept?AcceptNotice:a==GuideAction.Explore?ExploreNotice:SubmitNotice;
    private static string Button(GuideAction a)=>a==GuideAction.Accept?"确认接取（临时NEW任务）":a==GuideAction.Explore?"确认探索（临时NEW规则）":"确认交付（650经验）";
    private static GuideReply Reject(long id,string code)=>new(id,false,code,null,null);
    public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("reentrant_dispose");disposed=true;Retire();}}
}
