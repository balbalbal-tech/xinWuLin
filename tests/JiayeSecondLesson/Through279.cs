using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private async Task Through279(TrainingHostFixture f,TrainingHostWire c)
    {
        var story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Accept,Intent(story,274));Check(story.Accepted,"accept274");
        story=await Story(c,StarterStoryOp.TeacherOther,new StarterStoryCommand {ExpectedRevision=story.State!.Revision,Session=story.Menu!.Session});Check(story.Accepted,"actual teacher3378 flag");
        story=await Story(c,StarterStoryOp.Finish,Intent(story,274));Check(story.Accepted,"finish274");
        foreach(var s in new[]{(Id:275,From:"martial-teacher",To:"restaurant"),(Id:276,From:"restaurant",To:"escort"),(Id:277,From:"escort",To:"yesou"),(Id:278,From:"yesou",To:"storage")})
        {
            story=await Open(c,s.From);story=await Story(c,StarterStoryOp.Accept,Intent(story,s.Id));Check(story.Accepted,"accept"+s.Id);
            await WalkNpc(f,c,s.To);story=await Open(c,s.To);
            if(s.Id==277) {story=await Story(c,StarterStoryOp.TeamCreate,new StarterTownTeamRequest {ExpectedRevision=story.State!.Revision,OperationId=story.State.Revision.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+Guid.NewGuid().ToString("N")});Check(story.Accepted,"real owned solo team for277");}
            story=await Story(c,StarterStoryOp.Finish,Intent(story,s.Id));Check(story.Accepted,"finish"+s.Id);
        }
        Check(story.State is {Experience:1110,Cash:850,Task3359:16},"genuine261–278 balances");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,279));Check(story.Accepted,"genuine279 adoption");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"novice_actual_items_required");
    }
}
