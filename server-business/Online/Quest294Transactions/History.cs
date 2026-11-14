using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Quest294Transactions;

internal static class Quest294History
{
    internal static IEnumerable<QuestHistoryEvent> Events(StoredAdventurePlayer p)=>
        new[]{p.Quest294?.Acceptance,p.Quest294?.Completion}.OfType<StoredQuest294Receipt>().Select(x=>
            new QuestHistoryEvent(new(x.Data.Request.ActorRevision,x.Data.Request.PlayerRevision),x.Data.ActorRevision,x.Data.PlayerRevision,
                x.Data.UnixMs,x.Data.ExperienceBefore,x.Data.ExperienceAfter,x.Data.Action==OrdinaryQuest294Action.Finish));
    internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long actorRevision,long time)
    {
        if(current.Quest293Birth!=prefix.Quest293Birth)throw new InvalidDataException("quest294_birth_prefix");
        var old=prefix.Quest294;var now=current.Quest294;
        if(old is not null)
        {
            if(now is null||old.Version!=now.Version||old.Acceptance!=now.Acceptance||
                old.Completion is not null&&old.Completion!=now.Completion)
                throw new InvalidDataException("quest294_receipt_prefix");
        }
        if(now is null)return;
        foreach(var receipt in new[]{old is null?now.Acceptance:null,old?.Completion is null?now.Completion:null}.OfType<StoredQuest294Receipt>())
            if(receipt.Data.Request.PlayerRevision<=prefix.Revision||receipt.Data.Request.ActorRevision<=actorRevision||receipt.Data.UnixMs<time)
                throw new InvalidDataException("quest294_appended_before_prefix");
    }
}
