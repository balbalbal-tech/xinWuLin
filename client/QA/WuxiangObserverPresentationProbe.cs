using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Wuxiang;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.QA;
// Native renderer/actor isolation with synthetic already-validated public receipts.
// Actual server/client/scope and packet identities are tested separately by TCP.
public partial class WuxiangObserverPresentationProbe : Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS WUXIANG_OBSERVER_NATIVE "+label);}
    private static IEnumerable<Node> Nodes(Node node){yield return node;foreach(Node c in node.GetChildren())foreach(var n in Nodes(c))yield return n;}
    public override async void _Ready()
    {
        try
        {
            ActorView Actor(uint id){var a=new ActorView();AddChild(a);a.Initialize(id,"",TrainingAssets.Model,Colors.White,true);a.SetProcess(false);a.ConfigureDirectSourceLocomotion();a.UpdateState(Vector3.Zero,false,false,true);a._Process(.01);return a;}
            var caster=Actor(42);var watcher=Actor(43);
            Check(caster.EntityId==42&&watcher.EntityId==43&&caster.SourceMeshCount==4&&watcher.SourceMeshCount==4,"two distinct real male1011 actors");
            var visual=new WuxiangReceiptPresentation{AutomaticAdvance=false};AddChild(visual);
            object remoteCreation=new();long seq=0;uint serial=1;
            MobileWuxiangVisualEvent Receipt(ushort op,bool cancel=false)=>new(++seq,3,remoteCreation,ObjGuid.Create(42,11),serial,(42UL<<32)|0x40000000UL|serial,op,cancel);
            Check(visual.Observe(Receipt(193),caster)&&visual.ActionCount==1,"public193 source action binds only caster");
            Check(caster.CurrentClip=="skill_sl_2006_m1"&&watcher.CurrentClip=="idle"&&!Nodes(watcher).OfType<ZhanmoSourceAnimation>().Any(),"observer own avatar stays idle");
            Check(visual.Observe(Receipt(194),caster)&&visual.Observe(Receipt(195),caster)&&visual.SoundCount==1,"source Go audio once on public195");
            var sound=Nodes(visual).OfType<AudioStreamPlayer>().Single();
            using(var decoded=sound.Stream)
                Check(sound.Playing&&decoded is AudioStreamOggVorbis&&Math.Abs(decoded.GetLength()-1.9736961126327515)<1e-9,"original native Ogg playback");
            var old=Receipt(197);Check(!visual.Observe(old with{Hero=new object()},caster)&&visual.Active,"foreign creation terminal cannot stop current actor");
            Check(!visual.Observe(old,watcher)&&visual.Active,"wrong actor terminal fenced");
            Check(visual.Observe(Receipt(197),caster)&&!visual.Active&&sound.Playing,"normal terminal keeps exact owned audio tail");
            visual.Retire();Check(!sound.Playing,"remote scope retirement stops tail");
            serial++;Check(visual.Observe(Receipt(193),caster)&&visual.Observe(Receipt(194),caster)&&visual.Observe(Receipt(195),caster),"second public root");
            Check(visual.Observe(Receipt(197,true),caster)&&Nodes(visual).OfType<AudioStreamPlayer>().All(a=>!a.Playing),"public movement cancellation stops owned audio");
            serial++;Check(visual.Observe(Receipt(193),caster),"third public root");
            visual.Retire();remoteCreation=new();Check(!visual.Observe(Receipt(195),caster)&&!visual.Active,"new creation cannot resume retired193");
            serial++;Check(visual.Observe(Receipt(193),caster),"new original193 admits replacement creation");
            RemoveChild(caster);caster.QueueFree();Check(!visual.Active,"caster actor exit retires observed animation");
            Check(watcher.CurrentClip=="idle"&&!Nodes(visual).Any(n=>n is MeshInstance3D or GpuParticles3D),"no observer self animation or invented shield particles");
            visual.QueueFree();watcher.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);SourceModelLoader.Clear();
            GD.Print("WUXIANG_OBSERVER_NATIVE_FINALPASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("WUXIANG_OBSERVER_NATIVE_FAIL "+e);GetTree().Quit(1);}
    }
}
