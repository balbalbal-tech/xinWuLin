using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.SkillVisual.Weituo;
namespace Jianxia2.Client.QA;

// Native component negatives, not Saved/TCP evidence. The GS38 R3 parent owns
// the shared Completed/interruption fix; this extends its cases to the GS2359 profile.
internal static class TumoCrossSkillChecks
{
    internal static IReadOnlyList<string> Run(Node3D parent)
    {
        var checks=new List<string>();
        void Check(bool value,string label){if(!value)throw new InvalidDataException("tumo_cross:"+label);checks.Add(label);}
        ActorView Actor(Node3D root,uint id,string model)
        {var a=new ActorView();root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(Vector3.Zero,false,false,true);return a;}
        foreach(bool tumoFirst in new[]{true,false})
        {
            var root=new Node3D();parent.AddChild(root);
            var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
            var blade=new ZhanmoUnityVisuals();var fist=new WeituoUnityVisuals();root.AddChild(blade);root.AddChild(fist);
            int bladeCasts=0,fistCasts=0,bladeRetired=0,fistRetired=0;
            try
            {
                if(tumoFirst)
                {
                    Check(blade.Begin(1,caster,target,_=>bladeCasts++,_=>bladeRetired++,2359),"2359_to38_original_blade_begin");blade.Advance(1,.1);
                    Check(fist.Begin(1,caster,target,_=>fistCasts++,_=>fistRetired++),"2359_to38_independent_fist_takes_actor_lease");
                    blade.Advance(1,.8);
                    Check(!blade.Active&&blade.ActiveNodeCount==0&&!blade.SoundPlaying&&bladeCasts==0&&bladeRetired==1,"2359_to38_old_clock_and_trail_retired_without_cast");
                    fist.Advance(1,.166);
                    Check(fistCasts==1&&fistRetired==0&&caster.CurrentClip==WeituoSourceData.ClipName,"2359_to38_only_new_fist_casts");
                }
                else
                {
                    Check(fist.Begin(1,caster,target,_=>fistCasts++,_=>fistRetired++),"38_to2359_original_fist_begin");fist.Advance(1,.1);
                    Check(blade.Begin(1,caster,target,_=>bladeCasts++,_=>bladeRetired++,2359),"38_to2359_independent_blade_takes_actor_lease");
                    fist.Advance(1,.8);
                    Check(!fist.Active&&fist.ActiveNodeCount==0&&fistCasts==0&&fistRetired==1,"38_to2359_old_clock_and_ready_retired_without_cast");
                    blade.Advance(1,.666);
                    Check(bladeCasts==1&&bladeRetired==0&&caster.CurrentClip=="skill_sl_1005_m1","38_to2359_only_new_blade_casts");
                }
            }
            finally{blade.Retire(blade.CastOwner);fist.Retire(fist.CastOwner);root.QueueFree();}
        }
        {
            var root=new Node3D();parent.AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
            var blade=new ZhanmoUnityVisuals();root.AddChild(blade);int casts=0,retired=0;
            try
            {
                Check(blade.Begin(1,caster,target,_=>casts++,_=>retired++,2359),"2359_coarse_natural_begin");blade.Advance(1,2);
                Check(casts==1&&retired==0&&blade.CastDue&&blade.ActiveNodeCount==0&&caster.CurrentClip=="idle","2359_coarse_frame_crosses_cast_and_full_tail_without_false_interrupt");
                blade.Advance(1,1);Check(casts==1&&retired==0,"2359_coarse_natural_cast_remains_once");
            }
            finally{blade.Retire(blade.CastOwner);root.QueueFree();}
        }
        foreach(int other in new[]{24,27}) foreach(bool tumoFirst in new[]{true,false})
        {
            var root=new Node3D();parent.AddChild(root);var caster=Actor(root,10,ZhanmoSourceData.MaleModelPath);
            var target=Actor(root,105004,"res://assets/characters/monster_10019.gltf");
            var first=new ZhanmoUnityVisuals();var second=new ZhanmoUnityVisuals();root.AddChild(first);root.AddChild(second);
            int firstSkill=tumoFirst?2359:other,secondSkill=tumoFirst?other:2359,oldCasts=0,newCasts=0,oldRetired=0;
            string label=firstSkill+"_to_"+secondSkill;
            try
            {
                Check(first.Begin(1,caster,target,_=>oldCasts++,_=>oldRetired++,firstSkill),label+"_first_independent_wrapper");first.Advance(1,.1);
                Check(second.Begin(1,caster,target,_=>newCasts++,_=>{},secondSkill),label+"_new_wrapper_takes_actor_lease");
                first.Advance(1,.8);
                Check(!first.Active&&first.ActiveNodeCount==0&&!first.SoundPlaying&&oldCasts==0&&oldRetired==1,label+"_old_clock_trail_and_sound_retired");
                first.Retire(1);second.Advance(1,.666);
                Check(second.Active&&newCasts==1&&caster.CurrentClip==(secondSkill==2359?"skill_sl_1005_m1":secondSkill==27?"skill_sl_1009_m1":"act_j2_m1"),label+"_only_new_owner_casts");
            }
            finally{first.Retire(first.CastOwner);second.Retire(second.CastOwner);root.QueueFree();}
        }
        return checks;
    }
}
