using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using StoryReply=Jianxia2.Shared.StarterStoryReply;
internal sealed partial class OrdinaryGrowthHostSuite
{
    private async Task TeamCoexistence(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        string before=f.StateJson();
        await Reject(f,c,SocialOp.PartyLeave,new EmptyRequest(),"operation_unavailable_in_business_profile");
        await Reject(f,c,BusinessOp.NpcOpen,new BusinessOpenRequest{Npc=new("gs-script:100:1607:2970:li-feng-shou",1)},"npc_contact_context_unverified");
        Check(before==f.StateJson()&&f.Host.Store.State.AdventurePlayers[id].StarterTown!.Team is not null,"unreachable legacy LeaveTeam leaves actual team intact");
        var competing=JsonSerializer.Deserialize<OnlineState>(before,BusinessStore.Json)!;var owned=competing.Gameplay.Actors[id];owned.Travel!.PartyId=1;
        competing.Gameplay.Parties!.Add(1,new Jianxia2.BusinessScripts.HeldParty{Id=1,Generation=1,Revision=1,Leader=new(id,owned.Generation),Members=[new(id,owned.Generation)]});
        Jianxia2.BusinessScripts.NpcLearningService.Validate(competing.Gameplay,true);bool denied=false;
        try{BusinessStore.Validate(competing);}catch(InvalidDataException e){denied=e.Message=="online_party_profile_unsupported";}
        Check(denied,"complete valid competing party rejected at ordinary profile boundary");
        var story=await StoryState(c);var req=TeamIntent(story);var payload=JsonNode.Parse(WireJson.Encode(req))!.AsObject();payload["characterId"]=id+1;
        byte[] disk=File.ReadAllBytes(f.StoreFile);var packet=await c.Raw(StarterStoryOp.TeamDisband,payload.ToJsonString());
        Check(!Accepted(packet)&&Code(packet)=="malformed_payload"&&f.StateJson()==before&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"client cannot supply another owner");
    }
    private async Task TeamRotation(TrainingHostFixture f,TrainingHostWire c,StoryReply story)
    {
        StarterTownTeamRequest? evicted=null;
        for(int i=0;i<260;i++)
        {
            // Preserve the production60requests/sec protection. Only the test
            // clock advances, as in actual bounded movement/training tests.
            f.Clock.Advance(TimeSpan.FromMilliseconds(100));bool create=story.State!.StarterTown!.Team is null;
            var request=TeamIntent(story);if(i==1)evicted=request;
            story=await Story(c,create?StarterStoryOp.TeamCreate:StarterStoryOp.TeamDisband,request);Check(story.Accepted&&story.Saved,"repeatable bounded team transaction");
        }
        var town=f.Host.Store.State.AdventurePlayers[story.State!.CharacterId].StarterTown!;
        Check(town.TeamEvents.Count==128&&town.TeamCheckpoint.AppliedEvents>128&&story.State.StarterTown!.Team is not null,"128-event checkpoint beyond old257 limit");
        var damaged=JsonSerializer.Deserialize<OnlineState>(f.StateJson(),BusinessStore.Json)!;var dt=damaged.AdventurePlayers[story.State.CharacterId].StarterTown!;
        dt.TeamCheckpoint=dt.TeamCheckpoint with{ThroughRevision=dt.Completions[276].PlayerRevision};bool rejected=false;
        try{BusinessStore.Validate(damaged);}catch(InvalidDataException){rejected=true;}Check(rejected,"checkpoint revision tamper rejected");
        await Reject(f,c,StarterStoryOp.TeamCreate,evicted! with{RequestId=Guid.NewGuid().ToString("N")},"starter_revision_stale");
        await Reject(f,c,StarterStoryOp.TeamCreate,evicted! with{RequestId=Guid.NewGuid().ToString("N"),ExpectedRevision=story.State.Revision},"starter_team_operation_id");
        story=await Story(c,StarterStoryOp.TeamDisband,TeamIntent(story));Check(story.Accepted&&story.State!.StarterTown!.Team is null,"disband remains possible beyond257");
        story=await Story(c,StarterStoryOp.TeamCreate,TeamIntent(story));Check(story.Accepted&&story.State!.StarterTown!.Team is not null,"create remains possible beyond257");
        story=await Open(c,"yesou");Check(story.Menu!.Tasks.Single(t=>t.TaskId==277).CanFinish,"rolling history preserves actual277 condition");
    }
}
