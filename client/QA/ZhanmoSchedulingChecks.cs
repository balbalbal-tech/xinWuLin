using Godot;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Synthetic Saved protocol records for scheduling negatives only. Each enters
// the unchanged strict five-argument receipt consumer. Normal HUD/TCP is separate.
internal static class ZhanmoSchedulingChecks
{
    internal static IReadOnlyList<string> Run(Node3D root)
    {
        var checks=new List<string>();
        void Check(bool value,string label){if(!value)throw new InvalidDataException("zhanmo_schedule:"+label);checks.Add(label);}
        var binding=WenshuReceiptFixture.binding;
        string learned=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("24:1"))).ToLowerInvariant();
        var before=WenshuReceiptFixture.baseline with { EquippedWeaponType=3, LearnedSkillCount=1,
            LearnedSkillsSha256=learned,SkillCatalogSha256=new string('d',64) };
        CombatTestLearnedExecutionSkill[] skills=[new(24,1,1,true,false,"test-proxy-single-impact",8,11036)];
        var receipt=new CombatTestVisualReceipts();var projection=new CombatTestMonsterProjection();
        Check(receipt.Bind(binding)&&receipt.ObserveSnapshot(binding,before)&&projection.Bind(binding)&&projection.TryApply(binding,before),"strict_synthetic_baseline");
        ActorView Create(uint id,string model){var a=new ActorView();root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(Vector3.Zero,false,false,true);return a;}
        var caster=Create(binding.CharacterId,ZhanmoSourceData.MaleModelPath);
        var first=Create(105004,"res://assets/characters/monster_10019.gltf");
        var second=Create(105001,"res://assets/characters/monster_10025.gltf");
        var adapter=new CombatTestVisualAdapter{AutomaticAdvance=false};root.AddChild(adapter);
        Check(adapter.Activate(binding,before.Combat!.Epoch),"current_adapter_activation");
        var results=new List<CombatTestVisualResult>();int releases=0,cancelled=0;
        adapter.DeferredPresentationCompleted+=r=>{if(r.Diagnostic=="zhanmo_default_cast_point;go_hit_addressable_unbound")results.Add(r);else if(r.Diagnostic=="zhanmo_owner_retired_before_default_cast")cancelled++;};
        adapter.PresentationHoldChanged+=()=>
        {
            releases++;
            // Same terminal reconciliation rule as the real Adventure join.
            var m=projection.Frame!.Monsters.Single(m=>m.EntityId==105004);
            if(!adapter.HoldsZhanmoLife(projection.Frame,m,first))first.ReconcileActiveSkillLife(!m.Alive);
        };
        (CombatTestActionRequest,CombatTestReply) Saved(CombatTestState old,long target,char op)
        {
            var targetBefore=old.Combat!.Monsters.Single(m=>m.EntityId==target);
            var q=WenshuReceiptFixture.Command(24) with{RequestId=new string(op,32),OperationId=new string(op,32),
                TargetId=target,ExpectedTargetRevision=targetBefore.Revision,ExpectedActorRevision=old.ActorRevision,
                ExpectedPlayerRevision=old.PlayerRevision,ExpectedTestRevision=old.Revision};
            var ev=new List<CombatTestCombatEvent>();
            void Add(string kind,int damage,int hpBefore,int hpAfter)=>ev.Add(new(old.Combat.LastEventId+ev.Count+1,q.OperationId,kind,24,1,target,1,damage,hpBefore,hpAfter,old.Hp,old.Hp,old.Mana,old.Mana-1,1000));
            Add("Cast",0,targetBefore.Hp,targetBefore.Hp);Add("Damage",targetBefore.Hp,targetBefore.Hp,0);Add("Hurt",0,0,0);Add("Death",0,0,0);Add("Completed",0,0,0);
            var state=old with{Revision=old.Revision+1,ActorRevision=old.ActorRevision+1,PlayerRevision=old.PlayerRevision+1,Mana=old.Mana-1,
                Combat=old.Combat with{Monsters=old.Combat.Monsters.Select(m=>m.EntityId==target?m with{Revision=m.Revision+1,Hp=0,Lifecycle="dead"}:m).ToArray(),Events=ev,LastEventId=ev[^1].EventId}};
            return(q,new CombatTestReply{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state});
        }
        try
        {
            var(q1,r1)=Saved(before,105004,'a');
            var c1=CombatTestLearnedExecutionContext.Capture(before,binding.MovementSession,skills,24);
            Check(receipt.TryConsume(binding,r1,q1,c1,out var b1)&&b1.SourceClientSkillId==11036,"first_strict_five_argument_receipt");
            var v1=adapter.Play(b1,caster,1,first,1);projection.TryApply(binding,r1.State);
            Check(v1.FeedbackDeferred&&adapter.HoldsZhanmoLife(projection.Frame!,projection.Frame!.Monsters.Single(m=>m.EntityId==105004),first)&&!first.Dead,"first_canonical_dead_pose_held");
            var(q2,r2)=Saved(r1.State!,105001,'b');
            var c2=CombatTestLearnedExecutionContext.Capture(r1.State,binding.MovementSession,skills,24);
            Check(receipt.TryConsume(binding,r2,q2,c2,out var b2),"second_strict_five_argument_receipt");
            // No Advance or natural process occurred: both accepted results are
            // delivered in the same process frame, not a gameplay retry.
            var v2=adapter.Play(b2,caster,1,second,1);projection.TryApply(binding,r2.State);
            Check(v2.FeedbackDeferred&&results.Count==0&&cancelled==1&&adapter.DeathCount==0&&adapter.HurtCount==0,"supersession_never_invents_early_cast_point");
            Check(first.Dead&&releases==1&&!adapter.HoldsZhanmoLife(projection.Frame!,projection.Frame!.Monsters.Single(m=>m.EntityId==105004),first),"superseded_hold_reconciles_canonical_terminal");
            Check(adapter.ZhanmoFeedbackPending&&!second.Dead&&adapter.ChantCount==2,"new_owner_keeps_own_pending_presentation");
            var replay=adapter.Play(b2,caster,1,second,1);
            Check(!replay.CastPlayed&&adapter.ChantCount==2&&adapter.ZhanmoFeedbackPending,"duplicate_batch_does_not_cancel_current_owner");
            adapter.Advance(.665);Check(results.Count==0&&!second.Dead,"new_owner_no_early_feedback");
            adapter.Advance(.001);Check(results.Count==1&&results[0].Receipt.OperationId==q2.OperationId&&second.Dead&&adapter.DeathCount==1,"only_new_owner_cast_point_feedback");
            adapter.Advance(.2);Check(results.Count==1&&adapter.DeathCount==1,"completed_owner_does_not_repeat");
        }
        finally{adapter.Invalidate();root.QueueFree();}
        return checks;
    }
}
