using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

static class Program
{
 const string Inventory="NewNpcTestInventoryRead",Character="NewNpcTestCharacterRead",Backdrop="NewNpcReadBackdropClose";
 static readonly string[] Names=[Inventory,Character,"NewNpcTestDerivedLevel","NewNpcTestTrainingEquipment","NewNpcTestClaim","NewTestShortcut",Inventory+"Extra",Character.ToLowerInvariant()];
 static void Need(bool condition,string label){if(!condition)throw new InvalidOperationException(label);}
 static NewConfiguredNpcReadResult Menu(long id=1)=>new(1,new string('a',64),id,7,8,1,2,3,4,5,"menu-"+id,30,"NPC",new string('b',64),"Menu","","title",["line"],[new("talk:a","read A","Talk")],0,1);
 sealed class Harness
 {
  public readonly NewConfiguredNpcReadView View=new();public int Owner=1,ExpectedOwner=1,Reads,Closed;
  public bool Available=true,ThrowCurrent;public readonly Dictionary<string,int> Opens=Names.ToDictionary(x=>x,_=>0);
  public Harness(){View.GetViewport().Focus=null;View.GetViewport().Handled=0;Input.LeftDown=false;View.Closed+=()=>Closed++;}
  public IReadOnlyList<NewConfiguredNpcTestEntry> Entries()=>Names.Select(name=>new NewConfiguredNpcTestEntry(name,name,
    ()=>{if(ThrowCurrent)throw new InvalidOperationException("QUEUED_CURRENT_MUST_NOT_BE_READ");return Available&&Owner==ExpectedOwner;},
    ()=>{Opens[name]++;if(name is Inventory or Character)View.Close();})).ToArray();
  public void Show(NewConfiguredNpcReadResult? menu=null)=>View.Show(menu??Menu(),(_,_)=>Reads++,testEntries:Entries());
  public Button B(string name)=>View.FixtureButton(name);
  public void Zero()=>Need(Reads==0&&Opens.Values.Sum()==0,"no action from presentation");
 }
 static string[] Cycle(Harness h)
 {
  var list=new List<string>();string at=Backdrop;
  for(int i=0;i<20;i++){Need(!list.Contains(at),"cycle repeated before close");list.Add(at);at=h.B(at).FocusNext;if(at==Backdrop)return list.ToArray();}
  throw new InvalidOperationException("cycle did not close");
 }
 static void CycleIs(Harness h,params string[] names)
 {Need(Cycle(h).SequenceEqual(names),"exact ordered cycle");foreach(var name in names)Need(h.B(name).FocusMode==Control.FocusModeEnum.All,"cycle member focus mode");}
 static void Check(string name,Action run){run();Console.WriteLine("CHECK "+name);}
 static int Main()
 {
  Check("exact_readonly_allowlist_invalid_queued_hidden",()=>
  {
   var h=new Harness();h.Show();
   CycleIs(h,Backdrop,"NewNpcReadChoice_0","NewNpcReadClose",Inventory,Character);
   Need(h.View.FixtureReadOnlyButtons().Select(x=>x.Name).SequenceEqual(new[]{Inventory,Character}),"exact two allowlist IDs");
   foreach(var name in Names.Skip(2))Need(h.B(name).FocusMode==Control.FocusModeEnum.None,"mutating/unknown shortcuts stay excluded");
   Need(h.B("NewNpcReadExecutionDisabled").Disabled,"source execution row remains disabled");
   var inv=h.B(Inventory);inv.FreeForTest(); // Name getter throws if helper reads after free.
   var chr=h.B(Character);chr.QueueFree();Need(GodotObject.IsInstanceValid(chr)&&chr.IsInsideTree(),"queued remains valid/in tree premise");
   // Real helper must reject these before touching Name/Current. Other footer Currents remain ordinary.
   Need(h.View.FixtureReadOnlyButtons().Length==0,"invalid and queued are not candidates");
   h.View.FixtureRebuild(false);CycleIs(h,Backdrop,"NewNpcReadChoice_0","NewNpcReadClose");
   var q=new Harness();q.Show();
   foreach(var name in Names)q.B(name).QueueFree();
   q.ThrowCurrent=true;Need(!q.View.FixtureRefresh(),"queued entries skipped by availability poll");q.Zero();
   var hidden=new Harness();hidden.Show();hidden.B(Inventory).Hide();hidden.B(Character).GetParent().Hide();
   hidden.View.FixtureRebuild(false);CycleIs(hidden,Backdrop,"NewNpcReadChoice_0","NewNpcReadClose");hidden.Zero();
   h.Zero();
  });
  Check("pending_immediate_disabled_callback_no_duplicate",()=>
  {
   var h=new Harness();h.Show();var inv=h.B(Inventory);var chr=h.B(Character);inv.GrabFocus();
   h.View.SetPending(true);
   Need(inv.Disabled&&chr.Disabled&&h.View.FixturePending,"immediate footer disable");
   Need(ReferenceEquals(h.View.GetViewport().Focus,h.B(Backdrop)),"pending focuses safe close");
   inv.EmitPressed();chr.EmitPressed();h.Zero();
   CycleIs(h,Backdrop,"NewNpcReadClose");
   h.View.SetPending(false);Need(!inv.Disabled&&!chr.Disabled,"pending clear restores eligible entries");
   var row=h.B("NewNpcReadChoice_0");row.EmitPressed();row.EmitPressed();inv.EmitPressed();
   Need(h.Reads==1&&h.View.FixturePending&&inv.Disabled&&h.Opens.Values.Sum()==0,"real row read sets pending once");
  });
  Check("current_owner_change_rebuild_and_focus_fallback",()=>
  {
   var h=new Harness();h.Show();var inv=h.B(Inventory);inv.GrabFocus();h.Owner=2;h.View._Process(0);
   Need(inv.Disabled&&h.B(Character).Disabled,"owner mismatch disabled both");
   CycleIs(h,Backdrop,"NewNpcReadChoice_0","NewNpcReadClose");
   Need(ReferenceEquals(h.View.GetViewport().Focus,h.B(Backdrop)),"ineligible focus falls back");
   inv.EmitPressed();h.Zero();
   h.Owner=1;h.View._Process(0);Need(!inv.Disabled,"same owner eligibility restored");
   CycleIs(h,Backdrop,"NewNpcReadChoice_0","NewNpcReadClose",Inventory,Character);
   h.Available=false;inv.EmitPressed();h.Zero(); // Still-enabled UI cannot bypass the Current callback.
   h.View._Process(0);Need(inv.Disabled,"next frame reflects Current false");
  });
  Check("same_menu_focus_restore_and_actual_reveal_method",()=>
  {
   var h=new Harness();var menu=Menu();h.Show(menu);var old=h.B(Inventory);old.GrabFocus();
   long generation=h.View.FixtureGeneration;h.Show(menu);
   Need(h.View.FixtureGeneration>generation,"Show retires prior render generation");
   var inv=h.B(Inventory);Need(!ReferenceEquals(inv,old)&&ReferenceEquals(h.View.GetViewport().Focus,inv),"same menu footer focus restored");
   old.EmitPressed();h.Zero();
   var scroll=h.View.FixtureOptions();scroll.SetOffset(0);inv.GetParent().Position=new(0,500);
   int before=scroll.SetCalls;inv.GrabFocus();
   Need(scroll.SetCalls>before&&scroll.Offset>0,"real RevealKeyboardChoice reached managed scroll seam");
   Input.LeftDown=true;before=scroll.SetCalls;inv.EmitFocusEntered();Input.LeftDown=false;
   Need(scroll.SetCalls==before,"mouse drag guard unchanged");
   h.Zero();
  });
  Check("replacement_generation_old_footer_cannot_open",()=>
  {
   var h=new Harness();h.Show(Menu(1));var old=h.B(Inventory);long generation=h.View.FixtureGeneration;
   h.Owner=2;h.ExpectedOwner=2;h.Show(Menu(2));
   Need(h.View.FixtureGeneration>generation&&h.View.IsOpen,"new menu generation active");
   old.Disabled=false;old.EmitPressed();h.Zero();
   h.B(Inventory).EmitPressed();
   Need(h.Opens[Inventory]==1&&h.Closed==1&&!h.View.IsOpen,"new callback works, old did not");
  });
  Check("close_reopen_old_callback_and_close_event",()=>
  {
   var h=new Harness();h.Show();var old=h.B(Character);h.View.Close();h.View.Close();
   Need(h.Closed==1&&!h.View.IsOpen,"Close event only for prior open menu");
   old.Disabled=false;old.EmitPressed();h.Zero();
   h.Owner=3;h.ExpectedOwner=3;h.Show(Menu(3));old.EmitPressed();h.Zero();
   h.B(Character).EmitPressed();Need(h.Opens[Character]==1&&h.Closed==2,"fresh reopened callback");
  });
  Check("existing_disabled_current_gate_and_explicit_press_once",()=>
  {
   var h=new Harness();h.Show();var b=h.B(Inventory);
   b.Disabled=true;b.EmitPressed();h.Zero();
   b.Disabled=false;h.Available=false;b.EmitPressed();h.Zero();
   h.Available=true;b.EmitPressed();b.EmitPressed();
   Need(h.Opens[Inventory]==1&&h.Closed==1&&!h.View.IsOpen,"real closure once when local Open closes menu");
   // No claim of indefinite debounce for an action that keeps Current true and leaves menu open.
  });
  Check("no_native_enter_space_claim_generic_shortcut_unchanged",()=>
  {
   var h=new Harness();h.Show();h.B(Inventory).GrabFocus();
   h.View._UnhandledKeyInput(new InputEventKey{Pressed=true,Keycode=Key.Enter});
   h.View._UnhandledKeyInput(new InputEventKey{Pressed=true,Keycode=Key.Space});
   Need(h.View.GetViewport().Handled==0,"production reading handler does not synthesize button activation");h.Zero();
   var scroll=h.View.FixtureText();int sets=scroll.SetCalls;
   h.View._UnhandledKeyInput(new InputEventKey{Pressed=true,Keycode=Key.Pagedown});
   Need(h.View.GetViewport().Handled==1&&scroll.SetCalls==sets+1,"existing reading key handler still reached");h.Zero();
   var generic=h.B("NewTestShortcut");Need(generic.FocusMode==Control.FocusModeEnum.None&&!Cycle(h).Contains(generic.Name),"generic remains mouse-only");
   generic.EmitPressed();Need(h.Opens["NewTestShortcut"]==1&&h.View.IsOpen,"existing generic explicit callback not removed");
   h.B(Inventory).EmitPressed();Need(h.Opens[Inventory]==1&&!h.View.IsOpen,"explicit read-only callback positive, not native key dispatch");
  });
  Console.WriteLine("PASS 8 controlled read-only NPC footer groups; whole View/Keyboard/Model with managed facade; no native Enter/Space, Main, assets or network");
  return 0;
 }
}
