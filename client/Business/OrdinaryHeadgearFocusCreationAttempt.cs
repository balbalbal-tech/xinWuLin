using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal sealed class OrdinaryHeadgearFocusCreationAttempt
{
    private string? account;
    private OrdinaryHeadgearFocusCreateRequest? intent,wire;
    private long connection,authentication,epoch;
    internal bool Blocked {get;private set;}
    internal bool Unknown {get;private set;}
    internal bool CanRetry(string owner)=>Blocked&&Unknown&&owner==account;
    internal OrdinaryHeadgearFocusCreateRequest? Retry(string owner,string requestId)=>CanRetry(owner)?intent! with{RequestId=requestId}:null;
    internal bool Prepare(string owner,OrdinaryHeadgearFocusCreateRequest request)
    {
        if(Blocked||string.IsNullOrEmpty(owner)||request.CreationId is not {Length:32}||request.Gender!="male"||!OrdinaryHeadgearFocusDefinitions.Known(request.Intent))return false;
        account=owner;intent=request with{RequestId=""};wire=null;Unknown=false;return true;
    }
    internal bool Track(string owner,OrdinaryHeadgearFocusCreateRequest request,long conn,long auth,long scope)
    {
        if(intent is null||owner!=account||(Blocked&&!Unknown)||(request with{RequestId=""})!=intent||
            request.RequestId is not {Length:32}||conn<0||auth<0||scope<0)return false;
        wire=request;connection=conn;authentication=auth;epoch=scope;Blocked=true;Unknown=false;return true;
    }
    internal bool Matches(string owner,string requestId,long conn,long auth,long scope)=>wire is not null&&
        owner==account&&wire.RequestId==requestId&&conn==connection&&auth==authentication&&scope==epoch;
    internal void Retire()
    {
        wire=null;if(Blocked)Unknown=true;else{intent=null;account=null;}
    }
    internal void MarkUnknown(string owner,string requestId,long conn,long auth,long scope)
    {if(Matches(owner,requestId,conn,auth,scope))Unknown=true;}
    //1 accepted, -1 definitive pre-handoff refusal,0 ignored/unknown.
    internal int Settle(OrdinaryHeadgearFocusCreateResult reply,string owner,long conn,long auth,long scope)
    {
        if(!Matches(owner,reply.RequestId,conn,auth,scope)||reply.CreationId!=intent!.CreationId||reply.Characters is null||reply.Characters.Any(c=>c is null))return 0;
        if(!reply.Saved){Unknown=true;return 0;}
        if(reply.Accepted&&reply.Code==""&&reply.CharacterId!=0&&reply.CreatedIntent==intent.Intent&&
            reply.Characters.Count(c=>c.Id==reply.CharacterId&&c.Name==intent.Name&&c.AppearanceId==intent.AppearanceId&&c.Gender==intent.Gender)==1)
        {Clear();return 1;}
        // Only service codes proved after absence of a durable prior nonce and
        // before Store handoff. Policy/nonce/transport/generic failures stay unknown.
        if(!reply.Accepted&&reply.CharacterId==0&&reply.CreatedIntent is null&&reply.Code is
            ("headgear_creation_not_enabled" or "adventure_character_name_invalid" or "adventure_character_name_taken" or
             "adventure_character_slots_full" or "adventure_character_capacity" or "adventure_presentation_unsupported" or
             "adventure_creation_clock_unsupported" or "adventure_spawn_not_on_navigation"))
        {Clear();return -1;}
        Unknown=true;return 0;
    }
    private void Clear(){account=null;intent=null;wire=null;Blocked=false;Unknown=false;}
}
