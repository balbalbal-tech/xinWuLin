using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
// Newly reconstructed fixture. Only the literal Accept entry prefix below is production.
// Close/status/continuation are boundary doubles, NOT real View.Close/Closed dispatch.
sealed class MainAcceptEntrySlice
{
    public readonly NewConfiguredNpcReadClientState npcClient;
    public NewConfiguredWorldPosition? position;
    public NewConfiguredNpcSourceCatalog? npcSource;
    public NewConfiguredEntityState[] roster;
    public bool ready=true;
    public readonly Status status=new();
    public sealed class Status { public string Text="unchanged"; }
    public int CloseCalls,DirectStatusGeneration,ContinuationCalls;
    public MainAcceptEntrySlice(NewConfiguredNpcReadClientState state,NewConfiguredWorldPosition p,NewConfiguredEntityState[] entities,NewConfiguredNpcSourceCatalog source)
    {npcClient=state;position=p;roster=entities;npcSource=source;}
    private void CloseReadOnlyNpc(){CloseCalls++;DirectStatusGeneration++;npcClient.Cancel();}
    public void Receive(NewConfiguredNpcReadResult value)=>AcceptNpc(value);
    private void AcceptNpc(NewConfiguredNpcReadResult value)
    {
        // Full issued target/key/page correlation; late canceled/retired requests cannot reopen any panel.
        if(!ready||position is null||npcSource is null)return;
        bool npcHadPending=npcClient.Pending is not null,npcHadMenu=npcClient.Menu is not null;
        if(!npcClient.Accept(value,position,roster,npcSource))
        {if(npcClient.Pending is null&&npcClient.Menu is null){CloseReadOnlyNpc();if(npcHadPending||npcHadMenu)status.Text=NewConfiguredNpcReadExpiryNotice.ForExpired(npcHadPending,npcHadMenu);}return;}
        ContinuationCalls++; // Stop before successful UI/business continuation.
    }
}
