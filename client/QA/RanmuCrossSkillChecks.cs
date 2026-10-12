using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Weituo;
namespace Jianxia2.Client.QA;

// Native component negatives, not Saved/TCP evidence. The GS38 R3 parent owns
// the shared Completed/interruption fix; this extends its cases to the GS27 profile.
internal static class RanmuCrossSkillChecks
{
    internal static IReadOnlyList<string> Run(Node3D parent)
    {
        var checks=new List<string>();
        void Check(bool value,string label){if(!value)throw new InvalidDataException("ranmu_cross:"+label);checks.Add(label);}
        ActorView Actor(Node3D root,uint id,string model)
        {var a=new ActorView();root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(Vector3.Zero,false,false,true);return a;}
        foreach(bool ranmuFirst in new[]{true,false})
        {
            var root=new Node3D();parent.AddChild(root);
            var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
            var blade=new ZhanmoUnityVisuals();var fist=new WeituoUnityVisuals();root.AddChild(blade);root.AddChild(fist);
            int bladeCasts=0,fistCasts=0,bladeRetired=0,fistRetired=0;
            try
            {
                if(ranmuFirst)
                {
                    Check(blade.Begin(1,caster,target,_=>bladeCasts++,_=>bladeRetired++,27),"27_to38_original_blade_begin");blade.Advance(1,.1);
                    Check(fist.Begin(1,caster,target,_=>fistCasts++,_=>fistRetired++),"27_to38_independent_fist_takes_actor_lease");
                    blade.Advance(1,.8);
                    Check(!blade.Active&&blade.ActiveNodeCount==0&&bladeCasts==0&&bladeRetired==1,"27_to38_old_clock_and_trail_retired_without_cast");
                    fist.Advance(1,.166);
                    Check(fistCasts==1&&fistRetired==0&&caster.CurrentClip==WeituoSourceData.ClipName,"27_to38_only_new_fist_casts");
                }
                else
                {
                    Check(fist.Begin(1,caster,target,_=>fistCasts++,_=>fistRetired++),"38_to27_original_fist_begin");fist.Advance(1,.1);
                    Check(blade.Begin(1,caster,target,_=>bladeCasts++,_=>bladeRetired++,27),"38_to27_independent_blade_takes_actor_lease");
                    fist.Advance(1,.8);
                    Check(!fist.Active&&fist.ActiveNodeCount==0&&fistCasts==0&&fistRetired==1,"38_to27_old_clock_and_ready_retired_without_cast");
                    blade.Advance(1,.666);
                    Check(bladeCasts==1&&bladeRetired==0&&caster.CurrentClip=="skill_sl_1009_m1","38_to27_only_new_blade_casts");
                }
            }
            finally{blade.Retire(blade.CastOwner);fist.Retire(fist.CastOwner);root.QueueFree();}
        }
        {
            var root=new Node3D();parent.AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
            var blade=new ZhanmoUnityVisuals();root.AddChild(blade);int casts=0,retired=0;
            try
            {
                Check(blade.Begin(1,caster,target,_=>casts++,_=>retired++,27),"27_coarse_natural_begin");blade.Advance(1,2);
                Check(casts==1&&retired==0&&blade.CastDue&&blade.ActiveNodeCount==0&&caster.CurrentClip=="idle","27_coarse_frame_crosses_cast_and_full_tail_without_false_interrupt");
                blade.Advance(1,1);Check(casts==1&&retired==0,"27_coarse_natural_cast_remains_once");
            }
            finally{blade.Retire(blade.CastOwner);root.QueueFree();}
        }
        return checks;
    }
}
