from pathlib import Path
root=Path(__file__).resolve().parents[2]
s=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
addition=s.split('string incoming=WorldMapIncomingPortals.Describe',1)[1].split('BuildDetailImage(selected, portals, npcs);',1)[0]
assert '(catalog,selected.Id,_experimentalPortalWalk,_experimentalMapSet)' in addition
assert 'incoming.Length>0' in addition and 'Ui.Wrap(incoming,14,Ui.Muted)' in addition
assert 'WorldMapIncomingPortals' in addition
assert all(t not in addition for t in ['Requested','RequestPortal','Ui.Button','_state.Select'])
print('PASS 4 static display binding checks (not engine execution)')
