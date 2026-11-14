from pathlib import Path
s=(Path(__file__).resolve().parents[2]/"client/UI/ConfiguredWorldMapView.CoordinateInspect.cs").read_text()
a=s.index("        var confirmed=new Button");b=s.index("        _coordinateInspectFill=",a);part=s[a:b]
for gate in ["projection.MapId!=currentMap","CurrentInputs()","Live(confirmed)","ReferenceEquals(confirmed.GetParent(),row)","ReferenceEquals(draft,_coordinateInspectDraft)","projection.MapId!=_state.CurrentMapId","WorldMapCoordinateDraft.TryCurrent(_state.CurrentMapId,_state.X,_state.Z,projection"]:assert gate in part,gate
for forbidden in ["TryLocate","ScrollHorizontal","marker.","GrabFocus","Send","Requested","hero.","_coordinateXDraft"]:assert forbidden not in part,forbidden
assert "x.Text=px;z.Text=pz;draft.X=x.Text;draft.Z=z.Text;" in part
print("PASS last-confirmed state, same-map lifetime and text-only write source contracts; no runtime UI acceptance")
