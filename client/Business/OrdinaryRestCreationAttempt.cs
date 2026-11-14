using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal enum RestCreationPhase { Empty, Prepared, Attempted, Unknown }
internal enum RestCreationSettlement { Ignored, Unknown, Accepted, KnownRejected }

// A single process-local barrier, not persistence or authentication. The controller
// supplies its actual transport/authentication/UI generations after send admission.
// Neither closing UI nor changing account proves a creation failed.
internal sealed class OrdinaryRestCreationAttempt
{
    private sealed record Wire(string RequestId,long Connection,long Authentication,long Epoch);
    private AdventureCreateRequest? intent;
    private Wire? wire;
    internal AdventureCreateRequest? Intent=>intent;
    internal string Account {get;private set;}="";
    internal RestCreationPhase Phase {get;private set;}
    internal bool Blocked=>Phase is RestCreationPhase.Attempted or RestCreationPhase.Unknown;

    internal bool Prepare(string account,AdventureCreateRequest request)
    {
        if(!Valid(account,request))return false;
        var semantic=request with{RequestId=""};
        if(Blocked)return Account==account&&intent==semantic;
        Account=account;intent=semantic;wire=null;Phase=RestCreationPhase.Prepared;
        return true;
    }
    // Call only after the existing sender passed capacity/owner/preflight checks,
    // immediately before handing this exact immutable wire request to transport.
    internal bool Track(string account,AdventureCreateRequest request,long connection,long authentication,long epoch)
    {
        if(Phase is not (RestCreationPhase.Prepared or RestCreationPhase.Unknown)||
            intent is null||Account!=account||!Valid(account,request)||
            intent!=(request with{RequestId=""})||!Id(request.RequestId)||
            connection<0||authentication<0||epoch<0)return false;
        // A retry may change transport ID, never the durable creation identity.
        if(wire?.RequestId==request.RequestId)return false;
        wire=new(request.RequestId,connection,authentication,epoch);
        Phase=RestCreationPhase.Attempted;return true;
    }
    internal bool MarkUnknown(string account,string requestId,long connection,long authentication,long epoch)
    {
        if(!Matches(account,requestId,connection,authentication,epoch))return false;
        Phase=RestCreationPhase.Unknown;return true;
    }
    internal void Retire()
    {
        wire=null;
        if(Blocked){Phase=RestCreationPhase.Unknown;return;}
        Clear(); // No admitted send: changing an unattempted choice is safe.
    }
    internal RestCreationSettlement TrySettle(AdventureCreateResult reply,string account,long connection,long authentication,long epoch)
    {
        if(reply is null||!Matches(account,reply.RequestId,connection,authentication,epoch))return RestCreationSettlement.Ignored;
        if(reply.Version==1&&reply.RequestOpcode==OrdinaryRestOp.CreateCharacter&&!reply.Accepted&&reply.Saved&&reply.CharacterId==0&&reply.CreatedRestIdentity is null&&!reply.WasReplay&&KnownPreHandoffRejection(reply.Code))
        {Clear();return RestCreationSettlement.KnownRejected;}
        // Saved=false, generic errors and nonce conflicts do not establish absence
        // of an earlier durable creation. Only audited pre-handoff codes above unlock; other/generic errors never unlock.
        if(reply.Version!=1||reply.RequestOpcode!=OrdinaryRestOp.CreateCharacter||!reply.Accepted||!reply.Saved||
            reply.Code!=""||reply.CharacterId==0||
            !OrdinaryRestDefinitions.Known(reply.CreatedRestIdentity)||reply.CreatedRestIdentity!=intent!.RestIntent||
            reply.Characters is null||reply.Characters.Count>4)
            return Unknown();
        var matches=reply.Characters.Where(c=>c is not null&&c.Id==reply.CharacterId).ToArray();
        if(matches.Length!=1||matches[0].Archived||matches[0].Level<1||
            matches[0].Name!=intent.Name||matches[0].AppearanceId!=intent.AppearanceId||matches[0].Gender!=intent.Gender)
            return Unknown();
        Clear();return RestCreationSettlement.Accepted;
    }
    // Contract requires exact prior-receipt lookup BEFORE these gates and no
    // storage handoff before returning Saved=true. Re-audit with server changes.
    private static bool KnownPreHandoffRejection(string code)=>code is
        "adventure_rest_creation_not_enabled" or "adventure_character_name_invalid" or
        "adventure_character_name_taken" or "adventure_character_slots_full" or
        "adventure_character_capacity" or "adventure_presentation_unsupported" or
        "adventure_creation_clock_unsupported" or
        "adventure_spawn_not_on_navigation";
    private RestCreationSettlement Unknown(){Phase=RestCreationPhase.Unknown;return RestCreationSettlement.Unknown;}
    private bool Matches(string account,string requestId,long connection,long authentication,long epoch)=>
        Blocked&&intent is not null&&Account==account&&wire==new Wire(requestId,connection,authentication,epoch);
    private void Clear(){intent=null;wire=null;Account="";Phase=RestCreationPhase.Empty;}
    private static bool Valid(string account,AdventureCreateRequest r)=>
        !string.IsNullOrWhiteSpace(account)&&account.Length<=256&&r is not null&&r.Version==1&&Id(r.CreationId)&&
        r.Name is {Length:>=2 and <=16}&&r.Name==r.Name.Trim()&&r.AppearanceId!=0&&
        r.Gender is {Length:>0 and <=32}&&r.PolicyId is {Length:>0 and <=256}&&r.PolicyVersion>0&&
        OrdinaryRestDefinitions.Known(r.RestIntent);
    private static bool Id(string? id)=>id is {Length:32}&&id.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
}
