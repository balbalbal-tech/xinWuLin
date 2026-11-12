using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
// Exact Main entry prefix only. Continuation and Close/status are boundary doubles.
sealed class MainReadEntrySlice
{
    public readonly NewConfiguredNpcReadClientState npcClient;
    public NewConfiguredWorldPosition? position;
    public bool PlayerHealthAllowsAction=true,ready=true;
    public readonly Status status=new();
    public sealed class Status { public string Text="unchanged"; }
    public int CloseCalls,ContinuationCalls;
    public MainReadEntrySlice(NewConfiguredNpcReadClientState state,NewConfiguredWorldPosition p){npcClient=state;position=p;}
    private void CloseNpc(){CloseCalls++;npcClient.Cancel();}
    public void Click()=>ReadNpc("unused-entry",0);
    private void ReadNpc(string key,int page)
    {
        if(!PlayerHealthAllowsAction||!ready||position is null||npcClient.Pending is not null||npcClient.Menu is null)return;
        if(NewConfiguredNpcReadExpiryNotice.TryExpire(npcClient,out string npcExpiryNotice)){CloseNpc();status.Text=npcExpiryNotice;return;}
        ContinuationCalls++; // Stop before business dispatch; not a real send.
    }
}
