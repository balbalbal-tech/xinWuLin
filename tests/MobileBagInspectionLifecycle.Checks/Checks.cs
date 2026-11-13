using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal sealed record Observation(string Label,int Assertions);
    internal static readonly List<string> Completed=new();
    internal static readonly List<Observation> Observations=new();
    private static int assertions;
    private static void Require(bool condition,string detail)
    { assertions++;if(!condition)throw new InvalidOperationException(detail); }
    private static void Case(string label,Action test)
    {
        assertions=0;SourcePrefabView.Created.Clear();test();
        if(assertions==0)throw new InvalidOperationException("empty_case");
        Completed.Add(label);Observations.Add(new(label,assertions));Console.WriteLine("PASS "+label);
    }
    private static MobileEquipmentInspection Spear()=>new(101,1,40,8,new(31,51),new(10,10),new(12345,321,1006,73,new(10,30),new(0,0)));
    private static MobileEquipmentInspection Bow()=>new(101,1,41,9,new(34,63),new(10,10),new(12346,322,1008,71,new(13,42),new(0,0)));
    private void Confirm() => ObserveMobileBagInspection(_mobileEquipment!,MobileCombatPracticeLoadState.Ready,Spear());
    internal static void RunChecks()
    {
        Case("capability_and_single_open",()=>{
            var denied=Fixture(false);Require(denied.Entry.Subscribers==0,"disabled capability did not bind");
            denied.Entry.Click();Require(denied.QueryCalls==0&&SourcePrefabView.Created.Count==0,"disabled entry no request/tip");
            var u=Fixture();u.Entry.Click();
            Require(u.QueryCalls==1&&ReferenceEquals(u.LastRequestedState,u._mobileEquipment),"single explicit read owner");
            Require(SourcePrefabView.Created.Count==1&&u.Tip.CloneCalls==1,"one tip and refresh row");
            Require(u.MedicineCloseCalls==1&&u._mobileBagInspectionDisplay.Waiting,"initial waiting");
        });
        Case("stale_bag_entry_fences",()=>{
            foreach(string change in new[]{"panel","epoch","state","inactive","busy"})
            {
                var u=Fixture();var invoke=u.Entry.CapturePressed();
                if(change=="panel")u._sourcePanel=u._mobileEquipmentPanel=SourcePrefabView.Bag(u._modal);
                else if(change=="epoch")u._mobileEquipmentEpoch++;
                else if(change=="state")u._mobileEquipment=new MobileEquipmentState();
                else if(change=="inactive")u._mobileEquipment!.Active=false;
                else u._mobileEquipment!.Busy=true;
                invoke();Require(u.QueryCalls==0&&u._mobileBagInspectionTip is null,"entry fence "+change);
            }
            var current=Fixture();current.Entry.Click();Require(current.QueryCalls==1,"current entry remains usable");
        });
        Case("reparented_description_reference",()=>{
            var u=Fixture();u.Entry.Click();var tip=u.Tip;var label=tip.Description!;
            Require(label.GetParent().Name=="MobileBagInspectionText","actual method reparented label");
            Require(ReferenceEquals(u._mobileBagInspectionText,label),"stored exact label");
            Require(tip.Component<Label>("$itemDes") is null,"old lookup intentionally unavailable");
            Require(label.Text.Contains("正在读取")&&tip.Scroll is {RefreshCalls:1},"initial text uses retained label");
            Require(tip.Scroll!.Size==new Vector2(360,220),"bounded requested scroll geometry");
        });
        Case("loading_never_reissues",()=>{
            var u=Fixture();u.Entry.Click();var request=u.RefreshButton.CapturePressed();
            for(int i=0;i<100;i++){request();u.ObserveMobileBagInspection(u._mobileEquipment!,MobileCombatPracticeLoadState.Loading,null);}
            Require(u.QueryCalls==1,"waiting callback and observation no extra requests");
            Require(u.RefreshButton.Disabled&&u._mobileBagInspectionDisplay.Waiting,"waiting button locked");
            Require(!u.Tip.Description!.Text.Contains("31–51"),"no stale range in label");
            Require(u.Tip.CloneCalls==1,"observations do not clone rows");
        });
        Case("confirmed_updates_retained_label_and_scroll",()=>{
            var u=Fixture();u.Entry.Click();var tip=u.Tip;var label=tip.Description!;int writes=tip.SourceTextCalls,refresh=tip.Scroll!.RefreshCalls,offsets=tip.Scroll.Offsets.Count;
            u.Confirm();
            Require(ReferenceEquals(label,u._mobileBagInspectionText)&&label.Text.Contains("31–51")&&label.Text.Contains("12345"),"actual formatter in retained label");
            Require(tip.SourceTextCalls==writes+1&&tip.Scroll.RefreshCalls==refresh+1,"one changed-text write/bounds refresh");
            Require(tip.Scroll.Offsets.Count==offsets+1&&tip.Scroll.Offsets[^1]==0,"changed text resets bounded scroll");
            Require(!u.RefreshButton.Disabled&&!u._mobileBagInspectionDisplay.Waiting,"confirmed read allows explicit refresh");
        });
        Case("same_text_preserves_scroll",()=>{
            var u=Fixture();u.Entry.Click();u.Confirm();var tip=u.Tip;var scroll=tip.Scroll!;scroll.SetOffset(55);
            int writes=tip.SourceTextCalls,refresh=scroll.RefreshCalls,offsets=scroll.Offsets.Count;
            for(int i=0;i<100;i++)u.Confirm();
            Require(tip.SourceTextCalls==writes&&scroll.RefreshCalls==refresh,"same text no redundant refresh");
            Require(scroll.Offsets.Count==offsets&&scroll.Offsets[^1]==55,"same text preserves scroll offset");
            Require(u.QueryCalls==1&&tip.CloneCalls==1,"frame observation has no action/allocation");
        });
        Case("explicit_refresh_withdraws_old_display",()=>{
            var u=Fixture();u.Entry.Click();u.Confirm();u.RefreshButton.Click();
            Require(u.QueryCalls==2&&u._mobileBagInspectionDisplay.Waiting,"one manual refresh request");
            Require(!u.Tip.Description!.Text.Contains("31–51")&&!u.Tip.Description!.Text.Contains("12345"),"prior numbers withdrawn synchronously");
            Require(u.RefreshButton.Disabled,"waiting again");
            u.ObserveMobileBagInspection(u._mobileEquipment!,MobileCombatPracticeLoadState.Ready,Bow());
            Require(u.Tip.Description!.Text.Contains("34–63")&&!u.Tip.Description!.Text.Contains("12345"),"new provided result only");
            Require(u.QueryCalls==2,"result did not request itself");
        });
        Case("local_refusal_can_retry",()=>{
            var u=Fixture();u.AcceptRequests=false;u.Entry.Click();
            Require(u.QueryCalls==1&&!u._mobileBagInspectionDisplay.Waiting&&!u.RefreshButton.Disabled,"refusal unlocks manual retry");
            Require(u.Tip.Description!.Text.Contains("查询未发出"),"refusal visible in real retained label");
            u.AcceptRequests=true;u.RefreshButton.Click();
            Require(u.QueryCalls==2&&u._mobileBagInspectionDisplay.Waiting&&u.RefreshButton.Disabled,"later explicit retry only");
        });
        Case("close_retires_current_tip",()=>{
            var u=Fixture();u.Entry.Click();u.Confirm();var tip=u.Tip;var close=((Button)tip.Object("$closeBg")!).CapturePressed();
            close();
            Require(tip.IsQueuedForDeletion()&&tip.QueueCalls==1,"current fake tip queued once");
            Require(u._mobileBagInspectionTip is null&&u._sourceItemTip is null&&u._mobileBagInspectionRefresh is null&&u._mobileBagInspectionText is null&&u._mobileBagInspectionTextScroll is null,"all current tip refs cleared");
            Require(!u._mobileBagInspectionDisplay.Waiting&&!u._mobileBagInspectionDisplay.Text.Contains("31–51"),"display reset");
            u.ObserveMobileBagInspection(u._mobileEquipment!,MobileCombatPracticeLoadState.Ready,Spear());close();
            Require(u.QueryCalls==1&&u._mobileBagInspectionTip is null&&tip.QueueCalls==1,"late result and old close have no effect");
        });
        Case("old_tip_callbacks_do_not_touch_replacement",()=>{
            var u=Fixture();u.Entry.Click();u.Confirm();var old=u.Tip;
            var oldClose=((Button)old.Object("$closeBg")!).CapturePressed();var oldRefresh=u.RefreshButton.CapturePressed();
            u.Entry.Click();var current=u.Tip;long epoch=u._mobileBagInspectionTipEpoch;int calls=u.QueryCalls;
            Require(!ReferenceEquals(old,current)&&old.IsQueuedForDeletion()&&calls==2,"replacement explicit open retires prior tip");
            oldClose();oldRefresh();
            Require(ReferenceEquals(u.Tip,current)&&ReferenceEquals(u._sourceItemTip,current)&&u._mobileBagInspectionTipEpoch==epoch,"old close/refresh cannot retire replacement");
            Require(u.QueryCalls==calls&&u._mobileBagInspectionDisplay.Waiting&&!current.IsQueuedForDeletion(),"old callbacks no read or state mutation");
        });
        Case("authority_changes_withdraw_without_auto_read",()=>{
            foreach(string change in new[]{"owner","revision","busy","inactive","capability"})
            {
                var u=Fixture();u.Entry.Click();u.Confirm();var state=u._mobileEquipment!;
                if(change=="owner"){u.ObserveMobileBagInspection(new MobileEquipmentState(),MobileCombatPracticeLoadState.Ready,Spear());}
                else
                {
                    if(change=="revision")state.Revision++;
                    else if(change=="busy")state.Busy=true;
                    else if(change=="inactive")state.Active=false;
                    else u._mobileBagInspectionEnabled=false;
                    u.ObserveMobileBagInspection(state,MobileCombatPracticeLoadState.Ready,Spear());
                }
                Require(!u.Tip.Description!.Text.Contains("31–51")&&!u._mobileBagInspectionDisplay.Waiting,"withdraw "+change);
                if(change is "busy" or "inactive" or "capability")Require(u.RefreshButton.Disabled,"unavailable disables refresh "+change);
                state.Busy=false;state.Active=true;u._mobileBagInspectionEnabled=true;
                u.ObserveMobileBagInspection(state,MobileCombatPracticeLoadState.Ready,Spear());
                Require(u.QueryCalls==1&&!u.Tip.Description!.Text.Contains("31–51"),"restored eligibility not unsolicited read "+change);
            }
        });
        Case("tooltip_subscription_and_hidden_resize",()=>{
            var u=Fixture();var button=u.Entry;int subscribers=u.TestViewport.ResizeSubscribers;
            Require(subscribers==1,"one initial resize subscription");
            u.BindMobileBagInspectionTooltip(button,u._mobileEquipmentPanel!,u._mobileEquipment!,u._mobileEquipmentEpoch);
            Require(u.TestViewport.ResizeSubscribers==subscribers,"bind-once marker avoids duplicate subscription");
            int measures=button.Theme!.DefaultFont.MeasureCalls;button.Hide();int shows=button.ShowCalls;
            u.TestViewport.Resize(120);
            Require(!button.Visible&&button.ShowCalls==shows,"hidden resize does not make button visible");
            Require(button.Theme.DefaultFont.MeasureCalls>measures&&button.TooltipText.Contains('\n'),"actual wrapping path measured fake font");
            button.EmitTreeExit();Require(u.TestViewport.ResizeSubscribers==0,"tree exit unsubscribes own viewport handler");
            measures=button.Theme.DefaultFont.MeasureCalls;u.TestViewport.Resize(700);
            Require(button.Theme.DefaultFont.MeasureCalls==measures,"no resize callback after exit");
        });
    }
}
