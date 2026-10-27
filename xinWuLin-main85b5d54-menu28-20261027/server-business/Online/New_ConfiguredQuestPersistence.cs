using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public interface INewConfiguredQuestPersistence { PinnedPolicy Policy{get;} IQuestStateStore QuestStore{get;} }
