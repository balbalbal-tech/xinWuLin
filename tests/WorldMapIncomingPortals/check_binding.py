from pathlib import Path
root=Path(__file__).resolve().parents[2]
def check(view,partial):
    assert view.count('AddIncomingPortalPages(catalog,selected.Id,generation);')==1
    assert 'string incoming=WorldMapIncomingPortals.Describe'not in view
    assert 'WorldMapIncomingPortals.ReadPage(catalog,selectedMapId,_experimentalPortalWalk,_experimentalMapSet)'in partial
    assert 'if(initial.Text.Length==0)return;'in partial and 'Ui.Wrap(initial.Text,14,Ui.Muted)'in partial
    assert 'label.Name="WorldMapIncomingPortals"'in partial
    assert all(t not in partial for t in ['Requested','RequestPortal','_state.Select(','_state.SetCatalog(','_state.SetLocation(','_state.RefreshView(','CallDeferred'])
    assert 'if(initial.PageCount<=1)return;'in partial
    assert 'Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)'in partial
    assert 'selectedMapId==_state.SelectedMapId&&ownerEpoch==_state.OwnerEpoch' in partial
    assert 'ReferenceEquals(content,_content)'in partial and 'IsAncestorOf(content)'in partial
    for name in ['content','panel','label','controls','previous','next']:
        assert 'GodotObject.IsInstanceValid('+name+')'in partial and '!'+name+'.IsQueuedForDeletion()'in partial
    assert 'controls.IsAncestorOf(previous)'in partial and 'controls.IsAncestorOf(next)'in partial
    assert '!GodotObject.IsInstanceValid(sender)||sender.IsQueuedForDeletion()||sender.Disabled'in partial
    assert 'page=result.PageIndex;label.Text=result.Text;'in partial
    assert 'previous.Pressed+=()=>Shift(-1,previous);'in partial and 'next.Pressed+=()=>Shift(1,next);'in partial
    return True
check((root/'client/UI/ConfiguredWorldMapView.cs').read_text(),(root/'client/UI/ConfiguredWorldMapView.IncomingPages.cs').read_text())
print('PASS current paged read-only display/owner binding (source checks, not engine execution)')
