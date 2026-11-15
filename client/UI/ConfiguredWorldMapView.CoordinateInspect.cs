using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    // NEW text-only draft. Never retains a coordinate result, entity, viewport or action.
    private sealed class CoordinateInspectDraft(WorldMapCatalog catalog,uint map,uint currentMap,long owner)
    {
        internal readonly WorldMapCatalog Catalog=catalog;
        internal readonly uint Map=map,CurrentMap=currentMap;
        internal readonly long Owner=owner;
        internal string X="",Z="",NoteName="";
    }
    private CoordinateInspectDraft? _coordinateInspectDraft;
    private Func<WorldMapPlaceNotes.Note,bool>? _coordinateInspectNoteFill;
    private Func<WorldMapPlaceNotes.Note,bool>? _coordinateInspectNoteLocate;
    private void ClearCoordinateInspectDraft(){_coordinateInspectDraft=null;_coordinateInspectNoteFill=null;_coordinateInspectNoteLocate=null;}
    private void RetireInvalidCoordinateInspectDraft()
    {
        if(_coordinateInspectDraft is{} draft&&(!IsOpen||!ReferenceEquals(draft.Catalog,_state.Catalog)||
            draft.Map!=_state.SelectedMapId||draft.CurrentMap!=_state.CurrentMapId||draft.Owner!=_state.OwnerEpoch))
            ClearCoordinateInspectDraft();
    }
    private Func<WorldMapCatalogNpc?,WorldMapCatalogPortal?,bool>? _coordinateInspectFill;
    private Func<bool>? _coordinateInspectFocus;
    private bool CoordinateInspectHasFocus()=>_coordinateInspectFocus?.Invoke()==true;
    private void BuildCoordinateInspect(OriginalWorldMapLocalMap projection,ScrollContainer scroll,Panel marker,Vector2 size,long generation)
    {
        if(!Current(generation))return;
        _coordinateInspectNoteFill=null;_coordinateInspectNoteLocate=null;
        if(_content is not{} content||_state.Catalog is not{} catalog||projection.MapId!=_state.SelectedMapId)return;
        uint currentMap=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        RetireInvalidCoordinateInspectDraft();
        var draft=_coordinateInspectDraft??=new(catalog,projection.MapId,currentMap,owner);
        var row=new HFlowContainer{Name="WorldMapReadOnlyCoordinateRow"};content.AddChild(row);
        row.AddChild(Ui.Label("只读坐标",16));
        var x=new LineEdit{Name="WorldMapReadOnlyCoordinateX",PlaceholderText="X",MaxLength=32,CustomMinimumSize=new(88,0)};
        var z=new LineEdit{Name="WorldMapReadOnlyCoordinateZ",PlaceholderText="Z",MaxLength=32,CustomMinimumSize=new(88,0)};
        x.Text=draft.X;z.Text=draft.Z;
        row.AddChild(Ui.Label("X",16));row.AddChild(x);row.AddChild(Ui.Label("Z",16));row.AddChild(z);
        string bounds=WorldMapCoordinateBounds.Describe(projection);
        string pending=$"地图 {projection.MapId}：输入已更改，尚未定位；现有标记未更新。只读范围：{bounds}";
        x.TooltipText=z.TooltipText="NEW只读输入；Enter不移动也不定位。范围："+bounds;
        var locate=new Button{Name="WorldMapInspectCoordinates",Text="仅定位底图",FocusMode=FocusModeEnum.All};row.AddChild(locate);
        var hint=Ui.Wrap("NEW只读范围："+bounds+"。填写后显式点击仅定位底图；不会发送操作。",14,Ui.Muted);hint.Name="WorldMapCoordinateInspectHint";content.AddChild(hint);
        bool Live(Control control)=>GodotObject.IsInstanceValid(control)&&!control.IsQueuedForDeletion()&&control.IsInsideTree()&&control.IsVisibleInTree()&&IsAncestorOf(control);
        bool CurrentInputs()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            _state.CurrentMapId==currentMap&&_state.OwnerEpoch==owner&&_state.SelectedMapId==projection.MapId&&ExperimentalMapAllowed(projection.MapId)&&
            ReferenceEquals(content,_content)&&ReferenceEquals(projection,_detailImageMap)&&ReferenceEquals(scroll,_detailImageScroll)&&ReferenceEquals(marker,_detailEntityPreview)&&
            Live(content)&&Live(row)&&Live(x)&&Live(z)&&Live(locate)&&Live(hint)&&Live(scroll)&&GodotObject.IsInstanceValid(marker)&&!marker.IsQueuedForDeletion()&&marker.IsInsideTree()&&IsAncestorOf(marker)&&!locate.Disabled;
        if(!CurrentInputs()||!ReferenceEquals(draft,_coordinateInspectDraft))return;
        _coordinateInspectNoteFill=note=>
        {
            bool CurrentNote()=>CurrentInputs()&&ReferenceEquals(draft,_coordinateInspectDraft)&&
                note.Map==projection.MapId&&_placeNotes.Contains(note);
            if(!CurrentNote()||!double.IsFinite(note.X)||!double.IsFinite(note.Z)||
                note.X<projection.MinX||note.X>projection.MaxX||note.Z<projection.MinZ||note.Z>projection.MaxZ)return false;
            x.Text=note.X.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            if(!CurrentNote())return false;
            z.Text=note.Z.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            if(!CurrentNote())return false;
            hint.Text="已填入本图便签坐标；保留本地路点。尚未定位，不移动或传送。";
            return CurrentNote();
        };
        // Explicit same-view lookup only: no draft mutation, movement or map switch.
        _coordinateInspectNoteLocate=note=>
        {
            bool CurrentNote()=>CurrentInputs()&&ReferenceEquals(draft,_coordinateInspectDraft)&&
                note.Map==projection.MapId&&_placeNotes.Contains(note);
            if(!CurrentNote()||!WorldMapCoordinateInspect.TryLocate(projection,
                note.X.ToString("R",System.Globalization.CultureInfo.InvariantCulture),
                note.Z.ToString("R",System.Globalization.CultureInfo.InvariantCulture),size.X,size.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target,out string reason))return false;
            RetireRouteFirstLocation();
            if(!CurrentNote())return false;
            ClearRuntimeMonsterSelection();
            if(!CurrentNote())return false;
            scroll.ScrollHorizontal=(int)target.Horizontal;
            if(!CurrentNote())return false;
            scroll.ScrollVertical=(int)target.Vertical;
            if(!CurrentNote())return false;
            marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;
            if(!CurrentNote())return false;
            marker.Visible=true;
            if(!CurrentNote())return false;
            _detailEntityPointRatio=new((float)(target.X/size.X),(float)(target.Y/size.Y));
            hint.Text="已仅定位此便签；未更改坐标输入、路点或角色位置。";
            if(!CurrentNote())return false;
            for(Node? parent=scroll.GetParent();parent is not null;parent=parent.GetParent())
                if(parent is ScrollContainer outer)
                {outer.EnsureControlVisible(scroll);if(!CurrentNote())return false;}
            return true;
        };
        x.TextChanged+=text=>{if(CurrentInputs()&&ReferenceEquals(draft,_coordinateInspectDraft)) {draft.X=text;hint.Text=pending;}};
        z.TextChanged+=text=>{if(CurrentInputs()&&ReferenceEquals(draft,_coordinateInspectDraft)) {draft.Z=text;hint.Text=pending;}};
        var confirmed=new Button{Name="WorldMapFillConfirmedPosition",Text="填入上次确认位置（只读）",Disabled=projection.MapId!=currentMap};
        confirmed.TooltipText="仅当前角色所在地图可填入最近收到的服务器位置；不是动画/预测点，也不保证此刻仍在该点。只填草稿，不定位或移动。";
        row.AddChild(confirmed);
        confirmed.Pressed+=()=>
        {
            if(!CurrentInputs()||!Live(confirmed)||confirmed.Disabled||!ReferenceEquals(confirmed.GetParent(),row)||
                !ReferenceEquals(draft,_coordinateInspectDraft)||projection.MapId!=_state.CurrentMapId)return;
            if(!WorldMapCoordinateDraft.TryCurrent(_state.CurrentMapId,_state.X,_state.Z,projection,out string px,out string pz))
            {hint.Text="上次确认位置未知或超出此底图校准范围，未填入；草稿与现有标记未更新。";return;}
            x.Text=px;z.Text=pz;draft.X=x.Text;draft.Z=z.Text;
            hint.Text=$"已填入地图 {projection.MapId} 上次服务器确认坐标：X {px} / Z {pz}。只读草稿，尚未定位；不是预测点，不保证此刻仍在该处，不移动或传送。";
        };
        _coordinateInspectFill=(entity,portal)=>
        {
            if(!CurrentInputs()||!ReferenceEquals(draft,_coordinateInspectDraft)||(entity is null)==(portal is null))return false;
            uint mapId=entity?.MapId??portal!.SourceMapId;
            if(mapId!=projection.MapId||entity is not null&&!catalog.Npcs.Any(p=>ReferenceEquals(p,entity))||
                portal is not null&&!catalog.Portals.Any(p=>ReferenceEquals(p,portal)))return false;
            double px=entity?.X??portal!.X,pz=entity?.Z??portal!.Z;
            if(!double.IsFinite(px)||!double.IsFinite(pz)||px<projection.MinX||px>projection.MaxX||pz<projection.MinZ||pz>projection.MaxZ)return false;
            x.Text=px.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            z.Text=pz.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            draft.X=x.Text;draft.Z=z.Text;
            hint.Text=$"已填入地图 {mapId} 静态目录：{entity?.Name??portal!.Name} [{entity?.SpawnId??portal!.SpawnId}]。仅草稿，尚未定位；不代表玩家或实体的实时位置，不移动或传送。";
            return true;
        };
        (double X,double Z)? confirmedNote=null;
        var noteRow=new HFlowContainer();content.AddChild(noteRow);
        var noteName=new LineEdit{Name="WorldMapPlaceNoteName",PlaceholderText="地点便签名称（1–24字）",MaxLength=24,CustomMinimumSize=new(160,0)};noteRow.AddChild(noteName);
        noteName.Text=draft.NoteName;
        noteName.TextChanged+=text=>{if(CurrentInputs()&&Live(noteName)&&ReferenceEquals(draft,_coordinateInspectDraft))draft.NoteName=text;};
        var saveNote=new Button{Text="保存已定位坐标为便签",Disabled=true,FocusMode=FocusModeEnum.All};noteRow.AddChild(saveNote);
        saveNote.TooltipText="先成功仅定位底图，再保存该次校准坐标；不会采用之后尚未定位的输入。最多8项，关闭清空。";
        saveNote.Pressed+=()=>
        {
            if(!CurrentInputs()||!Live(noteName)||!Live(saveNote)||saveNote.Disabled||confirmedNote is not{} value)return;
            var refreshRows=_placeNoteRowsRefresh;if(refreshRows is null)return;
            _placeNotes.Bind(catalog,owner,currentMap);
            if(!_placeNotes.TryAdd(catalog,owner,currentMap,projection.MapId,noteName.Text,value.X,value.Z,out string reason)){hint.Text=reason;return;}
            refreshRows(); // Note rows only; no automatic persistence or movement confirmation.
        };
        _coordinateInspectFocus=()=>Current(generation)&&Live(x)&&Live(z)&&((x.HasFocus()||z.HasFocus())||(Live(noteName)&&noteName.HasFocus()));
        noteName.FocusExited+=()=>QueuePendingResize(generation);
        x.FocusExited+=()=>QueuePendingResize(generation);z.FocusExited+=()=>QueuePendingResize(generation);
        locate.Pressed+=()=>
        {
            if(!CurrentInputs())return;
            if(!WorldMapCoordinateInspect.TryLocate(projection,x.Text,z.Text,size.X,size.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target,out string reason))
            {hint.Text=$"地图 {projection.MapId}：{reason} 未更新现有标记。";return;}
            confirmedNote=(double.Parse(x.Text,System.Globalization.CultureInfo.InvariantCulture),double.Parse(z.Text,System.Globalization.CultureInfo.InvariantCulture));
            saveNote.Disabled=false;
            RetireRouteFirstLocation();ClearRuntimeMonsterSelection();
            scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
            marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;marker.Visible=true;
            _detailEntityPointRatio=new((float)(target.X/size.X),(float)(target.Y/size.Y));hint.Text=reason;
            for(Node? parent=scroll.GetParent();parent is not null;parent=parent.GetParent())
                if(parent is ScrollContainer outer)outer.EnsureControlVisible(scroll);
        };
    }
}
