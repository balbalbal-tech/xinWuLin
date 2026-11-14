from pathlib import Path
p=Path(__file__).resolve().parents[2]
s=(p/"client/UI/ConfiguredWorldMapView.CoordinateInspect.cs").read_text();v=(p/"client/UI/ConfiguredWorldMapView.cs").read_text();ui=(p/"client/UI/ConfiguredWorldMapView.CoordinateSource.cs").read_text()
a=s.index("        _coordinateInspectFill=(entity,portal)=>");b=s.index("        _coordinateInspectFocus=",a);body=s[a:b]
for gate in ["CurrentInputs()","ReferenceEquals(draft,_coordinateInspectDraft)","mapId!=projection.MapId","ReferenceEquals(p,entity)","ReferenceEquals(p,portal)","double.IsFinite(px)","projection.MinX","projection.MaxZ"]:assert gate in body,gate
for forbidden in ["TryLocate","ScrollHorizontal","GrabFocus","Requested","Send","_coordinateXDraft","_coordinateZDraft"]:assert forbidden not in body,forbidden
assert "_coordinateInspectFill=null;" in v
assert "new OptionButton" in ui and "choose.Selected-1" in ui and "!currentRows()" in ui
assert "ItemSelected+=" not in ui and "SelectPortal" not in ui and "RequestNpc" not in ui
assert "_state.CurrentMapId!=currentMap" in ui and "_state.OwnerEpoch!=owner" in ui
print("PASS selected-map exact catalog members to readonly draft only; source assertions, not GUI run")
