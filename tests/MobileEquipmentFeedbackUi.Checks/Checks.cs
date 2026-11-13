
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal sealed record Group(string Label,int Assertions);
    internal static readonly List<Group> Groups=new();
    internal static readonly List<string> Details=new();
    private static int assertions;
    private static void Check(bool condition,string label)
    {if(!condition)throw new InvalidOperationException(label);assertions++;Details.Add(label);}
    private static void Case(string label,Action test)
    {assertions=0;test();Groups.Add(new(label,assertions));Console.WriteLine("PASS "+label);}
    private static MobileEquipmentState State()=>new(){Revision=10,AppearanceRevision=20,
        Items=new[]{new MobileEquipmentItem(1,0,11,22,1001,"戒刀",true,10)}};
    private static GameUi Ui(MobileEquipmentState state)
    {
        var ui=new GameUi();ui.MobileEquipmentRequested+=(_,_)=>{ui.RequestCalls++;throw new InvalidOperationException("request must not execute");};
        ui.ShowMobileEquipment(state);return ui;
    }
    // Data setup only. The existing separate state tests cover protocol transitions; this helper does not.
    private static void Waiting(MobileEquipmentState state){state.Busy=true;state.Revision++;}
    private static void Completed(MobileEquipmentState state)
    {
        var item=state.Items.Single();state.Items=new[]{item with{Storage=0,Slot=10}};
        state.AppearanceEquipment=new[]{new AppearanceSlot(10,new(item.Guid,item.SerialNumber))};
        state.Revision++;state.AppearanceRevision++;state.Busy=false;
    }
    internal static void Run()
    {
        Case("dispatch_current_panel_owner_and_local_refusal",()=>{
            var s=State();var ui=Ui(s);var item=s.Items.Single();int render=ui.RenderCalls;
            ui.ModalOpen=false;ui.ObserveMobileEquipmentDispatch(s,item,false);
            Check(ui.Notices.Count==0,"closed wrapper emits no notice");
            ui.ModalOpen=true;ui.ObserveMobileEquipmentDispatch(State(),item,false);
            Check(ui.Notices.Count==0,"wrong owner dispatch emits no notice");
            ui.ObserveMobileEquipmentDispatch(s,item,false);
            Check(ui.Notices.SequenceEqual(new[]{MobileEquipmentFeedback.NotSubmitted}),"current local refusal visible");
            ui.ObserveMobileEquipment(s);
            Check(ui.Notices.Count==1&&ui.RenderCalls==render&&!s.Busy,"refusal neither completes nor rebuilds");
            Check(ui.RequestCalls==0,"dispatch observation sends no request");
        });
        Case("revision_rebuild_preserves_waiting_intent",()=>{
            var s=State();var ui=Ui(s);Waiting(s);ui.ObserveMobileEquipmentDispatch(s,s.Items.Single(),true);
            int render=ui.RenderCalls;var first=ui._mobileEquipmentPanel;
            ui.ObserveMobileEquipment(s);
            Check(ui.RenderCalls==render+1&&!ReferenceEquals(first,ui._mobileEquipmentPanel),"actual revision branch rebuilds panel");
            Check(ui.Notices.Count==0&&s.Busy,"rebuild keeps pending feedback silent");
            for(int i=0;i<100;i++)ui.ObserveMobileEquipment(s);
            Check(ui.RenderCalls==render+1&&ui.Notices.Count==0,"unchanged waiting frames do not rebuild or notify");
            Completed(s);ui.ObserveMobileEquipment(s);
            Check(ui.Notices.SequenceEqual(new[]{"服务器已确认装备：戒刀（武器位）。"}),"intent survives actual Render method");
            Check(ui.RequestCalls==0&&SourcePrefabView.CloneCalls==0,"empty-layout boundary performs no request or clone");
        });
        Case("completion_consumed_once_before_rebuild",()=>{
            var s=State();var ui=Ui(s);Waiting(s);ui.ObserveMobileEquipmentDispatch(s,s.Items.Single(),true);ui.ObserveMobileEquipment(s);
            int start=ui.Trace.Count,render=ui.RenderCalls;Completed(s);ui.ObserveMobileEquipment(s);
            Check(ui.Trace.Skip(start).SequenceEqual(new[]{"notice","render"}),"actual Observe consumes notice before Render");
            Check(ui.Notices.Count==1&&ui.RenderCalls==render+1,"one completion notice and revision rebuild");
            for(int i=0;i<100;i++)ui.ObserveMobileEquipment(s);
            Check(ui.Notices.Count==1&&ui.RenderCalls==render+1,"same evidence never repeats notice");
            Check(!s.Busy&&s.Items.Single().Storage==0&&ui.RequestCalls==0,"UI does not write provided operation state");
        });
        Case("reset_reopen_and_old_panel_close_retire_intent",()=>{
            var s=State();var ui=Ui(s);Waiting(s);ui.ObserveMobileEquipmentDispatch(s,s.Items.Single(),true);ui.ObserveMobileEquipment(s);
            var old=ui._mobileEquipmentPanel!;var oldClose=old.Bindings["$CloseBtn"];ui.ResetMobileEquipment();Completed(s);ui.ObserveMobileEquipment(s);
            Check(!ui.MobileEquipmentOpen&&ui.CloseCalls==1&&ui.Notices.Count==0,"reset and late completion stay closed and silent");
            ui.ShowMobileEquipment(s);var current=ui._mobileEquipmentPanel;long epoch=ui._mobileEquipmentEpoch;
            oldClose();
            Check(ui.MobileEquipmentOpen&&ReferenceEquals(current,ui._mobileEquipmentPanel)&&epoch==ui._mobileEquipmentEpoch,"late old panel close does not retire replacement");
            ui.ObserveMobileEquipment(s);
            Check(ui.Notices.Count==0,"reopen does not revive completed prior intent");
            var next=State();ui.ShowMobileEquipment(next);Waiting(next);ui.ObserveMobileEquipmentDispatch(next,next.Items.Single(),true);
            ui.ShowMobileEquipment(next);Completed(next);ui.ObserveMobileEquipment(next);
            Check(ui.Notices.Count==0&&ui.MobileEquipmentOpen,"explicit same-owner Show clears presentation intent");
            // Actual wrapper mismatch behavior is fail-closed, not a claim that arbitrary stale Observe leaves new UI open.
            ui.ObserveMobileEquipment(s);
            Check(!ui.MobileEquipmentOpen&&ui.Notices.Count==0&&ui.RequestCalls==0,"wrong owner observation resets without a success notice");
        });
        if(SourcePrefabView.CloneCalls!=0)throw new InvalidOperationException("unexpected resource allocation");
    }
}
