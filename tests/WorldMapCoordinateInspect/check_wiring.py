from pathlib import Path
r=Path(__file__).resolve().parents[2]
s=(r/'client/UI/ConfiguredWorldMapView.CoordinateInspect.cs').read_text()
assert all(x not in s for x in ['PointWalkRequested','PortalWalkRequested','NpcWalkRequested','_dispatchingPoint','WorldMapPointWalkSelection','RequestNpc','TextSubmitted+='])
assert 'ReferenceEquals(projection,_detailImageMap)' in s and 'ReferenceEquals(catalog,_state.Catalog)' in s
assert '_state.CurrentMapId==currentMap' in s and '_state.OwnerEpoch==owner' in s
assert 'Current(generation)' in s and 'IsQueuedForDeletion()' in s
v=(r/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert v.count('BuildCoordinateInspect(projection,imageScroll,preview,size,generation);')==1
assert v.index('holder.AddChild(preview);_detailEntityPreview=preview;')<v.index('BuildCoordinateInspect(projection,imageScroll,preview,size,generation);')
assert '|| CoordinateInspectHasFocus();' in v and '_coordinateInspectFocus=null;' in v
print('PASS independent read-only inputs; no request/Enter dispatch; loaded projection binding and owner/control gates; focus-aware resize (source only)')
