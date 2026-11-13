using Jianxia2.Client.Business;
internal static class Program
{
    static void Need(bool ok){if(!ok)throw new InvalidOperationException("approach contract");}
    static void Sent(BusinessMain p,int skill,int level)
    {
        Need(p.Attempts.Count==1);var r=p.Attempts[0];
        Need(r.Action=="cast-skill"&&r.SkillId==skill&&r.SkillLevel==level&&r.TargetId==105004&&r.TargetGeneration==1&&r.ExpectedTargetRevision==1);
    }
    public static int Main()
    {
        try
        {
            var p=BusinessMain.Fresh(true);p.Start();Sent(p,200,3);
            Need(p.Moves.Count==0&&!p.Pending&&!p.MouseArmed);
            p=BusinessMain.Fresh();p.Start();Need(p.Moves.Count==1&&p.Pending&&p.Attempts.Count==0&&!p.MouseArmed);
            p.Tick();p.Arrive();p._pendingCombatTest="read-only";p.Tick();Need(p.Pending&&p.Attempts.Count==0);
            p._pendingCombatTest=null;p.Tick();p.Tick();Sent(p,200,3);Need(!p.Pending&&p.Moves.Count==1);
            Console.WriteLine("PASS exact_skill_near_and_single_arrival");

            foreach(Action<BusinessMain> cancel in new Action<BusinessMain>[]{
                x=>x.Cancel(),x=>Need(x.TargetDown()),x=>x._ui.ModalOpen=true,x=>x.WindowValue.Focused=false,
                x=>x.Owner=false,x=>x._combatTestState=x._combatTestState! with{Hp=0},
                x=>x.Monster=x.Monster with{Generation=2},x=>x.Monster=x.Monster with{Hp=0,Lifecycle="dead"},
                x=>x.Skills[200]=new(2,2,"downgraded"),x=>x.Skills[200]=new(9,9,"disabled",false),
                x=>x.Mutation=true,x=>x._adventureSequence++})
            {
                p=BusinessMain.Fresh();p.Start();p.Arrive();cancel(p);p.Tick();
                Need(!p.Pending&&p.Attempts.Count==0&&p.Moves.Count==1);
            }
            Console.WriteLine("PASS cancellation_and_stale_owner_target_skill");

            p=BusinessMain.Fresh();p.OnMove=()=>{p._pendingAdventureMovement=null;p.Start(600,2);};
            p.Start();Need(p.Pending&&p.Moves.Count==2&&p.Attempts.Count==0);
            p.Arrive();p.Tick();p.Tick();Sent(p,600,2);Need(!p.Pending);
            Console.WriteLine("PASS reentrant_new_request_retains_its_owner");

            p=BusinessMain.Fresh();p._adventure.Map!.Safe=false;p.Start();Need(!p.Pending&&p.Moves.Count==0&&p.Attempts.Count==0);
            p=BusinessMain.Fresh();p.OnMove=()=>p._pendingAdventureMovement=null;p.Start();Need(!p.Pending&&p.Attempts.Count==0);
            p=BusinessMain.Fresh();p.Start();p.Arrive();p.SendAccepted=false;p.Tick();p.Tick();Sent(p,200,3);Need(!p.Pending&&p.Moves.Count==1);
            p=BusinessMain.Fresh(true);p.Resources=false;p.Start();Need(p.Moves.Count==0&&p.Attempts.Count==0);
            Console.WriteLine("PASS failed_plan_send_and_existing_gate");
            // Only the queue is controlled; the write/replace/token methods are exact production slices.
            Godot.Callable.Drain();p=BusinessMain.Fresh();p.Start();
            var waiting=p._ui.AdventureNotice;p.Cancel();Need(!p.Pending&&p._ui.AdventureNotice==waiting);
            Godot.Callable.Drain();Need(p._ui.AdventureNotice=="已放弃上一项尚未发出的技能（新操作或当前状态已变化）。"&&p.Attempts.Count==0);
            p=BusinessMain.Fresh();p.Start();waiting=p._ui.AdventureNotice;p.Cancel();
            p._ui.SetAdventureNotice(waiting);Godot.Callable.Drain();
            Need(p._ui.AdventureNotice==waiting&&!p.Pending&&p.Attempts.Count==0);
            Console.WriteLine("PASS owned_feedback_deferred_and_newer_equal_text");

            p=BusinessMain.Fresh();p._ui.RenderHook=()=>{p._pendingAdventureMovement=null;p.Start(600,2);};
            p.Start();Need(p.Pending&&p.Moves.Count==2&&p.Attempts.Count==0);
            Need(p._ui.AdventureNotice=="已请求靠近以施放replacement 2级一次；等待停止及位置确认，改换操作会放弃尚未发出的施放。");
            p.Cancel();Godot.Callable.Drain();
            Need(!p.Pending&&p.Attempts.Count==0&&p._ui.AdventureNotice=="已放弃上一项尚未发出的技能（新操作或当前状态已变化）。");
            Console.WriteLine("PASS reentrant_notice_preserves_new_intent_feedback");
            Console.WriteLine("RESULT groups=6");return 0;
        }
        catch(Exception e){Console.Error.WriteLine("FAIL "+e.Message);return 1;}
    }
}
