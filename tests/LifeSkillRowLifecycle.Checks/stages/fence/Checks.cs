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
            Case("baseline_old_tab_redirect",()=>
            {
                var u=Fresh();var old=u._craftingPanel!;var late=old.Component<Button>("$shengHuoBtn")!.CapturePressed();
                Check(late is not null,"before callback comes from the complete actual Open method");
                u.CloseModal();u.OpenOrdinaryCrafting();u.ObserveLifeSkillJournal(Actor(2),true);u.OpenLifeSkillJournal();u.Select(3);
                var current=u._craftingPanel!;Check(!ReferenceEquals(old,current)&&u._lifeSkillSelected==3,"new panel selected before manual late callback");
                late?.Invoke();
                Check(ReferenceEquals(current,u._craftingPanel)&&u._lifeSkillSelected==0&&!current.Object("$ShengHuoFuskillPage?")!.Visible,"old parameterless delegate resets new panel detail");
                Check(current.CloneCalls==1,"verified Tab reuse remains effective; this is selection ownership, not renewed clone growth");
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
                var u=Fresh();var p=u._craftingPanel!;var old=u.Row(3);var late=old.CapturePressed();
                u.ObserveLifeSkillJournal(Actor(2),true);Check(p.CloneCalls==2&&!ReferenceEquals(old,u.Row(3)),"same rows new character retire binding");
                late?.Invoke();Check(u._lifeSkillSelected==0,"old character callback rejected");
                u.Select(3);Check(u._lifeSkillSelected==3,"new character callback allowed");
            });
            Case("owner_generation",()=>
            {
                var u=Fresh();var old=u.Row(3);var late=old.CapturePressed();u.ObserveLifeSkillJournal(Actor(1,2),true);
                Check(!ReferenceEquals(old,u.Row(3)),"generation rebinding");late?.Invoke();Check(u._lifeSkillSelected==0,"old generation callback rejected");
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
                Check(!ReferenceEquals(old,u.Row(3))&&u._craftingPanel!.CloneCalls==2,"real values still rebuild");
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
            Case("residual_snapshot_rebuild",()=>
            {
                var a=Actor();var u=Fresh(a);var p=u._craftingPanel!;
                for(int i=1;i<=10;i++)u.ObserveLifeSkillJournal(a with{Revision=i,Skills=new[]{new BusinessSkill(3,1,79+i)}},true);
                Check(p.CloneCalls==11&&p.RegisteredButtons.Count==11,"real snapshot rebuild remains explicitly unfixed");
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
                Check(p.CloneCalls==2&&u.Detail().TooltipText=="桑耕 · 2级 / 上限99","real observed update still rebuilds");
                var current=u.Row(3);u.OpenLifeSkillJournal();
                Check(p.CloneCalls==2&&ReferenceEquals(current,u.Row(3))&&u._lifeSkillSelected==0&&!p.Object("$ShengHuoFuskillPage?")!.Visible,"tab reuses freshly rebuilt rows and clears detail");
                // Explicit collaborator state: model can update while the modal
                // is not presenting; Open must still compare current contents.
                u.ModalOpen=false;u.ObserveLifeSkillJournal(a with{Revision=2,Skills=new[]{new BusinessSkill(3,3,99)}},true);
                Check(p.CloneCalls==2,"no render while modal boundary is closed");
                u.ModalOpen=true;u.OpenLifeSkillJournal();
                Check(p.CloneCalls==3&&!ReferenceEquals(current,u.Row(3))&&u._lifeSkillSelected==0,"unrendered true update rebuilds on tab");
                u.Select(3);Check(u.Detail().TooltipText=="桑耕 · 3级 / 上限99","fresh selected details");
                u.OpenLifeSkillJournal();Check(p.CloneCalls==3&&!p.Object("$ShengHuoFuskillPage?")!.Visible,"next identical tab reuses again");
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
                    late?.Invoke();
                    Check(u._lifeSkillSelected==3&&u._lifeSkillRowsRevision==revision&&u._lifeSkillSignature==signature&&ReferenceEquals(row,u._lifeSkillRows.Single()),"captured tab rejected "+fault);
                    if(fault=="hidden-panel"||fault=="hidden-ancestor")
                    {p.Visible=true;u.Visible=true;late?.Invoke();Check(u._lifeSkillSelected==0&&p.CloneCalls==1,"restored current panel remains usable "+fault);}
                }
            });
#endif
        }
    }
}
