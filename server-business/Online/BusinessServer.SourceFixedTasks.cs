using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
using StoryReply=Jianxia2.Shared.StarterStoryReply;
using StoryEffect=Jianxia2.Shared.StarterStoryEffect;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Read-only source preflight shared by direct Host construction and CLI.
    // A rejected task profile must not create a marker, lock or business snapshot.
    // Service construction retains its own checks after this bounded early read.
    internal static void ValidateSourceFixedTaskInputs(SourceWorldStartup startup,string? taskRoot,string? growthRoot,string? experienceRoot)
    {
        if(startup.FixedTaskContacts is null)return;
        if(taskRoot!=startup.FixedTaskResourceRoot||growthRoot is null||experienceRoot is null||
            !Path.IsPathFullyQualified(taskRoot!)||!Path.IsPathFullyQualified(growthRoot)||!Path.IsPathFullyQualified(experienceRoot))
            throw new InvalidDataException("fixed_task_host_sources");
        if(StarterStoryMobileV2Catalog.Load(taskRoot!,2).Identity!=startup.FixedTaskCatalog?.Identity)
            throw new InvalidDataException("fixed_task_host_sources");
        _=Jianxia2.BusinessScripts.VerifiedPlayerGrowthEntry.Read(growthRoot);
        var experience=Jianxia2.BusinessHost.WantedCombat.Experience.OrdinaryExperienceCatalog.Load(experienceRoot);
        for(int level=2;level<=global::Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.MaximumLevel;level++)
            if(experience.Threshold(level)!=global::Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.Costs[level]||
                experience.Potential(level)!=global::Jianxia2.BusinessHost.OrdinaryGrowth.OrdinaryGrowthPolicy.Potential(level))
                throw new InvalidDataException("ordinary_growth_source_rows");
    }
    // Explicit task-only offline test entry. No listener/timer, identities or targets
    // are fabricated. Shares the same one-attempt lifecycle as the text-only entry.
    internal void InitializeSourceFixedTaskCoreForOfflineTransportTest()
    {
        lock(_gate)
        {
            if(_singleMapStartup is not null||!_initializationComplete||_started||_disposed||_stop.IsCancellationRequested||_peers.Count!=0||_offlineMobileCoreAttempted||
                _mobileCore is null||!UsesSharedFixedProfile||_mobileOptions is not{MobileMapId:25,TaskFlowVersion:MobileTaskFlowContract.Version,EnableSourceMovementBuffer:false,EnableStarter261:true,EnableManualLevelUp:true}||
                _sourceWorldStartup?.FixedTaskContacts is null||_sourceWorldStartup.RuntimeMapBinding.SourceGsMapId!=100||_sourceWorldStartup.RuntimeMapBinding.MobileMapId!=25||
                _starterStory is null||_mobileTaskFlowV2Catalog is null||_mobileTaskFlowV2Catalog.Identity!=_sourceWorldStartup.FixedTaskCatalog?.Identity)
                throw new InvalidOperationException("fixed_task_offline_core_scope");
            _offlineMobileCoreAttempted=true;
            try{_mobileCore.Init();_offlineMobileCoreInitialized=true;}
            catch{_initializationComplete=false;_stop.Cancel();throw;}
        }
    }
    private sealed record FixedTaskLive(MobilePlayerSenderLease Lease,MobileSelection Selection,SourceFixedReceipt Receipt,
        object Creation,object Root,SourceFixedTaskTarget Target,SourceFixedTaskContactCapability Role,MetricPoint Position,long ActorRevision);
    private sealed record FixedTaskMenu(string Token,string InventoryToken,long Revision,long MetricRevision,string SemanticFingerprint,long Started,long Expires,FixedTaskLive Live);
    private sealed partial class Peer
    {
        internal SourceFixedTaskAdapterCapability? FixedTaskAdapter;
        internal FixedTaskMenu? FixedTaskMenu,FixedTaskState;
    }
    private SourceFixedTaskAdapterIdentity? FixedTaskIdentity=>_sourceWorldStartup is{FixedTaskContacts:{} contacts,FixedTaskCatalog:{} tasks,FixedPublicContract:{} fixedContract} startup?
        new(1,SourceFixedTaskContactCatalog.Profile,contacts.Identity,tasks.Identity,startup.Identity,fixedContract.Identity):null;
    private SourceFixedTaskAdapterCapability? FixedTaskCapability=>FixedTaskIdentity is{} identity?
        new(identity,Array.AsReadOnly(_sourceWorldStartup!.FixedTaskContacts!.Capabilities.Select(c=>new SourceFixedTaskContact(c.NpcKey,c.Name,c.OriginIdentitySha256,c.TypedPlanIdentitySha256,c.TemplateIdentitySha256,c.ScriptRawHex,c.SourceMapId,c.AcceptTasks,c.FinishTasks)).ToArray())):null;
    private bool PreflightFixedTaskAdapter(SourceFixedTaskAdapterIdentity? requested,int taskVersion,out SourceFixedTaskAdapterCapability? accepted)
    {
        accepted=null;
        if(requested is null)return FixedTaskIdentity is null||taskVersion==0;
        if(taskVersion!=MobileTaskFlowContract.Version||requested!=FixedTaskIdentity)return false;
        accepted=FixedTaskCapability;return accepted is not null;
    }
    private FixedTaskLive ResolveSourceFixedTask(Peer peer,SourceFixedTaskTarget target)
    {
        if(!Monitor.IsEntered(_gate)||peer.FixedTaskAdapter is not{} negotiated||negotiated.Identity!=FixedTaskIdentity||target.Identity!=negotiated.Identity||
            !HasMobileTaskFlow(peer)||peer.IsClosing||!MobileAuthority(peer)||_sourceWorldPopulation is not{} population||
            peer.MobileWorld is not{Ready:true,SpeedReady:true,Runtime:{} runtime,PlayerConnection:{} lease,SourceRoster:{Committed:true}} scope||
            !SourceScopeCurrent(peer,scope,scope.SourceRoster.Scope)||!TryValidateMobilePlayerSender(lease,out var sender)||!ReferenceEquals(sender,peer)||
            !scope.Registry.IsLive(runtime)||peer.SourceFixedAccepted!=population.Startup.FixedPublicContract?.Identity||
            target.WorldEpoch!=population.WorldEpoch||target.SelectionEpoch!=peer.WholeSelectionEpoch||target.InstanceRaw!=scope.Instance.Raw||target.SourceMapId!=100)
            throw new InvalidOperationException("fixed_task_scope");
        var guid=new ObjGuid(target.RuntimeGuidRaw);
        if(guid.TypeId!=10)throw new InvalidOperationException("fixed_task_target_type");
        var entry=_mobileOrdinaryMaps?.FindSource(guid.Uid)??throw new InvalidOperationException("fixed_task_target_missing");
        var catalog=_sourceWorldStartup!.FixedTaskContacts!;
        if(!ReferenceEquals(population.Startup.FixedTaskContacts,catalog))throw new InvalidOperationException("fixed_task_catalog_owner");
        var receipt=population.FindFixed(entry)??throw new InvalidOperationException("fixed_task_membership");
        if(!ReferenceEquals(receipt.Admission,entry.Creature.SourceFixed))throw new InvalidOperationException("fixed_task_admission_owner");
        population.RequireFixedInteractionMembership(entry,receipt);
        var admission=receipt.Admission;var role=catalog.RequireExactAdmission(admission);
        var state=entry.Creature.Capture();var root=entry.Creature.InspectFixedRuntime();var loc=root.PrivateShimLocation;
        if(role.NpcKey!=target.NpcKey||role.OriginIdentitySha256!=target.OriginIdentitySha256||role.TypedPlanIdentitySha256!=target.TypedPlanIdentitySha256||
            role.TemplateIdentitySha256!=target.TemplateIdentitySha256||receipt.Generation!=target.RootGeneration||entry.Creature.SourceGeneration!=target.RootGeneration||
            receipt.Instance!=scope.Instance||receipt.WorldEpoch!=target.WorldEpoch||!ReferenceEquals(receipt.Root,root.RootLifetime)||
            !ReferenceEquals(receipt.Fifo,root.FifoLifetime)||!ReferenceEquals(receipt.Creation,entry.CreationIdentity)||!ReferenceEquals(state.CreationIdentity,entry.CreationIdentity)||
            !ReferenceEquals(receipt.WorldOwner,entry.LoadedWorld)||entry.LoadedWorld is not{IsRetired:false} world||!ReferenceEquals(entry.PlayerRegistry,scope.Registry)||
            !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(guid.Uid,entry.CreationIdentity)||!root.PoolResolvesSame||!root.SameFifo||!root.AttributeOwnerIsSelf||
            root.PoolIndex!=receipt.PoolIndex||root.RuntimeUid!=guid.Uid||state.Guid!=guid||state.Instance!=scope.Instance||!state.Live||state.IsDead||root.Hp<=0||state.Move.IsMoving||
            checked(loc.BaseX+(loc.OffsetX>>10))!=admission.Plan.Native.X||checked(loc.BaseY+(loc.OffsetY>>10))!=admission.Plan.Native.Y||loc.Direction!=0||
            world.Descriptor.MapId!=100||!world.Navigation.Contains(new(admission.Display.X,admission.Display.Z)))throw new InvalidOperationException("fixed_task_target_changed");
        var player=scope.Registry.CaptureMetric(runtime);var queue=scope.Registry.InspectMetricQueue(runtime);
        double dx=player.State.Position.X-state.Position.X,dz=player.State.Position.Z-state.Position.Z;
        if(player.Resources.Hp<=0||player.State.Moving||queue.PendingCount!=0||queue.RouteToken is not null||!scope.Registry.IsMetricSpatialTransferReady(runtime)||
            !double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>4)throw new InvalidOperationException("fixed_task_contact_required");
        return new(lease,scope,receipt,entry.CreationIdentity,root.RootLifetime,target,role,player.State.Position,_store.State.Gameplay.Actors[lease.Character].Revision);
    }
    private static bool SameFixedTaskLive(FixedTaskLive a,FixedTaskLive b)=>a.Target==b.Target&&ReferenceEquals(a.Lease,b.Lease)&&
        ReferenceEquals(a.Selection,b.Selection)&&ReferenceEquals(a.Receipt,b.Receipt)&&ReferenceEquals(a.Creation,b.Creation)&&ReferenceEquals(a.Root,b.Root)&&a.Position==b.Position&&a.ActorRevision==b.ActorRevision;
    private string FixedTaskSemanticFingerprint(StarterStoryCaller caller)
    {
        // Snapshot the complete player, actor and character business state. Only
        // the separately accounted metric bookkeeping revision is excluded.
        var p=_store.State.AdventurePlayers[caller.CharacterId];
        var player=JsonSerializer.SerializeToNode(p,BusinessStore.Json)!.AsObject();
        if(!player.Remove(nameof(p.Revision)))throw new InvalidOperationException("fixed_task_revision_snapshot");
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{
            Player=player,Actor=_store.State.Gameplay.Actors[caller.CharacterId],Character=_store.State.Characters[caller.CharacterId]
        },BusinessStore.Json))).ToLowerInvariant();
    }
    private bool CurrentFixedTaskMenu(Peer peer,StarterStoryCaller caller,FixedTaskMenu held,FixedTaskLive live)
    {
        double age=_time.GetElapsedTime(held.Started,_time.GetTimestamp()).TotalSeconds;
        long revision=_store.State.AdventurePlayers[caller.CharacterId].Revision,metric=_store.State.MobileMetricRecords[caller.CharacterId].Revision;
        return SameFixedTaskLive(held.Live,live)&&double.IsFinite(age)&&age>=0&&age<StarterMenuLifetimeSeconds&&
            revision>=held.Revision&&metric>=held.MetricRevision&&revision-held.Revision==metric-held.MetricRevision&&
            held.SemanticFingerprint==FixedTaskSemanticFingerprint(caller)&&MobileStarter261Admission(caller) is null;
    }
    private FixedTaskMenu NewFixedTaskMenu(StarterStoryCaller caller,FixedTaskLive live)=>new(
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
        _store.State.AdventurePlayers[caller.CharacterId].Revision,_store.State.MobileMetricRecords[caller.CharacterId].Revision,FixedTaskSemanticFingerprint(caller),_time.GetTimestamp(),checked(Now+StarterMenuLifetimeSeconds*1000),live);
    private StarterStoryFixedContactProof NewFixedTaskProof(Peer peer,StarterStoryCaller caller,FixedTaskLive live,long revision,
        StarterStoryFixedContactProof.Purpose purpose,int task)
    {
        string semantics=FixedTaskSemanticFingerprint(caller);
        return new(caller,_mobileTaskFlowV2Catalog!.Identity,live.Role.NpcKey,revision,purpose,task,()=>
        {
            try{return Monitor.IsEntered(_gate)&&MobileStarter261Admission(caller) is null&&
                _store.State.AdventurePlayers[caller.CharacterId].Revision==revision&&semantics==FixedTaskSemanticFingerprint(caller)&&
                SameFixedTaskLive(live,ResolveSourceFixedTask(peer,live.Target));}
            catch(InvalidOperationException){return false;}
        });
    }
    private void SendSourceFixedTask(Peer peer,ushort opcode,string id,bool accepted,string code,StarterStoryCaller? caller,
        SourceFixedTaskTarget? target,bool saved=true,IReadOnlyList<StoryEffect>? effects=null,bool replay=false)
    {
        StarterStoryView? view=null;StarterStoryMenu? menu=null;StarterStoryInventoryContext? inventory=null;
        if(caller is not null&&target is not null)
        {
            try
            {
                var live=ResolveSourceFixedTask(peer,target);long revision=_store.State.AdventurePlayers[caller.CharacterId].Revision;
                // A fresh VIEW proof after any mutation; never reuse the consumed mutation proof.
                view=_starterStory!.ViewFixedContact(caller,live.Role.NpcKey,revision,NewFixedTaskProof(peer,caller,live,revision,StarterStoryFixedContactProof.Purpose.View,0));
                if(view is not null&&peer.FixedTaskMenu is{} held&&CurrentFixedTaskMenu(peer,caller,held,live))
                {
                    menu=SourceFixedTaskAdapterContract.CreateMenu(held.Token,caller.CharacterId,caller.Generation,held.Revision,held.Expires,
                        view.Tasks.Where(t=>t.TaskId is>=261 and<=263&&(t.FromNpcKey==live.Role.NpcKey||t.ToNpcKey==live.Role.NpcKey)).Select(ProjectStarterTask).ToArray(),target,peer.FixedTaskAdapter!);
                    inventory=new(held.InventoryToken,caller.CharacterId,caller.Generation,held.Revision,held.Expires){Target=target};
                }
            }
            catch(InvalidOperationException){peer.FixedTaskMenu=null;peer.FixedTaskState=null;accepted=false;code="fixed_task_contact_stale";}
        }
        var projected=view is null?null:ProjectStarterState(view);
        if(projected is not null)projected=projected with{Tasks=projected.Tasks.Where(t=>t.TaskId is>=261 and<=263).ToArray()};
        Send(peer,StarterStoryOp.Reply,new StoryReply{RequestId=id,RequestOpcode=opcode,Enabled=true,TaskFlowVersion=MobileTaskFlowContract.Version,
            TaskFlowCatalogIdentity=_mobileTaskFlowV2Catalog!.Identity,SwitchPolicy=MobileTaskFlowContract.Policy,Accepted=accepted,Code=code,Saved=saved&&AllBusinessSaved,
            Target=target,WasReplay=replay,State=projected,Menu=menu,InventoryContext=inventory,Effects=effects??[]});
    }
    private void HandleSourceFixedTask(Peer peer,Packet packet,string id)
    {
        var caller=StarterCaller(peer);SourceFixedTaskTarget? target=null;
        try
        {
            bool equipment=packet.Opcode is StarterStoryOp.Equip or StarterStoryOp.Unequip;
            var r=equipment?null:Read<MobileTaskFlowRequest>(packet);var e=equipment?Read<MobileTaskEquipmentRequest>(packet):null;
            target=r?.Target??e?.Target;
            if(caller is null||target is null||MobileStarter261Admission(caller) is not null||
                (r?.TaskFlowVersion??e!.TaskFlowVersion)!=MobileTaskFlowContract.Version||(r?.CatalogIdentity??e!.CatalogIdentity)!=_mobileTaskFlowV2Catalog!.Identity||
                (r?.NpcKey??e!.NpcKey)!=target.NpcKey)throw new InvalidOperationException("fixed_task_request");
            if(equipment)SourceFixedTaskAdapterContract.ValidateEquipmentRequest(e!,peer.FixedTaskAdapter!);else SourceFixedTaskAdapterContract.ValidateRequest(r!,peer.FixedTaskAdapter!);
            var live=ResolveSourceFixedTask(peer,target);
            if(packet.Opcode==StarterStoryOp.StateRequest){peer.FixedTaskMenu=null;peer.FixedTaskState=NewFixedTaskMenu(caller,live);SendSourceFixedTask(peer,packet.Opcode,id,true,"",caller,target);return;}
            if(packet.Opcode==StarterStoryOp.Open)
            {
                var state=peer.FixedTaskState;peer.FixedTaskState=null;peer.FixedTaskMenu=null;
                if(state is null||r!.ExpectedRevision!=state.Revision||!CurrentFixedTaskMenu(peer,caller,state,live))throw new InvalidOperationException("fixed_task_revision_stale");
                peer.FixedTaskMenu=NewFixedTaskMenu(caller,live);SendSourceFixedTask(peer,packet.Opcode,id,true,"",caller,target);return;
            }
            var menu=peer.FixedTaskMenu;
            // Every attempted action consumes the menu. No cached proof or reusable capability.
            peer.FixedTaskMenu=null;peer.FixedTaskState=null;
            if(menu is null||!CurrentFixedTaskMenu(peer,caller,menu,live)||(r?.Session??e!.MenuSession)!=menu.Token||
                packet.Opcode!=StarterStoryOp.Close&&(r?.ExpectedRevision??e!.ExpectedRevision)!=menu.Revision)throw new InvalidOperationException("fixed_task_menu_stale");
            if(packet.Opcode==StarterStoryOp.Close){SendSourceFixedTask(peer,packet.Opcode,id,true,"",caller,target);return;}
            long currentRevision=_store.State.AdventurePlayers[caller.CharacterId].Revision;
            Jianxia2.BusinessHost.StarterStory.StarterStoryReply result;
            if(equipment)
            {
                if(e!.Session!=menu.InventoryToken||!_mobileTaskFlowV2Catalog!.EquipmentEnabled)throw new InvalidOperationException("fixed_task_inventory_stale");
                var equipmentProof=NewFixedTaskProof(peer,caller,live,currentRevision,packet.Opcode==StarterStoryOp.Equip?StarterStoryFixedContactProof.Purpose.Equip:StarterStoryFixedContactProof.Purpose.Unequip,0);
                result=ExecuteMobileTaskFlow(peer,()=>_starterStory!.EquipFixedContact(caller,e.InstanceId,e.ItemGeneration,packet.Opcode==StarterStoryOp.Equip,currentRevision,id,equipmentProof));
            }
            else
            {
                bool finish=packet.Opcode==StarterStoryOp.Finish;
                if(packet.Opcode is not(StarterStoryOp.Accept or StarterStoryOp.Finish)||!(finish?live.Role.FinishTasks:live.Role.AcceptTasks).Contains(r!.TaskId))throw new InvalidOperationException("fixed_task_role");
                var proof=NewFixedTaskProof(peer,caller,live,currentRevision,finish?StarterStoryFixedContactProof.Purpose.Finish:StarterStoryFixedContactProof.Purpose.Accept,r.TaskId);
                result=ExecuteMobileTaskFlow(peer,()=>_starterStory!.ExecuteFixedContact(caller,live.Role.NpcKey,r.TaskId,currentRevision,finish,proof));
            }
            if(result.Accepted&&result.Saved&&AllBusinessSaved)peer.FixedTaskMenu=NewFixedTaskMenu(caller,ResolveSourceFixedTask(peer,target));
            SendSourceFixedTask(peer,packet.Opcode,id,result.Accepted,result.Code,caller,target,result.Saved,result.Effects.Select(x=>new StoryEffect(x.Kind,x.SourceId,x.Before,x.After,x.Detail)).ToArray());
        }
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
        {peer.FixedTaskMenu=null;peer.FixedTaskState=null;SendSourceFixedTask(peer,packet.Opcode,id,false,error.Message,caller,target);}
    }
    private bool ReplaySourceFixedTask(Peer peer,Cached cached)
    {
        if(cached.Op is not(StarterStoryOp.StateRequest or StarterStoryOp.Open or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close or StarterStoryOp.Equip or StarterStoryOp.Unequip))return false;
        peer.FixedTaskMenu=null;peer.FixedTaskState=null;
        foreach(var frame in cached.Frames)
        {
            if(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))!=StarterStoryOp.Reply)continue;
            var old=WireJson.Decode<StoryReply>(frame.AsSpan(4));
            SendSourceFixedTask(peer,cached.Op,old.RequestId,false,"fixed_task_replay_reopen_required",StarterCaller(peer),old.Target,replay:true);
        }
        return true;
    }
}
