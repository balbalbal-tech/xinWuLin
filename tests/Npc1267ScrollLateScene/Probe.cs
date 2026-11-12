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
                var h=new Harness(this);var retired=h.Open();
                h.Now+=10000;h.State.Expire();h.Refresh();Need(h.State.Pending is null&&!h.State.OutcomeUnknown&&!h.View.Visible,"retired_read_only_setup");
                var fresh=h.Open();h.Receive(h.Reply(fresh,h.Owner,"NotAccepted"));await Click(h,"confirm");
                var begin=h.State.Pending?.Request??throw new InvalidDataException("begin_missing");Page(h,begin,0);await Geometry(h);await Bottom(h);
                var sc=h.Field<ScrollContainer>("reading");int offset=sc.ScrollVertical;var display=h.State.Display;string text=h.Field<Label>("body").Text;int sent=h.Sent.Count;
                h.Now+=1000;h.Refresh();await Frames();Need(sc.ScrollVertical==offset,"countdown_preserves_nonzero");text=h.Field<Label>("body").Text;
                long remaining=h.State.LocalRemainingMilliseconds;
                h.Receive(h.Reply(retired,h.Owner));await Frames();
                Need(ReferenceEquals(h.State.Display,display)&&h.Field<Label>("body").Text==text&&sc.ScrollVertical==offset&&offset>0&&h.State.Pending is null&&h.Sent.Count==sent&&h.State.LocalRemainingMilliseconds==remaining,"late_retired_reply_preserves_scroll_page_request_deadline");
                Reject(()=>h.State.Receive(h.Reply(retired,h.Owner)),"default1267_unknown_reply");h.Refresh();await Frames();
                Need(ReferenceEquals(h.State.Display,display)&&sc.ScrollVertical==offset&&h.Sent.Count==sent&&h.State.LocalRemainingMilliseconds==remaining,"duplicate_reply_preserves_scroll");
                await Click(h,"confirm");var ack=h.State.Pending?.Request??throw new InvalidDataException("ack_missing");
                Need(ack.Operation=="Acknowledge"&&sc.ScrollVertical==offset,"pending_ack_preserves_nonzero");sent=h.Sent.Count;text=h.Field<Label>("body").Text;remaining=h.State.LocalRemainingMilliseconds;
                var foreign=Harness.MakeOwner("synthetic-foreign");
                // Correctly encoded foreign-owner packet shares the current numeric request id.
                // It must fail scope decoding, before operation handling or display mutation.
                var wrong=h.Reply(ack,foreign,"Active");Reject(()=>h.State.Receive(wrong),"default1267_reply_scope");h.Refresh();await Frames();
                Need(ReferenceEquals(h.State.Pending?.Request,ack)&&ReferenceEquals(h.State.Display,display)&&h.Field<Label>("body").Text==text&&sc.ScrollVertical==offset&&offset>0&&h.Sent.Count==sent&&h.State.LocalRemainingMilliseconds==remaining,"wrong_owner_preserves_pending_scroll_page_request_deadline");
                h.Now+=1000;h.Refresh();await Frames();Need(h.State.LocalRemainingMilliseconds==remaining-1000&&sc.ScrollVertical==offset&&h.Sent.Count==sent,"deadline_continues_without_extension");
                Page(h,ack,1);await Frames();Need(h.State.Pending is null&&h.State.Display?.Page?.Index==1&&sc.ScrollVertical==0&&h.Sent.Count==sent,"correct_correlated_next_page_still_works");
                await h.Remove(this);completed.Add(width+"_nonzero_scroll_retired_duplicate_wrong_owner");GD.Print("CHECK "+completed[^1]);
            }
            Need(completed.Count==2,"two_combined_sequences");GD.Print("PASS NPC1267_SCROLL_LATE_REPLY "+assertions);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("FAIL NPC1267_SCROLL_LATE_REPLY "+e);GetTree().Quit(1);}
    }
}
