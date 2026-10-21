using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Source/native binding only. No ordinary learning, wire or gameplay admission.
public partial class GunsaoSourceActionProbe : Node3D
{
    private int checks;
    private void Check(bool yes,string name){if(!yes)throw new InvalidDataException(name);checks++;GD.Print("PASS GUNSAO_ACTION "+name);}
    public override async void _Ready()
    {
        try
        {
            // Reflection selects only the newly added internal source loader so this QA
            // can also be signature-checked against the old frozen Client metadata.
            // Runtime still invokes the real byte-pinned loader in this assembly.
            var loader=typeof(ZhanmoSourceData).GetMethod("LoadGunsaoCandidate",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)??throw new InvalidDataException("gunsao_loader_missing");
            var data=(ZhanmoSourceData)(loader.Invoke(null,null)??throw new InvalidDataException("gunsao_loader_null"));
            Check(data.ClipName=="skill_gb_2003_m1"&&data.SourceKeyExtent==.9333334&&data.PlaybackDurationSeconds==.9333334,"exact original clip and full tail with all700ms cast segment");
            Check(data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==1180,"all123 tracks41 paths1180 keys retained");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            uint guid=MobileRootWeaponInventoryCatalog.WireGuid(42,1009);
            var projection=OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=1009,Guid=guid,SerialNumber=guid,Count=1,Owner=42,Creator=42}}]);
            actor.SetCombatTestEquipmentAppearance(projection.Weapon);actor._Process(.01);
            Check(projection.UnmappedItems==0&&actor.EquippedAppearanceResource=="wea_stick_4"&&actor.EquippedAppearanceAttachmentCount==1,"real ordinary1009 model projection not borrowed sword or staff");
            Check(actor.TryReserveZhanmoAnimationOwner(out long lease),"real actor allocates finite original action lease");
            var sampler=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(sampler);
            Check(sampler.Initialize(actor,data,lease)&&sampler.BoundTrackCount==123,"all123 original paths bind actual rig");
            Check(actor.CurrentClip==data.ClipName,"source action owns actual native playback");
            foreach(double time in new[]{0,.233,.5,.7,.9,.9333334})
            {
                sampler.Sample(time);
                Check(data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(time)))<1e-5,"Scale"=>p.Scale.DistanceTo(t.Vector(time))<1e-5,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(time)))>.99999,_=>false};}),"all123 native sampled source curves at"+time);
            }
            sampler.Advance(.7);Check(!sampler.Finished&&actor.CurrentClip==data.ClipName,"700ms intermediate does not cut933ms source action");
            sampler.Advance(.233334);Check(sampler.Finished&&sampler.Completed&&actor.CurrentClip=="idle","full source tail naturally releases only its action lease");
            Check(actor.TryReserveZhanmoAnimationOwner(out long next)&&next>lease,"next lease is monotonic");
            var cancel=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(cancel);Check(cancel.Initialize(actor,data,next),"fresh source action binds after prior completion");cancel.Advance(.2);cancel.Stop();
            Check(cancel.Finished&&!cancel.Completed&&actor.CurrentClip=="idle","cancel retires its exact source animation owner");
            Check(actor.TryReserveZhanmoAnimationOwner(out long last),"third owner reserved");var exiting=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(exiting);Check(exiting.Initialize(actor,data,last),"third source instance initialized");RemoveChild(actor);exiting.Advance(.1);Check(exiting.Finished,"actual actor tree exit makes original sampler inert");actor.QueueFree();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"source model cache clean after actual Node lifetime");
            GD.Print("FINALPASS GUNSAO_ACTION "+checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL GUNSAO_ACTION "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Descendants(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var d in Descendants(c))yield return d;}
}
