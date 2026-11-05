using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private bool FactionTravelQuestWorldCurrent =>
        _adventureMovement is { Saved: true, Moving: false } movement &&
        _adventureWorld is { Saved: true, Self.Hp: > 0, Movement: { Saved: true, Moving: false } observed } world &&
        world.CharacterId == movement.CharacterId && world.CharacterGeneration == movement.CharacterGeneration &&
        world.Self.CharacterId == movement.CharacterId && world.Self.CharacterGeneration == movement.CharacterGeneration &&
        world.GsMap == movement.GsMap && world.ClientMap == movement.ClientMap &&
        world.PolicyId == movement.PolicyId && world.PolicyVersion == movement.PolicyVersion && world.NavigationSha256 == movement.NavigationSha256 &&
        observed.CharacterId == movement.CharacterId && observed.CharacterGeneration == movement.CharacterGeneration &&
        observed.Session == movement.Session && AdventureMapProfiles.Same(observed, movement) &&
        observed.PositionRevision == movement.PositionRevision && observed.Position == movement.Position && observed.LastSequence == movement.LastSequence;

    // NEW presentation/entry only. A travel menu has no character or revision
    // fields, so the UI must never infer task authority from its cached row.
    private (string Text, bool CanQuery) FactionTravelQuestJournalSummary()
    {
        if (_quest283Unavailable)
            return ("当前连接的任务283查询暂不可用。", false);
        if (_travelState is not { Enabled: true, Saved: true, Phase: "ready" } travel ||
            !TravelStateCurrent(travel) || !FactionTravelQuestWorldCurrent)
            return ("任务283状态尚未确认，请等待当前世界状态同步。", false);
        if (_quest283State is not { Saved: true } quest || !Quest283RevisionsReady(quest))
            return ("任务283状态尚未确认，可查看任务记录向服务器查询。", true);
        if (!quest.Enabled)
            return ("当前角色的任务283操作未开放。", false);
        // CanAccept/CanFinish also include contact with Yesou/XuanCi. A false
        // flag beside the travel NPC is not evidence of role ineligibility.
        return (quest.Phase switch {
            "unaccepted" => "任务283“加入门派-少林”尚未接取，请到泉州野叟处确认接取条件。",
            "accepted" => "任务283“加入门派-少林”已接取并保存，请在少林玄慈处交谈。",
            "completed" => "任务283“加入门派-少林”已完成并保存，可查看完成记录。",
            _ => "任务283状态尚未确认，可查看任务记录向服务器查询。"
        }, true);
    }

    private void ShowFactionTravelMenuWithQuest(FactionTravelMenu menu)
    {
        var summary = FactionTravelQuestJournalSummary();
        _ui.ShowFactionTravelMenu(menu, _cachedBusinessState!.Name, summary.Text, summary.CanQuery);
    }

    private void OpenFactionTravelQuestJournal(FactionTravelMenu menu)
    {
        if (!LegacyGameplayEnabled || !_ui.FactionTravelOpen || !AdventureGameplayReady || !TravelOwner ||
            TravelForeignBusy || _pendingTravel is not null || !FactionTravelQuestWorldCurrent ||
            _travelState is not { Enabled: true, Saved: true, Phase: "ready" } travel || !TravelStateCurrent(travel) ||
            !ReferenceEquals(menu, travel.Menu) || menu.ExpiresUnixMs <= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() ||
            _adventureMovement is not { Saved: true, Moving: false } ||
            _adventureWorld?.Npcs.Any(n => n.Key == menu.NpcKey && n.CanContact && n.InteractionImplemented) != true ||
            !FactionTravelQuestJournalSummary().CanQuery) return;
        // This existing path checks its own busy/owner gate before cancelling
        // the travel window, then sends only StateRequest (2450). It neither
        // accepts nor submits a task, and never commits or starts travel.
        OpenQuest283Journal();
    }
}
