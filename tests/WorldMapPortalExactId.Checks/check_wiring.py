"""Pure source checks, not execution of the full View."""
def wire(view,drafts,filter,host):
 assert view.count('private void BuildWindow() => BuildWindow(null);')==1
 assert view.count('private void BuildDetail() => BuildDetail(null);')==1
 assert view.count('var refreshDraft=PreserveExplicitLocalDrafts(generation,catalog,1); _state.SetCatalog(catalog); BuildWindow(refreshDraft);')==1
 assert view.count('var sortDraft=PreserveExplicitLocalDrafts(generation,catalog,1);')==1
 assert view.count('_state.RefreshView();BuildWindow(sortDraft);')==1
 assert view.count('var portalFilterDraft=PreserveExplicitLocalDrafts(generation,catalog);')==1
 assert view.count('BuildWindow(portalFilterDraft);')==1 and view.count('BuildDetail(portalFilterDraft);')==1
 assert view.count('AddPortalDestinationFilter(catalog,portalScroll,portalFilterRows,generation,portalFilterDraft);')==1
 assert '_state.RefreshView(); ClearWindow();'in view and '_portalDestinationSearch=null;'in view
 assert 'private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;'in view
 assert 'CreatePortalIntentNotice(column)'in view and '_portalIntentNotice=null;'in view and '_portalIntentRead=null;'in view
 assert 'if(!Current(generation)||!_detail||catalog is null||!ReferenceEquals(catalog,_state.Catalog))return null;'in drafts
 assert 'CurrentExplicitDraftControl(portal)'in drafts and 'WorldMapPortalFilterDraft.Capture(_state,portal!.Text,additionalViewRefreshes)'in drafts
 assert 'GodotObject.IsInstanceValid(input)&&input.IsInsideTree()&&input.IsVisibleInTree()&&IsAncestorOf(input)'in drafts
 assert filter.index('input.Text=portalFilterDraft?.Restore(_state)??"";')<filter.index('input.TextChanged+=')
 assert filter.count('input.TextChanged+=_=>Refresh();Refresh();')==1
 assert 'WorldMapPortalFilter.Matches(catalog,portal,input.Text)'in filter
 assert 'private bool Current(long generation)=>IsOpen&&generation==_state.ViewGeneration;'in host
 assert 'var draft=PreserveExplicitLocalDrafts(generation,catalog,kind is "sort" or "refresh"?1:0);'in host
 assert 'if(kind=="sort")_state.RefreshView();'in host and 'if(kind=="refresh")_state.SetCatalog(catalog!);'in host
 assert '_state.RefreshView();_content?.Retire();_portalDestinationSearch=null;'in host
 assert 'AddPortalDestinationFilter(_state.Catalog!,scroll,rows,_state.ViewGeneration,draft);'in host
 return True
