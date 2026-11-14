using Jianxia2.Client.Business;
namespace Godot {
 public class GodotObject {public bool Valid=true;public static bool IsInstanceValid(GodotObject o)=>o.Valid;}
 public class Control:GodotObject {public bool Visible=true,Queued;public bool IsQueuedForDeletion()=>Queued;public bool IsVisibleInTree()=>Visible;}
 public class Button:Control {public bool Disabled;}
 public class InputEvent{}
 public class InputEventKey:InputEvent {public bool Pressed=true,Echo,CtrlPressed,AltPressed,ShiftPressed,MetaPressed;public Key Keycode;}
 public enum Key {Escape,Key1,Key2,Key3,Key4,Key5,Key6,Key7,Key8,Key9,Other}
}
namespace Jianxia2.Client.UI {
 using Godot;public class SourcePrefabView:Control{}
 public partial class GameUi:Control {
  public CombatTestSkillBook Book=new();private CombatTestSkillBook _combatTestSkillBook=>Book;
  public Control?[] _combatTestSlots=new Control?[9];public SourcePrefabView? _combatTestHudOwner=new(),_ordinarySkillBar;public long _combatTestHudEpoch=1;
  public Control? _combatTestHudGroup=new();public bool ModalOpen,TextFocused,CombatTestSkillsAvailable=true;public string Page="adventure";public long CombatTestUiNow=10;
  public bool CombatTestSkillsOpen;private Control? _combatTestChoice;public void CloseModal(){}public void ShowCombatTestSkills(){}
  private readonly Dictionary<Control,Button> buttons=new();public Button Sender(int i)=>buttons[_combatTestSlots[i]!];
  private IEnumerable<Control> Tree(Control c)=>new[]{buttons[c]};public int Reasons;public bool LastDispatch;public void DropSubscriber()=>CombatTestSkillCastRequested=null;private void ShowCombatTestHudReason(int i,bool p){Reasons++;}
 public int Sent;public CombatTestSkillBinding? Last;
  public event Action<int,int>? CombatTestSkillCastRequested;public void RefreshCombatTestSkillsHud(){}
  public GameUi(){_ordinarySkillBar=_combatTestHudOwner;for(int i=0;i<9;i++){_combatTestSlots[i]=new();buttons.Add(_combatTestSlots[i]!,new());}CombatTestSkillCastRequested+=(id,l)=>{Sent++;Last=new(id,l);};Book.Observe(new(1,1,1,"s",true,0,new[]{new CombatTestSkillView(1,"test",0,0,2,2,true,"","",MaximumExecutableLevel:2)}));Book.Select(1,1);for(int i=0;i<9;i++)Book.Bind(i);Book.UpdateGates(1,1,new[]{new CombatTestSkillGate(1,true,"")},10);}
  public void StaleMouse()=>DispatchCombatTestHudSlot(0,0,_combatTestHudOwner!,_combatTestSlots[0]!);
  public void Mouse()=>LastDispatch=DispatchCombatTestHudSlot(0,_combatTestHudEpoch,_combatTestHudOwner!,_combatTestSlots[0]!);
 }
}
