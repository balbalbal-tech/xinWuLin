from pathlib import Path
r=Path(__file__).resolve().parents[2]
s=(r/'client/UI/ConfiguredWorldMapView.RouteFirstPreview.cs').read_text()
assert s.index('string returnQuery=_npcSearch?.Text??_npcQuery;')<s.index('Select(source);')
assert 'int returnPage=returnQuery==_npcQuery?_npcPage:0;' in s
assert s.count('AddRouteDestinationReturn(catalog,destination,source,owner,next,returnQuery,returnKind,returnPage);')==1
p=(r/'client/UI/ConfiguredWorldMapView.RouteDestinationReturn.cs').read_text()
assert all(x not in p for x in ['RequestPortal(', 'RequestNpc(', 'PortalWalkRequested', 'NpcWalkRequested', 'GrabFocus('])
print('PASS capture-before-selection, draft-page reset, route-return wiring, no movement/request/focus calls (source only)')
