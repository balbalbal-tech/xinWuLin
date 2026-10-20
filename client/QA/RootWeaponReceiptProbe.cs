using Godot;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Tumo;
using Jianxia2.Client.SkillVisual.RootWeapons;
namespace Jianxia2.Client.QA;

// Actual original m1 actor, ordinary equipment projection and ordinary receipt
// controller, but synthetic admitted receipts. TCP authority is a separate test.
public partial class RootWeaponReceiptProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS WEAPON_RECEIPT "+label);}
    private static IEnumerable<Node> Nodes(Node root){yield return root;foreach(Node child in root.GetChildren())foreach(var n in Nodes(child))yield return n;}
    private static bool HasStreamLength(Node root,double length)
    {
        foreach(var player in Nodes(root).OfType<AudioStreamPlayer>())
        {
            // The inspector owns this temporary C# RefCounted wrapper. Player
            // retains its native stream independently until normal retirement.
            using var stream=player.Stream;
            if(stream is not null&&Math.Abs(stream.GetLength()-length)<1e-8)return true;
        }
        return false;
    }
    public override async void _Ready()
    {
        try
        {
            foreach(var spec in MobilePlayerRootWeaponContract.All)
            {
                int gs=spec.GsSkillId,display=spec.ClientSkillId;var definition=MobilePlayerRootWeaponContract.Definition(spec);
                var source=RootWeaponPresentationProfile.Load(definition);
                Check(source.Tracks.Count==123&&source.ClipName==(gs==116?"skill_gb_2001_m1":"skill_ym_01_m1")&&definition.ManaCost==3&&definition.NormalStopMilliseconds==(gs==116?701:1534),gs+" exact source identity123 tracks and typedMP3 stop");
                var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
                actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
                uint guid=MobileRootWeaponInventoryCatalog.WireGuid(42,spec.ItemType);
                var projection=OrdinaryPlayerEquipmentAppearance.Select([new(){Slot=10,Item=new(){TypeId=spec.ItemType,Guid=guid,SerialNumber=guid,Count=1,Owner=42,Creator=42}}]);
                Check(projection.UnmappedItems==0&&projection.Weapon?.UnityItem==spec.ItemType,gs+" real ordinary Type selects source weapon not invented model");
                actor.SetCombatTestEquipmentAppearance(projection.Weapon);actor._Process(.01);
                Check(actor.SourceMeshCount==5&&actor.EquippedAppearanceAttachmentCount==1&&actor.EquippedAppearanceResource==(gs==116?"wea_stick_4":"wea_spear_4"),gs+" actual mesh remains ordinary equipped authority");
                var target=new ActorView();AddChild(target);target.Initialize(28733,"",HumanoidImpactTargets.Model,Colors.White,true);target.SetProcess(false);target.UpdateState(Vector3.Zero,false,false,true);
                var visual=new TumoDemoReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
                TumoDemoVisualIdentity Root(long owner,bool stages=true)
                {
                    visual.Retire();var id=new TumoDemoVisualIdentity(new object(),new object(),new object(),(uint)owner,(ulong)(1000+owner),definition,true);
                    if(!visual.BindAccepted188(owner,id,actor))throw new InvalidDataException("weapon receipt bind");
                    if(stages&&(!visual.Observe(owner,id,1,193,0)||!visual.Observe(owner,id,2,194,checked((int)definition.ChannelMilliseconds))||!visual.Observe(owner,id,3,195,checked((int)definition.CastMilliseconds))))throw new InvalidDataException("weapon receipt stages");
                    return id;
                }
                var first=Root(1,false);Check(visual.ActionCount==0&&visual.PlayingSoundCount==0,gs+"188 predicts neither action nor audio");
                Check(!visual.Observe(1,first,1,194,checked((int)definition.ChannelMilliseconds)),gs+" channel before chant rejected");
                Check(visual.Observe(1,first,2,193,0)&&visual.ActionCount==1&&actor.CurrentClip==source.ClipName,gs+"193 starts own original action once");
                var sampler=Nodes(actor).OfType<ZhanmoSourceAnimation>().Single(a=>!a.Finished);
                Check(sampler.BoundTrackCount==123&&!visual.Observe(1,first,3,193,0),gs+" all original paths and duplicate193 suppressed");
                actor._Process(.01);Check(!sampler.Finished&&actor.CurrentClip==source.ClipName,gs+" idle never overwrites source animation lease");
                Check(!visual.ObserveConfirmedDamage(1,first,4,2,9,target,()=>true),gs+" unconfirmed early176 cannot play sound");
                Check(!visual.Observe(1,first,4,194,checked((int)definition.ChannelMilliseconds+1)),gs+" wrong stage timing rejected");
                Check(visual.Observe(1,first,5,194,checked((int)definition.ChannelMilliseconds))&&visual.ChannelSoundCount==1,gs+" original soundGo at actual194 Channel once");
                Check(!visual.Observe(1,first,6,194,checked((int)definition.ChannelMilliseconds))&&visual.ChannelSoundCount==1,gs+" duplicate194 no sound replay");
                using(var sound=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),RootWeaponPresentationProfile.ChannelSound(display),default,32768)))
                    Check(sound is not null&&HasStreamLength(visual,sound.GetLength()),gs+" actual original Ogg channel stream");
                Check(visual.Observe(1,first,7,195,checked((int)definition.CastMilliseconds))&&visual.ActionCount==1&&visual.DamageSoundCount==0&&!Nodes(visual).OfType<MeshInstance3D>().Any(),gs+"195 no action replay or fabricated unresolved trail geometry");
                Check(!visual.ObserveConfirmedDamage(1,first with{TargetCreation=new object()},8,2,9,target,()=>true),gs+" wrong target lifetime rejected");
                Check(visual.ObserveConfirmedDamage(1,first,8,2,9,target,()=>true)&&visual.DamageSoundCount==(gs==116?0:1),gs+" exact positive176 source hit sound or original silent stick");
                if(gs==722)
                    using(var hit=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),RootWeaponPresentationProfile.SpearDamageSoundPath,default,32768)))
                        Check(hit is not null&&HasStreamLength(visual,hit.GetLength()),gs+" exact original yjpfqB damage stream");
                Check(!visual.ObserveConfirmedDamage(1,first,9,2,9,target,()=>true)&&!visual.ObserveConfirmedDamage(1,first,9,2,9,target,()=>true,2),gs+" duplicate and unsupported child ordinal rejected");
                sampler.Sample(source.SourceKeyExtent);
                Check(source.Tracks.All(t=>{var pose=sampler.ReadBoundPose(t.Path);if(pose is null)return false;var v=t.Kind=="Rotation"?Vector3.Zero:t.Vector(source.SourceKeyExtent);return t.Kind switch{"Position"=>pose.Position.DistanceTo(ZhanmoSourceData.Reflect(v))<1e-5,"Scale"=>pose.Scale.DistanceTo(v)<1e-5,"Rotation"=>Math.Abs(pose.Rotation.Dot(t.Rotation(source.SourceKeyExtent)))>.99999,_=>false};}),gs+" all123 native endpoint poses exact original full tail");
                visual.Advance(source.SourceKeyExtent);Check(sampler.Completed&&actor.CurrentClip=="idle"&&visual.Active,gs+" original full tail ends without invented197");
                Check(visual.Observe(1,first,10,197)&&!visual.Active&&!visual.ObserveConfirmedDamage(1,first,11,2,9,target,()=>true),gs+" actual197 retires root and new damage");
                var zero=Root(2);int sounds=visual.DamageSoundCount;
                Check(!visual.ObserveConfirmedDamage(2,zero,4,2,0,target,()=>true)&&!visual.ObserveConfirmedDamage(2,zero,5,2,9,target,()=>true)&&visual.DamageSoundCount==sounds,gs+" zero consumes exact primary and prevents late replay");
                var miss=Root(3);Check(!visual.ObserveConfirmedDamage(3,miss,4,1,0,target,()=>true)&&visual.DamageSoundCount==sounds,gs+" source miss is silent");
                var canceled=Root(4,false);visual.Observe(4,canceled,1,193,0);Check(visual.Observe(4,canceled,2,197,isCanceled:true)&&actor.CurrentClip=="idle"&&!visual.Observe(4,canceled,3,194,checked((int)definition.ChannelMilliseconds)),gs+" matching cancel releases lease and future audio");
                var damage=Root(5);visual.ObserveConfirmedDamage(5,damage,4,2,9,target,()=>true);int playing=visual.PlayingSoundCount;
                Check(visual.Observe(5,damage,5,197,isCanceled:true)&&(gs==116||visual.PlayingSoundCount<playing),gs+" cancellation revokes its own confirmed hit tail");
                var exit=Root(6);RemoveChild(actor);Check(!visual.Active&&visual.PlayingSoundCount==0,gs+" caster tree exit retires all owned action audio");
                actor.QueueFree();target.QueueFree();visual.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"source model ownership cleanup");GD.Print("FINALPASS WEAPON_RECEIPT "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL WEAPON_RECEIPT "+e);GetTree().Quit(1);}
    }
}
