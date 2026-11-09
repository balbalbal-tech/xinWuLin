"""Static production binding/lifecycle checks, not native engine execution."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
view=(root/'client/UI/ConfiguredWorldMinimapView.cs').read_text()
main=(root/'client/Business/New_ConfiguredWorldMain.Minimap.cs').read_text()
checks={
 'actual actor heading source': 'hero.Position.X,-hero.Position.Z,hero.DisplayHeadingRadians)' in main,
 'no inferred velocity or target heading': 'Math.Atan' not in main and 'Velocity' not in main,
 'existing actor/map/epoch ownership': 'current!=(map,epoch,actor)' in view,
 'unknown projected heading hides indicator': 'facing.Visible=ConfiguredMinimapFacing.TryProject(renderedYaw,out float rotation)' in view,
 'owner retirement hides indicator': 'Visible=false;owner=null;\n        if(facing is not null)facing.Visible=false;' in view,
 'indicator inherits clipped marker': 'marker.AddChild(facing)' in view and 'ClipContents=true' in view,
 'no new input action': 'GuiInput+=' not in view and 'Pressed+=' not in view and 'PointWalkRequested' not in view,
 'existing main visibility fences': 'if(!ExplorerStopProfile||!SourceHudVisible' in main and 'world.IsAncestorOf(hero)' in main,
}
for name,ok in checks.items():
 if not ok:raise AssertionError(name)
 print('PASS STATIC:',name)
print('PASS TOTAL',len(checks),'MINIMAP_FACING_BINDING; no Godot run')
