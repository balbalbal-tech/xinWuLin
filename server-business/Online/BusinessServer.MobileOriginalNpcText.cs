using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW readonly mapping from the complete persisted gameplay authority. The
    // original GetLevel wrapper reads paired NPC+D6; its load binding is not
    // claimed here, and this adaptation does not alter that NPC field.
    private int ReadMobileOriginalNpcLevel(IsolatePreExportScope scope,MobilePlayerSenderLease lease)
    {
        if(!Monitor.IsEntered(_gate)||!ReferenceEquals(scope,_mobileTaskEventScope))
            throw new InvalidOperationException("npc_level_scope_owner");
        _=ValidateMobilePlayerSender(lease);
        int player=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
        _=scope.RequireNpcTalkPlayer(player,NpcTalkPhase.NamedChoice,0);
        var token=new ActorToken(lease.Character,_store.State.Gameplay.Actors[lease.Character].Generation);
        var before=_npc.ActorSnapshot(token);
        if(before.Id!=lease.Character||before.Generation!=lease.CharacterGeneration||before.Level is <1 or >short.MaxValue)
            throw new NotSupportedException("npc_level_authority_domain");
        var after=_npc.ActorSnapshot(token);
        if(after.Id!=before.Id||after.Generation!=before.Generation||after.Level!=before.Level||after.Revision!=before.Revision||
            _store.State.Gameplay.Actors[lease.Character].Generation!=token.Generation)
            throw new InvalidOperationException("npc_level_authority_changed");
        _=ValidateMobilePlayerSender(lease);
        _=scope.RequireNpcTalkPlayer(player,NpcTalkPhase.NamedChoice,0);
        return before.Level;
    }
    private void IssueMobileOriginalNpcTalkText(IsolatePreExportScope scope,MobilePlayerSenderLease lease,
        NpcTalkTargetLease target,int count,ReadOnlyMemory<byte> callback,ReadOnlyMemory<byte> text)
    {
        if(count!=1||!callback.IsEmpty)throw new NotSupportedException("npc_talk_text_empty_callback_domain");
        var request=_mobileOriginalNpcRequest??throw new NotSupportedException("mobile_original_npc_rpc_request_required");
        ValidateMobileOriginalNpcRequest(request);
        if(!ReferenceEquals(scope,request.Service.Scope)||!ReferenceEquals(lease,request.Proof.PlayerLease))
            throw new InvalidOperationException("mobile_original_npc_talk_owner_changed");
        int player=lease.Registry.InspectPlayerBacking(lease.Runtime).PlayerPoolIndex;
        _=scope.RequireNpcTalkPlayer(player,NpcTalkPhase.NamedChoice,0);
        var issued=lease.Registry.IssuePlayerEmptyCallbackTalk(lease.Runtime,text);
        SendMobileOriginalSayMenu(lease,target,issued,()=>ValidateMobileOriginalNpcRequest(request));
        _mobileOriginalNpcMenus[request.Peer.Id]=new(request.Proof,issued,request.Service.Script);
    }
}
