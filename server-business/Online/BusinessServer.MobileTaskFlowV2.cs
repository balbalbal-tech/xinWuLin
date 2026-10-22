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
    private sealed record TaskFlowAuthenticationDecision(int Version,string? Identity,MobileTaskFlowExperienceDomain? ExperienceDomain);
    private sealed partial class Peer
    {
        internal int TaskFlowVersionAccepted;
        internal string? TaskFlowCatalogIdentity;
        internal MobileTaskFlowExperienceDomain? TaskFlowExperienceDomain;
    }
    private static StarterStoryMobileV2Catalog? PrepareMobileTaskFlow(BusinessServerOptions options)
    {
        int version=options.MobileBootstrap?.TaskFlowVersion??0;
        if(options.MobileBootstrap?.TaskExperienceRulesVersion is not(null or 1 or 2)||version==0&&options.MobileBootstrap?.TaskExperienceRulesVersion==2)throw new InvalidDataException("mobile_task_experience_rules_options");
        if(version==0)return null;
        if(version!=MobileTaskFlowContract.Version||options.MobileBootstrap?.EnableStarter261!=true||
            options.MobileBootstrap.EnableManualLevelUp!=true||options.StarterStoryRoot is null||
            options.CityTourRoot is not null||options.StarterTrainingRoot is not null||options.StarterTownRoot is not null||options.NoviceHuntingRoot is not null)
            throw new InvalidDataException("mobile_task_v2_options_unsupported");
        var mobile=options.MobileBootstrap;
        if(mobile.EnableCombatPractice||mobile.EnableCombatBasicAttack||mobile.EnableCombatMedicine||mobile.EnableCombatHpMedicine||
           mobile.EnableWeaponSupply||mobile.EnableWeaponInstance||mobile.EnableEquipmentCombat||mobile.EnableTumoDemo||mobile.EnableBladeActionDemo||
           mobile.EnableBladeRootCombat||mobile.EnableBladeRootField||mobile.EnableBladeRootEndurance)
            throw new InvalidDataException("mobile_task_v2_profile_combination_unsupported");
        return StarterStoryMobileV2Catalog.Load(options.StarterStoryRoot,mobile.TaskExperienceRulesVersion);
    }
    // Pure negotiation: root commits this decision only after all feature checks.
    private bool PreflightMobileTaskFlow(int version,bool starter,bool manual,out TaskFlowAuthenticationDecision decision,out string error)
    {
        decision=new(0,null,null);error="mobile_task_flow_version_mismatch";
        if(_mobileTaskFlowV2Catalog is null){if(version!=0)return false;error="";return true;}
        if(version!=MobileTaskFlowContract.Version||!starter||!manual)return false;
        decision=new(version,_mobileTaskFlowV2Catalog.Identity,_mobileTaskFlowV2Catalog.ExperienceDomain);error="";return true;
    }
    private static void CommitMobileTaskFlowDecision(Peer peer,TaskFlowAuthenticationDecision decision)
    {peer.TaskFlowVersionAccepted=decision.Version;peer.TaskFlowCatalogIdentity=decision.Identity;peer.TaskFlowExperienceDomain=decision.ExperienceDomain;}
    private bool HasMobileTaskFlow(Peer p)=>p.TaskFlowVersionAccepted==MobileTaskFlowContract.Version&&
        _mobileTaskFlowV2Catalog is not null&&p.TaskFlowCatalogIdentity==_mobileTaskFlowV2Catalog.Identity;
    private StarterStoryMenu? CurrentMobileTaskFlowMenu(Peer peer,StarterStoryCaller caller)
    {
        if(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu))return null;
        if(!ValidateMobileStarter261Menu(peer,menu)){_mobileStarter261Menus.Remove(peer.Id);return null;}
        var view=_starterStory!.View(caller,"yesou");var npc=_starterStory.NpcBindings.Single(n=>n.Key=="yesou");
        return view is null?null:new(menu.Token,caller.CharacterId,caller.Generation,menu.IssuedRevision,
            npc.Key,npc.Name,npc.UnitySpawnId,npc.UnityEntryId,menu.Expires,view.Tasks.Select(ProjectStarterTask).ToArray());
    }
    private void SendMobileTaskFlow(Peer peer,ushort opcode,string id,bool accepted,string code,StarterStoryCaller? caller,
        bool saved=true,IReadOnlyList<StoryEffect>? effects=null,bool replay=false)
    {
        var view=caller is null?null:_starterStory?.View(caller);
        Send(peer,StarterStoryOp.Reply,new StoryReply{RequestId=id,RequestOpcode=opcode,Enabled=true,
            TaskFlowVersion=MobileTaskFlowContract.Version,TaskFlowCatalogIdentity=_mobileTaskFlowV2Catalog!.Identity,
            SwitchPolicy=MobileTaskFlowContract.Policy,Accepted=accepted,Code=code,Saved=saved&&AllBusinessSaved,
            WasReplay=replay,State=view is null?null:ProjectStarterState(view),Menu=caller is null?null:CurrentMobileTaskFlowMenu(peer,caller),Effects=effects??[]});
    }
    private void HandleMobileTaskFlowV2(Peer peer,Packet packet,string id)
    {
        var request=Read<MobileTaskFlowRequest>(packet);var caller=StarterCaller(peer);
        string? code=!HasMobileTaskFlow(peer)||request.TaskFlowVersion!=MobileTaskFlowContract.Version||
            request.CatalogIdentity!=_mobileTaskFlowV2Catalog!.Identity?"mobile_task_flow_version_mismatch":
            caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        if(code is not null){SendMobileTaskFlow(peer,packet.Opcode,id,false,code,null);return;}
        if(packet.Opcode==StarterStoryOp.StateRequest){IssueMobileStarter261StateReceipt(peer,caller!);SendMobileTaskFlow(peer,packet.Opcode,id,true,"",caller);return;}
        if(packet.Opcode==StarterStoryOp.Close){_mobileStarter261StateReceipts.Remove(peer.Id);
            bool ok=_mobileStarter261Menus.TryGetValue(peer.Id,out var held)&&held.Token==request.Session;
            if(ok)_mobileStarter261Menus.Remove(peer.Id);SendMobileTaskFlow(peer,packet.Opcode,id,ok,ok?"":"starter_session_stale",caller);return;}
        if(packet.Opcode==StarterStoryOp.Open){
            _mobileStarter261Menus.Remove(peer.Id);
            code=request.NpcKey!="yesou"?"starter_npc_unsupported":
                !_mobileStarter261StateReceipts.Remove(peer.Id,out var issued)||request.ExpectedRevision!=issued.IssuedRevision||
                !ValidateMobileStarter261Menu(peer,issued)?"starter_revision_stale":null;
            if(code is null)try{CreateMobileStarter261Menu(peer,caller!);}catch(InvalidOperationException){code="starter_npc_contact_required";}
            SendMobileTaskFlow(peer,packet.Opcode,id,code is null,code??"",caller);return;
        }
        if(packet.Opcode is not(StarterStoryOp.Accept or StarterStoryOp.Finish)){SendMobileTaskFlow(peer,packet.Opcode,id,false,"mobile_task_v2_operation_unsupported",caller);return;}
        code=_mobileTaskFlowV2Catalog!.Capability(request.TaskId);if(code.Length==0)code=null;
        if(code is null&&(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||request.Session!=menu.Token||
            request.ExpectedRevision!=menu.IssuedRevision||!ValidateMobileStarter261Menu(peer,menu)))code="starter_session_stale";
        if(code is not null){_mobileStarter261Menus.Remove(peer.Id);_mobileStarter261StateReceipts.Remove(peer.Id);SendMobileTaskFlow(peer,packet.Opcode,id,false,code,caller);return;}
        long revision=_store.State.AdventurePlayers[caller!.CharacterId].Revision;
        var result=ExecuteMobileTaskFlow(peer,()=>packet.Opcode==StarterStoryOp.Accept?
            _starterStory!.Accept(caller,"yesou",request.TaskId,revision):_starterStory!.Finish(caller,"yesou",request.TaskId,revision));
        if(result.Accepted){_mobileStarter261Menus.Remove(peer.Id);CreateMobileStarter261Menu(peer,caller);}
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
        if(cached.Op is not(StarterStoryOp.StateRequest or StarterStoryOp.Open or StarterStoryOp.Accept or StarterStoryOp.Finish or StarterStoryOp.Close))return false;
        var caller=StarterCaller(peer);var code=!HasMobileTaskFlow(peer)?"mobile_task_flow_version_mismatch":caller is null?"starter_owner_required":MobileStarter261Admission(caller);
        foreach(var frame in cached.Frames){if(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2))!=StarterStoryOp.Reply)continue;
            var old=WireJson.Decode<StoryReply>(frame.AsSpan(4));
            if(code is null&&cached.Op==StarterStoryOp.StateRequest)IssueMobileStarter261StateReceipt(peer,caller!);
            SendMobileTaskFlow(peer,cached.Op,old.RequestId,code is null&&old.Accepted,code??old.Code,caller,replay:true);}
        return true;
    }
}
