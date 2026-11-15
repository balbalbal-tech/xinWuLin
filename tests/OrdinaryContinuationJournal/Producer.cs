using Jianxia2.Shared;
// Exact producer method; only storage/receipt outer types are doubles. No Store or Host.
public sealed record ReceiptData(long PlayerRevision,long ExperienceBefore=0,long ExperienceAfter=0);
public sealed record Receipt(ReceiptData Data,string Sha256);
public sealed record History(Receipt Acceptance,Receipt? Completion);
public sealed record StoredAdventurePlayer(uint CharacterId,int CharacterGeneration,long Revision,History? Quest283=null,History? Quest293=null,History? Quest294=null,History? Quest295=null);
public sealed class Producer{
    public OrdinaryContinuationJournalSnapshot ProjectContinuationJournal(StoredAdventurePlayer p)
    {
        var rows=new List<OrdinaryContinuationJournalRow>();
        if(p.Quest283 is { } q283)
            rows.Add(new(283,q283.Acceptance.Data.PlayerRevision,q283.Acceptance.Sha256,
                q283.Completion is null?"accepted":"completed",q283.Completion?.Data.PlayerRevision??0,q283.Completion?.Sha256??"",
                q283.Completion is { } f283?checked(f283.Data.ExperienceAfter-f283.Data.ExperienceBefore):0));
        if(p.Quest293 is { } q293)
            rows.Add(new(293,q293.Acceptance.Data.PlayerRevision,q293.Acceptance.Sha256,
                q293.Completion is null?"accepted":"completed",q293.Completion?.Data.PlayerRevision??0,q293.Completion?.Sha256??"",
                q293.Completion is { } f293?checked(f293.Data.ExperienceAfter-f293.Data.ExperienceBefore):0));
        if(p.Quest294 is { } q294)
            rows.Add(new(294,q294.Acceptance.Data.PlayerRevision,q294.Acceptance.Sha256,
                q294.Completion is null?"accepted":"completed",q294.Completion?.Data.PlayerRevision??0,q294.Completion?.Sha256??"",
                q294.Completion is { } f294?checked(f294.Data.ExperienceAfter-f294.Data.ExperienceBefore):0));
        if(p.Quest295 is { } q295)
            rows.Add(new(295,q295.Acceptance.Data.PlayerRevision,q295.Acceptance.Sha256,
                q295.Completion is null?"accepted":"completed",q295.Completion?.Data.PlayerRevision??0,q295.Completion?.Sha256??"",
                q295.Completion is { } f295?checked(f295.Data.ExperienceAfter-f295.Data.ExperienceBefore):0));
        return new(1,p.CharacterId,p.CharacterGeneration,p.Revision,rows.AsReadOnly());
    }
}
