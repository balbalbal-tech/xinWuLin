using Godot;
namespace Jianxia2.Client.UI;

// Read-only lazy route text. Never emits a movement or portal request.
public partial class WorldMapRouteButton : Button
{
    public Func<string>? RouteTooltip { get; set; }
    public override string _GetTooltip(Vector2 atPosition)=>RouteTooltip?.Invoke()??TooltipText;
    public static WorldMapRouteButton Create(string text,Action action,Vector2 minimum)
    {
        var button=new WorldMapRouteButton {Text=text,CustomMinimumSize=minimum,MouseDefaultCursorShape=CursorShape.PointingHand};
        button.Pressed+=action;
        return button;
    }
}
