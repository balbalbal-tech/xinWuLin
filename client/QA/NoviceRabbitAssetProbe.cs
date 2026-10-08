using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.QA;
public partial class NoviceRabbitAssetProbe:Node
{
    public override void _Ready()
    {
        try
        {
            NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);
            var a=new ActorView();AddChild(a);a.Initialize(910001,"小白兔",NoviceHuntingAssets.Model,Colors.White,nativePresentation:true);NoviceHuntingAssets.VerifyLoaded(a,false);
            AnimationPlayer? Find(Node node)=>node is AnimationPlayer player?player:node.GetChildren().Select(Find).FirstOrDefault(x=>x is not null);
            var animation=Find(a)??throw new InvalidDataException("missing_animation_player");
            var tracks=new[]{"idle","run","attack","hurt","death"}.Select(name=>{var key=animation.GetAnimationList().Single(k=>k==name||k.EndsWith("/"+name,StringComparison.Ordinal));var clip=animation.GetAnimation(key);return new{name,paths=Enumerable.Range(0,clip.GetTrackCount()).Select(i=>new{path=clip.TrackGetPath(i).ToString(),keys=clip.TrackGetKeyCount(i),distinctValues=Enumerable.Range(0,clip.TrackGetKeyCount(i)).Select(k=>clip.TrackGetKeyValue(i,k).ToString()).Distinct().Count(),first=clip.TrackGetKeyValue(i,0).ToString(),last=clip.TrackGetKeyValue(i,clip.TrackGetKeyCount(i)-1).ToString()}).ToArray()};}).ToArray();
            if(tracks.Any(clip=>clip.paths.Length==0||clip.paths.Any(t=>t.keys<1||t.path.Length==0)||!clip.paths.Any(t=>t.keys>=2&&t.distinctValues>1)))throw new InvalidDataException("unkeyed_original_clip");
            var clips=new[]{"idle","run","attack","hurt","death"}.Select(name=>new{name,tracks=a.TrainingClipTrackCount(name),seconds=a.TrainingClipLength(name)}).ToArray();
            File.WriteAllText(OS.GetEnvironment("NOVICE_RABBIT_PROBE_OUTPUT"),JsonSerializer.Serialize(new{passed=true,model=a.ModelPath,clips,tracks}));
            GD.Print(JsonSerializer.Serialize(clips));GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
}
