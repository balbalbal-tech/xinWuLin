namespace Jianxia2.Client.UI;

// Read-only presentation of the active runtime configuration. This is not an
// admission list, route solver, teleport command or alternate world database.
public sealed record WorldMapCatalogMap(uint Id, string Name, uint ResourceMapId = 0, string Availability = "");
public sealed record WorldMapCatalogPortal(string Key, uint SourceMapId, uint SpawnId, string Name,
    double X, double Z, uint TargetMapId, string Provenance = "原版传送点", bool Available = true, string AvailabilityCode = "")
{
    // Display metadata only. False means a retained future link has not been
    // observed in its source map's current roster, never permission to use it.
    public bool AvailabilityKnown { get; init; } = true;
}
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
    private readonly IReadOnlyDictionary<uint, WorldMapCatalogPortal[]> _outgoing;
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
            string.IsNullOrWhiteSpace(x.Key) || string.IsNullOrWhiteSpace(x.Name) || !Finite(x.X, x.Z) || x.Available && !x.AvailabilityKnown) ||
            portalRows.Select(x => x.Key).Distinct(StringComparer.Ordinal).Count() != portalRows.Length)
            throw new ArgumentException("world_map_portals");
        if (npcRows.Any(x => !ids.Contains(x.MapId) || x.SpawnId == 0 || string.IsNullOrWhiteSpace(x.Name) || !Finite(x.X, x.Z)) ||
            npcRows.Select(x => (x.MapId, x.SpawnId)).Distinct().Count() != npcRows.Length ||
            npcRows.Any(x=>x.SourceNpc&&(x.Monster||x.EntityId==0||x.PrototypeId==0||x.SourceRecordSha256 is not{Length:64}||!x.SourceRecordSha256.All(char.IsAsciiHexDigit))))
            throw new ArgumentException("world_map_npcs");
        Revision = revision; Maps = Array.AsReadOnly(mapRows); Portals = Array.AsReadOnly(portalRows); Npcs = Array.AsReadOnly(npcRows);
        _maps = new System.Collections.ObjectModel.ReadOnlyDictionary<uint, WorldMapCatalogMap>(mapRows.ToDictionary(x => x.Id));
        // Catalog rows are immutable; share stable ordering, never query admission.
        _outgoing = new System.Collections.ObjectModel.ReadOnlyDictionary<uint, WorldMapCatalogPortal[]>(
            portalRows.Where(p => p.Available || !p.AvailabilityKnown).OrderBy(p => p.SourceMapId).ThenBy(p => p.SpawnId)
                .ThenBy(p => p.TargetMapId).ThenBy(p => p.Key, StringComparer.Ordinal)
                .GroupBy(p => p.SourceMapId).ToDictionary(g => g.Key, g => g.ToArray()));
    }
    public WorldMapCatalogMap? Find(uint id) => _maps.GetValueOrDefault(id);
    // NEW explicit display sort, never navigation distance or availability.
    // Preserve catalog row identities and stable ordering for equal distances.
    public IReadOnlyList<WorldMapCatalogPortal> PortalsNear(uint mapId,double? x,double? z)
    {
        var rows=Portals.Where(p=>p.SourceMapId==mapId);
        if(x is not double ox||z is not double oz||!double.IsFinite(ox)||!double.IsFinite(oz))return Array.AsReadOnly(rows.ToArray());
        return Array.AsReadOnly(rows.OrderBy(p=>PortalDistance(p,ox,oz)).ToArray());
    }
    // Share the scaled hypotenuse across display ordering and route tie-breaking.
    // Avoid squaring finite deltas into infinity or zero; this is not navigation.
    private static double PortalDistance(WorldMapCatalogPortal p,double x,double z)
    {
        double dx=Math.Abs(p.X-x),dz=Math.Abs(p.Z-z),largest=Math.Max(dx,dz);
        if(!double.IsFinite(largest))return double.PositiveInfinity;
        if(largest==0)return 0;
        double ratio=Math.Min(dx,dz)/largest;
        return largest*Math.Sqrt(1+ratio*ratio);
    }

    // Parse the existing explicit lookup syntax for read-only presentation.
    // Returning a query neither selects an entity nor grants an action.
    public static bool TryGetEntityQuery(string? text, out string entityQuery)
    {
        string query = text?.Trim() ?? "";
        int prefix = query.StartsWith("实体:", StringComparison.Ordinal) || query.StartsWith("实体：", StringComparison.Ordinal) ? 3 :
            query.StartsWith("entity:", StringComparison.OrdinalIgnoreCase) ? 7 : 0;
        entityQuery = prefix == 0 ? "" : query[prefix..].Trim();
        return prefix != 0;
    }
    public IEnumerable<WorldMapCatalogMap> Search(string? text)
    {
        string query = text?.Trim() ?? "";
        // NEW explicit entity lookup only filters the existing map directory.
        // It neither selects a spawn nor grants movement or travel admission.
        if (TryGetEntityQuery(query, out string entityQuery))
        {
            var mapIds = Npcs.Where(x => WorldMapEntityQuery.Matches(x,entityQuery))
                .Select(x => x.MapId).ToHashSet();
            return Maps.Where(x => mapIds.Contains(x.Id));
        }
        // NEW explicit exact map ID syntax; malformed prefixed input stays empty.
        // Never reinterpret a typed ID as an entity, travel capability or name.
        int mapPrefix=query.StartsWith("地图:",StringComparison.Ordinal)||query.StartsWith("地图：",StringComparison.Ordinal)?3:
            query.StartsWith("map:",StringComparison.OrdinalIgnoreCase)?4:0;
        if(mapPrefix!=0)
        {
            string id=query[mapPrefix..].Trim();
            if(id.Length==0||!id.All(char.IsAsciiDigit)||
                !uint.TryParse(id,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out uint exact)||exact==0)
                return Array.Empty<WorldMapCatalogMap>();
            return Maps.Where(x=>x.Id==exact);
        }
        if(query.StartsWith('#'))
            return WorldMapEntityQuery.TryHashId(query,out uint hashId)?Maps.Where(x=>x.Id==hashId):Array.Empty<WorldMapCatalogMap>();
        bool numericMapQuery = query.Length is > 0 and <= 10 && query.All(char.IsAsciiDigit);
        return Maps.Where(x => query.Length == 0 || x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (numericMapQuery && x.Id.ToString(System.Globalization.CultureInfo.InvariantCulture).Contains(query, StringComparison.Ordinal)));
    }
    // NEW read-only directed route preview. Minimize portal hops only, not walk
    // distance, item cost, access requirements, or server admission. Equal-hop
    // routes prefer fewer unverified future links. Keep the
    // catalog's exact route records and never synthesize a travel capability.
    public IReadOnlyList<WorldMapCatalogPortal>? PreviewPortalRoute(uint fromMapId,uint toMapId,
        IReadOnlyCollection<uint>? allowedMaps=null)=>PreviewPortalRoute(fromMapId,toMapId,allowedMaps,null,null);
    public IReadOnlyList<WorldMapCatalogPortal>? PreviewPortalRoute(uint fromMapId,uint toMapId,
        IReadOnlyCollection<uint>? allowedMaps,double? originX,double? originZ)
    {
        bool originValid=originX is double ox&&originZ is double oz&&double.IsFinite(ox)&&double.IsFinite(oz);
        double FirstDistance(WorldMapCatalogPortal p)
        {
            if(!originValid)return 0;
            return PortalDistance(p,originX!.Value,originZ!.Value);
        }
        var allowed=allowedMaps?.ToHashSet();
        bool Allowed(uint id)=>_maps.ContainsKey(id)&&(allowed is null||allowed.Contains(id));
        if(!Allowed(fromMapId)||!Allowed(toMapId))return null;
        if(fromMapId==toMapId)return Array.AsReadOnly(Array.Empty<WorldMapCatalogPortal>());
        // Minimize hops first, then unverified future legs. Stable insertion
        // order preserves deterministic spawn/key tie-breaking for equal costs.
        // Optional current-map coordinates only break remaining ties by first-entry
        // straight-line distance; no navigation, cost or travel authority is inferred.
        // Neither priority changes the current-first-leg admission requirement.
        var best=new Dictionary<uint,(int Hops,int Unknown,double Distance)>{{fromMapId,(0,0,0)}};
        var previous=new Dictionary<uint,WorldMapCatalogPortal>();
        var pending=new PriorityQueue<uint,(int Hops,int Unknown,double Distance,long Order)>();
        long order=0;pending.Enqueue(fromMapId,(0,0,0,order++));
        while(pending.TryDequeue(out uint mapId,out var priority))
        {
            if(!best.TryGetValue(mapId,out var cost)||cost.Hops!=priority.Hops||cost.Unknown!=priority.Unknown||cost.Distance!=priority.Distance)continue;
            if(mapId==toMapId)
            {
                var result=new List<WorldMapCatalogPortal>();
                for(uint id=toMapId;id!=fromMapId;)
                {var step=previous[id];result.Add(step);id=step.SourceMapId;}
                result.Reverse();return result.AsReadOnly();
            }
            if(!_outgoing.TryGetValue(mapId,out var routes))continue;
            foreach(var route in routes)
            {
                // Only observed available current entries can be a first leg.
                if(mapId==fromMapId&&!route.Available)continue;
                if(!Allowed(route.TargetMapId))continue;
                var next=(Hops:cost.Hops+1,Unknown:cost.Unknown+(route.AvailabilityKnown?0:1),Distance:mapId==fromMapId?FirstDistance(route):cost.Distance);
                if(best.TryGetValue(route.TargetMapId,out var prior)&&
                    (prior.Hops<next.Hops||prior.Hops==next.Hops&&(prior.Unknown<next.Unknown||prior.Unknown==next.Unknown&&prior.Distance<=next.Distance)))continue;
                best[route.TargetMapId]=next;previous[route.TargetMapId]=route;
                pending.Enqueue(route.TargetMapId,(next.Hops,next.Unknown,next.Distance,order++));
            }
        }
        return null;
    }
    // NEW text only. The selected-map heading is shown separately by the View.
    // Provenance describes the directory row, not original behavior or access.
    public string DescribePortalRoute(uint fromMapId,uint toMapId,bool portalWalkAllowed,
        IReadOnlyCollection<uint>? allowedMaps=null)=>DescribePortalRoute(fromMapId,toMapId,portalWalkAllowed,allowedMaps,null,null);
    public string DescribePortalRoute(uint fromMapId,uint toMapId,bool portalWalkAllowed,
        IReadOnlyCollection<uint>? allowedMaps,double? originX,double? originZ)
    {
        if(fromMapId==toMapId&&_maps.ContainsKey(fromMapId))return "";
        if(!portalWalkAllowed)return "NEW：当前范围未开放传送入口，未提供跨图路线参考。";
        var preview=PreviewPortalRoute(fromMapId,toMapId,allowedMaps,originX,originZ);
        if(preview is not{Count:>0})return "NEW：当前目录未给出首段已可用的跨图路线；不代表原版没有路线。";
        string MapLabel(uint id)=>$"{_maps[id].Name} [{id}]";
        string Number(double value)=>value.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture);
        static string Origin(WorldMapCatalogPortal p)=>p.Provenance switch
        {
            "NEW-configured-map-guide-network-v1"=>"NEW 导游网络（非原版传送网络还原）",
            "NEW-worlddb-retained-portal-link-v1"=>"保留的来源传送连接",
            _ when string.IsNullOrWhiteSpace(p.Provenance)=>"目录未标明来源",
            _=>"目录标记："+p.Provenance
        };
        // Keep the destination visible for long routes. The ellipsis describes
        // omitted intermediate map labels, not a direct traversable connection.
        IEnumerable<string> destinations=preview.Count<=8
            ? preview.Select(p=>MapLabel(p.TargetMapId))
            : preview.Take(4).Select(p=>MapLabel(p.TargetMapId))
                .Concat(new[]{$"…（省略{preview.Count-8}个中间地图）"})
                .Concat(preview.TakeLast(4).Select(p=>MapLabel(p.TargetMapId)));
        var labels=new[]{MapLabel(fromMapId)}.Concat(destinations);
        var first=preview[0];
        // NEW same-map display measurement only, never total-route length or arrival.
        // The live tooltip caller supplies current coordinates on every lookup.
        string entryDistance="";
        if(originX is double dx&&originZ is double dz&&double.IsFinite(dx)&&double.IsFinite(dz))
        {
            double distance=PortalDistance(first,dx,dz);
            if(double.IsFinite(distance))
            {
                string format=distance>0&&distance<0.1||distance>=1e9?"0.###E+0":"0.0";
                entryDistance=$"\n距首段入口直线约 {distance.ToString(format,System.Globalization.CultureInfo.InvariantCulture)} 坐标单位（不是步行距离，也不是到达证明）。";
            }
        }
        int guideCount=preview.Count(p=>p.Provenance=="NEW-configured-map-guide-network-v1");
        int unverifiedCount=preview.Count(p=>!p.AvailabilityKnown);
        return $"NEW 传送路线参考（{preview.Count}段）：{string.Join(" → ",labels)}"+
            $"\n首段入口：{first.Name} [出生点 {first.SpawnId}] · X {Number(first.X)} / Z {Number(first.Z)}"+
            $"\n首段入口来源：{Origin(first)}"+entryDistance+
            (unverifiedCount>0?$"\n后续 {unverifiedCount} 段尚未在来源地图验证，可能无法通行；仅作路线规划。":"")+
            (guideCount>0?$"\n本路线含 {guideCount}/{preview.Count} 段 NEW 导游连接，不代表原版路线算法。":"")+
            "\n优先选择传送连接段数最少的路线；同段数优先未验证连接更少的路线。"+
            (originX is double ox&&originZ is double oz&&double.IsFinite(ox)&&double.IsFinite(oz)
                ? "其余相同时优先当前坐标直线更近的首段入口；直线距离不表示可达路线。":"")+
            "未计算步行距离或费用，也未核验其他前置条件。逐段到达入口后仍由服务器校验。";
    }
    public WorldMapCatalogPortal? ResolvePortal(WorldMapPortalSelection selection, uint currentMapId, long ownerEpoch)
        => selection.OwnerEpoch == ownerEpoch && selection.SourceMapId == currentMapId
            ? Portals.FirstOrDefault(x => x.SourceMapId == currentMapId && x.SpawnId == selection.SpawnId && x.Key == selection.Key && x.Available) : null;
}

// Pure lifetime state: old buttons, queued clicks and previous catalog snapshots
// cannot become commands after close, replacement, reconnect or map transition.
public sealed class WorldMapWindowState
{
    // NEW window-local map IDs only; never stores rows, permissions or view snapshots.
    private readonly List<uint> _browseHistory=new();
    private int _browseIndex=-1;
    public uint? BrowseHistoryTarget(int step)
    {
        int index=_browseIndex+step;
        return IsOpen&&step is -1 or 1&&index>=0&&index<_browseHistory.Count?_browseHistory[index]:null;
    }
    public void ResetBrowseHistory()
    {
        _browseHistory.Clear();_browseIndex=-1;
        if(IsOpen&&Catalog?.Find(SelectedMapId) is not null)Select(SelectedMapId);
    }
    public bool MoveBrowseHistory(int step)
    {
        if(BrowseHistoryTarget(step) is not uint id||Catalog?.Find(id) is null)return false;
        _browseIndex+=step;SelectedMapId=id;ViewGeneration++;return true;
    }
    private void RecordBrowseSelection(uint id)
    {
        if(_browseIndex+1<_browseHistory.Count)_browseHistory.RemoveRange(_browseIndex+1,_browseHistory.Count-_browseIndex-1);
        if(_browseIndex>=0&&_browseHistory[_browseIndex]==id)return;
        _browseHistory.Add(id);
        if(_browseHistory.Count>32)_browseHistory.RemoveAt(0);
        _browseIndex=_browseHistory.Count-1;
    }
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
        ResetBrowseHistory();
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
        _browseHistory.Clear();_browseIndex=-1;IsOpen = true;return Select(CurrentMapId);
    }
    public void Close() { IsOpen = false; ViewGeneration++;_browseHistory.Clear();_browseIndex=-1; }
    public void RefreshView() { ViewGeneration++; }
    public bool Select(uint mapId)
    {
        if (!IsOpen || Catalog?.Find(mapId) is null) return false;
        SelectedMapId = mapId; ViewGeneration++;RecordBrowseSelection(mapId);return true;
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

// NEW read-only explicit prototype lookup. Never substitutes a template ID for
// a live entity/spawn identity or grants an action capability.
public static class WorldMapEntityQuery
{
    // NEW read-only exact spawn/map alias recovered from the historical candidate.
    // Keep its strict ASCII/length rules; malformed explicit input never broadens.
    internal static bool TryHashId(string query,out uint id)
    {
        id=0;
        var digits=query.AsSpan(1);
        return digits.Length is >0 and <=10&&digits.IndexOfAnyExceptInRange('0','9')<0&&
            uint.TryParse(digits,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out id)&&id!=0;
    }
    public static bool Matches(WorldMapCatalogNpc row,string query)
    {
        if(query.StartsWith('#'))return TryHashId(query,out uint spawnId)&&row.SpawnId==spawnId;
        int prefix=query.StartsWith("原型:",StringComparison.Ordinal)||query.StartsWith("原型：",StringComparison.Ordinal)?3:
            query.StartsWith("prototype:",StringComparison.OrdinalIgnoreCase)?10:0;
        if(prefix!=0)
        {
            string id=query[prefix..].Trim();
            return id.Length>0&&id.All(char.IsAsciiDigit)&&
                uint.TryParse(id,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out uint prototype)&&
                prototype!=0&&row.PrototypeId==prototype;
        }
        return query.Length==0||row.Name.Contains(query,StringComparison.OrdinalIgnoreCase)||
            (query.All(char.IsAsciiDigit)&&row.SpawnId.ToString(System.Globalization.CultureInfo.InvariantCulture).Contains(query,StringComparison.Ordinal));
    }
}
