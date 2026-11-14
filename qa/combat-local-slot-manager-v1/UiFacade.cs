// Compile-only outer source prefab/GameUi helpers; real UI partial and Godot DLL.
using Godot;using Jianxia2.Client.Business;using System.Text.Json;
namespace Jianxia2.Client.UI;
public partial class SourcePrefabImage:Control {public Texture2D? Texture;public float Fill;}
public partial class SourcePrefabView:Control {
 public Control? Object(string x)=>null;public JsonElement SerializedNode(Control c)=>default;
 public static T? ChildComponent<T>(Control c,string s)where T:class=>null;
 public static void SetSourceText(Label l,string s){}
}
public partial class GameUi:Control {
 private readonly CombatTestSkillBook _combatTestSkillBook=new();private SourcePrefabView? _ordinarySkillBar=null,_adventureHud=null;private Control? _modal=null;
 private bool _ordinarySkillCanCast=false,_ordinaryJiayeCanCast=false,_combatTestSkillSuspended=false;
 public bool TextFocused=>false;private bool CombatTestSkillsOpen=>false;private Control? _combatTestChoice=null;private void CloseModal(){}private void ShowCombatTestSkills(){}
 private bool CombatTestPanelCurrent(SourcePrefabView p)=>true;private bool CombatTestPanelEpoch(SourcePrefabView p,long e)=>e==_combatTestSkillBook.Epoch;
 private string Page=>"adventure";private bool ModalOpen=>false;private bool CombatTestSkillsAvailable=>false;private long CombatTestUiNow=>0;
 public event Action<int,int>? CombatTestSkillCastRequested;
 private static IEnumerable<Control> Tree(Control c)=>[];
 private static Texture2D? CombatTestDisplayIcon(CombatTestSkillView? v)=>null;private static Texture2D? CombatTestKnownIcon(CombatTestSkillView? v)=>null;
 private static string CombatTestExecutionText(CombatTestSkillView v)=>"";private static string CombatTestIconDescription(CombatTestSkillView? v)=>"";
 private static void SpriteIn(Control c,string s,Texture2D? t){}private static void VisibleIn(Control c,string s,bool b){}private static void TextIn(Control c,string s,string t){}
 private void SetAdventureNotice(string s,bool b){}
}
