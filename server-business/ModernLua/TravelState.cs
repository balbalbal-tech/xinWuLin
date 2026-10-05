using System.Text.Json.Serialization;
namespace Jianxia2.BusinessScripts;

public sealed class ActorTravelState
{
    [JsonRequired] public int FightState {get;set;}
    [JsonRequired] public long? PartyId {get;set;}
    [JsonRequired] public string InteractionDomain {get;set;}="";
}
public sealed class HeldParty
{
    [JsonRequired] public long Id {get;set;}
    [JsonRequired] public int Generation {get;set;}
    [JsonRequired] public long Revision {get;set;}=1;
    [JsonRequired] public ActorToken Leader {get;set;}
    [JsonRequired] public List<ActorToken> Members {get;set;}=[];
}
public sealed record TravelPartySeed(long Id,int Generation,ActorToken Leader,IReadOnlyList<ActorToken> Members);
public sealed record WorldMembershipView(int Map,bool ResourcesActive,IReadOnlyList<long> Actors);
