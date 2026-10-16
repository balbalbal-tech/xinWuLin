using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost;

// NEW durable Host admission history. Missing history remains Unknown, not zero.
internal sealed record StoredMobileLoginHistory
{
    [JsonRequired] public required long CharacterGeneration {get;init;}
    [JsonRequired] public required int CurrentLoginUnixSeconds {get;init;}
}
internal sealed record MobileLoginHistoryAdmission(long CharacterGeneration,int? Previous,int Current);
internal sealed partial class BusinessStore
{
    private static void ValidateMobileLoginHistories(OnlineState state)
    {
        if(state.MobileLoginHistories is not{} histories)return;
        if(state.Characters is null||state.AdventurePlayers is null||histories.Count>1000)
            throw new InvalidDataException("mobile_login_history_invalid_schema");
        foreach(var (id,history) in histories)
            if(history is null||!state.Characters.ContainsKey(id)||!state.AdventurePlayers.TryGetValue(id,out var actor)||
                actor.CharacterGeneration!=history.CharacterGeneration||history.CharacterGeneration<=0||history.CurrentLoginUnixSeconds<=0)
                throw new InvalidDataException("mobile_login_history_invalid_owner_or_time");
    }
    internal MobileLoginHistoryAdmission PrepareMobileLoginHistory(uint id,long generation,long unixSeconds)
    {
        ValidateMobileLoginHistories(State);
        if(!State.AdventurePlayers.TryGetValue(id,out var actor)||actor.CharacterGeneration!=generation||generation<=0)
            throw new InvalidOperationException("mobile_login_history_character_generation");
        if(unixSeconds is <=0 or >int.MaxValue)throw new InvalidOperationException("mobile_login_history_clock_domain");
        int current=(int)unixSeconds;
        int? previous=State.MobileLoginHistories?.GetValueOrDefault(id)?.CurrentLoginUnixSeconds;
        return new(generation,previous,current);
    }
    internal void CommitMobileLoginHistory(uint id,MobileLoginHistoryAdmission admission)
    {
        var before=State.MobileLoginHistories;
        var prior=before?.GetValueOrDefault(id);
        if(prior?.CurrentLoginUnixSeconds!=admission.Previous||
            State.AdventurePlayers[id].CharacterGeneration!=admission.CharacterGeneration)
            throw new InvalidOperationException("mobile_login_history_stale_prepare");
        var replacement=before is null?new Dictionary<uint,StoredMobileLoginHistory>():new(before);
        replacement[id]=new(){CharacterGeneration=admission.CharacterGeneration,CurrentLoginUnixSeconds=admission.Current};
        var next=CloneMetricState();next.MobileLoginHistories=replacement;
        Write(next,validateWholeContext:()=>
        {
            if(!ReferenceEquals(State.MobileLoginHistories,before)||State.AdventurePlayers[id].CharacterGeneration!=admission.CharacterGeneration)
                throw new InvalidOperationException("mobile_login_history_stale_commit");
        });
        State.MobileLoginHistories=replacement; // only after the existing durable replacement succeeds
    }
}
