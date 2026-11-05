using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// Actual MainWindow/RoleTaskWindowItemSlot widgets, NEW stale-read binding.
// Standalone component; not yet mounted into default Main or a quest registry.
public partial class NewSourceTaskTrackerView:Control
{
 private SourcePrefabView? source;
 private INewSourceTaskTrackerAdapter? adapter;
 private NewSourceTaskTrackerSnapshot? snapshot;
 private Button? inspect;
 private Button? goToLocation;private INewSourceTaskDestinationAdapter? destination;
 private long presentation;
 private readonly ConditionalWeakTable<NewSourceTaskTrackerSnapshot,object> issued=new();
 public override void _Ready(){SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);MouseFilter=MouseFilterEnum.Ignore;}
 public void Show(INewSourceTaskTrackerAdapter value)
 {
  var next=value.Current;
  // Model/owner validation deliberately precedes resource construction.
  if(next is not null&&(next.DisplayOwner is null||next.DisplayRevision<0||next.QuestId==0||next.Phase is not("Active" or "Ready")||string.IsNullOrWhiteSpace(next.Title)||next.Title.Length>200||string.IsNullOrWhiteSpace(next.ConfirmedObjective)||next.ConfirmedObjective.Length>500))throw new InvalidDataException("source_tracker_snapshot");
  if(next is null||!value.IsCurrent(next)){Clear();return;}
  if(ReferenceEquals(adapter,value)&&ReferenceEquals(snapshot,next)){Refresh();return;}
  Clear();adapter=value;snapshot=next;long own=presentation;
  try
  {
   source=SourcePrefabView.Create(this,"LegacyTaskTracker",exclusiveTextureLifetime:true);
   source.ShowRoot();source.SetVisible("$Jiao",false);source.SetVisible("$subsfx",false);source.SetVisible("$subsfxlab",false);source.SetVisible("$bg (1)",false);
   // Original template is normally positioned by the NGUI table/tween. NEW
   // standalone placement preserves authored row widgets, not the offscreen tween.
   source.Object("template")!.Position=new(162,280);
   var title=source.Component<Label>("Label")??throw new InvalidDataException("source_tracker_title");title.Size=new(480,36);title.ClipText=true;title.Text=next.Title;
   var body=source.Component<Label>("MainTaskInfo")??throw new InvalidDataException("source_tracker_objective");body.Size=new(520,132);body.ClipText=true;body.VerticalAlignment=VerticalAlignment.Top;body.Text="上次核验 · 非实时进度\n"+next.ConfirmedObjective;body.TooltipText=next.ConfirmedObjective;
   var background=source.Component<SourcePrefabImage>("$bg")??throw new InvalidDataException("source_tracker_background");background.Size=new(520,202);
   inspect=source.Bind("template",()=>Request(value,next,own),"SourceTaskTrackerInspect")??throw new InvalidDataException("source_tracker_button");inspect.Position=new(-142,-35);inspect.Size=new(520,202);inspect.TooltipText="上次核验 · 非实时进度\n"+next.ConfirmedObjective+"\n\n"+"前往同地图来源 NPC，真实到达 1.5 范围并完成准入后仅核验任务进度；不会自动接取、提交或发奖。新点击/Esc取消；未知操作仍禁用。";
   if((next.QuestId is 1206 or 1209)&&next.Phase=="Active"&&value is INewSourceTaskDestinationAdapter location)
   {
    // NEW remapping of retained original [交] text/button, not recovered original
    // navigation semantics. Separate footer lies outside the NPC row hit box.
    destination=location;source.SetVisible("$Jiao",true);
    var holder=source.Object("$Jiao")??throw new InvalidDataException("source_tracker_location_holder");
    holder.GlobalPosition=inspect.GetGlobalTransform()*new Vector2(0,inspect.Size.Y+12);
    var caption=source.Component<Label>("$Jiao")??throw new InvalidDataException("source_tracker_location_caption");
    caption.SetMeta("unity_bound_text_rect",new Vector2(160,44));caption.AutowrapMode=TextServer.AutowrapMode.Off;caption.Position=Vector2.Zero;caption.Size=new(160,44);caption.Text="前往地点";caption.ClipText=true;caption.HorizontalAlignment=HorizontalAlignment.Center;caption.VerticalAlignment=VerticalAlignment.Center;
    goToLocation=source.Bind("$Jiao",()=>RequestLocation(value,location,next,own),"SourceTaskTrackerGoToLocation")??throw new InvalidDataException("source_tracker_location_button");
    goToLocation.Position=Vector2.Zero;goToLocation.Size=new(160,44);
    goToLocation.TooltipText="NEW：仅步行至来源任务地点；到达仍由服务器核验，不接取、不提交、不发奖。新输入可撤销本地意图；已发步行仍由服务器处理。";
   }

   BindTrackerTooltip(inspect,own);
   if(goToLocation is not null)BindTrackerTooltip(goToLocation,own);
  }
  catch(Exception error)when(error is IOException or InvalidDataException or System.Text.Json.JsonException)
  {Clear();throw new NewSourceTaskTrackerResourceException("source_tracker_local_resource",error);}
  catch{Clear();throw;}
  Refresh(); // controller/owner validation is never inside the resource catch
 }
 // Tooltip ownership is presentation-only; the original request gates and buttons stay unchanged.
 private void BindTrackerTooltip(Button button,long own)
 {
  var viewport=GetViewport();string raw=button.TooltipText;float lastWidth=float.NaN;Rid lastFont=default;int lastSize=0;
  bool Mounted()=>own==presentation&&source is not null&&GodotObject.IsInstanceValid(button)&&button.IsInsideTree();
  void Update()
  {
   if(!Mounted())return;
   float width=Math.Max(1,viewport.GetVisibleRect().Size.X-32);
   var font=button.GetThemeFont("font","TooltipLabel");int size=button.GetThemeFontSize("font_size","TooltipLabel");
   if(lastWidth==width&&lastFont.Equals(font.GetRid())&&lastSize==size)return;
   lastWidth=width;lastFont=font.GetRid();lastSize=size;button.TooltipText=WrapTrackerTooltip(raw,font,size,width);
  }
  void Resize()
  {
   if(!Mounted())return;
   bool wasVisible=button.Visible;button.Hide();Update();
   if(wasVisible&&Mounted())button.Show();
  }
  Update();button.MouseEntered+=Update;viewport.SizeChanged+=Resize;bool subscribed=true;
  button.TreeExiting+=()=>{if(!subscribed)return;subscribed=false;if(GodotObject.IsInstanceValid(viewport))viewport.SizeChanged-=Resize;};
 }
 private static string WrapTrackerTooltip(string text,Font font,int fontSize,float width)
 {
  if(font.GetMultilineStringSize(text,HorizontalAlignment.Left,-1,fontSize).X<=width)return text;
  var output=new System.Text.StringBuilder();string line="";var elements=System.Globalization.StringInfo.GetTextElementEnumerator(text);
  while(elements.MoveNext())
  {
   string element=elements.GetTextElement();
   if(element.Contains('\n')||element.Contains('\r')){output.Append(line).Append(element);line="";continue;}
   string next=line+element;
   if(line.Length>0&&font.GetStringSize(next,HorizontalAlignment.Left,-1,fontSize).X>width){output.Append(line).Append('\n');line=element;}
   else line=next;
  }
  return output.Append(line).ToString();
 }
 private bool Current()=>adapter is not null&&snapshot is not null&&ReferenceEquals(adapter.Current,snapshot)&&adapter.IsCurrent(snapshot);
 private void Refresh()
 {
  if(inspect is not null)inspect.Disabled=!Current()||issued.TryGetValue(snapshot!,out _)||!adapter!.CanInspect(snapshot!);
  if(goToLocation is not null)goToLocation.Disabled=!Current()||snapshot is not{QuestId:1206 or 1209,Phase:"Active"} row||destination is null||!destination.CanGoToLocation(row);
 }
 private void RequestLocation(INewSourceTaskTrackerAdapter expected,INewSourceTaskDestinationAdapter navigation,NewSourceTaskTrackerSnapshot value,long own)
 {
  if(own!=presentation||!ReferenceEquals(adapter,expected)||!ReferenceEquals(destination,navigation)||!ReferenceEquals(snapshot,value)||!Current()||value is not{QuestId:1206 or 1209,Phase:"Active"}||goToLocation is not{Disabled:false}||!goToLocation.IsVisibleInTree()||!navigation.CanGoToLocation(value))return;
  // Consume the matching UI event before a receiver can close/change controls.
  goToLocation.AcceptEvent();goToLocation.Disabled=true;navigation.RequestGoToLocation(value);
 }

 private void Request(INewSourceTaskTrackerAdapter expected,NewSourceTaskTrackerSnapshot value,long own)
 {
  if(own!=presentation||!ReferenceEquals(adapter,expected)||!ReferenceEquals(snapshot,value)||!Current()||!expected.CanInspect(value)||issued.TryGetValue(value,out _))return;
  issued.Add(value,new());Refresh();expected.RequestInspect(value);
 }
 // Closing only retires presentation. It never changes a controller's unknown
 // mutation/read state. Re-showing the same exact issued snapshot cannot reissue.
 public void Clear()
 {
  presentation++;adapter=null;snapshot=null;inspect=null;goToLocation=null;destination=null;
  if(source is not null){source.Hide();RemoveChild(source);source.QueueFree();source=null;}
 }
 public override void _Process(double delta){if(snapshot is not null&&!Current())Clear();else Refresh();}
 public override void _ExitTree(){Clear();}
}
