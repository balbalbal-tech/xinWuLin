using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private bool _originalNpcMarkerLayer;
    private void ResetNpcMarkerLayer()=>_originalNpcMarkerLayer=false;
    private void BuildNpcMarkerLayer(Control holder,WorldMapCatalogNpc[] rows,long generation,WorldMapCatalog? catalog)
    {
        if(_content is null||catalog is null||_state.SelectedMapId!=WorldMapNpcMarkerQualification.AuditedMapId)return;
        long owner=_state.OwnerEpoch;
        var binding=rows.Where(row=>row.SourceNpc).Select(row=>(Row:row,Icon:holder.GetNodeOrNull<Control>("WorldMapNpcMarker_"+row.SpawnId)))
            .Where(pair=>pair.Icon is not null).ToArray();
        int qualified=binding.Count(pair=>WorldMapNpcMarkerQualification.Matches(pair.Row));
        var box=new VBoxContainer{Name="WorldMapNpcMarkerLayerBox"};_content.AddChild(box);
        var choice=new CheckBox{Name="WorldMapNpcMarkerLayer",Text="NPC图标：仅原版静态资格（泉州）",ButtonPressed=_originalNpcMarkerLayer,
            SizeFlagsHorizontal=SizeFlags.ExpandFill,ClipText=true};choice.AddThemeFontSizeOverride("font_size",14);box.AddChild(choice);
        choice.TooltipText="未勾选保留NEW全部来源NPC图标。原版静态显示资格55与原版精选列表51是不同来源规则；只切换底图NPC图标，不改变目录、查询、确认点、怪物、入口、走近或传送。未知/身份不匹配的NPC不会取得原版资格；并非原版实时状态。";
        var note=Ui.Wrap("",14,Ui.Muted);note.Name="WorldMapNpcMarkerLayerStatus";box.AddChild(note);
        bool CurrentLayer()=>Current(generation)&&_detail&&_state.SelectedMapId==25&&_state.OwnerEpoch==owner&&
            ReferenceEquals(catalog,_state.Catalog)&&GodotObject.IsInstanceValid(choice)&&choice.IsInsideTree()&&choice.IsVisibleInTree()&&
            GodotObject.IsInstanceValid(holder)&&holder.IsInsideTree()&&holder.IsVisibleInTree()&&ReferenceEquals(holder.GetParent(),_detailImageScroll);
        void Apply()
        {
            foreach(var pair in binding)if(pair.Icon is{} icon&&GodotObject.IsInstanceValid(icon))
                icon.Visible=!_originalNpcMarkerLayer||WorldMapNpcMarkerQualification.Matches(pair.Row);
            int visible=_originalNpcMarkerLayer?qualified:binding.Length;
            note.Text=$"底图NPC图标 {visible}/{binding.Length}；原版静态资格来源55（本底图匹配 {qualified}）。与精选列表来源51独立，不筛目录或改变操作权限。";
        }
        choice.Toggled+=enabled=>{if(!CurrentLayer()||choice.ButtonPressed!=enabled)return;_originalNpcMarkerLayer=enabled;Apply();};
        Apply();
    }
}
