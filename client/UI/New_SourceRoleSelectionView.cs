using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;
public partial class NewSourceRoleSelectionView:Control
{
 private SourcePrefabView? source;
 private INewSourceRoleSelectionAdapter? adapter;
 private NewRoleSelectionSnapshot? snapshot;
 private Button? enter;
 private string? selected;
 private long presentation;
 private readonly List<(NewRoleSelectionRow Row,Control Node,Button Button)> rows=[];
 private readonly ConditionalWeakTable<NewRoleSelectionSnapshot,object> issued=new();
 private readonly ConditionalWeakTable<object,List<(INewSourceRoleSelectionAdapter Adapter,NewRoleSelectionSnapshot Snapshot)>> unresolved=new();
 private Control? scroll;private Vector2 scrollOrigin;private float maxScroll;
 public override void _Ready(){SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);MouseFilter=MouseFilterEnum.Ignore;}
 public void Show(INewSourceRoleSelectionAdapter value)
 {
  var s=value.Current;
  if(s is not null&&(s.DisplayOwner is null||s.DirectoryRevision<0||!Enum.IsDefined(s.Phase)||s.Rows.IsDefault||s.Rows.Length>64||s.Notice is null||s.Notice.Length>500||s.Rows.Any(r=>r is null||string.IsNullOrWhiteSpace(r.OpaqueId)||r.OpaqueId.Length>128||string.IsNullOrWhiteSpace(r.Name)||r.Name.Length>64||r.Career is not(1 or 2 or 3))||s.Rows.Select(r=>r.OpaqueId).Distinct(StringComparer.Ordinal).Count()!=s.Rows.Length))throw new InvalidDataException("source_role_directory_snapshot");
  if(s is null||!value.IsCurrent(s)){Clear();return;}
  if(ReferenceEquals(adapter,value)&&ReferenceEquals(snapshot,s)){Refresh();return;}
  Clear();adapter=value;snapshot=s;long own=presentation;
  try
  {
   source=SourcePrefabView.Create(this,"LegacySupportedRoleSelector",exclusiveTextureLifetime:true);source.ShowRoot();
   var grid=source.Object("$itemGrid?")!;grid.Position=new(-300,-220);var clip=source.PanelClip(grid)??throw new InvalidDataException("source_role_grid_clip");scroll=source.ClipPanel(grid,true);scrollOrigin=scroll.Position;maxScroll=Math.Max(0,(s.Rows.Length-1)*163+78-clip.End.Y);
   var template=source.Object("item")!;
   for(int i=0;i<s.Rows.Length;i++)
   {
    var row=s.Rows[i];var node=i==0?template:source.CloneSubtree(template,scroll);node.Visible=true;node.Position=new(0,i*163);
    foreach(var button in Descendants(node).OfType<Button>())button.MouseFilter=MouseFilterEnum.Ignore;
    SourcePrefabView.ChildNamed(node,"$createRole")!.Visible=false;SourcePrefabView.ChildNamed(node,"$roleInfo")!.Visible=true;
    SourcePrefabView.ChildNamed(node,"$lv")!.Visible=false;SourcePrefabView.ChildNamed(node,"Label")!.Visible=false;SourcePrefabView.ChildNamed(node,"$createTime")!.Visible=false;
    var name=SourcePrefabView.ChildComponent<Label>(node,"$roleName")!;name.Text=row.Name;name.ClipText=true;name.TooltipText=row.Name;
    SourcePrefabView.ChildComponent<Label>(node,"$clsName")!.Text="NEW 训练职业 "+row.Career;SourcePrefabView.ChildComponent<Label>(node,"$index")!.Text=(i+1).ToString();
    var hit=node.GetChildren().OfType<Button>().Single();hit.Name="SourceRoleRow"+i;hit.MouseFilter=MouseFilterEnum.Stop;hit.Pressed+=()=>{if(Current(value,s,own)&&s.Phase==NewRoleSelectionPhase.Ready&&!Blocked(s)){selected=row.OpaqueId;Refresh();}};rows.Add((row,node,hit));
   }
   if(s.Rows.IsEmpty)template.Visible=false;
   source.Object("Info")!.Position=Vector2.Zero;source.Object("$RoleName")!.Position=new(30,-120);source.Object("$RoleCareer")!.Position=new(30,-55);
   source.Object("lisu_title")!.Position=new(-300,-340);var title=source.Component<Label>("lisu_title")!;title.Size=new(780,80);title.Position=new(-190,0);title.ClipText=true;title.Text="NEW训练角色 · 固定1011 · 基础25/27\n"+(s.Rows.IsEmpty?"暂无角色；等待可信目录创建入口":s.Notice);title.TooltipText=NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation+"\n"+s.Notice;
   source.Object("$EnterGameBtn")!.Position=new(240,300);source.Object("$ReturnBtn")!.Position=new(-240,300);
   enter=source.Bind("$EnterGameBtn",()=>Select(value,s,own),"SourceRoleEnter")??throw new InvalidDataException("source_role_enter");
   source.Bind("$ReturnBtn",()=>{if(Current(value,s,own)){Clear();value.CancelPresentation(s);}},"SourceRoleBack");
  }
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException){Clear();throw new NewSourceRoleSelectionResourceException("source_role_local_resource",e);}
  catch{Clear();throw;}
  Refresh();
 }
 private static IEnumerable<Node> Descendants(Node node){yield return node;foreach(var child in node.GetChildren())foreach(var item in Descendants(child))yield return item;}
 private bool Current(INewSourceRoleSelectionAdapter a,NewRoleSelectionSnapshot s,long own)=>own==presentation&&ReferenceEquals(adapter,a)&&ReferenceEquals(snapshot,s)&&ReferenceEquals(a.Current,s)&&a.IsCurrent(s);
 private bool Blocked(NewRoleSelectionSnapshot s){if(!unresolved.TryGetValue(s.DisplayOwner,out var list))return false;list.RemoveAll(x=>x.Adapter.HasDefinitiveOutcome(x.Snapshot));if(list.Count==0){unresolved.Remove(s.DisplayOwner);return false;}return true;}
 private bool Editable()=>adapter is not null&&snapshot is not null&&Current(adapter,snapshot,presentation)&&snapshot.Phase==NewRoleSelectionPhase.Ready&&!issued.TryGetValue(snapshot,out _)&&!Blocked(snapshot);
 private bool Allowed()=>Editable()&&selected is not null&&snapshot!.Rows.Any(r=>r.OpaqueId==selected)&&adapter!.CanSelect(snapshot,selected);
 private void Refresh()
 {
  if(enter is null)return;enter.Disabled=!Allowed();bool editable=Editable();
  foreach(var item in rows){item.Button.Disabled=!editable;SourcePrefabView.ChildNamed(item.Node,"$select")!.Visible=item.Row.OpaqueId==selected;}
  var row=selected is null?null:snapshot!.Rows.FirstOrDefault(r=>r.OpaqueId==selected);source!.SetText("$RoleName",row is null?"请先选择目录中的角色":row.Name);source.SetText("$RoleCareer",row is null?"":("NEW 训练职业 "+row.Career));
  if(scroll is not null)scroll.Position=new(scrollOrigin.X,Math.Clamp(scroll.Position.Y,scrollOrigin.Y-maxScroll,scrollOrigin.Y));
 }
 private void Select(INewSourceRoleSelectionAdapter a,NewRoleSelectionSnapshot s,long own){if(!Current(a,s,own)||!Allowed())return;issued.Add(s,new());unresolved.GetValue(s.DisplayOwner,_=>[]).Add((a,s));string id=selected!;Refresh();a.RequestSelect(s,id);}
 public void Clear()
 {
  if(adapter is not null&&snapshot is not null&&snapshot.Phase is NewRoleSelectionPhase.Waiting or NewRoleSelectionPhase.OutcomeUnknown){var list=unresolved.GetValue(snapshot.DisplayOwner,_=>[]);if(!list.Any(x=>ReferenceEquals(x.Adapter,adapter)&&ReferenceEquals(x.Snapshot,snapshot)))list.Add((adapter,snapshot));}
  presentation++;adapter=null;snapshot=null;selected=null;enter=null;scroll=null;rows.Clear();if(source is not null){source.Hide();RemoveChild(source);source.QueueFree();source=null;}
 }
 public override void _Process(double delta){if(adapter is not null&&snapshot is not null&&!Current(adapter,snapshot,presentation))Clear();else Refresh();}
 public override void _ExitTree()=>Clear();
}
