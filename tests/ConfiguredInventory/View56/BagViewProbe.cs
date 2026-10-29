using Godot;
using System.Collections.Immutable;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class BagViewProbe:Node
{
 private readonly List<string> checks=[];private SubViewport viewport=null!;private string output="";private int worldClicks;
 private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static Rect2 Rect(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 private static T Field<T>(object target,string name)=>(T)target.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(target)!;
 private async Task Click(Vector2 at){viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();viewport.PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("BAG_VIEW_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceInventoryView).Assembly.ManifestModule.ModuleVersionId.ToString()=="f2ce353a-bd01-491b-8454-7202d26c330b","actual_client16bd_mvid");
   Check(typeof(NewConfiguredInventoryRead).Assembly.ManifestModule.ModuleVersionId.ToString()=="be2b56b4-dd05-4ff0-9dbf-817b81b53eed","actual_shared9fc_mvid");
   viewport=new SubViewport{Size=new Vector2I(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);var world=new ColorRect{Color=Colors.DarkSlateGray,MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(world);world.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);world.GuiInput+=e=>{if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})worldClicks++;};
   foreach(var size in new[]{new Vector2I(1440,900),new Vector2I(1280,720),new Vector2I(1920,1080)})
   {
    viewport.Size=size;string tag=$"{size.X}x{size.Y}";var clock=new TestClock();var state=new NewConfiguredInventoryReadClientState(clock);var transport=new object();NewInventoryClientOwner? owner=new(transport,1,1,new("fixture-character",101,1,1,1));int requests=0,closed=0;NewInventoryReadRequest? pending=null;
    var view=new NewConfiguredSourceInventoryView();canvas.AddChild(view);view.Configure(state,()=>owner,()=>{requests++;pending=state.Refresh(owner!);},()=>closed++);var source=view.GetChildren().OfType<SourcePrefabView>().Single();var bag=source.Object("$MainBagForm?")!;var close=source.At<Button>("$MainBagForm?/topRightBtns/$CloseBtn")!;
    var status=Field<Label>(view,"status");var rows=Field<Label>(view,"rows");var refresh=Field<Button>(view,"refresh");var next=Field<Button>(view,"next");var previous=Field<Button>(view,"previous");
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames(6);
    Check(source.SourceNodeCount==273&&bag is not null&&close is not null,tag+"_original_bag273_and_close");
    Check(bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString() is "panel" or "right").Count()==2&&bag.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString() is "panel" or "right").All(c=>!c.IsVisibleInTree()),tag+"_sample_slots_and_currency_hidden");
    Check(view.Visible&&status.Text=="库存未同步"&&rows.Text=="",tag+"_unknown_not_empty");
    int before=worldClicks;await Click(Rect(refresh).GetCenter());Check(requests==1&&state.Loading&&worldClicks==before,tag+"_refresh_once_loading_no_world");
    await Click(Rect(refresh).GetCenter());Check(requests==1&&worldClicks==before,tag+"_loading_disables_second_refresh");
    void Deliver(ImmutableArray<NewInventoryReadRow> entries,long revision)
    {
     var scope=new NewInventoryReadScope(owner!.Source.CharacterId,101,1,1,1,revision,new string((char)('a'+revision),64),NewConfiguredInventoryRead.InventorySha256(entries));var reply=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,pending!.RequestId,pending.Owner,"Page","ok",scope,new(entries.Length,0,1,entries));if(!state.Receive(new(transport,1,1),owner,true,NewConfiguredInventoryRead.EncodeReply(reply)))throw new InvalidDataException("fixture_reply_not_accepted");view.Render();
    }
    Deliver([],1);await Frames();Check(status.Text.Contains("服务端已确认：背包为空")&&rows.Text=="",tag+"_complete_empty_confirmed");
    await Click(Rect(refresh).GetCenter());Check(state.Loading&&status.Text.Contains("上次服务端确认：")&&status.Text.Contains("背包为空"),tag+"_loading_marks_previous_snapshot");
    var rejected=new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,pending!.RequestId,pending.Owner,"Rejected","not_ready");state.Receive(new(transport,1,1),owner,true,NewConfiguredInventoryRead.EncodeReply(rejected));view.Render();await Frames();Check(status.Text.Contains("同步被拒绝")&&status.Text.Contains("上次服务端确认："),tag+"_rejected_not_fresh_empty");
    await Click(Rect(refresh).GetCenter());var entries=Enumerable.Range(0,13).Select(i=>new NewInventoryReadRow($"{i:D2}[color=red]原始键[/color]",i+1)).ToImmutableArray();Deliver(entries,2);await Frames();Check(rows.GetClass()=="Label"&&rows.Text.Contains("[color=red]原始键[/color]")&&status.Text.Contains("原物品目录未绑定"),tag+"_opaque_plain_text_not_item_names");
    Check(rows.Text.Split('\n').Length==12&&new Rect2(Vector2.Zero,new Vector2(size.X,size.Y)).Encloses(Rect(rows)),tag+"_twelve_rows_control_bounds");
    await Click(Rect(next).GetCenter());Check(rows.Text==entries[12].RawKey+" × 13"&&worldClicks==before,tag+"_next_thirteenth_no_world");
    await Click(Rect(previous).GetCenter());Check(rows.Text.Split('\n').Length==12&&rows.Text.StartsWith(entries[0].RawKey)&&worldClicks==before,tag+"_previous_twelve_no_world");
    Check(rows.TooltipText==rows.Text&&status.Text.EnumerateRunes().Where(r=>!char.IsWhiteSpace((char)r.Value)).All(r=>status.GetThemeFont("font").HasChar(r.Value)),tag+"_tooltip_literal_chinese_font");
    await Click(Rect(refresh).GetCenter());clock.Advance(10001);await Frames();Check(state.Status=="TimedOut"&&status.Text.Contains("同步超时")&&status.Text.Contains("上次服务端确认："),tag+"_view_tick_timeout_preserves_marked_snapshot");
    int prior=requests;owner=owner with{Source=owner.Source with{CharacterId="other-character"}};await Click(Rect(refresh).GetCenter());Check(requests==prior&&!state.IsOpen&&!view.Visible,tag+"_changed_owner_cannot_refresh_old_window");
    state.Activate(owner,NewConfiguredInventoryRead.Mode);view.Open();await Frames();await Click(Rect(close).GetCenter());Check(closed==1&&!state.IsOpen&&!view.Visible,tag+"_original_close_retires_once");
    int outside=worldClicks;await Click(new Vector2(40,size.Y-40));Check(worldClicks==outside+1,tag+"_closed_modal_restores_world_input");
    var textures=Field<Dictionary<string,Texture2D>>(source,"_textures");Check(textures.Count>0&&textures.Values.All(t=>t is ImageTexture)&&(!Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported"))||!Directory.EnumerateFiles(ProjectSettings.GlobalizePath("res://.godot/imported"),"*.ctex",SearchOption.AllDirectories).Any()),tag+"_actual_raw_textures_no_ctex");
    view.QueueFree();await Frames();
   }
   File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Controlled actual native Bag View only; not Main/TCP/server inventory/raster/Windows"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
 private sealed class TestClock:TimeProvider{private long now=1;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long milliseconds)=>now+=milliseconds;}
}
