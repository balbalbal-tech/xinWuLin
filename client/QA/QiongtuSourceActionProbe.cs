using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Source/native binding only. No ordinary learning, wire or gameplay admission.
public partial class QiongtuSourceActionProbe : Node3D
{
    private int checks;
    private void Check(bool yes,string name){if(!yes)throw new InvalidDataException(name);checks++;GD.Print("PASS QIONGTU_ACTION "+name);}
    public override async void _Ready()
    {
        try
        {
            // Reflection selects only the newly added internal source loader so this QA
            // can also be signature-checked against the old frozen Client metadata.
            // Runtime still invokes the real byte-pinned loader in this assembly.
            var loader=typeof(ZhanmoSourceData).GetMethod("LoadQiongtuCandidate",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)??throw new InvalidDataException("qiongtu_loader_missing");
            var data=(ZhanmoSourceData)(loader.Invoke(null,null)??throw new InvalidDataException("qiongtu_loader_null"));
            Check(data.ClipName=="skill_gb_2004_m1"&&data.SourceKeyExtent==.8333334&&data.PlaybackDurationSeconds==.8333334,"exact original clip and full tail not truncated to598ms stage total");
            Check(data.Tracks.Count==126&&data.Tracks.Select(t=>t.Path).Distinct().Count()==42&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==973,"all126 tracks42 paths973 keys retained");
            Check(data.Tracks.Count(t=>t.Path=="\u3000\ue813\ue811")==3,"original PUA node is not dropped or renamed to guessed bone");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            uint guid=MobileRootWeaponInventoryCatalog.WireGuid(42,1009);
            var projection=OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=1009,Guid=guid,SerialNumber=guid,Count=1,Owner=42,Creator=42}}]);
            actor.SetCombatTestEquipmentAppearance(projection.Weapon);actor._Process(.01);
            Check(projection.UnmappedItems==0&&actor.EquippedAppearanceResource=="wea_stick_4"&&actor.EquippedAppearanceAttachmentCount==1,"real ordinary1009 model projection not borrowed sword or staff");
            var pua=Descendants(actor).OfType<Node3D>().Single(n=>n.Name.ToString()=="\u3000\ue813\ue811");var initial=pua.Transform;
            Check(actor.TryReserveZhanmoAnimationOwner(out long lease),"real actor allocates finite original action lease");
            var sampler=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(sampler);
            Check(sampler.Initialize(actor,data,lease)&&sampler.BoundTrackCount==126,"all126 original paths bind actual rig including real PUA node");
            Check(actor.CurrentClip==data.ClipName&&sampler.ReadBoundPose("\u3000\ue813\ue811") is not null,"source action owns playback and PUA track binds natively");
            foreach(double time in new[]{0,.166,.332,.598,.7,.8333334})
            {
                sampler.Sample(time);
                Check(data.Tracks.All(t=>{var p=sampler.ReadBoundPose(t.Path);if(p is null)return false;return t.Kind switch{"Position"=>p.Position.DistanceTo(ZhanmoSourceData.Reflect(t.Vector(time)))<1e-5,"Scale"=>p.Scale.DistanceTo(t.Vector(time))<1e-5,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(time)))>.99999,_=>false};}),"all126 native sampled source curves at"+time);
            }
            Check(pua.Transform.IsEqualApprox(initial),"three additional constant source channels preserve original PUA model transform");
            sampler.Advance(.598);Check(!sampler.Finished&&actor.CurrentClip==data.ClipName,"stage598ms does not prematurely cut833ms source action");
            sampler.Advance(.235334);Check(sampler.Finished&&sampler.Completed&&actor.CurrentClip=="idle","full source tail naturally releases only its action lease");
            Check(pua.Transform.IsEqualApprox(initial),"normal stop retains unchanged original extra mesh-node transform");
            Check(actor.TryReserveZhanmoAnimationOwner(out long next)&&next>lease,"next lease is monotonic");
            var cancel=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(cancel);Check(cancel.Initialize(actor,data,next),"fresh source action binds after prior completion");cancel.Advance(.2);cancel.Stop();
            Check(cancel.Finished&&!cancel.Completed&&actor.CurrentClip=="idle"&&pua.Transform.IsEqualApprox(initial),"cancel retires source owner without leftover PUA pose");
            Check(actor.TryReserveZhanmoAnimationOwner(out long last),"third owner reserved");var exiting=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(exiting);Check(exiting.Initialize(actor,data,last),"third source instance initialized");RemoveChild(actor);exiting.Advance(.1);Check(exiting.Finished,"actual actor tree exit makes original sampler inert");actor.QueueFree();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"source model cache clean after actual Node lifetime");
            GD.Print("FINALPASS QIONGTU_ACTION "+checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL QIONGTU_ACTION "+e);GetTree().Quit(1);}
    }
    private static IEnumerable<Node> Descendants(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var d in Descendants(c))yield return d;}
}
