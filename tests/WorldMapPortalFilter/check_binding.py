"""Source wiring checks, not Godot input simulation."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
s=(root/'client/UI/ConfiguredWorldMapView.PortalFilter.cs').read_text()
main=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert 'Current(generation)&&_detail' in s
assert 'row.Visible=match' in s and 'scroll.ScrollVertical=0' in s
assert 'input.Text=""' in s and 'input.TextChanged+=_=>Refresh()' in s
assert '无匹配目的地' in s and '显示 {shown}/{rows.Count}' in s
assert '_content.MoveChild(controls,scroll.GetIndex())' in s
assert all(token not in s for token in ['WalkRequested','RequestPortal(','_dispatchingPoint','_state.Select('])
assert '!Current(generation)||!GodotObject.IsInstanceValid(row)||!row.IsVisibleInTree()||!ExperimentalPortalAllowed(portal)' in main
assert '_state.RequestPortal(portal.Key, portal.SourceMapId, portal.SpawnId, generation)' in main
assert 'AddPortalDestinationFilter(catalog,portalScroll,portalFilterRows,generation)' in main
print('PASS 9 static binding checks (not engine execution)')
