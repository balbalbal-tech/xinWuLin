using Jianxia2.BusinessHost.Quest293Transactions;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Quest295Transactions;

internal static class Quest295History
{
    internal static IEnumerable<QuestHistoryEvent> Events(StoredAdventurePlayer p)=>
        new[]{p.Quest295?.Acceptance,p.Quest295?.Completion}.OfType<StoredQuest295Receipt>().Select(x=>
            new QuestHistoryEvent(new(x.Data.Request.ActorRevision,x.Data.Request.PlayerRevision),x.Data.ActorRevision,x.Data.PlayerRevision,
                x.Data.UnixMs,x.Data.ExperienceBefore,x.Data.ExperienceAfter,x.Data.Action==OrdinaryQuest295Action.Finish));
    internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long actorRevision,long time)
    {
        if(current.Quest293Birth!=prefix.Quest293Birth)throw new InvalidDataException("quest295_birth_prefix");
        var old=prefix.Quest295;var now=current.Quest295;
        if(old is not null)
        {
            if(now is null||old.Version!=now.Version||old.Acceptance!=now.Acceptance||
                old.Completion is not null&&old.Completion!=now.Completion)
                throw new InvalidDataException("quest295_receipt_prefix");
        }
        if(now is null)return;
        foreach(var receipt in new[]{old is null?now.Acceptance:null,old?.Completion is null?now.Completion:null}.OfType<StoredQuest295Receipt>())
            if(receipt.Data.Request.PlayerRevision<=prefix.Revision||receipt.Data.Request.ActorRevision<=actorRevision||receipt.Data.UnixMs<time)
                throw new InvalidDataException("quest295_appended_before_prefix");
    }
}
