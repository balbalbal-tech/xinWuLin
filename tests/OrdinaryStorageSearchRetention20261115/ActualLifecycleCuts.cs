using System;using Jianxia2.Shared;
// Exact lifecycle method cuts; UI object operations are disclosed outer doubles.
internal sealed partial class LifecycleProbe {
    private void ObserveStorageSearchOwner(OrdinaryStorageState? state)
    {
        if(state is not {CharacterId:>0,Generation:>0})return;
        var owner=(state.CharacterId,state.Generation);
        if(_storageSearchOwner is {} prior&&prior!=owner)ResetStorageSearch();
        _storageSearchOwner=owner;
    }
    private void ResetStorageSearch()
    {
        _storageSearchOwner=null;_storageSearchIndex=0;_storageSearchResetting=true;
        try{if(_storageSearchInput is{} input&&GodotObject.IsInstanceValid(input)&&!input.IsQueuedForDeletion())input.Text="";}
        finally{_storageSearchResetting=false;}
    }

internal void Refresh(OrdinaryStorageState? state,bool busy,bool fresh){
        ObserveStorageSearchOwner(state);
        if(!ReferenceEquals(_storageUiState,state)||busy||!fresh)_storageSearchIndex=0;
        bool rebind=!ReferenceEquals(_storageUiState,state)||_storageRenderedPage!=_storageBagPage;
        if(rebind){_storageRenderEpoch++;_storageRenderedPage=_storageBagPage;}
        if(rebind||busy||!fresh)ClearStorageSelection();
_storageUiState=state;}
}
