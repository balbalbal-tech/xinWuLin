using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private ConfiguredWorldMinimapView? explorerMinimap;
    private void CreateExplorerMinimap(CanvasLayer canvas)
    {explorerMinimap=new();canvas.AddChild(explorerMinimap);}
    private void RefreshExplorerMinimap()
    {
        if(explorerMinimap is null)return;
        explorerMinimap.Hide();
        // Deliberately limited to the existing ordinary exploration profile.
        // This display never negotiates or grants any world capability.
        if(GetViewport().GetVisibleRect().Size.X<800||GetViewport().GetVisibleRect().Size.Y<480)return;
        if(!ExplorerStopProfile||!SourceHudVisible||sourceHud?.NavigationMenuOpen==true||position is not{} p||mountedEpoch!=p.MapEpoch||
            mapFacingMountedMap!=p.ClientMapId||hero is null||!GodotObject.IsInstanceValid(hero)||
            hero.IsQueuedForDeletion()||!hero.IsInsideTree()||world is null||!GodotObject.IsInstanceValid(world)||
            world.IsQueuedForDeletion()||!world.IsInsideTree()||!world.IsAncestorOf(hero))return;
        explorerMinimap.Present(p.ClientMapId,p.MapEpoch,hero.GetInstanceId(),hero.Position.X,-hero.Position.Z,hero.DisplayHeadingRadians);
    }
}
