using System;
using System.Collections.Generic;

// Controlled call graph: actual Select/SelectDetail and Refresh callback bodies below.
// Catalog, state, rendering, scope, and bookmark dependencies are explicit doubles.
sealed class WorldMapCatalog { public HashSet<uint> Maps = new(){25,168}; public object? Find(uint id)=>Maps.Contains(id)?this:null; }
enum WorldMapEntityKind { All }
sealed class State {
    public WorldMapCatalog? Catalog=new(); public uint SelectedMapId=25,CurrentMapId=25;
    public long OwnerEpoch=7,ViewGeneration=1; public bool Reject;
    public bool Select(uint id){if(Reject)return false;SelectedMapId=id;return true;}
    public void SetCatalog(WorldMapCatalog catalog){Catalog=catalog;ViewGeneration++;}
}
abstract class Probe {
    protected readonly State _state=new();
    protected (WorldMapCatalog Catalog,uint Origin,uint Destination,uint CurrentMap,long Epoch)? _portalDetailOrigin;
    protected (uint Map,long Epoch,double X,double Z)? _portalNearOrigin;
    protected bool _detail; protected int _npcPage,_localZoomStep; protected string _npcQuery="";
    protected WorldMapEntityKind _npcKind; protected object? _currentMapContext;
    public bool Restricted; public int Builds; public void Seed()=>_portalNearOrigin=(25,7,10,20);
    protected bool ExperimentalMapAllowed(uint id)=>!Restricted;
    protected void CaptureCurrentMapContext(){}
    protected void ResetNpcMarkerLayer(){}
    protected void BuildWindow(object? draft=null){Builds++;}
    protected bool Current(long generation)=>generation==_state.ViewGeneration;
    protected object? PreserveExplicitLocalDrafts(long generation,WorldMapCatalog? catalog,int n)=>null;
    public bool HasSort=>_portalNearOrigin.HasValue;
    public void RejectSelection()=>_state.Reject=true;
    public abstract void Choose(uint id);
    public abstract void Refresh();
}

sealed class Before:Probe {
    public override void Choose(uint id)=>Select(id);
    public override void Refresh(){ var catalog=_state.Catalog!; long generation=_state.ViewGeneration; if (!Current(generation)) return; _currentMapContext=null; var refreshDraft=PreserveExplicitLocalDrafts(generation,catalog,1); _state.SetCatalog(catalog); BuildWindow(refreshDraft); }
    private void Select(uint id) => SelectDetail(id, null);
    private void SelectDetail(uint id, string? detailQuery,uint? portalOrigin=null)
    {
        if(!ExperimentalMapAllowed(id)||_state.Catalog?.Find(id) is null)return;
        uint previousMap=_state.SelectedMapId;
        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();
        if (!_state.Select(id)) return;
        _portalDetailOrigin=portalOrigin is uint source&&source==previousMap&&source!=id&&
            _state.Catalog is{} sourceCatalog&&sourceCatalog.Find(source) is not null&&ExperimentalMapAllowed(source)
            ?(sourceCatalog,source,id,_state.CurrentMapId,_state.OwnerEpoch):null;
        ResetNpcMarkerLayer();
        _detail = true; _npcPage = 0; _localZoomStep = 0; _npcQuery = detailQuery ?? ""; _npcKind = WorldMapEntityKind.All; BuildWindow();
    }
}

sealed class After:Probe {
    public override void Choose(uint id)=>Select(id);
    public override void Refresh(){ var catalog=_state.Catalog!; long generation=_state.ViewGeneration; if (!Current(generation)) return; _currentMapContext=null; var refreshDraft=PreserveExplicitLocalDrafts(generation,catalog,1); _state.SetCatalog(catalog); BuildWindow(refreshDraft); }
    private void Select(uint id) => SelectDetail(id, null);
    private void SelectDetail(uint id, string? detailQuery,uint? portalOrigin=null)
    {
        if(!ExperimentalMapAllowed(id)||_state.Catalog?.Find(id) is null)return;
        uint previousMap=_state.SelectedMapId;
        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();
        if (!_state.Select(id)) return;
        _portalDetailOrigin=portalOrigin is uint source&&source==previousMap&&source!=id&&
            _state.Catalog is{} sourceCatalog&&sourceCatalog.Find(source) is not null&&ExperimentalMapAllowed(source)
            ?(sourceCatalog,source,id,_state.CurrentMapId,_state.OwnerEpoch):null;
        // Ordinary selection starts a new detail view, not a stale distance-sort snapshot.
        _portalNearOrigin=null;
        ResetNpcMarkerLayer();
        _detail = true; _npcPage = 0; _localZoomStep = 0; _npcQuery = detailQuery ?? ""; _npcKind = WorldMapEntityKind.All; BuildWindow();
    }
}

static class Program {
    static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);}
    static void Main(){
        var old=new Before(); old.Seed();old.Choose(168);old.Choose(25);
        Check(old.HasSort,"baseline reproduces stale sorting after browse/return");
        var fixedView=new After();fixedView.Seed();fixedView.Choose(168);
        Check(!fixedView.HasSort,"successful destination selection retires old sort");
        fixedView.Choose(25);Check(!fixedView.HasSort,"return does not revive old sort");
        var blocked=new After();blocked.Seed();blocked.Restricted=true;blocked.Choose(168);
        Check(blocked.HasSort&&blocked.Builds==0,"restricted selection preserves live sort");
        var missing=new After();missing.Seed();missing.Choose(999);
        Check(missing.HasSort&&missing.Builds==0,"missing destination preserves live sort");
        var rejected=new After();rejected.Seed();rejected.RejectSelection();rejected.Choose(168);
        Check(rejected.HasSort&&rejected.Builds==0,"state-rejected selection preserves live sort");
        var refresh=new After();refresh.Seed();refresh.Refresh();
        Check(refresh.HasSort&&refresh.Builds==1,"actual Refresh callback preserves sort with rendering double");
    }
}
