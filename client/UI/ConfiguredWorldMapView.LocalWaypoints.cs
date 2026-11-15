using Godot;
using System.Globalization;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // NEW local order reference. Never invokes PointWalkRequested or builds a route.
    private void BuildLocalWaypoints(Container parent,OriginalWorldMapLocalMap map,long generation,
        LineEdit xInput,LineEdit zInput,Action disarm)
    {
        var catalog=_state.Catalog;long owner=_state.OwnerEpoch;
        var points=new List<(double X,double Z)>();
        var panel=new VBoxContainer{Name="WorldMapLocalWaypoints"};parent.AddChild(panel);
        panel.AddChild(Ui.Wrap("本地路点顺序（最多8点）：仅范围检查，不保证可达。选择只填坐标，仍需点击前往；刷新、关闭或换图会清空。",14,Ui.Muted));
        var actions=new HFlowContainer();panel.AddChild(actions);
        var add=new Button{Name="WorldMapWaypointAdd",Text="加入路点"};actions.AddChild(add);
        var undo=new Button{Name="WorldMapWaypointUndo",Text="撤销末点",Disabled=true};actions.AddChild(undo);
        var clear=new Button{Name="WorldMapWaypointClear",Text="清空路点",Disabled=true};actions.AddChild(clear);
        var notice=Ui.Wrap("尚无路点。",14,Ui.Muted);panel.AddChild(notice);
        var rows=new VBoxContainer();panel.AddChild(rows);
        var buttons=new List<Button>();
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&IsAncestorOf(c);
        bool CurrentPlan()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            _state.CurrentMapId==map.MapId&&_state.SelectedMapId==map.MapId&&_state.OwnerEpoch==owner&&
            ExperimentalMapAllowed(map.MapId)&&ReferenceEquals(parent,_content)&&Live(parent)&&Live(panel)&&
            panel.IsVisibleInTree()&&ReferenceEquals(panel.GetParent(),parent)&&Live(xInput)&&Live(zInput)&&
            Live(actions)&&Live(rows)&&Live(notice)&&Live(add)&&Live(undo)&&Live(clear);
        bool Sender(Button b)=>CurrentPlan()&&Live(b)&&b.IsVisibleInTree()&&!b.Disabled;
        void Refresh()
        {
            if(!CurrentPlan())return;
            add.Disabled=points.Count>=8;if(!CurrentPlan())return;
            undo.Disabled=points.Count==0;if(!CurrentPlan())return;
            clear.Disabled=points.Count==0;if(!CurrentPlan())return;
            for(int i=0;i<buttons.Count;i++)
            {
                var b=buttons[i];if(!Live(b))return;
                if(i<points.Count)
                {
                    var p=points[i];b.Text=$"{i+1}. X {p.X.ToString("R",CultureInfo.InvariantCulture)} / Z {p.Z.ToString("R",CultureInfo.InvariantCulture)} · 填入坐标";
                    if(!CurrentPlan()||!Live(b))return;
                }
                b.Visible=i<points.Count;if(!CurrentPlan())return;
            }
            notice.Text=points.Count==0?"尚无路点。":$"已记录 {points.Count}/8 点；按编号查看，不会自动步行。";
        }
        for(int i=0;i<8;i++)
        {
            int slot=i;var button=new Button{Name="WorldMapWaypoint_"+(i+1),Visible=false};rows.AddChild(button);buttons.Add(button);
            button.Pressed+=()=>
            {
                if(!Sender(button)||slot>=points.Count||!ReferenceEquals(button.GetParent(),rows))return;
                var p=points[slot];disarm();
                xInput.Text=p.X.ToString("R",CultureInfo.InvariantCulture);
                if(!CurrentPlan())return;
                zInput.Text=p.Z.ToString("R",CultureInfo.InvariantCulture);
                if(!CurrentPlan())return;
                disarm();notice.Text=$"已填入路点 {slot+1}；尚未发送步行请求。";
            };
        }
        add.Pressed+=()=>
        {
            if(!Sender(add)||points.Count>=8)return;
            if(!CoordinateNumber(xInput.Text,out double x)||!CoordinateNumber(zInput.Text,out double z)||
                x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ)
            {notice.Text="请先输入当前地图范围内的有限坐标；未加入路点。";return;}
            points.Add((x,z));Refresh();
        };
        undo.Pressed+=()=>{if(!Sender(undo)||points.Count==0)return;points.RemoveAt(points.Count-1);Refresh();};
        clear.Pressed+=()=>{if(!Sender(clear))return;points.Clear();Refresh();};
    }
}
