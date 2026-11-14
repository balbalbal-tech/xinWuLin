from pathlib import Path
p=Path(__file__).resolve().parents[2]
s=(p/'client/UI/ConfiguredWorldMapView.RouteLegs.cs').read_text()
v=(p/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert v.count('AddRouteLegBrowser(_content,catalog,selected.Id,generation);')==1
assert 'PreviewPortalRoute(source,destination,_experimentalMapSet,_state.X,_state.Z)' in s
assert 'Math.Min(16,route.Count)' in s and '后续段未显示' in s
assert 'version!=revision' in s and '++revision;Ui.Clear(rows)' in s
for gate in ['Current(generation)','ReferenceEquals(catalog,_state.Catalog)','_state.CurrentMapId==source','_state.OwnerEpoch==owner','ReferenceEquals(p,leg)','ExperimentalMapAllowed(leg.SourceMapId)','ExperimentalMapAllowed(leg.TargetMapId)']:
 assert gate in s,gate
assert 'Select(leg.SourceMapId);' in s and '没有匹配底图；仍可浏览来源地图' in s
assert 'ReferenceEquals(token,_routeFirstLocationOwner)' in s
assert 'WorldMapPortalPreview.TryLocate' in s
for forbidden in ['SendAsync','RequestPortal','PortalWalkRequested','NpcWalkRequested','PointWalkRequested','GrabFocus','FocusPortalReturnAfterBrowse','ReturnCurrentMapContext']:
 assert forbidden not in s,forbidden
print('PASS bounded real-catalog route browsing and lifetime/source contracts; not runtime UI verification')
