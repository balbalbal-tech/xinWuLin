using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
public partial class IntegrationProbe:Node3D
{
 int checks;
 void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks++;}
 async Task Push(Key key,bool pressed=true,bool echo=false,bool ctrl=false,bool shift=false,bool alt=false,bool meta=false)
 {GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Unicode=key==Key.T?(uint)'t':0,Pressed=pressed,Echo=echo,CtrlPressed=ctrl,ShiftPressed=shift,AltPressed=alt,MetaPressed=meta});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 NewConfiguredAll31HealthSnapshot Snapshot(NewConfiguredWorldMain m,long revision,IReadOnlyDictionary<uint,(long Generation,int Hp)>? changed=null)
 {
  return new(1,m.Scope.MapId,m.Scope.RuntimeMapId,m.Scope.MapEpoch,1,m.Instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,m.Registry.SubsetSha256,new string((char)('b'+revision),64),m.Registry.Candidates.Keys.Order().Select(id=>{var v=changed is not null&&changed.TryGetValue(id,out var value)?value:(1L,100);return new NewConfiguredAll31HealthRow(id,v.Item1,$"{m.Instance}:{id}:{v.Item1}",revision+1,v.Item2,100);}).ToArray());
 }
 NewConfiguredAll31HealthPage[] Pages(NewConfiguredAll31HealthSnapshot s)
 {int total=s.Rows.Length,n=Math.Max(1,(total+31)/32);return Enumerable.Range(0,n).Select(i=>new NewConfiguredAll31HealthPage(1,s.MapId,s.RuntimeMapId,s.MapEpoch,1,s.CombatInstanceId,s.CombatRevision,s.RegistrySha256,s.MapSubsetSha256,s.Checkpoint,NewConfiguredAll31CombatProtocol.Hash(s),i,n,total,s.Rows.Skip(i*32).Take(32).ToArray())).ToArray();}
 void Publish(NewConfiguredWorldMain m,NewConfiguredAll31HealthSnapshot s)
 {var pages=Pages(s);for(int i=0;i<pages.Length;i++)Check(m.State.AcceptHealth(m.Scope,pages[i])==(i==pages.Length-1),"only complete actual ordered health set publishes");}
 public override async void _Ready()
 {
  try
  {
   Check(new[]{typeof(All31Registry),typeof(NewAll31ClientMapRegistry),typeof(NewAll31CombatClientState),typeof(NewAll31ClientScope),typeof(NewConfiguredAll31HealthRow),typeof(NewConfiguredBasicAttackSelection),typeof(NewConfiguredClickAttackIntent)}.All(t=>t.Assembly==GetType().Assembly),"actual registry/state/selection/intent types compiled in current fixture assembly, no historical Client DLL");
   var source=All31Registry.LoadFile(System.Environment.GetEnvironmentVariable("CYCLE_REGISTRY")!);var registry=new NewAll31ClientMapRegistry(source,93);
   Check(registry.Candidates.Count>=3,"real map93 source candidate set");var ids=registry.Candidates.Keys.Order().Take(3).ToArray();
   var eye=new Camera3D{Position=new(0,0,10),Current=true};AddChild(eye);eye.LookAt(Vector3.Zero);
   var view=new NewConfiguredWorldPresentation();AddChild(view);view.Seed(registry,ids);
   var main=new NewConfiguredWorldMain();AddChild(main);main.Setup(registry,view,eye);Publish(main,Snapshot(main,0));
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(main.State.Ready&&GetViewport().GuiGetFocusOwner() is null,"real health published; naturally no GUI focus");
   Check(ids.All(id=>view.IsAll31CyclePickable(eye,id,1)),"three actual source IDs pass actual camera/mesh picker");
   main.Click(ids[0]);Check(main.Active&&main.Selected==ids[0]&&main.AttackCalls==0&&main.MoveCalls==0,"actual click partial captures life before pose/approach can issue");
   main.ResumeNpcNavigation();int npc=main.NpcCancels;await Push(Key.T);
   Check(!main.Active&&main.Selected==ids[1]&&view.Selection==ids[1],"actual Input retires click; handler cycles from pre-attack selected life");
   Check(main.NpcNavigationActive&&main.NpcCancels==npc,"T does not invoke NPC cancellation adapter");
   main.Tick();Check(main.AttackCalls==0&&main.MoveCalls==0,"retired real click tick cannot continue");
   await Push(Key.T);Check(main.Selected==ids[2],"next ascending actual candidate");await Push(Key.T);Check(main.Selected==ids[0],"wrap to first");
   await Push(Key.T,false);await Push(Key.T,echo:true);Check(main.Selected==ids[0],"release and echo do not cycle");
   await Push(Key.T,ctrl:true);await Push(Key.T,alt:true);await Push(Key.T,shift:true);await Push(Key.T,meta:true);Check(main.Selected==ids[0],"modifiers let UI own input");
   var panel=new VBoxContainer();AddChild(panel);var button=new Button{Text="UI"};var edit=new LineEdit();panel.AddChild(button);panel.AddChild(edit);button.FocusNext=edit.GetPath();edit.FocusPrevious=button.GetPath();button.GrabFocus();
   await Push(Key.T);Check(main.Selected==ids[0]&&GetViewport().GuiGetFocusOwner()==button,"Button focus preserves selection");await Push(Key.Tab);Check(GetViewport().GuiGetFocusOwner()==edit,"Tab traversal stays GUI");await Push(Key.T);Check(edit.Text=="t"&&main.Selected==ids[0],"LineEdit receives T");
   panel.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(GetViewport().GuiGetFocusOwner() is null,"UI deletion naturally retires focus");
   main.SetModal(true);await Push(Key.T);Check(main.Selected==ids[0],"modal blocks T");main.SetModal(false);
   main.HoldPose=false;await Push(Key.Key1);Check(main.AttackCalls==1&&main.State.AttackPending,"unchanged 1 gate issues actual pending DTO through fixture sink");
   await Push(Key.T);Check(main.Selected==ids[1]&&main.State.AttackPending&&main.AttackCalls==1,"T preserves real pending request while changing selection");
   var damage=new Dictionary<uint,(long,int)>{{ids[0],(1,75)}};var committed=Snapshot(main,1,damage);
   var result=new NewConfiguredAll31AttackResult(1,1,93,1,1,"Committed",main.Instance,1,committed.Checkpoint);
   Check(main.State.AcceptResult(main.Scope,result)&&main.State.WaitingForHealth,"real receipt waits complete health");main.Receipt(result);Check(main.Selected==ids[1]&&!main.Active,"late receipt never restarts retired click or changes selection");
   var pages=Pages(committed);Check(pages.Length>1,"real map requires multiple pages");Check(!main.State.AcceptHealth(main.Scope,pages[0])&&main.State.AttackPending,"partial snapshot preserves pending");
   for(int i=1;i<pages.Length;i++)Check(main.State.AcceptHealth(main.Scope,pages[i])==(i==pages.Length-1),"remainder completes real state");
   Check(main.State.Ready&&main.State.Published[ids[0]].Hp==75&&main.Selected==ids[1],"complete accounting does not overwrite newly selected target");
   Check(!main.Remember(uint.MaxValue,1)&&main.Selected==ids[1],"foreign source cannot read-only capture");Check(!main.Remember(ids[2],2)&&main.Selected==ids[1],"wrong life cannot capture");
   await Push(Key.Escape);Check(main.Selected==0&&view.Selection==0,"unchanged Escape clears local selection");
   view.HideAll();await Push(Key.T);Check(main.Selected==0&&main.AttackCalls==1&&main.MoveCalls==0,"empty actual visible set never attacks or moves");view.ShowAll();
   await Push(Key.T);Check(main.Selected==ids[0],"explicit T selects after visibility restored");
   damage[ids[0]]=(1,0);Publish(main,Snapshot(main,2,damage));view.SetLife(ids[0],1,false);Check(main.Selected==0,"real published target death invalidates selection");
   await Push(Key.T);Check(main.Selected==ids[1],"dead source excluded from cycle");main.SetDead(true);await Push(Key.T);Check(main.Selected==0,"player death prevents selection and resolution");main.SetDead(false);
   await Push(Key.T);Check(main.Selected==ids[1],"new explicit selection after player context returns");main.LoseOwner();await Push(Key.T);Check(main.Selected==0,"connection owner change invalidates old choice");
   Check(main.AttackCalls==1&&main.MoveCalls==0,"all T events generated no command sink call; not TCP or server proof");
   GD.Print($"PASS {checks} integrated candidate handler/source-click/basic/input/real-All31-state checks; fixture outer Main/transport/render registration, not full Main or OS acceptance");GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
