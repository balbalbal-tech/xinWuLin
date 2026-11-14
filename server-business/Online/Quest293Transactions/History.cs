using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Quest293Transactions;

internal sealed record QuestHistoryPosition(long ExpectedActorRevision,long ExpectedPlayerRevision);
internal sealed record QuestHistoryEvent(QuestHistoryPosition Request,long ActorRevision,long PlayerRevision,
    long UnixMs,long ExperienceBefore,long ExperienceAfter,bool ChangesExperience);

internal static class Quest293History
{
    internal static IEnumerable<QuestHistoryEvent> Events(StoredAdventurePlayer p)=>
        new[]{p.Quest293?.Acceptance,p.Quest293?.Completion}.OfType<StoredQuest293Receipt>().Select(x=>
            new QuestHistoryEvent(new(x.Data.Request.ActorRevision,x.Data.Request.PlayerRevision),x.Data.ActorRevision,x.Data.PlayerRevision,
                x.Data.UnixMs,x.Data.ExperienceBefore,x.Data.ExperienceAfter,x.Data.Action==OrdinaryQuest293Action.Finish));
    internal static void RequireRetainedPrefix(StoredAdventurePlayer current,StoredAdventurePlayer prefix,long actorRevision,long time)
    {
        if(current.Quest293Birth!=prefix.Quest293Birth)throw new InvalidDataException("quest293_birth_prefix");
        var old=prefix.Quest293;var now=current.Quest293;
        if(old is not null)
        {
            if(now is null||old.Version!=now.Version||old.Acceptance!=now.Acceptance||
                old.Completion is not null&&old.Completion!=now.Completion)
                throw new InvalidDataException("quest293_receipt_prefix");
        }
        if(now is null)return;
        foreach(var receipt in new[]{old is null?now.Acceptance:null,old?.Completion is null?now.Completion:null}.OfType<StoredQuest293Receipt>())
            if(receipt.Data.Request.PlayerRevision<=prefix.Revision||receipt.Data.Request.ActorRevision<=actorRevision||receipt.Data.UnixMs<time)
                throw new InvalidDataException("quest293_appended_before_prefix");
    }
}
