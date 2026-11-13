using Godot;
using Jianxia2.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Jianxia2.Client.UI
{
    public partial class GameUi
    {
        internal static readonly List<string> Completed=new();
        internal static readonly List<object> Observations=new();
        private static int assertions;
        private static void Check(bool value,string message){assertions++;if(!value)throw new InvalidOperationException(message);}
        private static void Case(string label,Action check)
        {int before=assertions;check();Completed.Add(label);Observations.Add(new{label,assertions=assertions-before});Console.WriteLine("PASS "+label);}
        private static BusinessActorState Actor(uint owner=1,int generation=1,long revision=0,params BusinessSkill[] skills)
            =>new(){CharacterId=owner,Generation=generation,Revision=revision,Saved=true,Name="managed fixture",Skills=skills.Length==0?new[]{new BusinessSkill(3,1,79)}:skills};
        private static GameUi Fresh(BusinessActorState? state=null,bool adopted=false)
        {var viewport=new Viewport();var ui=new GameUi();viewport.AddChild(ui);ui.OpenOrdinaryCrafting();ui.ObserveLifeSkillJournal(state??Actor(),true,adopted);ui.OpenLifeSkillJournal();return ui;}
        private Button Row(int id)=>_lifeSkillRows.Select(FirstButton).Single(b=>b is not null&&b.Name=="LifeSkillJournal_"+id)!;
        private Label Detail()=>SourcePrefabView.ChildComponent<Label>(_craftingPanel!.Object("$ShengHuoFuskillPage?")!,"$titleName")!;
        private void Select(int id)=>Row(id).EmitPressed();
        internal static void RunChecks()
        {
#if !CANDIDATE
            Case("baseline_snapshot_growth",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;
                for(int i=1;i<=10;i++)u.ObserveLifeSkillJournal(a with{Revision=i,Skills=new[]{new BusinessSkill(3,1,79+i)}},true);
                Check(p.CloneCalls==11&&p.RegisteredButtons.Count==11,"cumulative tested before still allocates on real snapshot changes");
                int before=p.CloneCalls;for(int i=0;i<16;i++)u.Select(3);
                Check(p.CloneCalls==before&&u._lifeSkillRows.Count==1,"verified selection and Tab fixes remain separate from growth");
            });
#else
            Case("repeated_selection",()=>
            {
                var u=Fresh();var p=u._craftingPanel!;var row=u._lifeSkillRows.Single();var b=u.Row(3);long rev=u._lifeSkillRowsRevision;
                for(int i=0;i<128;i++)u.Select(3);
                Check(p.CloneCalls==1&&p.RegisteredButtons.Count==1,"no extra row registrations from selection");
                Check(ReferenceEquals(row,u._lifeSkillRows.Single())&&ReferenceEquals(b,u.Row(3)),"same row and button");
                Check(b.Subscribers==1&&u._lifeSkillRowsRevision==rev,"binding and row revision preserved");
                Check(u._lifeSkillSelected==3&&u.Detail().Text=="桑耕"&&u.Detail().TooltipText=="桑耕 · 1级 / 上限79","exact detail");
            });
            Case("detail_preserved",()=>
            {
                var u=Fresh(Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,99)),true);var p=u._craftingPanel!;
                u.Select(3);Check(u.Detail().TooltipText=="桑耕 · 1级 / 上限99","selected server values");
                Check(p.Object("$ShengHuoFuskillPage?")!.Visible&&!p.Object("$SkiiShengcanPage?")!.Visible&&!p.Object("$SkiiCaijiPage?")!.Visible,"same detail visibility");
                Check(p.CloneCalls==2&&u.RecipeOpenCalls==1,"selection neither rebuilds nor crafts");
            });
            Case("unchanged_snapshot",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;var b=u.Row(3);long rev=u._lifeSkillRowsRevision;
                u.ObserveLifeSkillJournal(a with{Revision=1},true);u.ObserveLifeSkillJournal(a with{Revision=2},true);
                Check(p.CloneCalls==1&&ReferenceEquals(b,u.Row(3))&&u._lifeSkillRowsRevision==rev,"unchanged admitted rows stay bound");
                b.EmitPressed();Check(u._lifeSkillSelected==3,"current row stays usable");
            });
            Case("family1_navigation",()=>
            {
                var a=Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79));var u=Fresh(a,true);
                for(int i=0;i<8;i++)
                {
                    var old=u._craftingPanel!;int calls=u.RecipeOpenCalls;u.Select(3);var late3=u.Row(3).CapturePressed();
                    u.Select(1);Check(u.RecipeOpenCalls==calls+1&&!u._lifeSkillList,"existing recipe opening boundary retained");
                    Check(!ReferenceEquals(old,u._craftingPanel),"recipe navigation retires old panel");
                    late3?.Invoke();Check(u._lifeSkillSelected==0,"old detail signal cannot select in recipe");
                    u.OpenLifeSkillJournal();Check(u._lifeSkillRows.Count==2,"same admitted records available on return");
                }
            });
            Case("owner_character",()=>
            {
                var u=Fresh();var p=u._craftingPanel!;var old=u.Row(3);var late=old.CapturePressed();long prior=u._lifeSkillRowsRevision;
                u.ObserveLifeSkillJournal(Actor(2),true);Check(p.CloneCalls==1&&ReferenceEquals(old,u.Row(3))&&u._lifeSkillRowsRevision>prior&&old.Subscribers==1,"same ID new character retires binding without new allocation");
                late?.Invoke();Check(u._lifeSkillSelected==0,"old character callback rejected");
                u.Select(3);Check(u._lifeSkillSelected==3,"new character callback allowed");
            });
            Case("owner_generation",()=>
            {
                var u=Fresh();var old=u.Row(3);var late=old.CapturePressed();long prior=u._lifeSkillRowsRevision;u.ObserveLifeSkillJournal(Actor(1,2),true);
                Check(ReferenceEquals(old,u.Row(3))&&u._lifeSkillRowsRevision>prior&&old.Subscribers==1,"generation rebinding without new allocation");late?.Invoke();Check(u._lifeSkillSelected==0,"old generation callback rejected");
                u.Select(3);Check(u.Detail().Text=="桑耕","new generation valid");
            });
            Case("admission_and_unavailable",()=>
            {
                var a=Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79));var u=Fresh(a,true);
                var late1=u.Row(1).CapturePressed();int calls=u.RecipeOpenCalls;
                u.ObserveLifeSkillJournal(a,false,true);Check(u._lifeSkillRows.Count==0,"unavailable clears rows");late1?.Invoke();Check(u.RecipeOpenCalls==calls,"unavailable old recipe callback blocked");
                u.ObserveLifeSkillJournal(a,true,false);Check(u._lifeSkillRows.Count==0&&u.Detail().Text=="待核实","unadopted family1 not granted");
                u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(1228,1,1)}},true,true);
                Check(u._lifeSkillRows.Count==0,"unknown ID rejected by real model");
                u.ObserveLifeSkillJournal(a with{Revision=2,Skills=Array.Empty<BusinessSkill>()},true,true);
                Check(u._lifeSkillRows.Count==0&&u.Detail().Text=="未学习","empty authoritative state");
            });
            Case("changed_snapshot_stale",()=>
            {
                var a=Actor();var u=Fresh(a);u.Select(3);var old=u.Row(3);var late=old.CapturePressed();
                u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(3,2,99)}},true);
                Check(ReferenceEquals(old,u.Row(3))&&u._craftingPanel!.CloneCalls==1&&old.Subscribers==1,"real values rebind existing row");
                Check(u.Detail().TooltipText=="桑耕 · 2级 / 上限99","selection survives real value refresh");
                long rev=u._lifeSkillRowsRevision;late?.Invoke();Check(u._lifeSkillRowsRevision==rev&&u.Detail().TooltipText=="桑耕 · 2级 / 上限99","old row cannot reapply stale values");
                u.ObserveLifeSkillJournal(a,true);Check(u._lifeSkillRows.Count==0,"real model rejects stale actor revision");
            });
            Case("close_reopen_late",()=>
            {
                var a=Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79));var u=Fresh(a,true);var old=u._craftingPanel!;
                var late1=u.Row(1).CapturePressed();var late3=u.Row(3).CapturePressed();
                var previous=old.Component<Button>("$lastBtn")!.CapturePressed();var next=old.Component<Button>("$nextBtn")!.CapturePressed();
                u.CloseModal();late1?.Invoke();late3?.Invoke();Check(!u.ModalOpen,"late closed callbacks cannot reopen");
                u.OpenOrdinaryCrafting();u.ObserveLifeSkillJournal(Actor(2,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79)),true,true);u.OpenLifeSkillJournal();
                var current=u._craftingPanel!;int calls=u.RecipeOpenCalls;var rows=u._lifeSkillRows.ToArray();long rev=u._lifeSkillRowsRevision;
                late1?.Invoke();late3?.Invoke();previous?.Invoke();next?.Invoke();
                Check(ReferenceEquals(current,u._craftingPanel)&&u.RecipeOpenCalls==calls&&u._lifeSkillSelected==0,"old panel actions cannot displace new panel");
                Check(u._lifeSkillRowsRevision==rev&&u._lifeSkillRows.SequenceEqual(rows),"new rows unchanged");
            });
            Case("reset",()=>
            {
                var u=Fresh();var late=u.Row(3).CapturePressed();u.ResetLifeSkillJournal();late?.Invoke();
                Check(u._lifeSkillSelected==0&&!u._lifeSkillList,"reset invalidates actions");
                u.OpenLifeSkillJournal();Check(u._lifeSkillRows.Count==0&&u.Detail().Text=="同步中","reset does not resurrect authority");
            });
            Case("retired_button",()=>
            {
                foreach(string fault in new[]{"disabled","queued","invalid","detached","foreign-parent","hidden-panel","hidden-ancestor","hidden-button"})
                {
                    var u=Fresh();var b=u.Row(3);var late=b.CapturePressed();
                    if(fault=="disabled")b.Disabled=true;else if(fault=="queued")b.QueueFree();else if(fault=="invalid")b.Valid=false;
                    else if(fault=="hidden-panel")u._craftingPanel!.Visible=false;else if(fault=="hidden-ancestor")u.Visible=false;else if(fault=="hidden-button")b.Visible=false;
                    else if(fault=="detached")b.GetParent().RemoveChild(b);else {b.GetParent().RemoveChild(b);u.AddChild(b);}
                    late?.Invoke();Check(u._lifeSkillSelected==0,"retired button rejected "+fault);
                    if(fault.StartsWith("hidden",StringComparison.Ordinal))
                    {u.Visible=true;u._craftingPanel!.Visible=true;b.Visible=true;b.EmitPressed();Check(u._lifeSkillSelected==3,"restored current binding remains usable "+fault);}
                }
            });
            Case("pager_context",()=>
            {
                var u=Fresh(Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79)),true);var p=u._craftingPanel!;
                Check(u._lifeSkillJournal.PageCount==1&&u._lifeSkillRows.Count==2,"actual admission upper bound");
                Check(p.Component<Button>("$lastBtn")!.Disabled&&p.Component<Button>("$nextBtn")!.Disabled,"no fabricated pages");
                Check(u.LifeSkillJournalPanelCurrent(p),"current actual panel fence");
                var previous=p.Component<Button>("$lastBtn")!.CapturePressed();var next=p.Component<Button>("$nextBtn")!.CapturePressed();
                u.CloseModal();Check(!u.LifeSkillJournalPanelCurrent(p),"closed actual fence");previous?.Invoke();next?.Invoke();Check(u._lifeSkillPage==0,"old pager inert");
            });
            Case("bounded_snapshot_rebind",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;
                for(int i=1;i<=10;i++)u.ObserveLifeSkillJournal(a with{Revision=i,Skills=new[]{new BusinessSkill(3,1,79+i)}},true);
                Check(p.CloneCalls==1&&p.RegisteredButtons.Count==1&&u.Row(3).Subscribers==1&&u.Row(3).TooltipText.Contains("1 / 89"),"real snapshot changes reuse one registration with final values");
                int before=p.CloneCalls;for(int i=0;i<16;i++)u.Select(3);
                Check(p.CloneCalls==before&&u._lifeSkillRows.Count==1,"selection adds no more clones");
            });
            Case("repeat_tab_reset",()=>
            {
                var u=Fresh();var p=u._craftingPanel!;var row=u._lifeSkillRows.Single();var b=u.Row(3);long rev=u._lifeSkillRowsRevision;
                for(int i=0;i<128;i++)
                {
                    u.Select(3);Check(p.Object("$ShengHuoFuskillPage?")!.Visible,"selected detail visible before tab");
                    u.OpenLifeSkillJournal();
                    Check(u._lifeSkillSelected==0&&u._lifeSkillPage==0&&!p.Object("$ShengHuoFuskillPage?")!.Visible,"tab still resets selection/page and hides details");
                }
                Check(p.CloneCalls==1&&p.RegisteredButtons.Count==1&&u._lifeSkillRowsRevision==rev,"same snapshot repeated tab adds no clone or binding");
                Check(ReferenceEquals(row,u._lifeSkillRows.Single())&&ReferenceEquals(b,u.Row(3))&&b.Subscribers==1,"same actual bound row retained");
            });
            Case("snapshot_then_tab",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;u.Select(3);
                u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(3,2,99)}},true);
                Check(p.CloneCalls==1&&u.Detail().TooltipText=="桑耕 · 2级 / 上限99","real observed update rebinds existing allocation");
                var current=u.Row(3);u.OpenLifeSkillJournal();
                Check(p.CloneCalls==1&&ReferenceEquals(current,u.Row(3))&&u._lifeSkillSelected==0&&!p.Object("$ShengHuoFuskillPage?")!.Visible,"tab reuses freshly rebound rows and clears detail");
                // Explicit collaborator state: model can update while the modal
                // is not presenting; Open must still compare current contents.
                u.ModalOpen=false;u.ObserveLifeSkillJournal(a with{Revision=2,Skills=new[]{new BusinessSkill(3,3,99)}},true);
                Check(p.CloneCalls==1,"no render while modal boundary is closed");
                u.ModalOpen=true;u.OpenLifeSkillJournal();
                Check(p.CloneCalls==1&&ReferenceEquals(current,u.Row(3))&&u._lifeSkillSelected==0&&current.TooltipText.Contains("3 / 99"),"unrendered true update rebinds on tab");
                u.Select(3);Check(u.Detail().TooltipText=="桑耕 · 3级 / 上限99","fresh selected details");
                u.OpenLifeSkillJournal();Check(p.CloneCalls==1&&!p.Object("$ShengHuoFuskillPage?")!.Visible,"next identical tab reuses again");
            });
            Case("tab_empty_unconfirmed",()=>
            {
                foreach(var item in new[]{
                    (state:Actor() with{Skills=Array.Empty<BusinessSkill>()},title:"未学习",tip:"尚未学习生活技能"),
                    (state:Actor() with{Saved=false},title:"待保存",tip:"生活技能保存待确认"),
                    (state:Actor(1,1,0,new BusinessSkill(1228,1,1)),title:"待核实",tip:"生活技能来源待核实")})
                {
                    var u=Fresh(item.state);var p=u._craftingPanel!;
                    for(int i=0;i<16;i++){u.OpenLifeSkillJournal();Check(u.Detail().Text==item.title&&u.Detail().TooltipText==item.tip&&p.Object("$ShengHuoFuskillPage?")!.Visible,"empty/unconfirmed title preserved");}
                    Check(p.CloneCalls==0&&u._lifeSkillRows.Count==0,"no fabricated rows");
                }
                var pending=Fresh();pending.ObserveLifeSkillJournal(null,false);
                for(int i=0;i<16;i++){pending.OpenLifeSkillJournal();Check(pending.Detail().Text=="同步中"&&pending._craftingPanel!.Object("$ShengHuoFuskillPage?")!.Visible,"unavailable synchronization hint preserved");}
                Check(pending._craftingPanel!.CloneCalls==1&&pending._lifeSkillRows.Count==0,"unavailable tab creates no further row");
            });
            Case("late_bound_tab",()=>
            {
                var u=Fresh();var old=u._craftingPanel!;var late=old.Component<Button>("$shengHuoBtn")!.CapturePressed();
                Check(late is not null,"real Open method bound the old life tab");
                u.CloseModal();late?.Invoke();Check(!u.ModalOpen,"old closed tab does not reopen");
                u.OpenOrdinaryCrafting();u.ObserveLifeSkillJournal(Actor(2),true);u.OpenLifeSkillJournal();u.Select(3);
                var current=u._craftingPanel!;var row=u._lifeSkillRows.Single();long revision=u._lifeSkillRowsRevision;
                late?.Invoke();
                Check(ReferenceEquals(current,u._craftingPanel)&&u._lifeSkillSelected==3&&current.Object("$ShengHuoFuskillPage?")!.Visible,"old panel delegate cannot reset current selected detail");
                Check(ReferenceEquals(row,u._lifeSkillRows.Single())&&u._lifeSkillRowsRevision==revision,"old delegate leaves current rows intact");
                current.Component<Button>("$shengHuoBtn")!.EmitPressed();
                Check(u._lifeSkillSelected==0&&!current.Object("$ShengHuoFuskillPage?")!.Visible&&current.CloneCalls==1,"current actual tab still resets detail without cloning");
            });
            Case("first_recipe_to_list",()=>
            {
                var viewport=new Viewport();var u=new GameUi();viewport.AddChild(u);u.OpenOrdinaryCrafting();
                var p=u._craftingPanel!;u.ObserveLifeSkillJournal(Actor(),true);
                Check(!u._lifeSkillList&&u._lifeSkillRows.Count==0,"starts on real Open recipe branch");
                Check(u.OrdinaryCraftingViewEpoch==1&&u.OrdinaryCraftingCount==1&&u.QueueControlBindingCalls==1,"real Open initialization and explicit queue-binding boundary");
                p.Component<Button>("$shengHuoBtn")!.EmitPressed();
                Check(u._lifeSkillList&&u._lifeSkillRows.Count==1&&u._lifeSkillSelected==0,"current first tab is not blocked by a list-only fence");
                Check(ReferenceEquals(p,u._craftingPanel)&&u.RecipeOpenCalls==1&&p.CloneCalls==1,"same panel and one admitted row");
            });
            Case("tab_panel_fence_matrix",()=>
            {
                foreach(string fault in new[]{"wrong-crafting","wrong-source","invalid","queued","detached","hidden-panel","hidden-ancestor","wrong-section","closed-modal"})
                {
                    var u=Fresh();u.Select(3);var p=u._craftingPanel!;var row=u._lifeSkillRows.Single();
                    var late=p.Component<Button>("$shengHuoBtn")!.CapturePressed();long revision=u._lifeSkillRowsRevision;string signature=u._lifeSkillSignature;
                    if(fault=="wrong-crafting")u._craftingPanel=new SourcePrefabView();
                    else if(fault=="wrong-source")u._sourcePanel=new SourcePrefabView();
                    else if(fault=="invalid")p.Valid=false;
                    else if(fault=="queued")p.QueueFree();
                    else if(fault=="detached")u.RemoveChild(p);
                    else if(fault=="hidden-panel")p.Visible=false;
                    else if(fault=="hidden-ancestor")u.Visible=false;
                    else if(fault=="wrong-section")u._section="other";
                    else u.ModalOpen=false;
                    var expectedRows=u._lifeSkillRows.ToArray();long expectedRevision=u._lifeSkillRowsRevision;int expectedSelected=u._lifeSkillSelected;string expectedSignature=u._lifeSkillSignature;
                    if(fault=="detached")Check(u._lifeSkillPoolPanel is null&&expectedRows.Length==0&&expectedRevision>revision,"owner TreeExiting retires detached pool");
                    else Check(expectedSelected==3&&expectedRevision==revision&&expectedSignature==signature&&ReferenceEquals(row,expectedRows.Single()),"non-exit setup preserves existing state");
                    late?.Invoke();
                    Check(u._lifeSkillSelected==expectedSelected&&u._lifeSkillRowsRevision==expectedRevision&&u._lifeSkillSignature==expectedSignature&&u._lifeSkillRows.SequenceEqual(expectedRows),"captured tab rejected "+fault);
                    if(fault=="hidden-panel"||fault=="hidden-ancestor")
                    {p.Visible=true;u.Visible=true;late?.Invoke();Check(u._lifeSkillSelected==0&&p.CloneCalls==1,"restored current panel remains usable "+fault);}
                }
            });

            Case("subset_pool_reuse",()=>
            {
                var a=Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79));
                var u=Fresh(a,true);var p=u._craftingPanel!;var one=u.Row(1);var three=u.Row(3);
                var late3=three.CapturePressed();int recipeCalls=u.RecipeOpenCalls;
                u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(1,1,1)}},true,true);
                Check(u._lifeSkillRows.Count==1&&ReferenceEquals(one,u.Row(1))&&three.Subscribers==0&&three.Disabled&&!three.IsVisibleInTree(),"absent ID retired without destroying allocation");
                late3?.Invoke();Check(u._lifeSkillSelected==0&&u.RecipeOpenCalls==recipeCalls,"removed ID captured delegate rejected");
                u.ObserveLifeSkillJournal(a with{Revision=2},true,true);
                Check(ReferenceEquals(three,u.Row(3))&&three.Subscribers==1,"returning ID reuses its original row");
                u.ObserveLifeSkillJournal(a with{Revision=3,Skills=Array.Empty<BusinessSkill>()},true,true);
                Check(u._lifeSkillRows.Count==0&&one.Subscribers==0&&three.Subscribers==0&&u.Detail().Text=="未学习","empty snapshot retires both rows");
                u.ObserveLifeSkillJournal(a with{Revision=4,Skills=new[]{new BusinessSkill(3,2,99)}},true,true);
                Check(u._lifeSkillRows.Count==1&&ReferenceEquals(three,u.Row(3))&&three.TooltipText.Contains("2 / 99"),"subset values refresh");
                u.ObserveLifeSkillJournal(a with{Revision=5},true,true);
                Check(p.CloneCalls==2&&p.RegisteredButtons.Count==2&&u._lifeSkillRowPool.Count==2&&u._lifeSkillRows.Count==2,"two ID allocation bound across shrink and expand");
            });
            Case("reset_live_allocation_ledger",()=>
            {
                var a=Actor(1,1,0,new BusinessSkill(1,1,1),new BusinessSkill(3,1,79));var u=Fresh(a,true);var p=u._craftingPanel!;
                var one=u.Row(1);var three=u.Row(3);var late=three.CapturePressed();
                for(int i=0;i<8;i++)
                {
                    u.ResetLifeSkillJournal();late?.Invoke();
                    Check(u._lifeSkillRowPool.Count==2&&u._lifeSkillRows.Count==0&&one.Subscribers==0&&three.Subscribers==0,"reset preserves allocation ledger and retires active handlers");
                    Check(one.Disabled&&three.Disabled&&!one.IsVisibleInTree()&&!three.IsVisibleInTree()&&one.TooltipText==""&&three.TooltipText=="","reset hides and disables both pooled entries");
                    u.OpenLifeSkillJournal();Check(u._lifeSkillRows.Count==0&&u.Detail().Text=="同步中","cleared model not resurrected by pool");
                    u.ObserveLifeSkillJournal(a,true,true);Check(ReferenceEquals(one,u.Row(1))&&ReferenceEquals(three,u.Row(3)),"fresh admitted values reactivate original allocations");
                    Check(p.CloneCalls==2&&one.Subscribers==1&&three.Subscribers==1,"reset cannot allocate duplicate registrations");
                }
            });
            Case("late_old_tree_exit",()=>
            {
                var u=Fresh();var old=u._craftingPanel!;var oldButton=u.Row(3);var late=old.CaptureTreeExiting();Check(late is not null&&oldButton.Subscribers==1,"real Bind installed TreeExiting ownership fence");
                u.CloseModal();Check(u._lifeSkillPoolPanel is null&&u._lifeSkillRowPool.Count==0,"actual owner exit clears old ledger");
                Check(oldButton.Subscribers==0,"owner exit unsubscribed its still-valid old button");
                u.OpenOrdinaryCrafting();u.ObserveLifeSkillJournal(Actor(2),true);u.OpenLifeSkillJournal();u.Select(3);
                var p=u._craftingPanel!;var b=u.Row(3);long rev=u._lifeSkillRowsRevision;
                late?.Invoke();
                Check(ReferenceEquals(p,u._lifeSkillPoolPanel)&&u._lifeSkillRowPool.Count==1&&ReferenceEquals(b,u.Row(3))&&u._lifeSkillRowsRevision==rev&&u._lifeSkillSelected==3,"late old owner cannot clear new pool");
                Check(p.CloneCalls==1&&b.Subscribers==1,"new pool retains one usable binding");
            });
            Case("held_retire_order",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;var row=u._lifeSkillRows.Single();var b=u.Row(3);
                var late=b.CapturePressed();b.ButtonPressed=true;RowFixture.Trace.Events.Clear();
                u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(3,2,99)}},true);
                var events=RowFixture.Trace.Events;int off=events.IndexOf(b.Identity+":unsubscribe"),cancel=events.IndexOf(b.Identity+":notification:47"),on=events.IndexOf(b.Identity+":subscribe"),show=events.LastIndexOf(row.Identity+":show");
                int text=events.FindIndex(x=>x.EndsWith(":text:2级",StringComparison.Ordinal));
                Check(off>=0&&off<cancel&&cancel<text&&text<on&&on<show,"old handler removed and cancellation requested before fresh text and subscription/show");
                Check(b.Subscribers==1&&p.CloneCalls==1,"rebind neither duplicates subscriptions nor clones");
                late?.Invoke();Check(u._lifeSkillSelected==0,"manually retained previous delegate cannot select after rebind");
                RowFixture.Trace.Events.Clear();var current=b.CapturePressed();long rev=u._lifeSkillRowsRevision;
                b.ButtonPressed=true;u.ObserveLifeSkillJournal(a with{Revision=2,Skills=new[]{new BusinessSkill(3,2,99)}},true);
                Check(RowFixture.Trace.Events.Count==0&&ReferenceEquals(current,b.CapturePressed())&&u._lifeSkillRowsRevision==rev,"same signature does not retire held attempt or rebind");
                b.EmitPressed();Check(u.Detail().TooltipText=="桑耕 · 2级 / 上限99","new current delegate uses new model");
                // No assertion treats fake ButtonPressed reset as native release evidence.
            });
            Case("broken_pool_closes_owner",()=>
            {
                foreach(string fault in new[]{"invalid-row","queued-row","detached-row","wrong-grid","invalid-button","queued-button","detached-button"})
                {
                    var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;var row=u._lifeSkillRows.Single();var b=u.Row(3);
                    if(fault=="invalid-row")row.Valid=false;else if(fault=="queued-row")row.QueueFree();
                    else if(fault=="detached-row")row.GetParent().RemoveChild(row);
                    else if(fault=="wrong-grid"){row.GetParent().RemoveChild(row);p.AddChild(row);}
                    else if(fault=="invalid-button")b.Valid=false;else if(fault=="queued-button")b.QueueFree();else b.GetParent().RemoveChild(b);
                    Exception? caught=null;try{u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(3,2,79)}},true);}catch(Exception e){caught=e;}
                    Check(caught is InvalidDataException&&caught.Message=="life_skill_row_pool_invalid","broken entry fails closed "+fault);
                    Check(!u.ModalOpen&&p.CloneCalls==1&&u._lifeSkillPoolPanel is null,"no replacement allocated in damaged owner "+fault);
                }
            });
            Case("clone_failure_preserves_original",()=>
            {
                foreach(bool afterAttach in new[]{false,true})
                {
                    var u=Fresh(Actor() with{Skills=Array.Empty<BusinessSkill>()});var p=u._craftingPanel!;
                    var original=new InvalidOperationException("clone_failure_"+afterAttach);p.CloneFailure=original;p.CloneFailureAfterAttach=afterAttach;
                    Exception? caught=null;try{u.ObserveLifeSkillJournal(Actor(1,1,1),true);}catch(Exception e){caught=e;}
                    Check(ReferenceEquals(original,caught),"original clone failure retained "+afterAttach);
                    Check(!u.ModalOpen&&p.IsQueuedForDeletion()&&u._lifeSkillPoolPanel is null,"failed whole owner is retired "+afterAttach);
                    Check(p.CloneCalls==1&&p.RegisteredButtons.Count==(afterAttach?1:0),"actual injection placement and no retry "+afterAttach);
                }
            });
            Case("presentation_cleanup_failure",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;var b=u.Row(3);var late=b.CapturePressed();
                var original=new InvalidOperationException("text_failure");var cleanup=new InvalidOperationException("close_failure");
                SourcePrefabView.TextFailure=original;u.CloseFailure=cleanup;Exception? caught=null;
                try{u.ObserveLifeSkillJournal(a with{Revision=1,Skills=new[]{new BusinessSkill(3,2,79)}},true);}
                catch(Exception e){caught=e;}finally{SourcePrefabView.TextFailure=null;}
                Check(ReferenceEquals(original,caught)&&ReferenceEquals(original.Data["LifeSkillRowCleanupFailure"],cleanup),"cleanup cannot replace presentation exception");
                Check(u._lifeSkillPoolFailed&&ReferenceEquals(p,u._lifeSkillPoolPanel),"failed live owner keeps allocation ledger when close itself fails");
                late?.Invoke();Check(u._lifeSkillSelected==0,"failed old delegate remains fenced");
                u.CloseFailure=null;u.ObserveLifeSkillJournal(a with{Revision=2,Skills=new[]{new BusinessSkill(3,3,79)}},true);u.OpenLifeSkillJournal();
                Check(p.CloneCalls==1&&u._lifeSkillPoolFailed&&b.Subscribers==0,"failed owner does not retry/rebind or allocate");
                u.CloseModal();Check(u._lifeSkillPoolPanel is null,"later actual close releases managed ledger");
            });
            Case("failure_never_closes_replacement",()=>
            {
                var u=Fresh(Actor() with{Skills=Array.Empty<BusinessSkill>()});var old=u._craftingPanel!;
                var replacement=new SourcePrefabView();u.AddChild(replacement);var original=new InvalidOperationException("late_owner_clone_failure");
                old.BeforeCloneFailure=()=>{u._craftingPanel=replacement;u._sourcePanel=replacement;u.BindLifeSkillJournal(replacement);};
                old.CloneFailure=original;old.CloneFailureAfterAttach=true;Exception? caught=null;
                try{u.ObserveLifeSkillJournal(Actor(1,1,1),true);}catch(Exception e){caught=e;}
                Check(ReferenceEquals(original,caught),"original exception from old owner preserved");
                Check(u.ModalOpen&&ReferenceEquals(u._craftingPanel,replacement)&&ReferenceEquals(u._sourcePanel,replacement)&&ReferenceEquals(u._lifeSkillPoolPanel,replacement)&&!replacement.IsQueuedForDeletion(),"failure cleanup does not close replacement owner");
                u.OpenLifeSkillJournal();Check(replacement.CloneCalls==1&&u.Row(3).Subscribers==1,"replacement owns its independent usable pool");
            });
            Case("repeated_bind_keeps_ledger",()=>
            {
                var u=Fresh();var p=u._craftingPanel!;var b=u.Row(3);long rev=u._lifeSkillRowsRevision;
                int previous=p.Component<Button>("$lastBtn")!.Subscribers,next=p.Component<Button>("$nextBtn")!.Subscribers;
                u.BindLifeSkillJournal(p);
                Check(ReferenceEquals(b,u.Row(3))&&p.CloneCalls==1&&u._lifeSkillRowsRevision==rev&&b.Subscribers==1,"same owner bind does not forget allocations or rebind");
                Check(previous==p.Component<Button>("$lastBtn")!.Subscribers&&next==p.Component<Button>("$nextBtn")!.Subscribers,"same owner does not duplicate pager handlers");
            });

            Case("root_button_row_supported",()=>
            {
                var a=Actor();var u=Fresh(a with{Skills=Array.Empty<BusinessSkill>()});var p=u._craftingPanel!;
                p.CloneRootButton=true;u.ObserveLifeSkillJournal(a with{Revision=1},true);
                var row=u._lifeSkillRows.Single();var button=u.Row(3);var late=button.CapturePressed();
                Check(ReferenceEquals(row,button)&&button.Subscribers==1&&p.CloneCalls==1,"real FirstButton accepts the row itself");
                Check(!row.IsAncestorOf(button),"root-button identity is distinct from descendant ancestry");
                u.ObserveLifeSkillJournal(a with{Revision=2,Skills=new[]{new BusinessSkill(3,2,99)}},true);
                Check(ReferenceEquals(row,u._lifeSkillRows.Single())&&ReferenceEquals(button,u.Row(3))&&p.CloneCalls==1&&button.Subscribers==1,"valid root Button survives pool validation and rebind");
                late?.Invoke();Check(u._lifeSkillSelected==0,"old root-button delegate remains fenced");
                button.EmitPressed();Check(u.Detail().TooltipText=="桑耕 · 2级 / 上限99","current root-button callback reads current values");
                u.ResetLifeSkillJournal();Check(button.Subscribers==0&&button.Disabled&&!row.Visible&&u._lifeSkillRowPool.Count==1,"reset retires root button but retains its allocation");
                u.OpenLifeSkillJournal();u.ObserveLifeSkillJournal(a,true);
                Check(ReferenceEquals(button,u.Row(3))&&button.Subscribers==1&&p.CloneCalls==1,"root row reactivated without cloning");
                u.CloseModal();Check(button.Subscribers==0&&u._lifeSkillPoolPanel is null,"owner exit unsubscribes root-button handler");
            });
#endif
        }
    }
}
