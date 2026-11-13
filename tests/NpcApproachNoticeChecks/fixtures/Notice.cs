namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // NEW presentation only. Requires the separately reviewed concrete HeaderStatusLabel
    // managed-write identity; neither this token nor the local intent is a server Move ID.
    private sealed record NpcApproachNotice(long IntentId,int Generation,HeaderStatusLabel Label,object Write,string Text);
    private NpcApproachNotice? npcApproachNotice;
    private const string NpcApproachCancelledNotice="已取消NPC靠近意图；已发送的步行仍由服务器处理，不会自动打开对话";
    private const string NpcApproachEndedNotice="本次NPC靠近意图已结束；已发送的步行仍由服务器处理，不会自动打开对话";

    private void PresentNpcApproachRunning(long intentId,string text)
    {
        if(npcApproach.CurrentId!=intentId)return;
        var label=status;int own=generation;
        object write=label.WriteOwnedText(text);
        // A setter callback can replace the intent/header/owner. Never restore our old owner.
        if(npcApproach.CurrentId==intentId&&generation==own&&ReferenceEquals(status,label)&&label.OwnsWrite(write))
            npcApproachNotice=new(intentId,own,label,write,text);
    }
    private void CancelNpcApproach()=>CancelNpcApproachWithNotice(NpcApproachEndedNotice);
    private void CancelNpcApproachForInput()=>CancelNpcApproachWithNotice(NpcApproachCancelledNotice);
    private void CancelNpcApproachWithNotice(string message)
    {
        var notice=npcApproachNotice;long? intentId=npcApproach.CurrentId;
        npcApproachNotice=null;
        // Keep original cancellation and tracker callback order. Retire our notice first,
        // Guide cancellation is pure field cleanup. Only the final tracker callback
        // or a label setter is a modeled reentry seam; no earlier callback guarantee.
        CancelNpcApproachCore();
        WriteRetiredNpcApproachNotice(notice,intentId,message);
    }
    private void WriteRetiredNpcApproachNotice(NpcApproachNotice? notice,long? intentId,string message)
    {
        if(notice is null||notice.IntentId!=intentId||npcApproach.CurrentId is not null||npcApproachNotice is not null||
            generation!=notice.Generation||!ReferenceEquals(status,notice.Label)||
            !notice.Label.OwnsWrite(notice.Write)||status.Text!=notice.Text)return;
        // No owner/state writes follow the setter: it may reenter a new intent.
        status.Text=message;
    }
    private void TickNpcApproach()
    {
        var notice=npcApproachNotice;long? intentId=npcApproach.CurrentId;
        TickNpcApproachCore();
        if(intentId is null||npcApproach.HasPending||!ReferenceEquals(npcApproachNotice,notice))return;
        // Retire only the captured record after the intent ended; a replacement survives.
        npcApproachNotice=null;
        // Successful handoff still retires its record, but is not cancellation or failure.
        if(npcApproach.LastEnd==NewConfiguredNpcApproachEnd.Consumed)return;
        WriteRetiredNpcApproachNotice(notice,intentId,NpcApproachEndedNotice);
    }
}
