using Godot;
using Jianxia2.Client.UI;
public partial class Probe:Node
{
 sealed class Creator:INewSourceCareerCreationAdapter
 {
  public NewCareerCreationSnapshot? Current{get;}=new(new(),1,NewCareerCreationPhase.Ready,"synthetic admitted directory",NewNamedCharacterNamePolicy.Id);
  public bool IsCurrent(NewCareerCreationSnapshot s)=>ReferenceEquals(s,Current);
  public bool CanCreate(NewCareerCreationSnapshot s,int career,string name)=>false;
  public void RequestCreate(NewCareerCreationSnapshot s,int career,string name)=>throw new Exception("unexpected create");
  public bool HasDefinitiveOutcome(NewCareerCreationSnapshot s)=>false;
  public void CancelPresentation(NewCareerCreationSnapshot s){}
 }
 sealed class Selector:INewSourceRoleSelectionAdapter
 {
  public NewRoleSelectionSnapshot? Current{get;}=new(new(),1,NewRoleSelectionPhase.Ready,[new("synthetic-row","只读角色",3)],"synthetic admitted directory");
  public bool IsCurrent(NewRoleSelectionSnapshot s)=>ReferenceEquals(s,Current);
  public bool CanSelect(NewRoleSelectionSnapshot s,string id)=>false;
  public void RequestSelect(NewRoleSelectionSnapshot s,string id)=>throw new Exception("unexpected select");
  public bool HasDefinitiveOutcome(NewRoleSelectionSnapshot s)=>false;
  public void CancelPresentation(NewRoleSelectionSnapshot s){}
 }
 int checks;
 void Check(bool ok,string name){if(!ok)throw new Exception(name);GD.Print("PASS "+name);checks++;}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 async Task Frames(){for(int i=0;i<8;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1280,720);GetTree().Root.ContentScaleSize=Vector2I.Zero;
   string text=NewConfiguredCharacterReadSnapshot.TrainingCareerExplanation;
   Check(text.Contains("以进入世界后的服务端确认为准")&&text.Contains("可能未命中")&&!text.Contains("水火棍27"),"actual_shared_explanation_no_unadmitted_damage");
   var layer=new CanvasLayer();AddChild(layer);var creator=new NewSourceCareerCreationView();layer.AddChild(creator);creator.Show(new Creator());await Frames();
   var form=Nodes(creator).OfType<SourcePrefabView>().Single();
   Check(form.SourcePath=="Assets/Resources/RoleCreatorForm.prefab","actual_original_creator_form");
   Check(Nodes(creator).OfType<Label>().Count(l=>l.TooltipText==text)>=3,"three_career_tooltips_use_current_explanation");
   var description=form.Component<Label>("$miaosu")!;
   Check(description.Text.StartsWith(text)&&description.TooltipText==description.Text,"creator_initial_description_and_tooltip");
   Nodes(creator).OfType<LineEdit>().Single().Text="新角色";await Frames();
   Check(description.Text.StartsWith(text)&&description.TooltipText==description.Text,"creator_name_refresh_uses_same_explanation");
   Check(Nodes(creator).OfType<Button>().Single(b=>b.Name=="SourceCareerCreate").Disabled,"no_create_permission_invented");
   creator.QueueFree();await Frames();
   var selector=new NewSourceRoleSelectionView();layer.AddChild(selector);selector.Show(new Selector());await Frames();
   form=Nodes(selector).OfType<SourcePrefabView>().Single();
   Check(form.SourcePath=="Assets/Resources/RoleSelectorForm.prefab","actual_original_selector_form");
   var title=form.Component<Label>("lisu_title")!;
   Check(title.Text.StartsWith("NEW训练角色 · 固定1011外观")&&!title.Text.Contains("25/27"),"actual_selector_title_no_damage_promise");
   Check(title.TooltipText.StartsWith(text),"actual_selector_tooltip_current_explanation");
   Check(Nodes(selector).OfType<Button>().Single(b=>b.Name=="SourceRoleEnter").Disabled,"no_selection_permission_invented");
   selector.QueueFree();await Frames();
   var character=new NewConfiguredSourceCharacterView();layer.AddChild(character);
   var owner=new NewCharacterReadOwner(new(),1,1,"synthetic-owner",1,25,1);
   Check(character.Open(new(owner,1,0,0,0,100,100)),"actual_character_view_accepts_valid_readonly_owner");await Frames();
   Check(Nodes(character).OfType<Label>().Single(l=>l.Name=="ConfirmedCharacterValues").TooltipText==text,"actual_character_tooltip_current_explanation");
   character.Close();character.QueueFree();await Frames();
   GD.Print("TRAINING_DAMAGE_COPY_PRESENTATION PASS "+checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
