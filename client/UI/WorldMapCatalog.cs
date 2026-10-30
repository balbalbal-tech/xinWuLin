namespace Jianxia2.Client.UI;

// Read-only presentation of the active runtime configuration. This is not an
// admission list, route solver, teleport command or alternate world database.
public sealed record WorldMapCatalogMap(uint Id, string Name, uint ResourceMapId = 0, string Availability = "");
public sealed record WorldMapCatalogPortal(string Key, uint SourceMapId, uint SpawnId, string Name,
    double X, double Z, uint TargetMapId, string Provenance = "原版传送点", bool Available = true, string AvailabilityCode = "");
public sealed record WorldMapCatalogNpc(uint MapId, uint SpawnId, string Name, double X, double Z,
    bool Monster = false, string Presentation = "", bool SourceNpc = false, uint EntityId = 0, uint PrototypeId = 0, string SourceRecordSha256 = "");
// Local view intent only, never a wire capability or caller-selected destination.
public sealed record WorldMapNpcWalkSelection(WorldMapCatalog Catalog,WorldMapCatalogNpc Npc,long OwnerEpoch,long ViewGeneration);
public sealed record WorldMapPortalSelection(string Key, uint SourceMapId, uint SpawnId, long OwnerEpoch);
public sealed record WorldMapRegion(uint MapId, double X, double Y, double Width, double Height);

public sealed class WorldMapCatalog
{
    public string Revision { get; }
    public IReadOnlyList<WorldMapCatalogMap> Maps { get; }
    public IReadOnlyList<WorldMapCatalogPortal> Portals { get; }
    public IReadOnlyList<WorldMapCatalogNpc> Npcs { get; }
    private readonly IReadOnlyDictionary<uint, WorldMapCatalogMap> _maps;
    public WorldMapCatalog(string revision, IEnumerable<WorldMapCatalogMap> maps,
        IEnumerable<WorldMapCatalogPortal> portals, IEnumerable<WorldMapCatalogNpc> npcs)
    {
        if (string.IsNullOrWhiteSpace(revision)) throw new ArgumentException("world_map_revision");
        var mapRows = maps.OrderBy(x => x.Id).ToArray();
        var portalRows = portals.OrderBy(x => x.SourceMapId).ThenBy(x => x.SpawnId).ToArray();
        var npcRows = npcs.OrderBy(x => x.MapId).ThenBy(x => x.Monster).ThenBy(x => x.SpawnId).ToArray();
        if (mapRows.Length == 0 || mapRows.Length > 4096 || mapRows.Any(x => x.Id == 0 || string.IsNullOrWhiteSpace(x.Name)) ||
            mapRows.Select(x => x.Id).Distinct().Count() != mapRows.Length) throw new ArgumentException("world_map_maps");
        var ids = mapRows.Select(x => x.Id).ToHashSet();
        static bool Finite(double x, double z) => double.IsFinite(x) && double.IsFinite(z);
        if (portalRows.Any(x => !ids.Contains(x.SourceMapId) || !ids.Contains(x.TargetMapId) || x.SpawnId == 0 ||
            string.IsNullOrWhiteSpace(x.Key) || string.IsNullOrWhiteSpace(x.Name) || !Finite(x.X, x.Z)) ||
            portalRows.Select(x => x.Key).Distinct(StringComparer.Ordinal).Count() != portalRows.Length)
            throw new ArgumentException("world_map_portals");
        if (npcRows.Any(x => !ids.Contains(x.MapId) || x.SpawnId == 0 || string.IsNullOrWhiteSpace(x.Name) || !Finite(x.X, x.Z)) ||
            npcRows.Select(x => (x.MapId, x.SpawnId)).Distinct().Count() != npcRows.Length ||
            npcRows.Any(x=>x.SourceNpc&&(x.Monster||x.EntityId==0||x.PrototypeId==0||x.SourceRecordSha256 is not{Length:64}||!x.SourceRecordSha256.All(char.IsAsciiHexDigit))))
            throw new ArgumentException("world_map_npcs");
        Revision = revision; Maps = Array.AsReadOnly(mapRows); Portals = Array.AsReadOnly(portalRows); Npcs = Array.AsReadOnly(npcRows);
        _maps = new System.Collections.ObjectModel.ReadOnlyDictionary<uint, WorldMapCatalogMap>(mapRows.ToDictionary(x => x.Id));
    }
    public WorldMapCatalogMap? Find(uint id) => _maps.GetValueOrDefault(id);
    public IEnumerable<WorldMapCatalogMap> Search(string? text)
    {
        string query = text?.Trim() ?? "";
        return Maps.Where(x => query.Length == 0 || x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            x.Id.ToString(System.Globalization.CultureInfo.InvariantCulture).Contains(query, StringComparison.Ordinal));
    }
    public WorldMapCatalogPortal? ResolvePortal(WorldMapPortalSelection selection, uint currentMapId, long ownerEpoch)
        => selection.OwnerEpoch == ownerEpoch && selection.SourceMapId == currentMapId
            ? Portals.FirstOrDefault(x => x.SourceMapId == currentMapId && x.SpawnId == selection.SpawnId && x.Key == selection.Key && x.Available) : null;
}

// Pure lifetime state: old buttons, queued clicks and previous catalog snapshots
// cannot become commands after close, replacement, reconnect or map transition.
public sealed class WorldMapWindowState
{
    public WorldMapCatalog? Catalog { get; private set; }
    public bool IsOpen { get; private set; }
    public long ViewGeneration { get; private set; }
    public uint CurrentMapId { get; private set; }
    public uint SelectedMapId { get; private set; }
    public long OwnerEpoch { get; private set; }
    public double? X { get; private set; }
    public double? Z { get; private set; }
    public void SetCatalog(WorldMapCatalog catalog)
    {
        Catalog = catalog; ViewGeneration++;
        // A replacement directory cannot keep an open window for a removed current map.
        // Retire queued callbacks before selecting any read-only fallback entry.
        if (IsOpen && catalog.Find(CurrentMapId) is null) Close();
        if (catalog.Find(SelectedMapId) is null) SelectedMapId = catalog.Find(CurrentMapId) is null ? catalog.Maps[0].Id : CurrentMapId;
    }
    public void SetLocation(uint mapId, double x, double z, long ownerEpoch)
    {
        bool changed = mapId != CurrentMapId || ownerEpoch != OwnerEpoch;
        CurrentMapId = mapId; OwnerEpoch = ownerEpoch;
        X = double.IsFinite(x) ? x : null; Z = double.IsFinite(z) ? z : null;
        if (changed) { Close(); SelectedMapId = mapId; }
    }
    public bool Open()
    {
        if (Catalog?.Find(CurrentMapId) is null) return false;
        IsOpen = true; ViewGeneration++; SelectedMapId = CurrentMapId; return true;
    }
    public void Close() { IsOpen = false; ViewGeneration++; }
    public void RefreshView() { ViewGeneration++; }
    public bool Select(uint mapId)
    {
        if (!IsOpen || Catalog?.Find(mapId) is null) return false;
        SelectedMapId = mapId; ViewGeneration++; return true;
    }
    public WorldMapNpcWalkSelection? RequestNpc(WorldMapCatalogNpc row,long viewGeneration)
    {
        if(!IsOpen||viewGeneration!=ViewGeneration||Catalog is null||SelectedMapId!=CurrentMapId||
            row.MapId!=CurrentMapId||!row.SourceNpc||row.Monster||!Catalog.Npcs.Any(x=>ReferenceEquals(x,row)))return null;
        return new(Catalog,row,OwnerEpoch,ViewGeneration);
    }
    public bool CurrentNpcRequest(WorldMapNpcWalkSelection request)=>IsOpen&&request.ViewGeneration==ViewGeneration&&
        request.OwnerEpoch==OwnerEpoch&&ReferenceEquals(request.Catalog,Catalog)&&
        RequestNpc(request.Npc,request.ViewGeneration) is not null;
    public WorldMapPortalSelection? RequestPortal(string key, uint sourceMapId, uint spawnId, long viewGeneration)
    {
        if (!IsOpen || viewGeneration != ViewGeneration || sourceMapId != SelectedMapId) return null;
        var request = new WorldMapPortalSelection(key, sourceMapId, spawnId, OwnerEpoch);
        return Catalog?.ResolvePortal(request, CurrentMapId, OwnerEpoch) is null ? null : request;
    }
}
