using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

// Synthetic State admission only. Reflection accesses actual internal View API,
// never Main/connection/accepted/trusted fields. No production method is copied.
public partial class Probe : Node
{
    internal sealed record SourcePage(uint DialogueId,string Text,string Sha256);
    internal sealed record PagesData(long PublisherEntity,long VerifierEntity,uint GroupId,SourcePage[] Pages,string SourcePointer);
    PagesData pages=null!; int width;
    int assertions; readonly List<string> completed = new();
    static string H(char c) => new(c,64);
    void Need(bool value,string label) { if(!value)throw new InvalidDataException(label); assertions++; }
    async Task Frames() { for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
    static void Reject(Action action,string error)
    { try { action(); } catch(InvalidDataException e) when(e.Message==error) { return; } throw new InvalidOperationException("expected:"+error); }
    sealed class Harness
    {
        internal long Now=1000; internal readonly NewDefault1267ClientState State;
        internal NewDefault1267Negotiation Owner;
        internal readonly Control View; internal readonly CanvasLayer Layer; readonly MethodInfo refresh;
        internal readonly List<NewDefault1267Request> Sent=new();
        internal Harness(Probe p)
        {
            State=new(()=>Now);Owner=MakeOwner("synthetic-A");Admit(Owner);
            var type=typeof(Jianxia2.Client.UI.NewDefault1267View);
            View=(Control)(Activator.CreateInstance(type,true)??throw new InvalidDataException("view_ctor"));
            refresh=type.GetMethod("Refresh",BindingFlags.NonPublic|BindingFlags.Instance)??throw new InvalidDataException("refresh");
            Layer=new CanvasLayer{Name="ConfiguredWorldInterface"};p.AddChild(Layer);Layer.AddChild(View);
            var configure=type.GetMethod("Configure",BindingFlags.NonPublic|BindingFlags.Instance)??throw new InvalidDataException("configure");
            configure.Invoke(View,new object[]{State,(Action<string>)(op=>{var q=State.Request(op);if(q is not null)Sent.Add(q);Refresh();}),(Action)(()=>{State.Close();Refresh();})});Refresh();
        }
        internal static NewDefault1267Negotiation MakeOwner(string id)=>new(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,H('a'),H('b'),id,11,21);
        internal void Admit(NewDefault1267Negotiation n)
        { Owner=n;State.Admit(new(1,n.Mode,22,n.Profile,n.ManifestIdentity,n.BindingIdentity),new(n,"AwaitingRosterAck",null,null));State.Observe(new(n,"Ready",7,H('c'))); }
        internal T Field<T>(string name)=>(T)(View.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(View)??throw new InvalidDataException(name));
        internal void Refresh()=>refresh.Invoke(View,null);
        internal NewDefault1267Request Open()
        { if(!State.Open(100013548,true))throw new InvalidDataException("open");var q=State.Request("Inspect")??throw new InvalidDataException("inspect");Sent.Add(q);Refresh();return q; }
        internal byte[] Reply(NewDefault1267Request q,NewDefault1267Negotiation owner,string phase="Active",long revision=7)
        { var r=new NewDefault1267Reply(1,owner.Mode,1267,owner.ManifestIdentity,owner.BindingIdentity,owner.CharacterId,owner.ConnectionGeneration,owner.MapEpoch,q.RequestId,"Snapshot","synthetic_read",revision,revision==7?H('c'):H('d'),phase,phase=="Completed"?1:0,71,phase=="Completed"?H('f'):"",false,"",0,null);return NewDefault1267ReplyCodec.Encode(r,owner,q.RequestId); }
        internal void Receive(byte[] bytes) { if(State.Receive(bytes))throw new InvalidDataException("snapshot_must_not_refresh_ledger");Refresh(); }
        internal async Task Remove(Probe p) { Layer.RemoveChild(View);View.QueueFree();p.RemoveChild(Layer);Layer.QueueFree();await p.Frames();p.Need(!GodotObject.IsInstanceValid(View),"freed_view");p.Need(!GodotObject.IsInstanceValid(Layer),"freed_canvas"); }
    }
    async Task Dismiss(Harness h)
    {
        await Frames();var b=h.Field<Button>("dismiss");var rect=b.GetGlobalRect();
        var viewport=GetViewport().GetVisibleRect();var panel=h.Field<PanelContainer>("panel");
        static float[] Box(Rect2 r)=>new[]{r.Position.X,r.Position.Y,r.Size.X,r.Size.Y};
        GD.Print("DIAGNOSTIC NPC1267_LATE_REPLY "+System.Text.Json.JsonSerializer.Serialize(new{
            stage="before_dismiss_inside",parentType=h.View.GetParent().GetType().FullName,
            panelParentType=panel.GetParent().GetType().FullName,canvasLayer=h.Layer.Layer,
            viewAnchors=new[]{h.View.AnchorLeft,h.View.AnchorTop,h.View.AnchorRight,h.View.AnchorBottom},
            viewOffsets=new[]{h.View.OffsetLeft,h.View.OffsetTop,h.View.OffsetRight,h.View.OffsetBottom},
            panelAnchors=new[]{panel.AnchorLeft,panel.AnchorTop,panel.AnchorRight,panel.AnchorBottom},
            panelOffsets=new[]{panel.OffsetLeft,panel.OffsetTop,panel.OffsetRight,panel.OffsetBottom},
            panelParentArea=new[]{panel.GetParentAreaSize().X,panel.GetParentAreaSize().Y},
            viewRect=Box(h.View.GetGlobalRect()),panelRect=Box(panel.GetGlobalRect()),buttonRect=Box(rect),viewportRect=Box(viewport),
            viewVisible=h.View.Visible,viewVisibleInTree=h.View.IsVisibleInTree(),panelVisibleInTree=panel.IsVisibleInTree(),
            buttonVisibleInTree=b.IsVisibleInTree(),buttonDisabled=b.Disabled,positiveWidth=rect.Size.X>0,
            viewportEnclosesButton=viewport.Encloses(rect),stateOpen=h.State.IsOpen,
            viewSize=new[]{h.View.Size.X,h.View.Size.Y},panelPosition=new[]{panel.Position.X,panel.Position.Y}}));
        Need(b.IsVisibleInTree()&&!b.Disabled&&rect.Size.X>0&&GetViewport().GetVisibleRect().Encloses(rect),"dismiss_inside");var at=rect.GetCenter();
        GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(),b),"hover_actual_button");
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
    async Task Click(Harness h,string field)
    {
        await Frames();var b=h.Field<Button>(field);var rect=b.GetGlobalRect();
        Need(b.IsVisibleInTree()&&!b.Disabled&&rect.Size.X>0&&rect.Size.Y>=40&&GetViewport().GetVisibleRect().Encloses(rect),"click_inside:"+field);
        var at=rect.GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
        Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(),b),"actual_hover:"+field);
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
    void Page(Harness h,NewDefault1267Request q,int index)
    {
        var n=h.Owner;var p=pages.Pages[index];var r=new NewDefault1267Reply(1,n.Mode,1267,n.ManifestIdentity,n.BindingIdentity,n.CharacterId,n.ConnectionGeneration,n.MapEpoch,q.RequestId,"Page","source_page",7,H('c'),"NotAccepted",0,71,"",false,"",0,new(index,4,pages.GroupId,p.DialogueId,p.Text,p.Sha256,H('e')));
        h.Receive(NewDefault1267ReplyCodec.Encode(r,n,q.RequestId));
    }
    async Task Bottom(Harness h)
    {
        await Frames();var sc=h.Field<ScrollContainer>("reading");var rect=sc.GetGlobalRect();var bar=sc.GetVScrollBar();
        Need(sc.IsVisibleInTree()&&GetViewport().GetVisibleRect().Encloses(rect)&&bar.MaxValue>bar.Page,"real_scroll_range");
        var at=rect.GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
        var hover=GetViewport().GuiGetHoveredControl();Need(hover==sc||(hover is not null&&sc.IsAncestorOf(hover)),"scroll_hover");
        for(int i=0;i<100&&sc.ScrollVertical+1<bar.MaxValue-bar.Page;i++)
        {GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.WheelDown,Pressed=true},true);GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.WheelDown,Pressed=false},true);await Frames();}
        Need(sc.ScrollVertical>0&&sc.ScrollVertical+1>=bar.MaxValue-bar.Page,"wheel_bottom");
    }
    async Task Geometry(Harness h)
    {
        await Frames();var panel=h.Field<PanelContainer>("panel");var rect=panel.GetGlobalRect();var viewport=GetViewport().GetVisibleRect();
        Need(viewport.Encloses(rect)&&rect.GetCenter().DistanceTo(viewport.GetCenter())<1,"panel_inside_centered");
        foreach(string field in new[]{"confirm","dismiss"}){var b=h.Field<Button>(field);Need(viewport.Encloses(b.GetGlobalRect())&&b.Size.Y>=40&&b.GetThemeFontSize("font_size")==20,"button_size_font:"+field);}
    }
    async Task ScrollCase(Vector2I original)
    {
        var h=new Harness(this);var inspect=h.Open();h.Receive(h.Reply(inspect,h.Owner,"NotAccepted"));await Click(h,"confirm");
        var begin=h.State.Pending?.Request??throw new InvalidDataException("begin_missing");Need(begin.Operation=="BeginAccept","physical_begin");Page(h,begin,0);await Geometry(h);await Bottom(h);
        var sc=h.Field<ScrollContainer>("reading");int offset=sc.ScrollVertical;var display=h.State.Display;h.Now+=1000;h.Refresh();await Frames();
        Need(sc.ScrollVertical==offset&&ReferenceEquals(display,h.State.Display),"same_page_countdown_preserves_offset");
        await Click(h,"confirm");var ack=h.State.Pending?.Request??throw new InvalidDataException("ack_missing");Need(ack.Operation=="Acknowledge"&&sc.ScrollVertical==offset,"pending_same_page_preserves_offset");
        int sent=h.Sent.Count;long remaining=h.State.LocalRemainingMilliseconds;
        GetTree().Root.Size=original.X==960?new(640,360):new(960,540);h.Refresh();await Geometry(h);
        GetTree().Root.Size=original;h.Refresh();await Geometry(h);
        Need(h.Sent.Count==sent&&h.State.LocalRemainingMilliseconds==remaining&&ReferenceEquals(h.State.Pending?.Request,ack),"resize_no_request_or_deadline_reset");
        Page(h,ack,1);await Frames();Need(sc.ScrollVertical==0,"new_page_top");await Bottom(h);await Click(h,"dismiss");
        Need(!h.State.IsOpen&&!h.View.Visible,"physical_closed");var fresh=h.Open();h.Receive(h.Reply(fresh,h.Owner,"NotAccepted"));await Click(h,"confirm");
        var begin2=h.State.Pending?.Request??throw new InvalidDataException("second_begin_missing");Page(h,begin2,0);await Frames();Need(sc.ScrollVertical==0,"reopen_page_top");
        await h.Remove(this);completed.Add(width+"_scroll_resize_lifecycle");GD.Print("CHECK "+completed[^1]);
    }
    public override async void _Ready()
    {
        try
        {
            using(var f=Godot.FileAccess.Open("res://fixture-data/SourcePages.json",Godot.FileAccess.ModeFlags.Read))
            { if(f is null||f.GetLength()>16384)throw new InvalidDataException("source_pages");pages=System.Text.Json.JsonSerializer.Deserialize<PagesData>(f.GetBuffer((long)f.GetLength()))??throw new InvalidDataException("pages_null"); }
            Need(pages.Pages.Length==4&&pages.PublisherEntity==100013548&&pages.GroupId==1267100,"source_page_selection");
            foreach(var size in new[]{new Vector2I(960,540),new Vector2I(640,360)})
            {
            width=size.X;GetTree().Root.Size=size;await Frames();Need(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),"actual_viewport");
            var a=new Harness(this);var q=a.Open();await Dismiss(a);
            Need(!a.State.IsOpen&&!a.View.Visible&&ReferenceEquals(a.State.Pending?.Request,q),"close_retains_pending");
            Need(!a.State.Open(100013548,true)&&a.Sent.Count==1,"no_reopen_while_pending");a.Receive(a.Reply(q,a.Owner));
            Need(a.State.Pending is null&&a.State.Display is null&&!a.View.Visible,"late_closed_reply_not_visible");
            var q2=a.Open();a.Receive(a.Reply(q2,a.Owner));Need(a.View.Visible&&a.State.Display?.Phase=="Active"&&a.Sent.Count==2,"explicit_reopen_only");
            await a.Remove(this);completed.Add(width+"_closed_pending_then_explicit_reopen");GD.Print("CHECK "+completed[^1]);

            var b=new Harness(this);var old=b.Open();b.Now+=10000;b.State.Expire();b.Refresh();
            Need(!b.View.Visible&&b.State.Pending is null&&!b.State.OutcomeUnknown,"readonly_expiry");var fresh=b.Open();b.Receive(b.Reply(fresh,b.Owner,"Completed",8));
            string text=b.Field<Label>("body").Text;var display=b.State.Display;b.Receive(b.Reply(old,b.Owner));
            Need(ReferenceEquals(b.State.Display,display)&&b.Field<Label>("body").Text==text&&b.View.Visible&&b.Field<Button>("confirm").Disabled&&b.Sent.Count==2,"retired_reply_preserves_new_ui");
            Reject(()=>b.State.Receive(b.Reply(old,b.Owner)),"default1267_unknown_reply");Need(ReferenceEquals(b.State.Display,display),"duplicate_preserves_display");
            await b.Remove(this);completed.Add(width+"_expired_old_reply_after_new_snapshot");GD.Print("CHECK "+completed[^1]);

            var c=new Harness(this);var qa=c.Open();var ownerA=c.Owner;var bytesA=c.Reply(qa,ownerA);c.State.Retire();c.Admit(Harness.MakeOwner("synthetic-B"));c.Refresh();var qb=c.Open();
            Need(qb.RequestId==qa.RequestId,"same_numeric_id_new_owner");Reject(()=>c.State.Receive(bytesA),"default1267_reply_scope");c.Refresh();
            Need(ReferenceEquals(c.State.Pending?.Request,qb)&&c.State.Display is null&&c.View.Visible&&c.Field<Button>("confirm").Disabled,"old_owner_not_displayed");
            c.Receive(c.Reply(qb,c.Owner));Need(c.State.Display?.CharacterId=="synthetic-B"&&c.State.Pending is null&&c.Sent.Count==2,"actual_B_decode_accepted");
            await c.Remove(this);completed.Add(width+"_owner_switch_same_request_id");GD.Print("CHECK "+completed[^1]);
            await ScrollCase(size);
            }
            Need(completed.Count==8,"six_temporal_two_scroll_sequences");GD.Print("PASS NPC1267_LAYOUT "+assertions);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("FAIL NPC1267_LAYOUT "+e);GetTree().Quit(1);}
    }
}
