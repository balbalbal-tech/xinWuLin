"""Small source/data binding check. Does not run Godot, connect, equip, or grant."""
import json,sys,hashlib
from pathlib import Path
root=Path(sys.argv[1]).resolve()
source=Path(sys.argv[2]).resolve() if len(sys.argv)>2 else root/'client/assets/ui/source/MainWindow.json'
checks=0
def check(value,label):
 global checks
 assert value,label
 checks+=1;print('PASS',label)
def body(text,signature):
 start=text.index('{',text.index(signature));depth=1;i=start+1
 while depth:
  depth+=(text[i]=='{')-(text[i]=='}');i+=1
 return text[start+1:i-1]
ui=(root/'client/UI/GameUi.MobileBootstrap.cs').read_text()
business=(root/'client/Business/BusinessMain.MobileEquipment.cs').read_text()
shell=(root/'client/UI/GameUi.Adventure.cs').read_text()
raw=source.read_bytes();data=json.loads(raw);nodes=[n for n in data['nodes'] if n['name']=='$bagBtn']
check('SourcePrefabView.Create(_page, "MainWindow")' in body(shell,'private void CreateAdventureHudShell()'),'actual HUD uses MainWindow, not LegacyMainWindow')
check(len(nodes)==1,'actual MainWindow data has one original bag node')
check(any(c.get('kind')=='button' for c in nodes[0]['components']),'original bag node has real button component')
check(any(c.get('kind')=='image' and c.get('sprite',{}).get('rect')==[1764,1495,101,101] for c in nodes[0]['components']) and 'if (name == "$bagBtn") graphic.PreserveAspect = true;' in ui,'original bag image keeps its full 101x101 source region and aspect')
check('Bind("$bagBtn", () =>' in ui and 'MobileEquipmentToggleRequested?.Invoke() == true' in ui,'mouse binds original bag node to equipment entry result')
check('Caption("$bagBtn", "背包", _adventureHudMenu' in ui and '"$WorldMapBtn" or "$bagBtn"' in ui,'bag is shown and admitted while map-guide entry remains')
check('Page == "adventure" && _mobileHudMap == map && ReferenceEquals(hud, _adventureHud)' in ui,'original current-HUD and map guard remains')
check('_ui.MobileEquipmentToggleRequested += ToggleMobileEquipment;' in business,'mouse event uses common equipment method')
keyboard=body(business,'private bool MobileEquipmentInput(')
check('Key.I or Key.F4' in keyboard and 'if (!ToggleMobileEquipment()) return false;' in keyboard,'I/F4 uses the same common method')
toggle=body(business,'private bool ToggleMobileEquipment()')
check('_ui.TextFocused' in toggle and '_ui.ModalOpen && !_ui.MobileEquipmentOpen' in toggle,'common gate rejects text input and unrelated modal')
check(all(x in toggle for x in ['_mobileExiting','_leaving','_logoutPending','EnableEquipmentPreview: true','Phase: MobileBootstrapPhase.InMap','EquipmentState: { Active: true } state','!owner.Connection.Connected']),'common gate requires live admitted current equipment owner')
check(toggle.index('return false;')<toggle.index('_ui.ShowMobileEquipment') and 'RequestEquipment(' not in toggle and 'TryClaim' not in toggle,'all gates precede opening, no automatic equip or grant')
check(toggle.count('owner.TryRequestMedicineState()')==1 and 'ObserveMobileMedicineBag(owner)' in toggle,'existing read-only medicine refresh is reused once')
print('SOURCE',source,'SHA256',hashlib.sha256(raw).hexdigest(),'OID',hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest())
print(f'FINALPASS {checks} source/data binding checks; no renderer or network execution')
