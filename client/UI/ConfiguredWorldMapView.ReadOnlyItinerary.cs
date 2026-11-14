using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private Func<string>? _itineraryRead;
    private Action<WorldMapCatalog,uint,WorldMapCatalogNpc?>? _itineraryTrack;
    private Action? _itineraryClear;
    private Label? _itineraryLabel;
    public void ConfigureReadOnlyItinerary(Func<string> read,Action<WorldMapCatalog,uint,WorldMapCatalogNpc?> track,Action clear)
    {_itineraryRead=read;_itineraryTrack=track;_itineraryClear=clear;}
    public void RefreshReadOnlyItinerary()
    {
        if(_itineraryLabel is{} label&&GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion()&&label.IsInsideTree())
            label.Text=_itineraryRead?.Invoke()??"";
    }
    private void BuildReadOnlyItinerary(Container parent,long generation,WorldMapCatalog catalog)
    {
        if(_itineraryRead is null)return;
        _itineraryLabel=Ui.Wrap(_itineraryRead(),14,Ui.Muted);_itineraryLabel.Name="WorldMapReadOnlyItineraryStatus";parent.AddChild(_itineraryLabel);
        var clear=Ui.Button("清除只读行程",()=>{if(Current(generation)){_itineraryClear?.Invoke();RefreshReadOnlyItinerary();}});
        clear.Name="WorldMapClearReadOnlyItinerary";parent.AddChild(clear);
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
