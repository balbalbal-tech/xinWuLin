using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
int checks=0;bool baseline=args.Contains("--baseline");
void Check(bool b,string label){if(!b)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
(RemoteCombatUnityVisuals Visual,ActorView Caster,ActorView Target,Node Renderer,SkillVisualFence Fence) Setup(uint display,long epoch)
{
    var v=new RemoteCombatUnityVisuals();var f=new SkillVisualFence(43,epoch,1);var c=new ActorView{EntityId=43};var t=new ActorView{EntityId=28732};
    Check(v.Activate(f),$"{display} actual renderer context active");
    Check(v.PlayChant(display,f,1,1,c),$"{display} actual chant admitted");
    Node renderer=display==11069?v.Children.OfType<LuohanUnityVisuals>().Single():v.Children.OfType<JiayeUnityVisuals>().Single();
    return(v,c,t,renderer,f);
}
int Active(Node n)=>n is LuohanUnityVisuals l?l.ActiveCount:((JiayeUnityVisuals)n).ActiveCount;
foreach(uint display in new uint[]{11069,11070})
{
    var x=Setup(display,1);var stop=new ActualStopConsumer(x.Visual);
    Check(x.Visual.PlayImpact(display,x.Fence,1,2,x.Caster,x.Target),$"{display} confirmed positive hurt creates actual lifecycle records");
    var sound=x.Renderer.Children.OfType<AudioStreamPlayer>().Single();var impact=x.Renderer.Children.OfType<TrackedNode>().Single();
    stop.Stop(new(display,1,true));
    if(baseline)
    {
        Check(sound.Stopped&&impact.Stopped&&Active(x.Renderer)==0,$"BASELINE REPRODUCED {display} cancelled197 truncates confirmed sound and effect");
        continue;
    }
    Check(!stop.ActionOpen&&stop.ClearedCast==1&&stop.Diagnostic=="actual197_cancelled",$"{display} cancellation still ends exact action and heading");
    Check(!sound.Stopped&&sound.Playing&&!impact.Stopped&&Active(x.Renderer)==2,$"{display} confirmed impact and sound survive cast cancellation");
    Check(x.Caster.Children.OfType<TrackedNode>().Single().Stopped,$"{display} chant animation is stopped");
    Check(x.Visual.PlayChant(display,x.Fence,2,3,x.Caster),$"{display} next explicit cast remains usable");
    stop.Stop(new(display,1,true));
    Check(!x.Caster.Children.OfType<TrackedNode>().Last().Stopped&&!sound.Stopped,$"{display} repeated old branch cannot retire new animation or previous tail");
    sound.FinishNow();impact.FinishNow();
    Check(Active(x.Renderer)==1,$"{display} actual renderer prunes engine-finished tail without guessed timer");
    x.Visual.Invalidate();Check(Active(x.Renderer)==0,$"{display} scope retirement still clears next action");

    var before=Setup(display,2);var beforeStop=new ActualStopConsumer(before.Visual);beforeStop.Stop(new(display,1,true));
    Check(Active(before.Renderer)==0&&before.Renderer.Children.OfType<AudioStreamPlayer>().Count()==0,$"{display} cancellation before hurt invents no tail or sound");

    var normal=Setup(display,3);Check(normal.Visual.PlayImpact(display,normal.Fence,1,2,normal.Caster,normal.Target),$"{display} normal confirmed hurt admitted");
    new ActualStopConsumer(normal.Visual).Stop(new(display,1,false));
    Check(Active(normal.Renderer)==2,$"{display} normal terminal preserves existing behavior");
    var normalSound=normal.Renderer.Children.OfType<AudioStreamPlayer>().Single();
    normal.Visual.Invalidate();Check(normalSound.Stopped&&Active(normal.Renderer)==0,$"{display} disconnect clears even a confirmed tail");

    var gone=Setup(display,4);Check(gone.Visual.PlayImpact(display,gone.Fence,1,2,gone.Caster,gone.Target),$"{display} target-owned impact admitted");
    new ActualStopConsumer(gone.Visual).Stop(new(display,1,true));gone.Target.ExitNow();
    Check(gone.Renderer.Children.OfType<AudioStreamPlayer>().Single().Stopped&&Active(gone.Renderer)==0,$"{display} exact target exit still retires confirmed tail");
}
Console.WriteLine($"{(baseline?"BASELINEPASS":"FINALPASS")} {checks} actual197 branch and production visual lifecycle; resource/engine doubles, no GUI");
