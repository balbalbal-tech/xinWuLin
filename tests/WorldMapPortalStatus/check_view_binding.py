"""Static binding/admission guard; not a Godot compile or UI runtime test."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2]
source=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
checks={
 'status line passes evidence bit':r'WorldMapAvailability\(\s*portal\.Available,\s*portal\.AvailabilityKnown,\s*portal\.AvailabilityCode\)',
 'tooltip passes evidence bit':r'WorldMapActionHint\(\s*portal\.Available, portal\.AvailabilityCode, ExperimentalPortalAllowed\(portal\),\s*selected\.Id == _state\.CurrentMapId, _experimentalMapReason, portal\.AvailabilityKnown\)',
 'button admission unchanged':r'action\.Disabled = !ExperimentalPortalAllowed\(portal\) \|\| selected\.Id != _state\.CurrentMapId \|\| !portal\.Available;',
 'request admission unchanged':r'if\(!ExperimentalPortalAllowed\(portal\)\)return;\s*if \(_state\.RequestPortal\(portal\.Key, portal\.SourceMapId, portal\.SpawnId, generation\) is \{ \} request\)\s*PortalWalkRequested\?\.Invoke\(request\);',
}
for label,pattern in checks.items():
 if not re.search(pattern,source):raise AssertionError(label)
 print('PASS STATIC:',label)
print('PASS TOTAL 4 VIEW_BINDING_CHECKS; no Godot execution')
