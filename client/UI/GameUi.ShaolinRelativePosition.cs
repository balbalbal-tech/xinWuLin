using Godot;
using System.Globalization;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private ShaolinRelativePositionView? _shaolinRelativePosition;
    private void BindShaolinRelativePosition(BusinessActorState actor,Control regions)
    {
        var view=new ShaolinRelativePositionView {Visible=false,ClipContents=true,MouseFilter=Control.MouseFilterEnum.Ignore};
        Ui.Anchor(view,LayoutPreset.TopRight,new(-270,112),new(246,206));
        _shaolinRelativePosition=view;
        regions.AddChild(view);
    }
    private void ResetShaolinRelativePosition()
    {
        var old=_shaolinRelativePosition;_shaolinRelativePosition=null;
        if(old is not null&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.QueueFree();
    }
    private void ObserveShaolinRelativePosition(BusinessActorState actor,AdventureMovementState movement)
    {
        var view=_shaolinRelativePosition;
        if(view is null||!GodotObject.IsInstanceValid(view)||view.IsQueuedForDeletion()||!view.IsInsideTree())return;
        bool valid=Page=="adventure"&&actor.CharacterId==_hudActor&&actor.Generation==_hudGeneration&&
            movement.CharacterId==actor.CharacterId&&movement.CharacterGeneration==actor.Generation&&
            movement.Session.Length>0&&movement.PositionRevision>=0&&movement.GsMap==204&&movement.ClientMap==10007&&
            AdventureMapProfiles.Matches(movement.GsMap,movement.ClientMap,movement.PolicyId,movement.PolicyVersion,movement.NavigationSha256)&&
            movement.Position.IsFinite&&movement.Destination.IsFinite;
        // The caller supplies the accepted movement snapshot. No local motion extrapolation or Saved requirement.
        view.SetSnapshot(valid?movement:null);
    }
}

// NEW local two-point diagram, NOT a map, navigation mesh, compass or route.
internal sealed partial class ShaolinRelativePositionView:Control
{
    private AdventureMovementState? _snapshot;
    internal void SetSnapshot(AdventureMovementState? snapshot)
    {
        _snapshot=snapshot;QueueRedraw();Visible=snapshot is not null;
    }
    public override void _Draw()
    {
        if(_snapshot is not{} s)return;
        var font=GetThemeDefaultFont();
        DrawRect(new Rect2(Vector2.Zero,Size),new Color(.05f,.07f,.10f,.92f));
        void Text(float y,string text)=>DrawString(font,new Vector2(8,y),text,HorizontalAlignment.Left,-1,12,Colors.White);
        Text(17,"NEW 少林 · 上次确认位置示意");
        var origin=new Vector2(123,90);
        DrawLine(new(20,90),new(226,90),Colors.Gray);DrawLine(new(123,38),new(123,140),Colors.Gray);
        DrawString(font,new(210,85),"+X",HorizontalAlignment.Left,-1,12,Colors.White);
        DrawString(font,new(127,43),"+Z",HorizontalAlignment.Left,-1,12,Colors.White);
        DrawCircle(origin,4,Colors.White);
        string N(double x)=>x.ToString("0.##",CultureInfo.InvariantCulture);
        if(s.Moving)
        {
            double dx=(double)s.Destination.X-s.Position.X,dz=(double)s.Destination.Z-s.Position.Z;
            double scale=Math.Max(Math.Abs(dx)/92,Math.Abs(dz)/42);
            var end=origin+(scale>0?new Vector2((float)(dx/scale),(float)(-dz/scale)):Vector2.Zero);
            DrawLine(origin,end,Colors.SkyBlue,2);DrawCircle(end,4,Colors.SkyBlue);
            Text(156,"目标差值 ΔX "+N(dx)+" / ΔZ "+N(dz));
        }
        else Text(156,"已确认停止 · 仅显示当前位置");
        Text(173,"当前位置 X "+N(s.Position.X)+" / Z "+N(s.Position.Z));
        Text(189,"白点为本人；蓝点为已确认目标");
        Text(203,"自适应直线示意 ≠ 路线或可达性");
    }
}
