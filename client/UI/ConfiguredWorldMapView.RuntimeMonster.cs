using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private Func<WorldMapCatalog,WorldMapCatalogNpc,long,Func<WorldMapRuntimeMonsterPosition?>?>? _runtimeMonsterCapture;
    private Func<WorldMapRuntimeMonsterPosition?>? _runtimeMonsterRead;
    private Label? _runtimeMonsterNotice;
    private bool _runtimeMonsterSelected;
    private string _runtimeMonsterIdentity="";
    private long _runtimeMonsterView,_runtimeMonsterRows;
    public void ConfigureRuntimeMonsterPosition(Func<WorldMapCatalog,WorldMapCatalogNpc,long,Func<WorldMapRuntimeMonsterPosition?>?> capture)
    {ClearRuntimeMonsterSelection();_runtimeMonsterCapture=capture;}
    private void ClearRuntimeMonsterSelection()
    {RetireRuntimeSnapshot();_runtimeMonsterSelected=false;_runtimeMonsterIdentity="";_runtimeMonsterRead=null;if(_runtimeMonsterNotice is{} label&&GodotObject.IsInstanceValid(label)){label.Text="";label.Visible=false;}}
    private void SelectRuntimeMonster(WorldMapCatalogNpc row,long view,long rows)
    {
        if(!row.Monster||row.SourceNpc||row.MapId!=_state.CurrentMapId||_state.Catalog is not{} catalog)return;
        _runtimeMonsterIdentity=$"选中怪物：{row.Name} [出生点 {row.SpawnId}]。\n";
        _runtimeMonsterSelected=true;_runtimeMonsterView=view;_runtimeMonsterRows=rows;
        _runtimeMonsterRead=_runtimeMonsterCapture?.Invoke(catalog,row,_state.OwnerEpoch);
        RefreshRuntimeMonsterPosition();
    }
    public override void _Process(double delta)=>RefreshRuntimeMonsterPosition();
    private void RefreshRuntimeMonsterPosition()
    {
        if(_runtimeMonsterNotice is not{} label||!GodotObject.IsInstanceValid(label))return;
        if(!Current(_runtimeMonsterView)||_runtimeMonsterRows!=_npcRowsGeneration||!_detail||_state.SelectedMapId!=_state.CurrentMapId)
        {ClearRuntimeMonsterSelection();return;}
        if(!_runtimeMonsterSelected){RetireRuntimeSnapshot();label.Visible=false;return;}
        var point=_runtimeMonsterRead?.Invoke();
        bool valid=point is not null&&point.PoseRevision>0&&_detailImageMap is{} map&&
            WorldMapLocalZoom.TryCenter(map,point.X,point.Z,1,1,1,1,out _);
        UpdateRuntimeSnapshot(point,valid);
        label.Text=_runtimeMonsterIdentity+"图例：金色圆框＝来源出生点定位；青色方框＝服务端确认快照。两者都不授予操作权限。\n"+(valid?$"服务端最近确认位置：X {Number(point!.X)} / Z {Number(point.Z)} · 位姿修订 {point.PoseRevision}。只读快照，不是实时追踪、寻路或攻击许可。来源出生点不变。":
            "运行时位置未确认或已失效；仅保留来源出生点，不据此判断怪物当前所在。");
        label.Visible=true;
    }
}
