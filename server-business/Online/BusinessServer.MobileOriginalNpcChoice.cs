using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private void ExecuteMobileOriginalNpcChoice(MobileNpcDialogueProof proof,IsolatePreExportScope scope,
        VerifiedNpcScriptIdentity script,NewMobileRuntimeRegistry.PlayerIssuedSayMenu issued,int index)
    {
        var lease=proof.PlayerLease;
        var peer=ValidateMobilePlayerSender(lease);
        var target=new MobileNpcTalkTarget(this,lease,proof,script);
        target.ValidateLive();
        if(issued.ScriptId!=script.ScriptId)throw new InvalidOperationException("npc_named_choice_script_identity");
        lease.Registry.ValidateIssuedPlayerSayMenu(lease.Runtime,issued);
        if(index<0||index>=issued.DisplayLabels.Count)throw new InvalidOperationException("npc_named_choice_index_not_issued");
        // Source saved ID is cleared before the callback; no rollback on a later
        // unsupported callback. The menu indices are never reordered or hidden.
        var choice=lease.Registry.ConsumePlayerSayChoice(lease.Runtime,issued,index);
        if(choice.ScriptId!=script.ScriptId||IsolatePreExportScope.OriginalNpcCallbackId(choice.CallbackBytes.Span)==0)
            throw new NotSupportedException("npc_named_choice_callback_unsupported");
        var player=new MobileNpcTalkPlayer(this,lease,scope,target);
        try{scope.ExecuteOriginalNpcNamed(player,target,script,choice.CallbackBytes);}
        catch(Exception error)
        {
            if(error.Message is "npc_talk_native_return_unverified_player_must_retire" or "npc_talk_script_restore_failed")
            {peer.EnterRecoveryMode();peer.Close();}
            throw;
        }
    }
}
