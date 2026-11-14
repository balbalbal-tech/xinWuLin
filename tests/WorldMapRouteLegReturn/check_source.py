from pathlib import Path
s=(Path(__file__).resolve().parents[2]/"client/UI/ConfiguredWorldMapView.RouteLegs.cs").read_text()
assert "BrowseRouteLeg(catalog,leg,source,owner,destination);" in s
assert s.index("content.AddChild(back)")<s.index("if(scroll is null||marker is null||projection is null)")
start=s.index("        back.Pressed+=()=>");end=s.index("        back.TooltipText",start);b=s[start:end]
for v in ["used||!Current(generation)","ReferenceEquals(catalog,_state.Catalog)","_state.CurrentMapId!=source","_state.OwnerEpoch!=owner","_state.SelectedMapId!=leg.SourceMapId","ExperimentalMapAllowed(destination)","ReferenceEquals(back.GetParent(),content)","used=true;Select(destination);"]:assert v in b,v
for forbidden in ["SendAsync","RequestPortal","GrabFocus","_npcQuery=","_localZoomStep=","ScrollHorizontal=","PreviewPortalRoute"]:assert forbidden not in b,forbidden
print("PASS ID-only one-view return guards, and availability before missing-image branch; source-only")
