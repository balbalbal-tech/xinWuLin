using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed class RootMedicineSession
    {
        internal required MobileSelection Scope;
        internal required string Token;
        internal long StateSequence;
        internal readonly Dictionary<string,(string Hash,MobileRootMedicineReply Reply)> Requests=[];
        internal RootMedicinePermit? Permit;
        internal readonly Dictionary<long,RootMedicinePublishedView> Views=[];
        internal void CancelForDeath()
        {
            // Death does not replace the movement/Tumo session. Keep its publication
            // high-water mark: the client retains state/inventory across 171/172.
            // Drop cached authorizations too; completed operations still replay from
            // the persisted ledger, while an unconsumed original88 must fail closed.
            Permit=null;
            Requests.Clear();
            Views.Clear();
        }
    }
    private sealed record RootMedicinePermit(MobileRootMedicineRequest Request,MobileRootMedicineAuthorization Authorization,
        long Started,object Runtime,object Lease);
    private readonly Dictionary<long,RootMedicineSession> _mobileRootMedicineSessions=[];
    private void RetireRootMedicine(Peer peer)=>_mobileRootMedicineSessions.Remove(peer.Id);
    private void CancelRootMedicineForDeath(Peer peer)
    {
        if(_mobileRootMedicineSessions.TryGetValue(peer.Id,out var session))session.CancelForDeath();
    }
    private RootMedicineSession RootMedicineSessionFor(Peer peer)
    {
        var scope=peer.MobileWorld??throw new InvalidOperationException("root_medicine_scope");
        string token=TumoSessionFor(peer).Token;
        if(!_mobileRootMedicineSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope)||session.Token!=token)
            _mobileRootMedicineSessions[peer.Id]=session=new(){Scope=scope,Token=token};
        return session;
    }
    private bool RootMedicinePending(Peer peer)
    {
        if(!_mobileRootMedicineSessions.TryGetValue(peer.Id,out var session)||session.Permit is not{} permit)return false;
        if(!ReferenceEquals(peer.MobileWorld,session.Scope)||_time.GetElapsedTime(permit.Started,_time.GetTimestamp()).TotalMilliseconds is <0 or >=MobileRootMedicineContract.AuthorizationMilliseconds)
        {
            session.Permit=null;
            var rejected=RootMedicineReply(peer,permit.Request,"rejected",false,"root_medicine_authorization_expired");
            session.Requests[permit.Request.RequestId]=(permit.Authorization.RequestHash,rejected);
            if(!peer.IsClosing&&ReferenceEquals(peer.MobileWorld,session.Scope))Send(peer,MobileRootMedicineContract.Reply,rejected);
            return false;
        }
        return true;
    }
    private bool RootMedicineBusy(Peer peer,MobileSelection scope)=>(MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer))||RootMedicinePending(peer)||!AllBusinessSaved||!TumoIdle(scope)||
        TumoSessionFor(peer).Cast is not null||_store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault() is{Status:"pending"};
    private MobileSelection RequireRootMedicineOwner(Peer peer,MobileRootMedicineRequest request)
    {
        if(!peer.BladeRootMedicineAccepted||!MobileBladeRootCombatEnabled||!TumoOwner(peer,out var scope,true))
            throw new InvalidOperationException("root_medicine_owner");
        RequireRootMedicineExecution(peer,request);
        if(MobileRootMedicinePolicy.Find(_store.State,scope.Character)?.Version==2&&!RootMedicineV2(peer))throw new InvalidOperationException("root_medicine_v2_required");
        if(MobileRootMedicinePolicy.Find(_store.State,scope.Character)?.Version==3&&!RootMedicineV3(peer))throw new InvalidOperationException("root_medicine_v3_required");
        var player=_store.State.AdventurePlayers[scope.Character];
        if(!MobileRootMedicineContract.Scope(request.CharacterId,request.Generation,request.MovementSession,request.MapId)||
            request.CharacterId!=scope.Character||request.Generation!=player.CharacterGeneration||request.MapId!=scope.Map.MobileMapId||request.MovementSession!=TumoSessionFor(peer).Token)
            throw new InvalidOperationException("root_medicine_scope");
        return scope;
    }
    private static ItemInSlot RootMedicineWireItem(MobileRootMedicineItem item,uint character)=>new()
    {Slot=item.Slot,Item=new(){Guid=item.WireGuid,SerialNumber=item.SerialNumber,TypeId=item.DisplayTypeId,Count=item.Count,Owner=character,Creator=character,Status=0}};
    private MobileRootMedicineState RootMedicineView(Peer peer,string requestId="",string code="")
    {
        if(!peer.BladeRootMedicineAccepted||!TumoOwner(peer,out var scope,true))throw new InvalidOperationException("root_medicine_view_owner");
        var session=RootMedicineSessionFor(peer);var id=scope.Character;var player=_store.State.AdventurePlayers[id];
        var actor=_store.State.Gameplay.Actors[id];var resources=scope.Registry.CaptureMetric(scope.Runtime!).Resources;
        bool granted=MobileRootMedicinePolicy.Find(_store.State,id) is not null;
        // View is deliberately side-effect-free: expiry is checked before requests.
        bool busy=(MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer))||session.Permit is not null||!AllBusinessSaved||!TumoIdle(scope)||TumoSessionFor(peer).Cast is not null||
            _store.State.MobileTumoCasts![id].Casts.LastOrDefault() is{Status:"pending"};
        // One immutable offer descriptor supplies both displayed execution and NEW quantity-one capacity.
        ConfiguredMedicineDefinition? configuredOffer=null;
        var view=new MobileRootMedicineState{RequestId=requestId,CharacterId=id,Generation=player.CharacterGeneration,MovementSession=session.Token,MapId=checked((int)scope.Map.MobileMapId),
            PolicyId=RootMedicineV3(peer)?MobileRootMedicineV3Contract.PolicyId:RootMedicineV2(peer)?MobileRootMedicineV2Contract.PolicyId:MobileRootMedicineContract.PolicyId,PolicyVersion=peer.RootMedicineVersion,
            ExecutionDefinitions=RootMedicineV3(peer)&&MobileRootMedicinePolicy.Find(_store.State,id)?.Version==3?MobileRootMedicinePolicy.Definitions3(_store.State,id):RootMedicineV2(peer)?MobileMedicineDefinitionRegistry.Active():null,
            ExecutionPhase=RootMedicineV3(peer)?MobileRootMedicinePolicy.Find(_store.State,id)?.Version==3?"configured":"legacy":null,
            ExecutionOwnerVersion=RootMedicineV3(peer)?MobileRootMedicinePolicy.Find(_store.State,id)?.Version??0:0,
            ExecutionEpoch=RootMedicineV3(peer)?MobileRootMedicinePolicy.ConfiguredGrant(_store.State,id)?.RevisionAfter??0:0,
            ConfiguredGrant=RootMedicineV3(peer)?MobileRootMedicinePolicy.ConfiguredGrant(_store.State,id):null,
            ConfiguredUsed=RootMedicineV3(peer)&&MobileRootMedicinePolicy.Find(_store.State,id) is{} mo?MobileRootMedicinePolicy.ConfiguredUsed(mo):0,
            ConfiguredOffer=(configuredOffer=RootMedicineV3(peer)&&MobileRootMedicinePolicy.Find(_store.State,id)?.Version!=3?ConfiguredMedicineCatalog.Active():null)?.Execution,
            CanSupplyConfigured=RootMedicineV3(peer)&&granted&&MobileRootMedicinePolicy.Find(_store.State,id)?.Version!=3&&ConfiguredMedicineCatalog.Enabled&&!busy&&AllBusinessSaved&&resources.Hp>0&&player.Inventory.BagSlots.Contains(0)&&configuredOffer is not null&&ConfiguredMedicineSupplyCapacity.HasCapacity(player.Inventory.FreeCells,player.Inventory.CurrentWeight,player.Inventory.MaximumWeight,configuredOffer.Source.Weight)&&MobileRootWeaponExtensionPolicy.HasExtension(MobileTumoEquipmentPolicy.Find(_store.State,id)!),StateSequence=checked(++session.StateSequence),Revision=MobileRootMedicinePolicy.Revision(_store.State,id),PlayerRevision=player.Revision,PositionRevision=actor.Revision,
            Granted=granted,Saved=AllBusinessSaved,CanSupply=!granted&&!busy&&resources.Hp>0&&player.Inventory.BagSlots.Count(v=>v==0)>=4,Busy=busy,
            Hp=resources.Hp,MaxHp=resources.MaxHp,Mp=resources.Mp,MaxMp=resources.MaxMp,HpUsed=MobileRootMedicinePolicy.HpUsed(_store.State,id),
            MpUsed=MobileRootMedicinePolicy.MpUsed(_store.State,id),Code=code,Items=MobileRootMedicinePolicy.Items(_store.State,id)};
        RememberRootMedicineSupplyView(peer,scope,session,view);
        return view;
    }
    private MobileRootMedicineReply RootMedicineReply(Peer peer,MobileRootMedicineRequest request,string stage,bool accepted,string code="",
        MobileRootMedicineAuthorization? authorization=null,MobileRootMedicineGrantReceipt? grant=null,MobileRootMedicineUseReceipt? use=null,bool replay=false,ConfiguredMedicineGrantV3? configuredGrant=null)=>new()
    {
        PolicyId=RootMedicineV3(peer)?MobileRootMedicineV3Contract.PolicyId:RootMedicineV2(peer)?MobileRootMedicineV2Contract.PolicyId:MobileRootMedicineContract.PolicyId,PolicyVersion=peer.RootMedicineVersion,
        RequestId=request.RequestId,Action=request.Action,Stage=stage,CharacterId=request.CharacterId,Generation=request.Generation,
        MovementSession=request.MovementSession,MapId=request.MapId,Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,
        Authorization=authorization,Grant=grant,Use=use,ConfiguredGrant=configuredGrant,State=peer.MobileWorld is not null&&peer.BladeRootMedicineAccepted?RootMedicineView(peer,request.RequestId,code):null
    };
    private T CommitRootMedicine<T>(Peer peer,Func<OnlineState,T> stage,Action validate)
    {
        if(!AllBusinessSaved||!TumoOwner(peer,out var scope)||_mobileGrowthLease is not null)throw new InvalidOperationException("root_medicine_transaction_owner");
        var id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        var result=stage(next);BusinessStore.Validate(next);validate();
        _mobileGrowthLease=scope.PlayerConnection;_mobilePracticeTargetValidator=validate;
        try
        {
            CommitMobileManualGrowth(next,()=>
            {
                player.Revision=next.AdventurePlayers[id].Revision;player.Hp=next.AdventurePlayers[id].Hp;player.Inventory=next.AdventurePlayers[id].Inventory;
                actor.Revision=next.Gameplay.Actors[id].Revision;_store.State.MobileMetricRecords[id]=next.MobileMetricRecords[id];
            });
        }
        finally{_mobileGrowthLease=null;_mobilePracticeTargetValidator=null;}
        return result;
    }
    private void HandleRootMedicine(Peer peer,Packet packet,string requestId)
    {
        MobileRootMedicineRequest? request=null;RootMedicineSession? session=null;string hash="";MobileRootMedicineReply? reply=null;
        try
        {
            request=Read<MobileRootMedicineRequest>(packet);var scope=RequireRootMedicineOwner(peer,request);
            session=RootMedicineSessionFor(peer);_=RootMedicinePending(peer);
            if(request.Action=="state")
            {if(request.Item is not null)throw new InvalidOperationException("root_medicine_state_shape");Send(peer,MobileRootMedicineContract.State,RootMedicineView(peer,requestId));return;}
            if(request.Action is not("supply" or "use" or "configured-supply"))throw new InvalidOperationException("root_medicine_action");
            hash=MobileRootMedicineContract.RequestHashFor(request);
            if(session.Requests.TryGetValue(requestId,out var cached))
            {
                if(cached.Hash!=hash)throw new InvalidOperationException("root_medicine_request_conflict");
                Send(peer,MobileRootMedicineContract.Reply,cached.Reply with{WasReplay=true});return;
            }
            if(session.Requests.Count>=512)throw new InvalidOperationException("root_medicine_request_limit");
            var id=scope.Character;var player=_store.State.AdventurePlayers[id];string operation=MobileRootMedicineContract.OperationIdFor(request);
            var owner=MobileRootMedicinePolicy.Find(_store.State,id);
            if(request.Action=="configured-supply"&&owner?.ConfiguredV3?.Grant is{} configured&&configured.OperationId==operation)
            {
                if(configured.RequestHash!=hash)throw new InvalidOperationException("root_medicine_replay_conflict");
                reply=RootMedicineReply(peer,request,"completed",true,configuredGrant:configured,replay:true);
            }
            else if(owner is not null&&(request.Action=="supply"&&owner.Grant.OperationId==operation||request.Action=="use"&&MobileRootMedicinePolicy.AllUses(owner).Any(u=>u.OperationId==operation)))
            {
                var grant=request.Action=="supply"?owner.Grant:null;var used=request.Action=="use"?MobileRootMedicinePolicy.AllUses(owner).Single(u=>u.OperationId==operation):null;
                if((grant?.RequestHash??used?.RequestHash)!=hash)throw new InvalidOperationException("root_medicine_replay_conflict");
                reply=RootMedicineReply(peer,request,"completed",true,grant:grant,use:used,replay:true);
            }
            else
            {
                if(MobilePlayerIsDead(peer))throw new InvalidOperationException(MobileRootMedicineContract.DeadError);
                if(RootMedicineBusy(peer,scope))throw new InvalidOperationException(MobileRootMedicineContract.PendingError);
                var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;var metric=scope.Registry.CaptureMetric(runtime);
                void Validate()
                {
                    if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||
                        !scope.Registry.IsLive(runtime)||!ReferenceEquals(_mobileRootMedicineSessions.GetValueOrDefault(peer.Id),session)||session.Permit is not null||!TumoIdle(scope))
                        throw new InvalidOperationException("root_medicine_owner_changed");
                    var actual=scope.Registry.CaptureMetric(runtime);
                    if(actual.RootRevision!=metric.RootRevision||actual.Resources!=metric.Resources||actual.State.Position!=metric.State.Position)
                        throw new InvalidOperationException("root_medicine_metric_changed");
                }
                if(request.Action=="configured-supply")
                {
                    if(!RootMedicineV3(peer)||request.Item is not null||request.DefinitionSha256!=ConfiguredMedicineCatalog.Active().Execution.DefinitionSha256)throw new InvalidOperationException("configured_medicine_supply_definition");
                    long supplyRevision=RequireRootMedicineSupplyView(peer,scope,session,request);
                    var grant=CommitRootMedicine(peer,next=>MobileRootMedicinePolicy.StageConfiguredSupply(next,id,player.CharacterGeneration,operation,hash,Now,supplyRevision,request.ExpectedMedicineRevision,request.MovementSession,request.MapId,request.DefinitionSha256),Validate);
                    try{SendMobile(peer,MobileWorldCodec.EncodeInventoryCreate(new(1,RootMedicineWireItem(grant.Item,id))));}catch{EnterMobileGlobalRecovery();throw;}
                    reply=RootMedicineReply(peer,request,"completed",true,configuredGrant:grant);
                }
                else if(request.Action=="supply")
                {
                    if(owner is not null)throw new InvalidOperationException(MobileRootMedicineContract.SupplyError);
                    if(request.Item is not null||request.ExpectedMedicineRevision!=0)throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
                    long supplyRevision=RequireRootMedicineSupplyView(peer,scope,session,request);
                    var grant=CommitRootMedicine(peer,next=>MobileRootMedicinePolicy.StageSupply(next,id,player.CharacterGeneration,operation,hash,Now,
                        supplyRevision,request.MovementSession,request.MapId),Validate);
                    try{foreach(var item in grant.Items)SendMobile(peer,MobileWorldCodec.EncodeInventoryCreate(new(1,RootMedicineWireItem(item,id))));}
                    catch{EnterMobileGlobalRecovery();throw;}
                    reply=RootMedicineReply(peer,request,"completed",true,grant:grant);
                }
                else
                {
                    if(request.Item is not{} item||!(MobileRootMedicineContract.IsItemValid(item,id)||RootMedicineV3(peer)&&MobileRootMedicineV3Contract.DynamicItem(item,id))||request.ExpectedMedicineRevision!=MobileRootMedicinePolicy.Revision(_store.State,id)||
                        !MobileRootMedicinePolicy.Items(_store.State,id).Contains(item))throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
                    MobileMedicineExecution? execution=RootMedicineV3(peer)&&owner?.Version==3?MobileRootMedicinePolicy.Execution3(_store.State,id,item):RootMedicineV2(peer)?MobileMedicineDefinitionRegistry.For(item.SourceInstanceId):null;
                    bool life=execution is not null?execution.Effect=="life_percent":MobileRootMedicineContract.IsHp(item.SourceInstanceId);
                    if(life?metric.Resources.Hp>=metric.Resources.MaxHp:metric.Resources.Mp>=metric.Resources.MaxMp)throw new InvalidOperationException(MobileRootMedicineContract.FullError);
                    if(execution is not null&&execution.DefinitionSha256!=request.DefinitionSha256)throw new InvalidOperationException("root_medicine_execution_changed");
                    var authorization=new MobileRootMedicineAuthorization(operation,hash,request.ExpectedMedicineRevision,item,checked(Now+MobileRootMedicineContract.AuthorizationMilliseconds)){Execution=execution};
                    Validate();session.Permit=new(request,authorization,_time.GetTimestamp(),runtime,lease);
                    reply=RootMedicineReply(peer,request,"authorized",true,authorization:authorization);
                }
            }
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();
            if(request is not null&&!peer.IsClosing)reply=RootMedicineReply(peer,request,"rejected",false,error is IOException?"root_medicine_save_failed":error.Message);
        }
        if(reply is null||peer.IsClosing||ObserveUnpublishedRecovery())return;
        if(session is not null&&hash.Length>0&&session.Requests.Count<512&&!session.Requests.ContainsKey(requestId))session.Requests[requestId]=(hash,reply);
        Send(peer,MobileRootMedicineContract.Reply,reply);
    }
    private bool HandleRootMedicineUse(Peer peer,Packet packet)
    {
        RootMedicinePermit? permit=null;RootMedicineSession? session=null;MobileRootMedicineReply? reply=null;
        try
        {
            var wire=MobileWorldCodec.DecodeItemUse(new(packet.Opcode,packet.Payload));
            if(!peer.BladeRootMedicineAccepted||!RootMedicinePending(peer))throw new InvalidOperationException("root_medicine_authorization_required");
            session=RootMedicineSessionFor(peer);permit=session.Permit!;session.Permit=null; // consume before any possible commit or response
            var request=permit.Request;var scope=RequireRootMedicineOwner(peer,request);var item=permit.Authorization.Item;
            if(wire.Storage!=item.Storage||wire.Slot!=item.Slot||wire.Count!=1)throw new InvalidOperationException("root_medicine_original88_shape");
            if(!ReferenceEquals(scope.Runtime,permit.Runtime)||!ReferenceEquals(scope.PlayerConnection,permit.Lease))throw new InvalidOperationException("root_medicine_authorization_creation");
            if(MobilePlayerIsDead(peer))throw new InvalidOperationException(MobileRootMedicineContract.DeadError);
            if(RootMedicineBusy(peer,scope))throw new InvalidOperationException(MobileRootMedicineContract.PendingError);
            var runtime=scope.Runtime!;var lease=scope.PlayerConnection!;var metric=scope.Registry.CaptureMetric(runtime);
            var execution=permit.Authorization.Execution;
            if(RootMedicineV2(peer)?execution is null||execution.DefinitionSha256!=request.DefinitionSha256||(RootMedicineV3(peer)&&MobileRootMedicinePolicy.Find(_store.State,scope.Character)?.Version==3?MobileRootMedicinePolicy.Execution3(_store.State,scope.Character,item):MobileMedicineDefinitionRegistry.For(item.SourceInstanceId))!=execution:execution is not null)
                throw new InvalidOperationException("root_medicine_execution_changed");
            var planned=execution is not null?(execution.MechanismSignature is not null?MobileRootMedicineV3Contract.Apply(execution,metric.Resources.Hp,metric.Resources.Mp):MobileRootMedicineV2Contract.Apply(execution,metric.Resources.Hp,metric.Resources.Mp)):(metric.Resources.Hp,metric.Resources.Mp);
            bool hp=execution is not null?execution.Effect=="life_percent":MobileRootMedicineContract.IsHp(item.SourceInstanceId);Action validateRecovery,applyRecovery;
            if(hp)
            {
                var preparation=scope.Registry.PrepareRootMedicineHealthRecovery(runtime,metric.RootRevision,metric.Resources.Hp,metric.Resources.MaxHp,
                    execution is not null?planned.Item1:MobileRootMedicinePolicy.RestoreLife(metric.Resources.Hp,metric.Resources.MaxHp));
                validateRecovery=()=>scope.Registry.ValidateMetricHealthRecovery(preparation);applyRecovery=()=>scope.Registry.ApplyMetricHealthRecovery(preparation);
            }
            else
            {
                var preparation=scope.Registry.PrepareMetricManaRecovery(runtime,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp,
                    execution is not null?planned.Item2:MobileRootMedicinePolicy.RestoreMana(metric.Resources.Mp,metric.Resources.MaxMp));
                validateRecovery=()=>scope.Registry.ValidateMetricManaRecovery(preparation);applyRecovery=()=>scope.Registry.ApplyMetricManaRecovery(preparation);
            }
            void Validate()
            {
                validateRecovery();
                if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.PlayerConnection,lease)||lease.Retired||
                    !ReferenceEquals(_mobileRootMedicineSessions.GetValueOrDefault(peer.Id),session)||session.Permit is not null||!TumoIdle(scope))
                    throw new InvalidOperationException("root_medicine_use_owner_changed");
                var actual=scope.Registry.CaptureMetric(runtime);
                if(actual.Resources!=metric.Resources||actual.State.Position!=metric.State.Position)throw new InvalidOperationException("root_medicine_use_metric_changed");
            }
            var receipt=CommitRootMedicine(peer,next=>execution?.MechanismSignature is not null?MobileRootMedicinePolicy.StageUseV3(next,scope.Character,request.Generation,permit.Authorization.OperationId,
                permit.Authorization.RequestHash,Now,permit.Authorization.MedicineRevision,item,metric.Resources.Hp,metric.Resources.MaxHp,metric.Resources.Mp,metric.Resources.MaxMp,
                request.MovementSession,request.MapId,execution):execution is not null?MobileRootMedicinePolicy.StageUseV2(next,scope.Character,request.Generation,permit.Authorization.OperationId,
                permit.Authorization.RequestHash,Now,permit.Authorization.MedicineRevision,item,metric.Resources.Hp,metric.Resources.MaxHp,metric.Resources.Mp,metric.Resources.MaxMp,
                request.MovementSession,request.MapId,execution):MobileRootMedicinePolicy.StageUse(next,scope.Character,request.Generation,permit.Authorization.OperationId,
                permit.Authorization.RequestHash,Now,permit.Authorization.MedicineRevision,item,metric.Resources.Hp,metric.Resources.MaxHp,metric.Resources.Mp,metric.Resources.MaxMp,
                request.MovementSession,request.MapId),Validate);
            try
            {
                applyRecovery();
                if(receipt.ItemAfter is{} after)SendMobile(peer,MobileWorldCodec.EncodeInventoryCount(new(item.Storage,item.Slot,after.Count,1)));
                else SendMobile(peer,MobileWorldCodec.EncodeInventoryDelete(new(item.Storage,item.Slot)));
                if(hp)PublishMobileRetaliationHealth(peer,scope,receipt.HpAfter,receipt.MaxHp);else PublishMobilePracticeMana(peer,scope,receipt.MpAfter,receipt.MaxMp);
                SendMobile(peer,new(89,[]));
            }
            catch{EnterMobileGlobalRecovery();throw;}
            reply=RootMedicineReply(peer,request,"completed",true,use:receipt);
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);return true;}
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();
            if(permit is not null&&!peer.IsClosing)reply=RootMedicineReply(peer,permit.Request,"rejected",false,error is IOException?"root_medicine_save_failed":error.Message);
            else if(!peer.IsClosing)SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement(error.Message));
        }
        if(reply is not null&&session is not null&&permit is not null&&!peer.IsClosing&&!ObserveUnpublishedRecovery())
        {session.Requests[permit.Request.RequestId]=(permit.Authorization.RequestHash,reply);Send(peer,MobileRootMedicineContract.Reply,reply);}
        return true;
    }
}
