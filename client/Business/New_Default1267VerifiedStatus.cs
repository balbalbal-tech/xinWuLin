using Jianxia2.Shared.ConfiguredWorld;

namespace Jianxia2.Client.Business;

// Read-only projection of the latest authoritative 1267 reply. It is scoped to
// one selected character, connection generation, and map epoch; it never owns
// an action token or resumes a task.
public sealed class NewDefault1267VerifiedStatus
{
    public sealed record Snapshot(string CharacterId,long ConnectionGeneration,long MapEpoch,
        long RootRevision,string RootSha256,string Phase,int Progress,bool Stale)
    {
        public string Text
        {
            get
            {
                string phase=Phase switch
                {
                    "NotAccepted"=>"未接取",
                    "Active"=>"进行中",
                    "Ready"=>"到访已记录，待提交",
                    "Completed"=>"已完成",
                    _=>"状态未知"
                };
                return $"1267 · 上次服务端核验：{phase}"+
                    (Stale?"（存档已变化，需重新核验）":"");
            }
        }
    }

    private sealed record Scope(string CharacterId,long ConnectionGeneration,long MapEpoch,
        string ManifestIdentity,string BindingIdentity);

    private NewDefault1267Agreement? agreement;
    private Scope? scope;
    private bool mutationPending;
    private bool outcomeUnknown;
    private bool readOnlyRetired;
    private long? observedRevision;
    private string observedHash="";
    public Snapshot? Current { get; private set; }

    public void Admit(NewDefault1267Agreement expected,NewDefault1267RootScope initial)
    {
        if(!NewDefault1267Agreement.Shape(expected)||!NewDefault1267RootScope.Shape(initial)||
            !expected.Matches(initial.Negotiation)||initial.State!="AwaitingRosterAck")
            throw new InvalidDataException("default1267_status_admit");
        var next=For(initial.Negotiation);
        Current=null;agreement=expected;scope=next;mutationPending=false;outcomeUnknown=false;readOnlyRetired=false;
        observedRevision=null;observedHash="";
    }

    public void Observe(NewDefault1267RootScope observed)
    {
        if(!NewDefault1267RootScope.Shape(observed)||agreement is null||!agreement.Matches(observed.Negotiation))
            throw new InvalidDataException("default1267_status_observe");
        if(observed.State=="ReadOnly")
        {
            Current=null;mutationPending=false;scope=For(observed.Negotiation);readOnlyRetired=true;
            observedRevision=null;observedHash="";
            return;
        }

        Scope next=For(observed.Negotiation);
        if(scope!=next)
        {
            Current=null;
            mutationPending=false;
            scope=next;
            observedRevision=null;observedHash="";
        }
        if(outcomeUnknown||readOnlyRetired)return;
        if(observed.State!="Ready")
        {
            if(Current is{} current)Current=current with{Stale=true};
            return;
        }
        long revision=observed.RootRevision!.Value;
        if(observedRevision is null||revision>observedRevision)
        {observedRevision=revision;observedHash=observed.RootSha256!;}
        else if(revision==observedRevision&&observedHash!=observed.RootSha256)
        {if(Current is{} current)Current=current with{Stale=true};return;}
        if(Current is not{} snapshot)return;
        if(!SameScope(snapshot,next))
        {
            Current=null;
            return;
        }
        if(revision>snapshot.RootRevision||revision==snapshot.RootRevision&&observed.RootSha256!=snapshot.RootSha256)
            Current=snapshot with{Stale=true};
    }

    public void MarkMutationPending()
    {
        mutationPending=true;
        if(Current is{} snapshot)Current=snapshot with{Stale=true};
    }

    public void ObserveUnknownOutcome()
    {
        Current=null;mutationPending=false;outcomeUnknown=true;
    }

    public void InvalidateSnapshot()
    {
        Current=null;mutationPending=false;
    }

    public void ObserveReply(NewDefault1267Reply reply)
    {
        if(agreement is null||scope is null||outcomeUnknown||readOnlyRetired)
        {
            Current=null;
            mutationPending=false;
            return;
        }
        var negotiation=new NewDefault1267Negotiation(reply.Version,reply.Mode,22,
            NewDefault1267Protocol.Profile,reply.ManifestIdentity,reply.BindingIdentity,
            reply.CharacterId,reply.ConnectionGeneration,reply.MapEpoch);
        if(!agreement.Matches(negotiation)||scope!=For(negotiation))
        {
            Current=null;
            mutationPending=false;
            return;
        }

        bool snapshot=reply.Status=="Snapshot"&&!reply.PersistenceAcknowledged;
        bool committed=reply.Status=="Committed"&&reply.PersistenceAcknowledged;
        if((snapshot||committed)&&NewDefault1267Protocol.Hex(reply.RootSha256,64)&&reply.RootRevision>=0&&
            reply.TotalExperience>=0&&reply.Progress==(reply.Phase is "Ready" or "Completed"?1:0)&&
            (reply.Phase is "NotAccepted" or "Active" or "Ready" or "Completed")&&
            (reply.Phase=="Completed"?NewDefault1267Protocol.Hex(reply.ReceiptId,64):reply.ReceiptId==""))
        {
            if(observedRevision is long known&&reply.RootRevision<known)
            {Current=null;mutationPending=false;return;}
            if(observedRevision==reply.RootRevision&&observedHash!=reply.RootSha256)
            {Current=null;mutationPending=false;return;}
            observedRevision=reply.RootRevision;observedHash=reply.RootSha256;
            Current=new(reply.CharacterId,reply.ConnectionGeneration,reply.MapEpoch,reply.RootRevision,
                reply.RootSha256,reply.Phase,reply.Progress,false);
            mutationPending=false;
            return;
        }

        // A known intermediate, rejected, or non-persisted response cannot make
        // an older task phase look current after an operation has started.
        if(mutationPending||reply.Status is "Page" or "Capability" or "Rejected" or "Cancelled")Current=null;
        mutationPending=false;
    }

    public void ClearWorldScope()
    {
        Current=null;scope=null;mutationPending=false;observedRevision=null;observedHash="";
    }

    public void Retire(){ClearWorldScope();agreement=null;outcomeUnknown=false;readOnlyRetired=false;}

    private static Scope For(NewDefault1267Negotiation n)=>new(n.CharacterId,n.ConnectionGeneration,
        n.MapEpoch,n.ManifestIdentity,n.BindingIdentity);

    private static bool SameScope(Snapshot s,Scope scope)=>s.CharacterId==scope.CharacterId&&
        s.ConnectionGeneration==scope.ConnectionGeneration&&s.MapEpoch==scope.MapEpoch;
}
