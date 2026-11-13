using Godot;
namespace Jianxia2.Client.UI;
// Explicit managed boundary: only the complete real IncomingPages partial is under test.
public partial class ConfiguredWorldMapView:Control
{
    private readonly WorldMapWindowState _state=new();
    private Control? _content;
    private bool _detail=true;
    private bool _experimentalPortalWalk=true;
    private HashSet<uint>? _experimentalMapSet=null;
    public bool IsOpen=>_state.IsOpen;
    private bool Current(long generation)=>IsOpen&&generation==_state.ViewGeneration;
    private bool ExperimentalMapAllowed(uint map)=>_experimentalMapSet is null||_experimentalMapSet.Contains(map);
    private static WorldMapCatalog Catalog()=>new("same",
        Enumerable.Range(1,10).Select(i=>new WorldMapCatalogMap((uint)i,"地图"+i)),
        Enumerable.Range(1,9).Select(i=>new WorldMapCatalogPortal("k"+i,(uint)i,(uint)i,"entry"+i,1,1,10)),
        Array.Empty<WorldMapCatalogNpc>());
    public ConfiguredWorldMapView()
    {_state.SetCatalog(Catalog());_state.SetLocation(1,0,0,7);_state.Open();_state.Select(10);BuildControlled();}
    private void BuildControlled()
    {
        // Actual View body is source-bound separately; construction here is a double.
        _state.RefreshView();_content?.Retire();_content=new Control();AddChild(_content);
        AddIncomingPortalPages(_state.Catalog!,_state.SelectedMapId,_state.ViewGeneration);
    }
    private T Find<T>(string name)where T:Control
    {
        T? Search(Control c)
        {if(c is T t&&c.Name==name)return t;foreach(var child in c.Children){var result=Search(child);if(result is not null)return result;}return null;}
        return Search(_content!)??throw new Exception(name);
    }
    public Label Label=>Find<Label>("WorldMapIncomingPortals");
    public Button Previous=>Find<Button>("WorldMapIncomingPrevious");
    public Button Next=>Find<Button>("WorldMapIncomingNext");
    public string State()=>System.Text.Json.JsonSerializer.Serialize(new{_state.IsOpen,_state.CurrentMapId,_state.SelectedMapId,_state.OwnerEpoch,_state.ViewGeneration,_state.X,_state.Z});
    public Control? QueuedProbe {get;private set;}
    private void QueueForTest(Control control){control.QueueFree();QueuedProbe=control;}
    public void Change(string kind)
    {
        switch(kind)
        {
            case "close":_state.Close();break;
            case "reopen":_state.Close();_state.Open();_state.Select(10);BuildControlled();break;
            case "map":_state.Select(9);break;
            case "catalog":_state.SetCatalog(Catalog());break;
            case "epoch":_state.SetLocation(1,0,0,8);break;
            case "generation":_state.RefreshView();break;
            case "content-replaced":_content=new Control();AddChild(_content);break;
            case "content-detached":_content!.Parent=null;break;
            case "content-retired":_content!.Retire();break;
            case "panel-hidden":Find<VBoxContainer>("WorldMapIncomingPortalsPanel").Visible=false;break;
            case "panel-detached":Find<VBoxContainer>("WorldMapIncomingPortalsPanel").Parent=null;break;
            case "panel-retired":Find<VBoxContainer>("WorldMapIncomingPortalsPanel").Retire();break;
            case "label-retired":Label.Retire();break;
            case "label-hidden":Label.Visible=false;break;
            case "controls-retired":Find<HFlowContainer>("WorldMapIncomingPortalPages").Retire();break;
            case "previous-retired":Previous.Retire();break;
            case "next-retired":Next.Retire();break;
            case "next-detached":Next.Parent=null;break;
            case "next-hidden":Next.Visible=false;break;
            case "scope-disabled":_experimentalPortalWalk=false;break;
            case "content-queued":QueueForTest(_content!);break;
            case "panel-queued":QueueForTest(Find<VBoxContainer>("WorldMapIncomingPortalsPanel"));break;
            case "label-queued":QueueForTest(Label);break;
            case "controls-queued":QueueForTest(Find<HFlowContainer>("WorldMapIncomingPortalPages"));break;
            case "previous-queued":QueueForTest(Previous);break;
            case "next-queued":QueueForTest(Next);break;
            default:throw new Exception(kind);
        }
    }
}
