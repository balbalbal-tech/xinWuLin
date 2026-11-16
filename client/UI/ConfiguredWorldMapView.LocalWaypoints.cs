using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private Func<WorldMapPlaceNotes.Note,bool>? _placeNoteWaypointAdd;
    private sealed record LocalWaypoint(double X,double Z);
    private sealed record ZoomWaypointDraft(WorldMapCatalog Catalog,uint Map,long Owner,long Generation,(double X,double Z)[] Points);
    private Func<ZoomWaypointDraft?>? _captureZoomWaypoints;
    private Action<ZoomWaypointDraft,int>? _restoreZoomWaypoints;
    // NEW local order reference. Only the explicit single-point button dispatches a walk; never builds or runs a route queue.
    private void BuildLocalWaypoints(Container parent,OriginalWorldMapLocalMap map,long generation,
        LineEdit xInput,LineEdit zInput,Action disarm)
    {
        if(!Current(generation))return;
        _placeNoteWaypointAdd=null;
        _captureZoomWaypoints=null;_restoreZoomWaypoints=null;
        var catalog=_state.Catalog;long owner=_state.OwnerEpoch;
        var points=new List<LocalWaypoint>();
        LocalWaypoint? lastFilledPoint=null; // Reference identity, not a movement selection.
        LocalWaypoint[]? previousEdit=null; // One bounded local snapshot, never a submitted movement queue.
        void RememberEdit()=>previousEdit=points.Select(p=>new LocalWaypoint(p.X,p.Z)).ToArray();
        var panel=new VBoxContainer{Name="WorldMapLocalWaypoints"};parent.AddChild(panel);
        panel.AddChild(Ui.Wrap("本地路点顺序（最多8点）：底图编号仅本地参考，可重叠；仅范围检查，不保证可达。可上移/下移调整参考顺序；选择只填坐标；NEW单点步行必须另点“请求走到此点”，不按列表自动执行；NEW：同图显式缩放或就近排列入口保留坐标与顺序；普通刷新、关闭或换图会清空。",14,Ui.Muted));
        var actions=new HFlowContainer();panel.AddChild(actions);
        var add=new Button{Name="WorldMapWaypointAdd",Text="加入路点"};actions.AddChild(add);
        var undo=new Button{Name="WorldMapWaypointUndo",Text="撤销末点",Disabled=true};actions.AddChild(undo);
        var clear=new Button{Name="WorldMapWaypointClear",Text="清空路点",Disabled=true};actions.AddChild(clear);
        var copy=new Button{Name="WorldMapWaypointsCopy",Text="复制全部路点",Disabled=true};actions.AddChild(copy);
        copy.TooltipText="仅点击时复制当前图ID、编号和X/Z；不读取剪贴板，不导航或保存。";
        var notice=Ui.Wrap("尚无路点。",14,Ui.Muted);panel.AddChild(notice);
        var fillOrigin=Ui.Wrap("尚未从本地路点填入坐标。",13,Ui.Muted);
        var rows=new VBoxContainer();panel.AddChild(rows);
        var reverse=new Button{Name="WorldMapWaypointsReverse",Text="反转顺序",Disabled=true,
            TooltipText="只反转本地参考编号；不自动返程、不修改已发送步行，也不证明可达。"};
        var restore=new Button{Name="WorldMapWaypointUndoEdit",Text="撤销上次编辑",Disabled=true,
            TooltipText="只恢复上一份本窗口路点坐标和顺序；不停止或改变已发送步行。仅一步，刷新/关闭失效。"};
        var measure=new Button{Name="WorldMapWaypointMeasure",Text="计算参考长度",Disabled=true,
            TooltipText="仅计算当前编号相邻点的平面直线长度之和；不是寻路距离、可达保证或预计行走。"};
        long rowsGeneration=0,locateGeneration=0;
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&IsAncestorOf(c);
        bool CurrentPlan()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            _state.CurrentMapId==map.MapId&&_state.SelectedMapId==map.MapId&&_state.OwnerEpoch==owner&&
            ExperimentalMapAllowed(map.MapId)&&ReferenceEquals(parent,_content)&&Live(parent)&&Live(panel)&&
            panel.IsVisibleInTree()&&ReferenceEquals(panel.GetParent(),parent)&&Live(xInput)&&Live(zInput)&&
            Live(actions)&&Live(rows)&&Live(notice)&&Live(add)&&Live(undo)&&Live(clear)&&Live(copy)&&Live(reverse)&&Live(restore);
        bool Sender(Button b)=>CurrentPlan()&&Live(b)&&b.IsVisibleInTree()&&!b.Disabled;
        actions.AddChild(reverse);
        if(!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||_state.OwnerEpoch!=owner||
            _state.CurrentMapId!=map.MapId||_state.SelectedMapId!=map.MapId||!ReferenceEquals(parent,_content)||
            !Live(parent)||!Live(panel)||!Live(actions)||!ReferenceEquals(panel.GetParent(),parent)||
            !ReferenceEquals(actions.GetParent(),panel)) {restore.QueueFree();return;}
        actions.AddChild(restore);
        if(!CurrentPlan()||!ReferenceEquals(reverse.GetParent(),actions)||!ReferenceEquals(restore.GetParent(),actions))return;
        actions.AddChild(measure);
        if(!CurrentPlan()||!Live(measure)||!ReferenceEquals(measure.GetParent(),actions))return;
        panel.AddChild(fillOrigin);
        if(!CurrentPlan()||!Live(fillOrigin)||!ReferenceEquals(fillOrigin.GetParent(),panel))return;
        panel.MoveChild(fillOrigin,rows.GetIndex());
        if(!CurrentPlan()||!Live(fillOrigin)||!ReferenceEquals(fillOrigin.GetParent(),panel))return;
        var renderMarkers=CreateLocalWaypointMarkers(map,CurrentPlan);
        void ShowFillOrigin()
        {
            if(!CurrentPlan()||!Live(fillOrigin)||!ReferenceEquals(fillOrigin.GetParent(),panel))return;
            int index=points.FindIndex(p=>ReferenceEquals(p,lastFilledPoint));
            if(index<0){lastFilledPoint=null;fillOrigin.Text="尚无有效的路点填入来源。";return;}
            var point=points[index];
            fillOrigin.Text=$"上次填入来源：路点 {index+1} · X {point.X.ToString("R",CultureInfo.InvariantCulture)} / Z {point.Z.ToString("R",CultureInfo.InvariantCulture)}；不是当前输入或已发送步行状态。";
        }
        void Refresh()
        {
            if(!CurrentPlan())return;
            long revision=++rowsGeneration; // Retire callbacks before any signal-emitting changes.
            add.Disabled=points.Count>=8;if(!CurrentPlan()||revision!=rowsGeneration)return;
            undo.Disabled=points.Count==0;if(!CurrentPlan()||revision!=rowsGeneration)return;
            clear.Disabled=points.Count==0;if(!CurrentPlan()||revision!=rowsGeneration)return;
            copy.Disabled=points.Count==0;if(!CurrentPlan()||revision!=rowsGeneration)return;
            measure.Disabled=points.Count<2;if(!CurrentPlan()||revision!=rowsGeneration)return;
            reverse.Disabled=points.Count<2;if(!CurrentPlan()||revision!=rowsGeneration)return;
            restore.Disabled=previousEdit is null;if(!CurrentPlan()||revision!=rowsGeneration)return;
            foreach(Node child in rows.GetChildren())
            {
                rows.RemoveChild(child);
                bool stillCurrent=CurrentPlan()&&revision==rowsGeneration;
                // Cleanup only the detached old row, never the replacement page's rows.
                if(GodotObject.IsInstanceValid(child)&&!child.IsQueuedForDeletion())child.QueueFree();
                if(!stillCurrent||!CurrentPlan()||revision!=rowsGeneration)return;
            }
            for(int i=0;i<points.Count;i++)
            {
                var point=points[i];int number=i+1;
                var row=new HFlowContainer();rows.AddChild(row);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row))return;
                var choose=new Button{Name="WorldMapWaypoint_"+number,
                    Text=$"{number}. X {point.X.ToString("R",CultureInfo.InvariantCulture)} / Z {point.Z.ToString("R",CultureInfo.InvariantCulture)} · 填入坐标"};
                row.AddChild(choose);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row)||!Live(choose))return;
                var remove=new Button{Name="WorldMapWaypointRemove_"+number,Text="删除"};row.AddChild(remove);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row)||!Live(remove))return;
                remove.TooltipText="只删除此本地路点，不停止或发起步行。";
                var up=new Button{Name="WorldMapWaypointUp_"+number,Text="上移",Disabled=i==0};row.AddChild(up);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row)||!Live(up))return;
                var down=new Button{Name="WorldMapWaypointDown_"+number,Text="下移",Disabled=i==points.Count-1};row.AddChild(down);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row)||!Live(down))return;
                up.TooltipText=down.TooltipText="只调整本地参考顺序和编号，不自动步行。";
                var update=new Button{Name="WorldMapWaypointUpdate_"+number,Text="更新坐标",
                    TooltipText="用当前X/Z输入替换此本地路点，保留顺序；不发送步行。"};row.AddChild(update);
                if(!CurrentPlan()||revision!=rowsGeneration||!Live(row)||!Live(update))return;
                bool CurrentRow(Button sender)=>revision==rowsGeneration&&Sender(sender)&&Live(row)&&
                    ReferenceEquals(row.GetParent(),rows)&&ReferenceEquals(sender.GetParent(),row)&&
                    points.Any(p=>ReferenceEquals(p,point));
                var locate=new Button{Name="WorldMapWaypointLocate_"+number,Text="仅定位此点",FocusMode=FocusModeEnum.All,
                    TooltipText="NEW：只滚动本图并高亮此路点；不改坐标草稿、不保存、不移动或执行后续点。"};
                row.AddChild(locate);
                if(!CurrentRow(locate))return;
                locate.Pressed+=()=>
                {
                    var scroll=_detailImageScroll;var marker=_detailEntityPreview;var projection=_detailImageMap;var size=_detailImageSize;
                    long activation=++locateGeneration;
                    bool CurrentLocate()=>activation==locateGeneration&&CurrentRow(locate)&&ReferenceEquals(projection,map)&&
                        ReferenceEquals(projection,_detailImageMap)&&ReferenceEquals(scroll,_detailImageScroll)&&
                        ReferenceEquals(marker,_detailEntityPreview)&&size==_detailImageSize&&scroll is not null&&marker is not null&&
                        Live(scroll)&&scroll.IsVisibleInTree()&&Live(marker)&&IsAncestorOf(scroll)&&IsAncestorOf(marker);
                    if(!CurrentLocate()||!WorldMapCoordinateInspect.TryLocate(map,point.X.ToString("R",CultureInfo.InvariantCulture),
                        point.Z.ToString("R",CultureInfo.InvariantCulture),size.X,size.Y,scroll!.GetHScrollBar().Page,
                        scroll.GetVScrollBar().Page,out var target,out _))return;
                    RetireRouteFirstLocation();if(!CurrentLocate())return;
                    ClearRuntimeMonsterSelection();if(!CurrentLocate())return;
                    scroll.ScrollHorizontal=(int)target.Horizontal;if(!CurrentLocate())return;
                    scroll.ScrollVertical=(int)target.Vertical;if(!CurrentLocate())return;
                    marker!.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;if(!CurrentLocate())return;
                    marker.Visible=true;if(!CurrentLocate())return;
                    _detailEntityPointRatio=new((float)(target.X/size.X),(float)(target.Y/size.Y));
                    for(Node? ancestor=scroll.GetParent();ancestor is not null;ancestor=ancestor.GetParent())
                    {
                        if(!CurrentLocate())return;
                        if(ancestor is ScrollContainer outer)outer.EnsureControlVisible(scroll);
                    }
                };
                bool OwnerPosition()=>_state.X is double px&&_state.Z is double pz&&double.IsFinite(px)&&double.IsFinite(pz)&&
                    px>=map.MinX&&px<=map.MaxX&&pz>=map.MinZ&&pz<=map.MaxZ;
                if(PointWalkRequested is not null&&OwnerPosition())
                {
                    var walk=new Button{Name="WorldMapWaypointWalk_"+number,Text="请求走到此点",FocusMode=FocusModeEnum.All,
                        TooltipText="NEW：只请求本图此点的一次步行，仍需现有入口与服务器核对；不自动走下一点、不标记到达、不传送。"};
                    row.AddChild(walk);
                    if(!CurrentRow(walk))return;
                    bool WalkCurrent()=>CurrentRow(walk)&&OwnerPosition()&&PointWalkRequested is not null&&
                        double.IsFinite(point.X)&&double.IsFinite(point.Z)&&Math.Abs(point.X)<=100000&&Math.Abs(point.Z)<=100000&&
                        point.X>=map.MinX&&point.X<=map.MaxX&&point.Z>=map.MinZ&&point.Z<=map.MaxZ;
                    long? walkArmed=null;
                    walk.FocusExited+=()=>walkArmed=null;
                    walk.ButtonDown+=()=>walkArmed=WalkCurrent()&&!_coordinateDoubleDown?_pointLocationGeneration:null;
                    walk.Pressed+=()=>
                    {
                        long? activation=walkArmed;walkArmed=null;
                        if(activation is null||activation!=_pointLocationGeneration||!WalkCurrent())return;
                        var request=new WorldMapPointWalkSelection(map.MapId,owner,point.X,point.Z);
                        _dispatchingPoint=request;
                        try{PointWalkRequested?.Invoke(request);}finally{_dispatchingPoint=null;}
                    };
                }
                void Move(Button sender,int offset)
                {
                    if(!CurrentRow(sender))return;
                    int index=points.FindIndex(p=>ReferenceEquals(p,point));
                    int destination=index+offset;
                    if(index<0||destination<0||destination>=points.Count)return;
                    RememberEdit();
                    (points[index],points[destination])=(points[destination],points[index]);
                    Refresh(); // Retires all old row callbacks before rebuilding numbers/markers.
                }
                up.Pressed+=()=>Move(up,-1);
                down.Pressed+=()=>Move(down,1);
                choose.Pressed+=()=>
                {
                    if(!CurrentRow(choose))return;
                    disarm();xInput.Text=point.X.ToString("R",CultureInfo.InvariantCulture);
                    if(!CurrentRow(choose))return;
                    zInput.Text=point.Z.ToString("R",CultureInfo.InvariantCulture);
                    if(!CurrentRow(choose))return;
                    disarm();
                    if(!CurrentRow(choose))return;
                    lastFilledPoint=point;ShowFillOrigin();
                    if(!CurrentRow(choose))return;
                    notice.Text=$"已填入路点 {number}；尚未发送步行请求。";
                };
                update.Pressed+=()=>
                {
                    if(!CurrentRow(update))return;
                    if(!CoordinateNumber(xInput.Text,out double x)||!CoordinateNumber(zInput.Text,out double z)||
                        x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ)
                    {notice.Text="请先输入当前地图范围内的有限坐标；原路点未更改。";return;}
                    int index=points.FindIndex(p=>ReferenceEquals(p,point));
                    if(index<0)return;
                    RememberEdit();
                    points[index]=new(x,z); // New identity retires this point's old callbacks; order is unchanged.
                    Refresh();
                };
                remove.Pressed+=()=>
                {
                    if(!CurrentRow(remove))return;
                    int index=points.FindIndex(p=>ReferenceEquals(p,point));
                    if(index<0)return;
                    RememberEdit();points.RemoveAt(index);Refresh();
                };
            }
            ShowFillOrigin();
            if(!CurrentPlan()||revision!=rowsGeneration)return;
            renderMarkers(points);
            if(!CurrentPlan()||revision!=rowsGeneration)return;
            notice.Text=points.Count==0?"尚无路点。":$"已记录 {points.Count}/8 点；按编号查看，不会自动步行。";
        }
        add.Pressed+=()=>
        {
            if(!Sender(add)||points.Count>=8)return;
            if(!CoordinateNumber(xInput.Text,out double x)||!CoordinateNumber(zInput.Text,out double z)||
                x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ)
            {notice.Text="请先输入当前地图范围内的有限坐标；未加入路点。";return;}
            RememberEdit();points.Add(new(x,z));Refresh();
        };
        copy.Pressed+=()=>
        {
            if(!Sender(copy)||!ReferenceEquals(copy.GetParent(),actions)||points.Count is <1 or >8)return;
            long revision=rowsGeneration;var snapshot=points.ToArray();
            string text="map:"+map.MapId.ToString(CultureInfo.InvariantCulture)+"\n"+
                string.Join("\n",snapshot.Select((p,i)=>(i+1).ToString(CultureInfo.InvariantCulture)+
                    ". X:"+p.X.ToString("R",CultureInfo.InvariantCulture)+" Z:"+p.Z.ToString("R",CultureInfo.InvariantCulture)));
            if(!Sender(copy)||revision!=rowsGeneration)return;
            if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
            {notice.Text="当前显示环境不支持剪贴板；未复制。";return;}
            DisplayServer.ClipboardSet(text);
            if(CurrentPlan()&&revision==rowsGeneration)
                notice.Text=$"已请求复制 {snapshot.Length} 个本地路点；不是可达路线或已执行步行。";
        };
        measure.Pressed+=()=>
        {
            if(!Sender(measure)||!ReferenceEquals(measure.GetParent(),actions)||points.Count is <2 or >8)return;
            long revision=rowsGeneration;var snapshot=points.ToArray();double total=0;
            for(int i=0;i<snapshot.Length;i++)
            {
                var point=snapshot[i];
                if(!double.IsFinite(point.X)||!double.IsFinite(point.Z)||point.X<map.MinX||point.X>map.MaxX||point.Z<map.MinZ||point.Z>map.MaxZ)return;
                if(i==0)continue;
                double dx=point.X-snapshot[i-1].X,dz=point.Z-snapshot[i-1].Z;
                total+=Math.Sqrt(dx*dx+dz*dz);
            }
            if(!double.IsFinite(total)||!Sender(measure)||revision!=rowsGeneration)return;
            notice.Text=$"本次计算：{snapshot.Length} 点 / {snapshot.Length-1} 段，平面直线总长 {total.ToString("F1",CultureInfo.InvariantCulture)}（世界坐标单位）；不是寻路距离或可达保证，不会自动步行。";
        };
        reverse.Pressed+=()=>
        {
            if(!Sender(reverse)||!ReferenceEquals(reverse.GetParent(),actions)||points.Count is <2 or >8)return;
            RememberEdit();points.Reverse(); // This list is a local draft, never a submitted movement queue.
            Refresh(); // Retires old row callbacks and redraws reference numbers/markers.
        };
        restore.Pressed+=()=>
        {
            if(!Sender(restore)||!ReferenceEquals(restore.GetParent(),actions)||previousEdit is not{} saved||saved.Length>8)return;
            previousEdit=null;points.Clear();
            points.AddRange(saved.Select(p=>new LocalWaypoint(p.X,p.Z)));
            Refresh(); // New point identities and row generation retire pre-undo callbacks.
        };
        undo.Pressed+=()=>{if(!Sender(undo)||points.Count==0)return;RememberEdit();points.RemoveAt(points.Count-1);Refresh();};
        clear.Pressed+=()=>{if(!Sender(clear)||points.Count==0)return;RememberEdit();points.Clear();Refresh();};
        if(!CurrentPlan())return;
        // Explicit same-map zoom/sort transfers bounded values, never controls, actions or movement intent.
        _captureZoomWaypoints=()=>CurrentPlan()&&catalog is not null&&points.Count<=8
            ?new ZoomWaypointDraft(catalog,map.MapId,owner,generation,points.Select(p=>(p.X,p.Z)).ToArray()):null;
        _restoreZoomWaypoints=(saved,viewRefreshes)=>
        {
            if(!CurrentPlan()||!ReferenceEquals(saved.Catalog,catalog)||saved.Map!=map.MapId||saved.Owner!=owner||
                viewRefreshes is not (1 or 2)||saved.Generation+viewRefreshes!=generation||points.Count!=0||saved.Points.Length>8||
                saved.Points.Any(p=>!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Math.Abs(p.X)>100000||Math.Abs(p.Z)>100000||
                    p.X<map.MinX||p.X>map.MaxX||p.Z<map.MinZ||p.Z>map.MaxZ))return;
            points.AddRange(saved.Points.Select(p=>new LocalWaypoint(p.X,p.Z)));
            // Undo history and last-fill identity deliberately restart with this fresh view.
            Refresh();
        };
        _placeNoteWaypointAdd=note=>
        {
            if(!CurrentPlan()||!_placeNotes.Contains(note)||note.Map!=map.MapId||points.Count>=8||
                !double.IsFinite(note.X)||!double.IsFinite(note.Z)||Math.Abs(note.X)>100000||Math.Abs(note.Z)>100000||
                note.X<map.MinX||note.X>map.MaxX||note.Z<map.MinZ||note.Z>map.MaxZ)return false;
            RememberEdit();points.Add(new(note.X,note.Z));Refresh();
            return CurrentPlan(); // No coordinate inputs, armed movement or network actions are touched.
        };
    }
}
