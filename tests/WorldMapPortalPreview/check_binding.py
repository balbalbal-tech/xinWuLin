"""Static wiring guardrails only; not engine input/lifecycle execution."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
s=(root/'client/UI/ConfiguredWorldMapView.PortalPreview.cs').read_text()
main=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert 'if(!Current(generation)||!_detail||' in s
assert '!row.IsInsideTree()||!row.IsVisibleInTree()' in s
assert '_state.Catalog,_state.SelectedMapId,portal,_detailImageMap' in s
assert '_experimentalMapSet,out var target' in s
assert '_detailEntityPointRatio=null;' in s and 'previous.Visible=false;' in s
assert 'scroll.ScrollHorizontal=(int)target.Horizontal' in s and 'marker.Visible=true' in s
assert all(token not in s for token in ['PortalWalkRequested','PointWalkRequested','NpcWalkRequested','RequestPortal(','_dispatchingPoint'])
assert 'AddPortalPreview(row,portal,generation,portalNotice);' in main
assert '_state.RequestPortal(portal.Key, portal.SourceMapId, portal.SpawnId, generation)' in main
assert '!ExperimentalPortalAllowed(portal) || selected.Id != _state.CurrentMapId || !portal.Available' in main
print('PASS 10 static binding checks (not engine execution)')
