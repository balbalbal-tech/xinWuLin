using Godot;
using System.Runtime.CompilerServices;
namespace Jianxia2.Client.UI;

// NEW supported-career adapter, original RoleCreator widgets; not public login yet.
public partial class NewSourceCareerCreationView:Control
{
 private SourcePrefabView? source;
 private INewSourceCareerCreationAdapter? adapter;
 private NewCareerCreationSnapshot? snapshot;
 private LineEdit? nameInput;
 private Button? create;
 private Label? feedback;
 private readonly List<(int Career,Control Row,Button Button)> choices=[];
 private int career=1;
 private long generation;
 private readonly ConditionalWeakTable<NewCareerCreationSnapshot,object> issued=new();
 private readonly ConditionalWeakTable<object,List<(INewSourceCareerCreationAdapter Adapter,NewCareerCreationSnapshot Snapshot)>> unresolved=new();
 public override void _Ready(){SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);MouseFilter=MouseFilterEnum.Ignore;}
 public void Show(INewSourceCareerCreationAdapter next)
 {
  var s=next.Current;
  if(s is not null&&(s.DisplayOwner is null||s.DisplayRevision<0||!Enum.IsDefined(s.Phase)||s.Notice is null||s.Notice.Length>500||s.NamePolicyId!=NewNamedCharacterNamePolicy.Id||s.IssuedName is not null&&NewNamedCharacterNamePolicy.Error(s.IssuedName) is not null||(s.IssuedName is null)!=(s.IssuedCareer is null)||s.IssuedCareer is not null and not(1 or 2 or 3)))throw new InvalidDataException("source_career_snapshot");
  if(s is null||!next.IsCurrent(s)){Clear();return;}
  if(ReferenceEquals(adapter,next)&&ReferenceEquals(snapshot,s)){Refresh();return;}
  Clear();adapter=next;snapshot=s;long own=generation;career=s.IssuedCareer??1;
  try
  {
   source=SourcePrefabView.Create(this,"LegacySupportedCareerCreator",exclusiveTextureLifetime:true);source.ShowRoot();source.Object("$LiuPaiGrid?")!.Position=Vector2.Zero;source.Object("Title")!.Position=Vector2.Zero;
   source.Object("nameInput")!.Position=new(-100,-150);
   nameInput=source.Component<LineEdit>("$inputLbl")??throw new InvalidDataException("source_career_name");nameInput.MaxLength=0;nameInput.Text=s.IssuedName??"新侠客";nameInput.TextChanged+=_=>Refresh();
   source.Object("RoleName")!.Position=new(-420,-150);source.SetText("RoleName","新角色名：");
   source.Object("SelectCareer")!.Position=new(-420,-60);source.SetText("SelectCareer","NEW 训练职业 1 / 2 / 3");
   var template=source.Object("LiuPaiSlot")??throw new InvalidDataException("source_career_template");
   for(int id=1;id<=3;id++)
   {
    int choice=id;var row=id==1?template:source.CloneSubtree(template);row.Position=new(-280+(id-1)*280,30);row.Visible=true;
    var label=SourcePrefabView.ChildComponent<Label>(row,"$Lab_LiuPai")??throw new InvalidDataException("source_career_label");label.Text="训练职业 "+id;label.TooltipText=NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation;label.Size=new(240,44);label.Position=new(-120,-22);label.ClipText=true;
    SourcePrefabView.ChildNamed(row,"$LiuPaiSprite")!.Visible=false;
    var button=row.GetChildren().OfType<Button>().Single();button.Name="SourceCareerChoice"+id;button.MouseFilter=MouseFilterEnum.Stop;button.Position=new(-130,-35);button.Size=new(260,70);button.Pressed+=()=>{if(Current(next,s,own)&&s.Phase==NewCareerCreationPhase.Ready&&!Blocked(s)){career=choice;Refresh();}};choices.Add((id,row,button));
   }
   source.Object("$createBtn")!.Position=new(240,220);
   // Text is an original child label, not the button container.
   SourcePrefabView.ChildComponent<Label>(source.Object("$createBtn")!,"Label")!.Text="创建新人物";
   source.Object("$returnBtn")!.Position=new(-240,220);
   source.Bind("$returnBtn",()=>{if(Current(next,s,own)){Clear();next.CancelPresentation(s);}},"SourceCareerBack");
   create=source.Bind("$createBtn",()=>Submit(next,s,own),"SourceCareerCreate")??throw new InvalidDataException("source_career_create");
   source.Object("$miaosu")!.Position=new(-420,100);var notice=feedback=source.Component<Label>("$miaosu")!;notice.Size=new(840,90);notice.AddThemeFontSizeOverride("font_size",20);notice.AutowrapMode=TextServer.AutowrapMode.WordSmart;notice.ClipText=true;notice.Text=NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation+"\n"+s.Notice;notice.TooltipText=notice.Text;
  }
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException){Clear();throw new NewSourceCareerCreationResourceException("source_career_local_resource",e);}
  catch{Clear();throw;}
  Refresh();
 }
 private bool Current(INewSourceCareerCreationAdapter a,NewCareerCreationSnapshot s,long own)=>own==generation&&ReferenceEquals(adapter,a)&&ReferenceEquals(snapshot,s)&&ReferenceEquals(a.Current,s)&&a.IsCurrent(s);
 private bool Blocked(NewCareerCreationSnapshot s)
 {
  if(!unresolved.TryGetValue(s.DisplayOwner,out var list))return false;
  list.RemoveAll(x=>x.Adapter.HasDefinitiveOutcome(x.Snapshot));if(list.Count==0){unresolved.Remove(s.DisplayOwner);return false;}return true;
 }
 private bool Allowed()=>adapter is not null&&snapshot is not null&&Current(adapter,snapshot,generation)&&snapshot.Phase==NewCareerCreationPhase.Ready&&career is 1 or 2 or 3&&!issued.TryGetValue(snapshot,out _)&&!Blocked(snapshot)&&nameInput is not null&&NewNamedCharacterNamePolicy.Error(nameInput.Text) is null&&adapter.CanCreate(snapshot,career,nameInput.Text);
 private void Refresh()
 {
  if(create is null)return;create.Disabled=!Allowed();
  if(feedback is not null&&snapshot is not null&&nameInput is not null){var error=NewNamedCharacterNamePolicy.Error(nameInput.Text);feedback.Text=error is null?(NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation+"\n"+snapshot.Notice):(error+"\n"+NewNamedCharacterNamePolicy.Explanation(error));feedback.TooltipText=feedback.Text;}
  bool editable=adapter is not null&&snapshot is not null&&Current(adapter,snapshot,generation)&&snapshot.Phase==NewCareerCreationPhase.Ready&&!issued.TryGetValue(snapshot,out _)&&!Blocked(snapshot);
  if(nameInput is not null)nameInput.Editable=editable;
  foreach(var item in choices){item.Button.Disabled=!editable;var marker=SourcePrefabView.ChildNamed(item.Row,"$Select");if(marker is not null)marker.Visible=item.Career==career;}
 }
 private void Submit(INewSourceCareerCreationAdapter a,NewCareerCreationSnapshot s,long own)
 {
  if(!Current(a,s,own)||!Allowed())return;
  issued.Add(s,new());var list=unresolved.GetValue(s.DisplayOwner,_=>[]);list.Add((a,s));
  string name=nameInput!.Text;int selected=career;Refresh();a.RequestCreate(s,selected,name);
 }
 public void Clear(){if(adapter is not null&&snapshot is not null&&snapshot.Phase is NewCareerCreationPhase.Waiting or NewCareerCreationPhase.OutcomeUnknown){var pending=unresolved.GetValue(snapshot.DisplayOwner,_=>[]);if(!pending.Any(x=>ReferenceEquals(x.Adapter,adapter)&&ReferenceEquals(x.Snapshot,snapshot)))pending.Add((adapter,snapshot));}generation++;adapter=null;snapshot=null;create=null;nameInput=null;feedback=null;choices.Clear();if(source is not null){source.Hide();RemoveChild(source);source.QueueFree();source=null;}}
 public override void _Process(double delta){if(adapter is not null&&snapshot is not null&&!Current(adapter,snapshot,generation))Clear();else Refresh();}
 public override void _ExitTree()=>Clear();
}
