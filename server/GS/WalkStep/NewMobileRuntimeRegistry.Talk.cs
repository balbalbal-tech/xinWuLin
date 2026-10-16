namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        internal uint IssueEmptyCallbackTalk()
        {
            Live();
            uint scriptId=ownedSlot!.ScriptMenu.ReadCurrentScriptId();
            if(scriptId==0)throw new NotSupportedException("player_talk_current_script_required");
            ownedSlot.ScriptMenu.ClearCurrentTalkCallbackAtE37dc4();
            // E37DD2 -> 4DCEA8(P,0x80,0), after the current count store.
            Put32(0x8720c,checked((uint)Read(0x8720c,4))&~0x80u);
            return scriptId;
        }
    }

    // Finite actual Talk(1,"",text), not a call to Say. The existing receipt
    // type is only a NEW mobile-output capability; no Say mutation/snapshot runs.
    public PlayerIssuedSayMenu IssuePlayerEmptyCallbackTalk(NewMobileRuntimeHandle handle,
        ReadOnlyMemory<byte> text)
    {
        if(text.Length>2046||text.Span.IndexOf((byte)0)>=0)
            throw new NotSupportedException("player_talk_single_text_domain");
        byte[] ownedText=text.ToArray();
        lock(gate)
        {
            var entry=ResolveSayPlayer(handle);
            uint scriptId=entry.Player.IssueEmptyCallbackTalk();
            var receipt=new PlayerIssuedSayMenu(this,handle,entry.Player,scriptId,ownedText,Array.Empty<byte[]>());
            entry.Player.ActiveSayMenu=receipt;
            return receipt;
        }
    }
}
