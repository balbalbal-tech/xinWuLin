using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private Func<string>? _itineraryRead;
    private Action<WorldMapCatalog,uint,WorldMapCatalogNpc?>? _itineraryTrack;
    private Action? _itineraryClear;
    private Label? _itineraryLabel;
    private Func<(long Generation,uint Map)?>? _itineraryTargetRead;
    private Action? _itineraryBrowseRefresh;
    public void ConfigureReadOnlyItinerary(Func<string> read,Action<WorldMapCatalog,uint,WorldMapCatalogNpc?> track,Action clear,Func<(long Generation,uint Map)?>? targetRead=null)
    {_itineraryRead=read;_itineraryTrack=track;_itineraryClear=clear;_itineraryTargetRead=targetRead;}
    public void RefreshReadOnlyItinerary()
    {
        if(_itineraryLabel is{} label&&GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion()&&label.IsInsideTree())
            label.Text=_itineraryRead?.Invoke()??"";
        _itineraryBrowseRefresh?.Invoke();
    }
    private void BuildReadOnlyItinerary(Container parent,long generation,WorldMapCatalog catalog)
    {
        if(_itineraryRead is null)return;
        _itineraryLabel=Ui.Wrap(_itineraryRead(),14,Ui.Muted);_itineraryLabel.Name="WorldMapReadOnlyItineraryStatus";parent.AddChild(_itineraryLabel);
        var clear=Ui.Button("清除只读行程",()=>{if(Current(generation)){_itineraryClear?.Invoke();RefreshReadOnlyItinerary();}});
        clear.Name="WorldMapClearReadOnlyItinerary";parent.AddChild(clear);
        uint currentMap=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        var row=new HFlowContainer{Name="WorldMapTrackedDestinationActions"};parent.AddChild(row);
        Button? button=null;(long Generation,uint Map)? shown=null;
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
        bool Scope()=>Current(generation)&&ReferenceEquals(catalog,_state.Catalog)&&_state.CurrentMapId==currentMap&&
            _state.OwnerEpoch==owner&&Live(parent)&&Live(row)&&ReferenceEquals(row.GetParent(),parent);
        (long Generation,uint Map)? Target()
        {
            var value=_itineraryTargetRead?.Invoke();
            return value is{} target&&target.Generation>0&&ExperimentalMapAllowed(target.Map)&&catalog.Find(target.Map) is not null?value:null;
        }
        _itineraryBrowseRefresh=()=>
        {
            if(!Scope())return;
            var next=Target();if(next==shown)return;
            if(button is{} old&&GodotObject.IsInstanceValid(old))
            {old.Disabled=true;old.Visible=false;row.RemoveChild(old);old.QueueFree();}
            button=null;shown=next;if(next is not{} expected)return;
            var selected=new Button{Name="WorldMapBrowseTrackedDestination",Text="查看跟踪目标（只读）"};
            selected.TooltipText="仅打开当前有效行程的目的地图；不恢复旧视野，不定位角色、不行走或传送。";
            button=selected;row.AddChild(selected);
            selected.Pressed+=()=>
            {
                if(!Scope()||!ReferenceEquals(button,selected)||!Live(selected)||selected.Disabled||
                    !ReferenceEquals(selected.GetParent(),row)||Target()!=expected)return;
                Select(expected.Map);
            };
        };
        _itineraryBrowseRefresh();
    }
    private void AddReadOnlyItineraryTarget(Container parent,long generation,WorldMapCatalog catalog,uint target)
    {
        if(_itineraryTrack is null)return;
        var track=Ui.Button("跟踪此目标路线（只读）",()=>
        {
            if(!Current(generation)||!_detail||_state.SelectedMapId!=target||!ReferenceEquals(catalog,_state.Catalog))return;
            var query=_npcSearch?.Text??_npcQuery;
            var rows=WorldMapEntitySearch.Find(catalog,target,query,_npcKind);
            // A unique explicitly filtered source NPC may be tracked; never guess among names.
            WorldMapCatalogNpc? npc=!string.IsNullOrWhiteSpace(query)&&rows.Count==1&&rows[0].SourceNpc&&!rows[0].Monster?rows[0]:null;
            _itineraryTrack(catalog,target,npc);RefreshReadOnlyItinerary();
        });
        track.Name="WorldMapTrackReadOnlyItinerary";
        track.TooltipText="NEW：只记录地图目标；实体筛选唯一命中来源NPC时同时记录其身份。每段仍需你自己选择现有入口，不发送行走、传送或交互。";
        parent.AddChild(track);
    }
}
