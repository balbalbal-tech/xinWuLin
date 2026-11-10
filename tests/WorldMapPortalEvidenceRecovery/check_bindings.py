from pathlib import Path
import hashlib,json
here=Path(__file__).resolve().parent;root=here.parents[1]
pins=json.loads((root/'docs/world-map-ui/portal-evidence-recovery-20261109/base-input-sha256.json').read_text())
for path,sha in pins.items(): assert hashlib.sha256((root/path).read_bytes()).hexdigest()==sha,('production snapshot changed',path)
original=(root/'client/UI/ConfiguredWorldMapView.cs').read_text();candidate=(here/'overrides/ConfiguredWorldMapView.cs').read_text()
start='            var action = Ui.Button(selected.Id == _state.CurrentMapId'
end='            action.TooltipText ='
a=original[original.index(start):original.index(end,original.index(start))]
b=candidate[candidate.index(start):candidate.index(end,candidate.index(start))]
assert a==b,'exact action handler/Disabled admission must remain byte-identical'
assert 'portal.Available,portal.AvailabilityKnown,portal.AvailabilityCode' in candidate
assert '_experimentalMapReason, portal.AvailabilityKnown); row.AddChild(action);' in candidate
assert '地图:25 或 map:25' in candidate,'current exact-map tooltip retained'
print('PASS 5 STATIC CURRENT VIEW BINDING/SNAPSHOT CHECKS; no engine run')
