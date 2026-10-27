using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Authority;
using XinWuLin.NewQuest1201.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>NEW transport capabilities. The serialized host holds this fence through real aggregate CAS.</summary>
public sealed class NewConfiguredQuest1201Session:ITrustedAuthorityBoundary,IDisposable
{
    private readonly object gate=new();private readonly INewConfiguredQuestPersistence save;
    private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<NewConfiguredPopulationSnapshot> roster;
    private readonly NewConfiguredNpcSourceCatalog source;private readonly QuestAuthority authority;private readonly TimeProvider clock;
    private readonly AuthenticatedSession session;private readonly TransportHandle handle;
    private long highestRequest;private bool disposed;
    private sealed record Lease(long RequestId,string Action,string Token,long Timestamp,NewConfiguredQuest1201Scope Scope);
    private Lease? capability;private long deliveryRequest;
    public NewConfiguredQuest1201Session(INewConfiguredQuestPersistence save,Func<NewConfiguredWorldPosition> position,
        Func<NewConfiguredPopulationSnapshot> roster,NewConfiguredNpcSourceCatalog source,TimeProvider? clock=null)
    {
        this.save=save;this.position=position;this.roster=roster;this.source=source;this.clock=clock??TimeProvider.System;
        var s=save.QuestStore.Read();session=new(Guid.NewGuid().ToString("N"),s.CharacterId,s.Position.MapEpoch,true,true);
        handle=new(Guid.NewGuid().ToString("N"));authority=new(save.Policy,save.QuestStore,this,this.clock);
    }
    public NewConfiguredQuest1201Result Handle(ushort opcode,NewConfiguredQuest1201Request request)
    {
        lock(gate)
        {
            try
            {
                if(disposed||request is null||request.Version!=1||request.RequestId<=highestRequest||request.RequestId<=0)throw Bad("request_replay_or_version");
                highestRequest=request.RequestId;
                if(request.PolicySha256!=NewConfiguredQuest1201Protocol.PolicySha256||request.QuestId!=1201)throw Bad("only_pinned_1201");
                if(!NewConfiguredQuest1201Protocol.IsRequest(opcode))throw Bad("opcode");
                if(opcode==NewConfiguredQuest1201Protocol.Cancel)
                {
                    if(request.CancelThroughRequestId<=0||request.CancelThroughRequestId>=request.RequestId)throw Bad("cancel_scope");
                    if(capability?.RequestId<=request.CancelThroughRequestId)capability=null;
                    if(deliveryRequest>0&&deliveryRequest<=request.CancelThroughRequestId){authority.OnWorldInvalidated(session.SessionId,session.ConnectionGeneration);deliveryRequest=0;}
                    return Result(request,"Cancelled","",null);
                }
                var actionLease=opcode is NewConfiguredQuest1201Protocol.Execute or NewConfiguredQuest1201Protocol.BeginTalk?capability:null;
                if(opcode is NewConfiguredQuest1201Protocol.Execute or NewConfiguredQuest1201Protocol.BeginTalk)capability=null;
                var context=Context(request.EntityId);ValidateRequestTarget(request,context);
                if(opcode==NewConfiguredQuest1201Protocol.Inspect)
                {
                    if(request.ExpectedQuestRevision!=-1||request.ExpectedCheckpoint!=""||!EmptyExtras(request))throw Bad("inspect_shape");
                    Invalidate();return Snapshot(request,context,"Snapshot",null);
                }
                var current=save.QuestStore.Read();
                if(request.ExpectedQuestRevision!=current.Quest.Revision||request.ExpectedCheckpoint!=current.Quest.CheckpointSha256)throw Bad("stale_quest");
                AuthorityReply reply;
                if(opcode is NewConfiguredQuest1201Protocol.Execute or NewConfiguredQuest1201Protocol.BeginTalk)
                {
                    if(request.DeliveryId!=""||request.CompletionNonce!=""||request.CancelThroughRequestId!=0||request.PageIndex!=0)throw Bad("action_shape");
                    var issued=actionLease;capability=null; // A presented action attempt consumes its current one-use capability, even on failure.
                    if(issued is null||issued.Action!=request.Action||!SameToken(issued.Token,request.Capability)||issued.Scope!=Scope(current,context)||clock.GetElapsedTime(issued.Timestamp,clock.GetTimestamp()).TotalSeconds>=30)throw Bad("action_capability_invalid_or_expired");
                    if(opcode==NewConfiguredQuest1201Protocol.BeginTalk)
                    {
                        if(request.Action!="BeginTalk")throw Bad("client_talk_forbidden");
                        reply=authority.BeginTalk(handle,Fence(request));deliveryRequest=request.RequestId;
                    }
                    else
                    {
                        var action=request.Action switch{"Accept"=>QuestAction.Accept,"Submit"=>QuestAction.Submit,_=>throw Bad("client_talk_forbidden")};
                        reply=authority.ApplyIntent(handle,new(){Fence=Fence(request),Action=action,OperationId="host_"+Guid.NewGuid().ToString("N")});
                    }
                }
                else if(opcode==NewConfiguredQuest1201Protocol.Acknowledge)
                {
                    if(request.Action!=""||request.Capability!=""||request.CancelThroughRequestId!=0)throw Bad("ack_shape");
                    reply=authority.AcknowledgeLastPage(handle,new(){SchemaVersion=1,DeliveryId=request.DeliveryId,PageIndex=request.PageIndex,CompletionNonce=request.CompletionNonce}); // Keep deliveryRequest tombstone until explicit invalidation, including invalid-nonce failure.
                }
                else throw Bad("opcode");
                if(reply.Status==AuthorityStatus.PageIssued&&reply.Page is{ } page)
                {
                    var scope=Scope(current,context);
                    if(page.Scope.RequestId!=request.RequestId.ToString(System.Globalization.CultureInfo.InvariantCulture)||page.Scope.CharacterId!=scope.CharacterId||page.Scope.ConnectionGeneration!=scope.ConnectionGeneration||page.Scope.QuestCheckpoint!=scope.CheckpointSha256||page.Scope.MapId!=scope.ClientMapId||page.Scope.MapEpoch!=scope.MapEpoch||page.Scope.EntityGeneration!=scope.Generation||page.Scope.EntityId!=scope.EntityId||page.Scope.SpawnId!=scope.SourceSpawnId||page.Scope.PrototypeId!=scope.PrototypeId||page.Scope.SourceRecordSha256!=scope.SourceRecordSha256||page.Scope.QuestRevision!=scope.QuestRevision)throw Bad("authority_page_scope");
                    return Result(request,"PageIssued","",scope,null,new(page.DeliveryId,page.SourceGroupId,page.SourceDialogueId,page.PageIndex,page.PageCount,page.SourceText,page.SourceTextSha256,page.CompletionNonce,page.ExpiresAtUtc));
                }
                if(reply.Status is AuthorityStatus.Committed or AuthorityStatus.Replayed)
                {
                    if(reply.Commit?.PersistenceAcknowledged!=true)throw Bad("commit_not_acknowledged");
                    return Snapshot(request,Context(request.EntityId),reply.Status.ToString(),reply.Commit.RequestReceiptSha256);
                }
                capability=null;return Result(request,reply.Status.ToString(),reply.Denial+":"+reply.ModelFailure,null);
            }
            catch(InvalidOperationException e){return Result(request,"Rejected",e.Message,null);}
        }
    }
    private static bool EmptyExtras(NewConfiguredQuest1201Request r)=>r.Action==""&&r.Capability==""&&r.DeliveryId==""&&r.PageIndex==0&&r.CompletionNonce==""&&r.CancelThroughRequestId==0;
    private NewConfiguredQuest1201Result Snapshot(NewConfiguredQuest1201Request request,TrustedAuthorityContext context,string status,string? receiptHash)
    {
        var s=save.QuestStore.Read();var scope=Scope(s,context);string action="";
        if(s.Quest.Phase==QuestPhase.NotAccepted&&context.Npc==save.Policy.Publisher)action="Accept";
        else if(s.Quest.Phase==QuestPhase.Active&&context.Npc==save.Policy.Verifier)action="BeginTalk";
        else if(s.Quest.Phase==QuestPhase.Ready&&context.Npc==save.Policy.Verifier)action="Submit";
        NewConfiguredQuest1201Capability? wire=null;
        if(action!="")
        {
            var modelAction=action=="BeginTalk"?QuestAction.Talk:Enum.Parse<QuestAction>(action);
            var dry=QuestModel.Apply(save.Policy,s.Quest,new Request{SchemaVersion=1,QuestId=1201,Action=modelAction,OperationId="dry_"+Guid.NewGuid().ToString("N"),ExpectedRevision=s.Quest.Revision,MapId=context.Position.MapId,Epoch=context.Position.MapEpoch,Generation=context.EntityGeneration,EntityId=context.Npc.EntityId,SpawnId=context.Npc.SpawnId,PrototypeId=context.Npc.PrototypeId,SourceRecordSha256=context.Npc.SourceRecordSha256,ConditionIndex=modelAction==QuestAction.Talk?0:-1,DialogueGroupId=modelAction==QuestAction.Talk?1201200u:0},new(context.Position.MapId,context.Position.MapEpoch,context.EntityGeneration,context.Position.Point,context.Npc,s.Inventory));
            if(dry.Success){string token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();capability=new(request.RequestId,action,token,clock.GetTimestamp(),scope);wire=new(action,token,30);}
        }
        var last=s.Quest.Receipts.LastOrDefault(); // Current snapshot always pairs with its current receipt, never a historical replay receipt.
        NewConfiguredQuest1201Receipt? receipt=last is null?null:new(last.Request.Action.ToString(),s.Quest.Revision,s.Quest.CheckpointSha256,last.Sha256,last.ExperienceDelta,s.Quest.Experience,true);
        return Result(request,status,"",scope,new(s.Quest.Phase.ToString(),s.Quest.Phase is QuestPhase.Ready or QuestPhase.Completed?1:0,s.Quest.Experience,wire,receipt));
    }
    private TrustedAuthorityContext Context(long target)
    {
        if(disposed)throw Bad("session_closed");var p=position();var actors=roster();
        if(p.ClientMapId!=1||actors.MapEpoch!=p.MapEpoch)throw Bad("current_map_epoch");
        var state=actors.Entities.SingleOrDefault(e=>e.Entity.EntityId==target);
        if(state is null||!state.Alive||!state.Entity.IsNpc||state.Generation<1)throw Bad("actual_npc_required");
        var e=state.Entity;source.RequireEntity(e);
        var actual=new NpcIdentity(e.EntityId,e.SourceId,e.PrototypeId,(int)e.ClientMapId,e.SourceRecordSha256,new(e.X,e.Y,e.Z));
        if(actual!=save.Policy.Publisher&&actual!=save.Policy.Verifier)throw Bad("wrong_source_npc");
        double dx=p.X-e.X,dz=p.Z-e.Z;if(dx*dx+dz*dz>save.Policy.ContactRangeXZ*save.Policy.ContactRangeXZ)throw Bad("too_far_1_5_xz");
        return new(session,NewConfiguredQuest1201Save.Stored(p),state.Generation,actual);
    }
    private void ValidateRequestTarget(NewConfiguredQuest1201Request r,TrustedAuthorityContext c)
    {
        if(r.MapEpoch!=c.Position.MapEpoch||r.WorldRevision!=c.Position.Revision||r.ClientMapId!=c.Position.MapId||r.EntityId!=c.Npc.EntityId||r.SourceSpawnId!=c.Npc.SpawnId||r.PrototypeId!=c.Npc.PrototypeId||r.Generation!=c.EntityGeneration)throw Bad("stale_or_forged_scope");
        if(save.QuestStore.Read().Position!=c.Position)throw Bad("aggregate_world_fence");
    }
    public AuthorityReply WithCurrent(TransportHandle supplied,long targetEntityId,Func<TrustedAuthorityContext,AuthorityReply> body)
    {
        lock(gate)
        {
            if(disposed||supplied!=handle)return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);
            try{return body(Context(targetEntityId));}catch(InvalidOperationException){return AuthorityReply.Reject(AuthorityDenial.WorldFenceMismatch);}
        }
    }
    private NewConfiguredQuest1201Scope Scope(QuestStoreSnapshot s,TrustedAuthorityContext c)=>new(s.CharacterId,session.ConnectionGeneration,(uint)c.Position.MapId,c.Position.MapEpoch,c.Position.Revision,(uint)c.Npc.EntityId,c.Npc.SpawnId,c.Npc.PrototypeId,c.EntityGeneration,c.Npc.SourceRecordSha256,s.Quest.Revision,s.Quest.CheckpointSha256);
    private static IntentFence Fence(NewConfiguredQuest1201Request r)=>new(){RequestId=r.RequestId.ToString(System.Globalization.CultureInfo.InvariantCulture),SchemaVersion=1,PolicySha256=r.PolicySha256,QuestId=r.QuestId,ExpectedQuestRevision=r.ExpectedQuestRevision,ExpectedQuestCheckpoint=r.ExpectedCheckpoint,MapId=(int)r.ClientMapId,MapEpoch=r.MapEpoch,EntityGeneration=r.Generation,TargetEntityId=r.EntityId};
    private static NewConfiguredQuest1201Result Result(NewConfiguredQuest1201Request r,string status,string code,NewConfiguredQuest1201Scope? scope,NewConfiguredQuest1201Snapshot? snapshot=null,NewConfiguredQuest1201Page? page=null)=>new(1,r.RequestId,NewConfiguredQuest1201Protocol.Mode,NewConfiguredQuest1201Protocol.PolicySha256,1201,status,code,scope,snapshot,page);
    private static bool SameToken(string expected,string supplied)=>supplied is not null&&supplied.Length==expected.Length&&CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected),Encoding.ASCII.GetBytes(supplied));
    private static InvalidOperationException Bad(string code)=>new("quest1201_"+code);
    public void Invalidate(){lock(gate){capability=null;deliveryRequest=0;authority.OnWorldInvalidated(session.SessionId,session.ConnectionGeneration);}}
    public void Dispose(){lock(gate){Invalidate();disposed=true;authority.OnDisconnected(session.SessionId,session.ConnectionGeneration);}}
}
