"""Source wiring checks, not Godot input simulation."""
from pathlib import Path
root=Path(__file__).resolve().parents[2]
s=(root/'client/UI/ConfiguredWorldMapView.PortalFilter.cs').read_text()
main=(root/'client/UI/ConfiguredWorldMapView.cs').read_text()
assert 'Current(generation)&&_detail' in s
assert 'row.Visible=match' in s and 'scroll.ScrollVertical=0' in s
assert 'input.Text=""' in s and 'input.TextChanged+=_=>Refresh()' in s
assert '无匹配目的地' in s and '显示 {shown}/{rows.Count}' in s
assert '_content.MoveChild(controls,scroll.GetIndex())' in s
assert all(token not in s for token in ['WalkRequested','RequestPortal(','_dispatchingPoint','_state.Select('])
assert '!Current(generation)||!GodotObject.IsInstanceValid(row)||!row.IsVisibleInTree()||!ExperimentalPortalAllowed(portal)' in main
assert '_state.RequestPortal(portal.Key, portal.SourceMapId, portal.SpawnId, generation)' in main
assert 'AddPortalDestinationFilter(catalog,portalScroll,portalFilterRows,generation,portalFilterDraft)' in main
print('PASS 9 static binding checks (not engine execution)')

# Resize lifetime contract; these are source assertions, not native focus events.
assert 'private LineEdit? _portalDestinationSearch;' in s
assert '_portalDestinationSearch=input;' in s
assert 'input.FocusExited+=()=>QueuePendingResize(generation);' in s
focus=main[main.index('private bool SearchHasFocus()'):main.index('private bool Current(long generation)')]
assert '_portalDestinationSearch?.HasFocus()==true' in focus
cleanup=main[main.index('private void ClearWindow()'):main.index('private bool SearchHasFocus()')]
assert '_portalDestinationSearch=null;' in cleanup
assert 'if(SearchHasFocus()){_pendingResizeGeneration=_state.ViewGeneration;return;}' in main
assert 'if(SearchHasFocus()){_pendingResizeGeneration=generation;return;}' in main
assert 'if(!Current(generation)' in main
# NEW same-owner draft retention replaces the historical always-empty rebuild contract.
# Restore must precede TextChanged, while the existing explicit-clear action remains.
assert 'input.Text=""' in s and 'input.Text=portalFilterDraft?.Restore(_state)??"";' in s[s.index('var input='):s.index('input.CustomMinimumSize=')] and s.index('input.Text=portalFilterDraft?.Restore(_state)??"";') < s.index('input.TextChanged+=_=>Refresh()')
print('PASS 9 additional static resize/focus contracts; no engine-event acceptance')
