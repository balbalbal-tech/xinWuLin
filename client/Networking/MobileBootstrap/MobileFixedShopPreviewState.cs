using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed record MobileFixedShopPreviewSnapshot(object ViewIdentity,SourceFixedShopPreviewTarget Target,string MenuToken,
    int PageIndex,int TotalOffers,IReadOnlyList<SourceFixedShopPreviewOffer> Offers)
{
    public bool CanTransact=>false;
}
// Pure local state. Caller supplies live dual-roster and exact creation checks;
// it must never replace these with a cached FixedAccepted boolean.
public sealed class MobileFixedShopPreviewState
{
    private readonly int thread=Environment.CurrentManagedThreadId;
    private readonly MobileFixedShopPreviewConfiguration configuration;
    private readonly SourceFixedShopPreviewScope scope;
    private readonly Func<bool> ownerCurrent;
    private readonly Func<SourceFixedShopPreviewTarget,object,bool> targetCurrent;
    private long sequence,pendingCapability,pendingPage;
    private int pendingIndex;
    private string pendingMenu="";
    private SourceFixedShopPreviewTarget? target;
    private object? creation;
    private bool retired,accepted;
    private readonly HashSet<string> negotiatedOrigins=new(StringComparer.Ordinal);
    private MobileFixedShopPreviewSnapshot? page;
    public string Status { get; private set; }="disabled";
    public bool Accepted { get { Live();return !retired&&accepted; } }
    public long PendingSequence { get { Live();return retired?0:pendingCapability!=0?pendingCapability:pendingPage; } }
    public bool Pending { get { Live();return !retired&&(pendingCapability!=0||pendingPage!=0); } }
    public MobileFixedShopPreviewSnapshot? Page { get { Live();return page; } }
    public MobileFixedShopPreviewState(MobileFixedShopPreviewConfiguration configuration,SourceFixedShopPreviewScope scope,
        Func<bool> ownerCurrent,Func<SourceFixedShopPreviewTarget,object,bool> targetCurrent)
    {
        this.configuration=configuration??throw new ArgumentNullException(nameof(configuration));
        SourceFixedShopPreviewWire.ValidateScope(scope);this.scope=scope;
        this.ownerCurrent=ownerCurrent??throw new ArgumentNullException(nameof(ownerCurrent));
        this.targetCurrent=targetCurrent??throw new ArgumentNullException(nameof(targetCurrent));
    }
    private void Live()
    {
        if(thread!=Environment.CurrentManagedThreadId)throw new InvalidOperationException("fixed_preview_thread");
        if(!retired&&!ownerCurrent())Retire();
        if(!retired&&target is not null&&creation is not null&&!targetCurrent(target,creation))CancelLocal("target_retired");
    }
    private long Next()=>sequence=checked(sequence+1);
    public SourceFixedShopPreviewCapabilitiesRequest? BeginCapabilities()
    {
        Live();if(retired||pendingCapability!=0||accepted)return null;
        pendingCapability=Next();Status="negotiating";
        return new(configuration.Identity,scope,pendingCapability);
    }
    public bool ReceiveCapabilities(SourceFixedShopPreviewCapabilitiesResult response)
    {
        Live();SourceFixedShopPreviewWire.Validate(response);
        if(retired||pendingCapability==0||response.Sequence!=pendingCapability||response.Identity!=configuration.Identity||response.Scope!=scope)return false;
        pendingCapability=0;
        negotiatedOrigins.Clear();
        accepted=response.Accepted&&response.Capabilities.Length>0&&configuration.Matches(response.Capabilities);
        if(accepted)foreach(var capability in response.Capabilities)negotiatedOrigins.Add(capability.OriginIdentitySha256);
        Status=accepted?"ready":response.Accepted?"capability_mismatch":response.Reason;
        return true;
    }
    public SourceFixedShopPreviewRequest? Open(SourceFixedShopPreviewTarget selected,object creationIdentity)
    {
        Live();SourceFixedShopPreviewWire.ValidateTarget(selected);ArgumentNullException.ThrowIfNull(creationIdentity);
        if(retired||!accepted||!negotiatedOrigins.Contains(selected.OriginIdentitySha256)||!targetCurrent(selected,creationIdentity))return null;
        CancelLocal("opening");target=selected;creation=creationIdentity;
        return RequestPage(0,"");
    }
    public SourceFixedShopPreviewRequest? ChangePage(int index,object viewIdentity)
    {
        Live();if(retired||!accepted||pendingPage!=0||page is null||!ReferenceEquals(page.ViewIdentity,viewIdentity)||
            index<0||index>=Math.Max(1,(page.TotalOffers+SourceFixedShopPreviewWire.OffersPerPage-1)/SourceFixedShopPreviewWire.OffersPerPage))return null;
        return RequestPage(index,page.MenuToken);
    }
    private SourceFixedShopPreviewRequest RequestPage(int index,string token)
    {
        pendingPage=Next();pendingIndex=index;pendingMenu=token;Status="loading";
        return new(configuration.Identity,scope,target!,pendingPage,token,index);
    }
    public bool ReceivePage(SourceFixedShopPreviewPage response)
    {
        Live();SourceFixedShopPreviewWire.Validate(response);
        if(retired||!accepted||pendingPage==0||response.Sequence!=pendingPage||response.Identity!=configuration.Identity||response.Scope!=scope||
            response.Target!=target||creation is null||!targetCurrent(response.Target,creation))return false;
        if(response.Status=="open"&&(response.PageIndex!=pendingIndex||pendingMenu.Length!=0&&response.MenuToken!=pendingMenu))return false;
        pendingPage=0;pendingMenu="";
        if(response.Status!="open"){CancelLocal(response.Status=="refused"?response.Reason:"closed");return true;}
        page=new(new object(),response.Target,response.MenuToken,response.PageIndex,response.TotalOffers,
            Array.AsReadOnly((SourceFixedShopPreviewOffer[])response.Offers.Clone()));Status="open";return true;
    }
    public SourceFixedShopPreviewClose? Close(object? viewIdentity=null)
    {
        Live();if(retired)return null;
        if(viewIdentity is not null&&(page is null||!ReferenceEquals(page.ViewIdentity,viewIdentity)))return null;
        SourceFixedShopPreviewClose? request=page is null?null:new(configuration.Identity,scope,page.Target,Next(),page.MenuToken);
        CancelLocal("closed");return request;
    }
    public bool ExpirePending(long expectedSequence)
    {
        Live();if(retired||expectedSequence<1)return false;
        if(pendingCapability==expectedSequence){pendingCapability=0;accepted=false;Status="timeout";return true;}
        if(pendingPage!=expectedSequence)return false;
        CancelLocal("timeout");return true;
    }
    // Caller timeout cancels only this local UI request; no movement or old RPC.
    public void CancelLocal(string reason="cancelled")
    { if(thread!=Environment.CurrentManagedThreadId)throw new InvalidOperationException("fixed_preview_thread");pendingPage=0;pendingMenu="";page=null;target=null;creation=null;Status=reason; }
    public void Retire()
    {if(thread!=Environment.CurrentManagedThreadId)throw new InvalidOperationException("fixed_preview_thread");retired=true;accepted=false;negotiatedOrigins.Clear();pendingCapability=0;CancelLocal("retired");}
}
