using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private LineEdit? _coordinateX,_coordinateZ;
    private Action? _coordinateRefresh;
    private uint _coordinateDraftMap;
    private long _coordinateDraftEpoch;
    private string _coordinateXDraft="",_coordinateZDraft="";
    private bool _coordinateDoubleDown;
    private void ResetCoordinateDraft()
    { _coordinateDraftMap=0;_coordinateDraftEpoch=0;_coordinateXDraft="";_coordinateZDraft=""; }
    private void TrackCoordinateActivation(InputEvent input)
    { _coordinateDoubleDown=input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true,DoubleClick:true}; }
    private static bool CoordinateNumber(string text,out double value)=>
        double.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out value)&&double.IsFinite(value)&&Math.Abs(value)<=100000;
    private void BuildCoordinateWalk(OriginalWorldMapLocalMap projection,long generation)
    {
        if(_content is null||projection.MapId!=_state.CurrentMapId||!ExperimentalMapAllowed(projection.MapId))return;
        long owner=_state.OwnerEpoch;var catalog=_state.Catalog;
        if(_coordinateDraftMap!=projection.MapId||_coordinateDraftEpoch!=owner)
        {
            _coordinateDraftMap=projection.MapId;_coordinateDraftEpoch=owner;
            _coordinateXDraft=_state.X?.ToString("R",CultureInfo.InvariantCulture)??"";
            _coordinateZDraft=_state.Z?.ToString("R",CultureInfo.InvariantCulture)??"";
        }
        var row=new HFlowContainer{Name="WorldMapCoordinateRow",SizeFlagsHorizontal=SizeFlags.ExpandFill};_content.AddChild(row);
        row.AddChild(Ui.Label("X",16));
        var xInput=new LineEdit{Name="WorldMapCoordinateX",Text=_coordinateXDraft,PlaceholderText="X坐标",MaxLength=32,CustomMinimumSize=new(88,0)};row.AddChild(xInput);
        row.AddChild(Ui.Label("Z",16));
        var zInput=new LineEdit{Name="WorldMapCoordinateZ",Text=_coordinateZDraft,PlaceholderText="Z坐标",MaxLength=32,CustomMinimumSize=new(88,0)};row.AddChild(zInput);
        var useCurrent=new Button{Name="WorldMapCoordinateUseCurrent",Text="填入当前位置",Disabled=true};row.AddChild(useCurrent);
        useCurrent.TooltipText="NEW：将本机当前呈现坐标填入草稿，不移动；仍需单独点击前往坐标。";
        var submit=new Button{Name="WorldMapCoordinateWalk",Text="前往坐标",Disabled=true};row.AddChild(submit);
        var copy=new Button{Name="WorldMapCoordinateCopy",Text="复制输入坐标"};row.AddChild(copy);
        copy.TooltipText="仅点击时复制此图ID与输入的X/Z；不读取剪贴板，不移动，不证明可达。";
        var hint=Ui.Wrap("",14,Ui.Muted);hint.Name="WorldMapCoordinateHint";_content.AddChild(hint);
        _coordinateX=xInput;_coordinateZ=zInput;
        xInput.FocusExited+=()=>QueuePendingResize(generation);zInput.FocusExited+=()=>QueuePendingResize(generation);
        string bounds=WorldMapCoordinateBounds.Describe(projection);
        xInput.TooltipText=zInput.TooltipText="NEW当前地图坐标；小数点用 .，可用科学记数法。范围："+bounds+"。输入框Enter仅结束编辑，不发起步行。";
        submit.TooltipText="NEW显式坐标步行请求；由服务器寻路，可拒绝。不会自动传送或执行任务。";
        long? armed=null;
        submit.FocusExited+=()=>armed=null;
        bool CurrentControls()=>Current(generation)&&_detail&&_state.CurrentMapId==projection.MapId&&
            _state.SelectedMapId==projection.MapId&&_state.OwnerEpoch==owner&&ExperimentalMapAllowed(projection.MapId)&&
            GodotObject.IsInstanceValid(row)&&row.IsInsideTree()&&row.IsVisibleInTree();
        bool OwnerPosition()=>_state.X is double x&&_state.Z is double z&&double.IsFinite(x)&&double.IsFinite(z)&&
            x>=projection.MinX&&x<=projection.MaxX&&z>=projection.MinZ&&z<=projection.MaxZ;
        bool Target(out double x,out double z)
        {
            x=z=0;
            return CoordinateNumber(xInput.Text,out x)&&CoordinateNumber(zInput.Text,out z)&&
                x>=projection.MinX&&x<=projection.MaxX&&z>=projection.MinZ&&z<=projection.MaxZ;
        }
        void Refresh()
        {
            if(!CurrentControls())return;
            useCurrent.Disabled=!WorldMapCoordinateDraft.TryCurrent(_state.CurrentMapId,_state.X,_state.Z,projection,out _,out _);
            bool ownerValid=OwnerPosition();bool valid=Target(out _,out _);submit.Disabled=!ownerValid||!valid;
            hint.Text=!ownerValid?"当前位置尚未确认，不能发送坐标步行。":!valid?"请输入范围内的有限数字（小数点用 .）："+bounds:
                "NEW：填写后点击前往；输入框内Enter不移动。坐标是请求，不保证可达。";
        }
        xInput.TextChanged+=text=>{if(!CurrentControls())return;_coordinateXDraft=text;armed=null;Refresh();};
        zInput.TextChanged+=text=>{if(!CurrentControls())return;_coordinateZDraft=text;armed=null;Refresh();};
        copy.Pressed+=()=>
        {
            bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&
                c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
            if(!CurrentControls()||!ReferenceEquals(catalog,_state.Catalog)||!Live(row)||!Live(copy)||copy.Disabled||
                !ReferenceEquals(copy.GetParent(),row)||!Live(xInput)||!Live(zInput)||!Live(hint))return;
            if(!Target(out double x,out double z))
            {hint.Text="请输入当前地图范围内的有限坐标；未复制。";return;}
            if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
            {hint.Text="当前显示环境不支持剪贴板；未复制。";return;}
            string text="map:"+projection.MapId.ToString(CultureInfo.InvariantCulture)+
                " X:"+x.ToString("R",CultureInfo.InvariantCulture)+" Z:"+z.ToString("R",CultureInfo.InvariantCulture);
            DisplayServer.ClipboardSet(text);
            if(CurrentControls()&&ReferenceEquals(catalog,_state.Catalog)&&Live(hint))
                hint.Text="已请求复制："+text+"（输入参考，不保证可达）。";
        };
        useCurrent.Pressed+=()=>
        {
            bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&
                c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
            bool CurrentFill()=>CurrentControls()&&ReferenceEquals(catalog,_state.Catalog)&&Live(row)&&
                Live(useCurrent)&&!useCurrent.Disabled&&ReferenceEquals(useCurrent.GetParent(),row)&&
                Live(xInput)&&Live(zInput)&&Live(hint)&&ReferenceEquals(_coordinateX,xInput)&&ReferenceEquals(_coordinateZ,zInput);
            if(!CurrentFill()||!WorldMapCoordinateDraft.TryCurrent(_state.CurrentMapId,_state.X,_state.Z,projection,out string x,out string z))return;
            armed=null;
            _coordinateXDraft=x;_coordinateZDraft=z;
            xInput.Text=x;
            if(!CurrentFill())return; // TextChanged can synchronously retire or replace these controls.
            zInput.Text=z;
            if(!CurrentFill())return;
            Refresh();
        };
        submit.ButtonDown+=()=>armed=CurrentControls()&&!submit.Disabled&&!_coordinateDoubleDown?_pointLocationGeneration:null;
        submit.Pressed+=()=>
        {
            long? activation=armed;armed=null;
            if(activation is null||activation!=_pointLocationGeneration||!CurrentControls()||!OwnerPosition()||!Target(out double x,out double z))return;
            var request=new WorldMapPointWalkSelection(projection.MapId,owner,x,z);
            _dispatchingPoint=request;
            try{PointWalkRequested?.Invoke(request);}finally{_dispatchingPoint=null;}
        };
        BuildLocalWaypoints(_content,projection,generation,xInput,zInput,()=>armed=null);
        _coordinateRefresh=Refresh;Refresh();
    }
}
