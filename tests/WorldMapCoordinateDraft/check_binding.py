"""Static wiring checks, not a Godot input/lifecycle simulation."""
from pathlib import Path
s=(Path(__file__).resolve().parents[2]/'client/UI/ConfiguredWorldMapView.CoordinateWalk.cs').read_text()
handler=s.split('useCurrent.Pressed+=()=>',1)[1].split('submit.ButtonDown+=',1)[0]
assert 'if(!CurrentControls()||!WorldMapCoordinateDraft.TryCurrent(' in handler
assert 'armed=null;' in handler
assert '_coordinateXDraft=x;_coordinateZDraft=z;' in handler
assert 'xInput.Text=x;zInput.Text=z;' in handler
assert 'PointWalkRequested' not in handler and '_dispatchingPoint=' not in handler
assert '_state.OwnerEpoch==owner' in s and '_state.SelectedMapId==projection.MapId' in s
assert 'useCurrent.Disabled=!WorldMapCoordinateDraft.TryCurrent(' in s
assert 'activation!=_pointLocationGeneration||!CurrentControls()||!OwnerPosition()||!Target(' in s
print('PASS 8 static binding checks (not engine execution)')
