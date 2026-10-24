using System.Buffers.Binary;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.Shared.Packet;
using StoryReply=Jianxia2.Shared.StarterStoryReply;
using StoryEffect=Jianxia2.Shared.StarterStoryEffect;
using SourceReply=Jianxia2.BusinessHost.StarterStory.StarterStoryReply;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly StarterStoryMobileV2Catalog? _mobileTaskFlowV2Catalog;
    private sealed record TaskFlowAuthenticationDecision(int Version,string? Identity,MobileTaskFlowExperienceDomain? ExperienceDomain,IReadOnlyList<MobileTaskNpcRole>? NpcRoles,string? ItemPolicy,IReadOnlyList<SourceItemGrantCapability>? ItemCapabilities,IReadOnlyList<SourceItemTaskGrantBinding>? ItemBindings,bool EquipmentEnabled,IReadOnlyList<MobileTaskCashCapability>? CashCapabilities);
    private sealed partial class Peer
    {
        internal IReadOnlyList<MobileTaskNpcRole>? TaskFlowNpcRoles;
        internal string? TaskItemPolicyIdentity;
        internal IReadOnlyList<SourceItemGrantCapability>? TaskItemCapabilities;
        internal IReadOnlyList<SourceItemTaskGrantBinding>? TaskItemBindings;
        internal bool TaskEquipmentEnabled;
        internal IReadOnlyList<MobileTaskCashCapability>? TaskCashCapabilities;
        internal int TaskFlowVersionAccepted;
        internal string? TaskFlowCatalogIdentity;
        internal MobileTaskFlowExperienceDomain? TaskFlowExperienceDomain;
    }
    internal static void ValidateMobileTaskFlowOptions(MobileBootstrapOptions? mobile,bool hasStarterSource,bool hasOtherTaskSources)
    {
        int version=mobile?.TaskFlowVersion??0;
        if(mobile?.TaskExperienceRulesVersion is not(null or 1 or 2)||version==0&&mobile?.TaskExperienceRulesVersion==2)throw new InvalidDataException("mobile_task_experience_rules_options");
        if(version==0)return;
        if(version!=MobileTaskFlowContract.Version||mobile?.EnableStarter261!=true||
            mobile.EnableManualLevelUp!=true||!hasStarterSource||hasOtherTaskSources)
            throw new InvalidDataException("mobile_task_v3_options_unsupported");
        if(mobile.EnableCombatPractice||mobile.EnableCombatBasicAttack||mobile.EnableCombatMedicine||mobile.EnableCombatHpMedicine||
           mobile.EnableWeaponSupply||mobile.EnableWeaponInstance||mobile.EnableEquipmentCombat||mobile.EnableTumoDemo||mobile.EnableBladeActionDemo||
           mobile.EnableBladeRootCombat||mobile.EnableBladeRootField||mobile.EnableBladeRootEndurance)
            throw new InvalidDataException("mobile_task_v3_profile_combination_unsupported");
    }
    private static StarterStoryMobileV2Catalog? PrepareMobileTaskFlow(BusinessServerOptions options)
    {
        ValidateMobileTaskFlowOptions(options.MobileBootstrap,options.StarterStoryRoot is not null,
            options.CityTourRoot is not null||options.StarterTrainingRoot is not null||options.StarterTownRoot is not null||options.NoviceHuntingRoot is not null);
        if(options.MobileBootstrap?.TaskFlowVersion is null or 0)return null;
        return StarterStoryMobileV2Catalog.Load(options.StarterStoryRoot!,options.MobileBootstrap.TaskExperienceRulesVersion);
    }
    // Pure negotiation: root commits this decision only after all feature checks.
    private bool PreflightMobileTaskFlow(int version,bool starter,bool manual,out TaskFlowAuthenticationDecision decision,out string error)
    {
        decision=new(0,null,null,null,null,null,null,false,null);error="mobile_task_flow_version_mismatch";
        if(_mobileTaskFlowV2Catalog is null){if(version!=0)return false;error="";return true;}
        if(_sourceWorldStartup?.FixedTaskContacts is not null&&version==0&&!starter&&!manual){error="";return true;}
        if(version!=MobileTaskFlowContract.Version||!starter||!manual)return false;
        decision=new(version,_mobileTaskFlowV2Catalog.Identity,_mobileTaskFlowV2Catalog.ExperienceDomain,_sourceWorldStartup?.FixedTaskContacts is not null?null:Array.AsReadOnly(_mobileTaskFlowV2Catalog.MobileNpcRoles.Select(x=>new MobileTaskNpcRole(x.Key,x.Name,x.SourceSpawnId,checked((uint)x.EntryId),x.ModelId,x.MapId)).ToArray()),_mobileTaskFlowV2Catalog.SourceItems.Identity,_mobileTaskFlowV2Catalog.ItemCapabilities,_mobileTaskFlowV2Catalog.ItemBindings,_mobileTaskFlowV2Catalog.EquipmentEnabled,_mobileTaskFlowV2Catalog.CashCapabilities);error="";return true;
    }
    private static void CommitMobileTaskFlowDecision(Peer peer,TaskFlowAuthenticationDecision decision)
    {peer.TaskFlowVersionAccepted=decision.Version;peer.TaskFlowCatalogIdentity=decision.Identity;peer.TaskFlowExperienceDomain=decision.ExperienceDomain;peer.TaskFlowNpcRoles=decision.NpcRoles;peer.TaskItemPolicyIdentity=decision.ItemPolicy;peer.TaskItemCapabilities=decision.ItemCapabilities;peer.TaskItemBindings=decision.ItemBindings;peer.TaskEquipmentEnabled=decision.EquipmentEnabled;peer.TaskCashCapabilities=decision.CashCapabilities;}
    private bool HasMobileTaskFlow(Peer p)=>p.TaskFlowVersionAccepted==MobileTaskFlowContract.Version&&
        _mobileTaskFlowV2Catalog is not null&&p.TaskFlowCatalogIdentity==_mobileTaskFlowV2Catalog.Identity;
    private StarterStoryMenu? CurrentMobileTaskFlowMenu(Peer peer,StarterStoryCaller caller)
    {
        if(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu))return null;
        if(!ValidateMobileStarter261Menu(peer,menu)){_mobileStarter261Menus.Remove(peer.Id);return null;}
        var view=_starterStory!.View(caller,menu.Proof.NpcKey);var npc=_starterStory.NpcBindings.Single(n=>n.Key==menu.Proof.NpcKey);
        return view is null?null:new(menu.Token,caller.CharacterId,caller.Generation,menu.IssuedRevision,
            npc.Key,npc.Name,npc.UnitySpawnId,npc.UnityEntryId,menu.Expires,view.Tasks.Where(t=>t.FromNpcKey==npc.Key||t.ToNpcKey==npc.Key).Select(ProjectStarterTask).ToArray());
    }
    private void SendMobileTaskFlow(Peer peer,ushort opcode,string id,bool accepted,string code,StarterStoryCaller? caller,
        bool saved=true,IReadOnlyList<StoryEffect>? effects=null,bool replay=false)
    {
        var view=caller is null?null:_starterStory?.View(caller);
        Send(peer,StarterStoryOp.Reply,new StoryReply{RequestId=id,RequestOpcode=opcode,Enabled=true,
            TaskFlowVersion=MobileTaskFlowContract.Version,TaskFlowCatalogIdentity=_mobileTaskFlowV2Catalog!.Identity,
            SwitchPolicy=MobileTaskFlowContract.Policy,Accepted=accepted,Code=code,Saved=saved&&AllBusinessSaved,
            InventoryContext=caller is not null&&view is not null&&_mobileTaskFlowV2Catalog.EquipmentEnabled?CurrentMobileTaskInventory(peer,caller):null,WasReplay=replay,State=view is null?null:ProjectStarterState(view),Menu=caller is null?null:CurrentMobileTaskFlowMenu(peer,caller),Effects=effects??[]});
    }
    private void HandleMobileTaskFlowV2(Peer peer,Packet packet,string id)
    {
        if(_sourceWorldStartup?.FixedTaskContacts is not null){HandleSourceFixedTask(peer,packet,id);return;}
        if(packet.Opcode is StarterStoryOp.Equip or StarterStoryOp.Unequip){if(Read<MobileTaskEquipmentRequest>(packet).Target is not null){SendMobileTaskFlow(peer,packet.Opcode,id,false,"fixed_task_not_negotiated",null);return;}HandleMobileTaskEquipment(peer,packet,id);return;}
        var request=Read<MobileTaskFlowRequest>(packet);var caller=StarterCaller(peer);
        if(request.Target is not null){SendMobileTaskFlow(peer,packet.Opcode,id,false,"fixed_task_not_negotiated",null);return;}
        string? code=!HasMobileTaskFlow(peer)||request.TaskFlowVersion!=MobileTaskFlowContract.Version||
            request.CatalogIdentity!=_mobileTaskFlowV2Catalog!.Identity?"mobile_task_flow_version_mismatch":
            caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        if(code is not null){SendMobileTaskFlow(peer,packet.Opcode,id,false,code,null);return;}
        if(packet.Opcode==StarterStoryOp.StateRequest){IssueMobileStarter261StateReceipt(peer,caller!,request.NpcKey);SendMobileTaskFlow(peer,packet.Opcode,id,true,"",caller);return;}
        if(packet.Opcode==StarterStoryOp.Close){_mobileStarter261StateReceipts.Remove(peer.Id);
            bool ok=_mobileStarter261Menus.TryGetValue(peer.Id,out var held)&&held.Token==request.Session;
            if(ok)_mobileStarter261Menus.Remove(peer.Id);SendMobileTaskFlow(peer,packet.Opcode,id,ok,ok?"":"starter_session_stale",caller);return;}
        if(packet.Opcode==StarterStoryOp.Open){
            _mobileStarter261Menus.Remove(peer.Id);
            code=_mobileTaskFlowV2Catalog!.Role(request.NpcKey) is null?"starter_npc_unsupported":
                !_mobileStarter261StateReceipts.Remove(peer.Id,out var issued)||request.ExpectedRevision!=issued.IssuedRevision||
                issued.Proof.NpcKey!=request.NpcKey||!ValidateMobileStarter261Menu(peer,issued)?"starter_revision_stale":null;
            if(code is null)try{CreateMobileStarter261Menu(peer,caller!,request.NpcKey);}catch(InvalidOperationException){code="starter_npc_contact_required";}
            SendMobileTaskFlow(peer,packet.Opcode,id,code is null,code??"",caller);return;
        }
        if(packet.Opcode is not(StarterStoryOp.Accept or StarterStoryOp.Finish)){SendMobileTaskFlow(peer,packet.Opcode,id,false,"mobile_task_v2_operation_unsupported",caller);return;}
        code=_mobileTaskFlowV2Catalog!.Capability(request.TaskId);if(code.Length==0)code=null;
        if(code is null&&(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||request.Session!=menu.Token||
            request.ExpectedRevision!=menu.IssuedRevision||request.NpcKey!=menu.Proof.NpcKey||!ValidateMobileStarter261Menu(peer,menu)))code="starter_session_stale";
        if(code is not null){_mobileStarter261Menus.Remove(peer.Id);_mobileStarter261StateReceipts.Remove(peer.Id);SendMobileTaskFlow(peer,packet.Opcode,id,false,code,caller);return;}
        string npcKey=_mobileStarter261Menus[peer.Id].Proof.NpcKey;
        long revision=_store.State.AdventurePlayers[caller!.CharacterId].Revision;
        var result=ExecuteMobileTaskFlow(peer,()=>packet.Opcode==StarterStoryOp.Accept?
            _starterStory!.Accept(caller,npcKey,request.TaskId,revision):_starterStory!.Finish(caller,npcKey,request.TaskId,revision));
        if(result.Accepted){_mobileStarter261Menus.Remove(peer.Id);CreateMobileStarter261Menu(peer,caller,npcKey);}
        SendMobileTaskFlow(peer,packet.Opcode,id,result.Accepted,result.Code,caller,result.Saved,
            result.Effects.Select(e=>new StoryEffect(e.Kind,e.SourceId,e.Before,e.After,e.Detail)).ToArray());
    }
    private SourceReply ExecuteMobileTaskFlow(Peer peer,Func<SourceReply> execute)
    {
        if(!Monitor.IsEntered(_gate)||!HasMobileTaskFlow(peer)||_mobileGrowthLease is not null||peer.MobileWorld?.PlayerConnection is not{} lease||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),peer))throw new InvalidOperationException("mobile_task_v2_execution_owner");
        long before=_store.State.AdventurePlayers[lease.Character].Experience;_mobileGrowthLease=lease;
        try{
            // Service preflights every action and commits one fully validated proposal.
            var result=execute();
            if(_store.WholeTransitionUnpublished||_starterStory?.Faulted==true){EnterMobileGlobalRecovery();return result;}
            if(result.Accepted){
                if(!result.Saved||!AllBusinessSaved||!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||peer.MobileWorld is not{} scope)
                    throw new InvalidOperationException("mobile_task_v2_publication_owner");
                long after=_store.State.AdventurePlayers[lease.Character].Experience;
                if(after!=before)SendMobile(peer,AttributeCodec.Encode(AttributeCodec.CreateMasked(85,scope.Hero,ObjectPropertyType.Hero,[new(22,checked((ulong)after))])));
            }
            return result;
        }catch{if(_store.WholeTransitionUnpublished||_starterStory?.Faulted==true)EnterMobileGlobalRecovery();throw;}
        finally{_mobileGrowthLease=null;}
    }
    private bool ReplayMobileTaskFlowV2(Peer peer,Cached cached)
    {
        if(_sourceWorldStartup?.FixedTaskContacts is not null)return ReplaySourceFixedTask(peer,cached);
        if(cached.Op is not(StarterStoryOp.StateRequest or StarterStoryOp.Open or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close or StarterStoryOp.Equip or StarterStoryOp.Unequip))return false;
        var caller=StarterCaller(peer);var code=!HasMobileTaskFlow(peer)?"mobile_task_flow_version_mismatch":caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        foreach(var frame in cached.Frames){if(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))!=StarterStoryOp.Reply)continue;
            var old=WireJson.Decode<StoryReply>(frame.AsSpan(4));
            if(cached.Op==StarterStoryOp.StateRequest)_mobileStarter261StateReceipts.Remove(peer.Id);
            SendMobileTaskFlow(peer,cached.Op,old.RequestId,code is null&&old.Accepted,code??old.Code,caller,replay:true);}
        return true;
    }
}
