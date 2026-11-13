
using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;
// Empty layout double: no asset loading, original prefab constructor or image path.
internal sealed class SourcePrefabView:Control
{
    internal readonly Dictionary<string,Action> Bindings=new();
    internal static int CloneCalls;
    public IEnumerable<(string,Button)> Buttons()=>Array.Empty<(string,Button)>();
    public Button? Bind(string name,Action callback,string label){Bindings[name]=callback;return new Button();}
    public void SetVisible(string name,bool value){}
    public void SetText(string name,string text){}
    public IEnumerable<Control> Objects(string name)=>Array.Empty<Control>();
    public Control? Object(string name)=>null;
    public Control? GridTemplate(Control grid)=>null;
    public Vector2 GridCell(Control grid)=>new(32,32);
    public Control CloneSubtree(Control template,Control grid){CloneCalls++;throw new InvalidOperationException("unexpected clone path");}
}
internal static class CombatTestItemIcons
{
    public static object? GetMobile(uint type,out string diagnostic){diagnostic="";throw new InvalidOperationException("unexpected icon path");}
}
public partial class GameUi:Control
{
    private string Page="adventure",_section="";
    private bool ModalOpen;
    private bool _mobileBagInspectionEnabled;
    private SourcePrefabView? _sourcePanel;
    internal readonly List<string> Trace=new(),Notices=new();
    internal int RenderCalls,CloseCalls,RequestCalls;
    private SourcePrefabView OpenRetainedPanel(string name,string section,bool exclusiveTextureLifetime)
    {
        if(name!="LegacyRoleBagForm"||!exclusiveTextureLifetime)throw new InvalidOperationException("unexpected panel");
        RenderCalls++;Trace.Add("render");_section=section;ModalOpen=true;
        return _sourcePanel=new SourcePrefabView();
    }
    private void CloseModal(){CloseCalls++;Trace.Add("close");ModalOpen=false;_sourcePanel=null;}
    private void SetAdventureNotice(string message,bool prominent){if(!prominent)throw new InvalidOperationException("notice flag");Notices.Add(message);Trace.Add("notice");}
    private void ResetMobileGrowth(){}
    private void ResetMobileRoleModel(){}
    private void ResetMobileBagInspection(){}
    private void CloseMobileMedicineTip(){}
    private void CloseMobileRootMedicineTip(){}
    private void CloseMobileBagInspection(){}
    private void ObserveMobileGrowth(MobileBootstrapSnapshot? snapshot,bool enabled,bool canRequest,long? cost){}
    private void RefreshMobileGrowth(){}
    private void RefreshMobileRoleModel(){}
    private void BindMobileGrowth(SourcePrefabView p,MobileEquipmentState s,long e){}
    private void BindMobileRoleModel(SourcePrefabView p,MobileEquipmentState s,long e){}
    private void BindMobileBagInspection(SourcePrefabView p,MobileEquipmentState s,long e){}
    private bool BindMobileRootMedicineSlot(SourcePrefabView p,Control s,long e,uint slot)=>false;
    private void BindMobileMedicineSlot(SourcePrefabView p,Control s,long e,bool hp){}
    private static IEnumerable<Node> Tree(Node node)=>new[]{node};
    private static void VisibleIn(Control slot,string name,bool value){}
    private static void SpriteIn(Control slot,string name,object? value){}
    private static void TextIn(Control slot,string name,string text){}
}
