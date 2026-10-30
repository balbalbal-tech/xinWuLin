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
   inspect=source.Bind("template",()=>Request(value,next,own),"SourceTaskTrackerInspect")??throw new InvalidDataException("source_tracker_button");inspect.Position=new(-142,-35);inspect.Size=new(520,202);inspect.TooltipText="前往同地图来源 NPC，真实到达 1.5 范围并完成准入后仅核验任务进度；不会自动接取、提交或发奖。新点击/Esc取消；未知操作仍禁用。";
  }
  catch(Exception error)when(error is IOException or InvalidDataException or System.Text.Json.JsonException)
  {Clear();throw new NewSourceTaskTrackerResourceException("source_tracker_local_resource",error);}
  catch{Clear();throw;}
  Refresh(); // controller/owner validation is never inside the resource catch
 }
 private bool Current()=>adapter is not null&&snapshot is not null&&ReferenceEquals(adapter.Current,snapshot)&&adapter.IsCurrent(snapshot);
 private void Refresh(){if(inspect is not null)inspect.Disabled=!Current()||issued.TryGetValue(snapshot!,out _)||!adapter!.CanInspect(snapshot!);}
 private void Request(INewSourceTaskTrackerAdapter expected,NewSourceTaskTrackerSnapshot value,long own)
 {
  if(own!=presentation||!ReferenceEquals(adapter,expected)||!ReferenceEquals(snapshot,value)||!Current()||!expected.CanInspect(value)||issued.TryGetValue(value,out _))return;
  issued.Add(value,new());Refresh();expected.RequestInspect(value);
 }
 // Closing only retires presentation. It never changes a controller's unknown
 // mutation/read state. Re-showing the same exact issued snapshot cannot reissue.
 public void Clear()
 {
  presentation++;adapter=null;snapshot=null;inspect=null;
  if(source is not null){source.Hide();RemoveChild(source);source.QueueFree();source=null;}
 }
 public override void _Process(double delta){if(snapshot is not null&&!Current())Clear();else Refresh();}
 public override void _ExitTree(){Clear();}
}
