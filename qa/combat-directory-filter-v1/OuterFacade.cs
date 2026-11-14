// Compile-only exterior contracts. No members from the 15 actual sources are redeclared.
using Godot;using System.Text.Json;
namespace Jianxia2.Client.UI;
public partial class SourcePrefabImage:Control {public Texture2D? Texture;public float Fill;public int ImageType;}
public sealed class SourceScrollRegion:Control {public float Maximum,Offset;public event Action? Changed;public void SetOffset(float f){}public void RefreshBounds(){}}
public partial class SourcePrefabView:Control {
 public Control? Object(string s)=>null;public IEnumerable<Control> Objects(string s)=>[];
 public IEnumerable<(string,Button)> Buttons()=>[];public JsonElement SerializedNode(Control c)=>default;
 public static Control? ChildNamed(Control p,string n)=>null;public static T? ChildComponent<T>(Control p,string n)where T:class=>null;
 public static void SetSourceText(Label l,string s){}public void SetLegacyLayerOffset(int i){}
 public void SetVisible(string s,bool b){}public void SetRichTextWithin(Control p,string n,string t){}
 public Control? GridTemplate(Control p)=>null;public Vector2 GridCell(Control p)=>default;public Control CloneSubtree(Control c,Control parent)=>new();
 public SourceScrollRegion? MakePanelScroll(Control p,string name)=>null;
}
public static class SourceIcons {public static Texture2D? Get(string s)=>null;}
public partial class GameUi:Control {
 private string Page=>"adventure";private bool ModalOpen=>false;public bool TextFocused=>false;private string _section="";
 private SourcePrefabView? _sourcePanel=null,_ordinarySkillBar=null,_adventureHud=null;private Control? _modal=null;
 private bool _ordinarySkillCanCast=false,_ordinaryJiayeCanCast=false;
 private static IEnumerable<Control> Tree(Control c)=>[];private static Button? FirstButton(Control c)=>null;
 private static void TextIn(Control c,string n,string t){}private static void VisibleIn(Control c,string n,bool b){}private static void SpriteIn(Control c,string n,Texture2D? t){}
 private SourcePrefabView OpenRetainedPanel(string name,string section,bool exclusiveTextureLifetime)=>new();
 private void CloseModal(){}private void SetAdventureNotice(string s,bool b){}private void ReflowOrdinarySkillDetails(SourcePrefabView p,Control c){}
}
