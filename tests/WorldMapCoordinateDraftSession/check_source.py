from pathlib import Path
root=Path(__file__).resolve().parents[2]
h=(root/'client/UI/ConfiguredWorldMapView.CoordinateInspect.cs').read_text()
v=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert 'internal string X="",Z="";' in h
assert 'x.Text=draft.X;z.Text=draft.Z;' in h
assert 'CurrentInputs()&&ReferenceEquals(draft,_coordinateInspectDraft)' in h
assert 'draft.Map!=_state.SelectedMapId||draft.CurrentMap!=_state.CurrentMapId||draft.Owner!=_state.OwnerEpoch' in h
assert 'ReferenceEquals(draft.Catalog,_state.Catalog)' in h
assert 'RetireInvalidCoordinateInspectDraft();\n        if (_state.Catalog' in v
assert 'public override void _ExitTree() { ClearCoordinateInspectDraft();' in v
assert 'public void Close()\n    {\n        ClearCoordinateInspectDraft();' in v
assert 'public void SetCatalog(WorldMapCatalog catalog)\n    {\n        ClearCoordinateInspectDraft();' in v
assert 'if(mapId!=_state.CurrentMapId||ownerEpoch!=_state.OwnerEpoch){ClearCoordinateInspectDraft();' in v
assert 'ClearCoordinateInspectDraft(); _state.SetCatalog(catalog);' in v
# Text callbacks save strings only, never locate or send. Creation restores only text.
for line in h.splitlines():
 if '.TextChanged+=' in line:
  assert 'draft.X=text' in line or 'draft.Z=text' in line
  assert all(s not in line for s in ['TryLocate','Requested','ScrollHorizontal','marker.','Send'])
assert 'TextSubmitted' not in h
print('PASS text-only restore, lifetime invalidation, guarded old callbacks; source assertions only')
