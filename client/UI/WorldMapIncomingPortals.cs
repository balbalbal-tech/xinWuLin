using System.Globalization;
namespace Jianxia2.Client.UI;

// NEW bounded read-only reverse lookup, not a path or admission algorithm.
public static class WorldMapIncomingPortals
{
    public const int PreviewLimit=4;
    public static string Describe(WorldMapCatalog catalog,uint selectedMapId,bool portalWalkAllowed,IReadOnlyCollection<uint>? allowedMaps=null)
    {
        if(catalog.Find(selectedMapId) is null||!portalWalkAllowed||allowedMaps is not null&&!allowedMaps.Contains(selectedMapId))return "";
        var rows=catalog.Portals.Where(p=>p.TargetMapId==selectedMapId&&p.SourceMapId!=selectedMapId&&
            (allowedMaps is null||allowedMaps.Contains(p.SourceMapId)))
            .OrderBy(p=>p.SourceMapId).ThenBy(p=>p.SpawnId).ThenBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        if(rows.Length==0)return "NEW：当前范围的目录未收录进入此图的跨图入口；不代表原版没有入口。";
        string Number(double value)=>value.ToString("0.0",CultureInfo.InvariantCulture);
        string Origin(WorldMapCatalogPortal p)=>p.Provenance switch
        {
            "NEW-configured-map-guide-network-v1"=>"NEW 导游连接",
            "NEW-worlddb-retained-portal-link-v1"=>"保留的来源连接",
            _=>"目录来源："+(string.IsNullOrWhiteSpace(p.Provenance)?"未标明":p.Provenance)
        };
        string Status(WorldMapCatalogPortal p)=>!p.AvailabilityKnown?"来源图待核验":p.Available?"目录记录可用，仍需复核":
            "目录记录不可用"+(string.IsNullOrWhiteSpace(p.AvailabilityCode)?"":"（"+p.AvailabilityCode+"）");
        var lines=rows.Take(PreviewLimit).Select(p=>$"• {catalog.Find(p.SourceMapId)!.Name} [{p.SourceMapId}]：{p.Name} [出生点 {p.SpawnId}] · X {Number(p.X)} / Z {Number(p.Z)} · {Origin(p)} · {Status(p)}");
        return $"NEW 进入此图的目录入口（{rows.Length} 条）：\n"+string.Join("\n",lines)+
            (rows.Length>PreviewLimit?$"\n另有 {rows.Length-PreviewLimit} 条；此处按来源地图/出生点顺序展示前 {PreviewLimit} 条，不是推荐排序。":"")+
            "\n只读来源参考，不是从当前位置出发的路线。需先到来源地图；接近入口后仍须服务器验证，不能远程传送。";
    }

    // NEW paged reference. Describe keeps its original four-row preview contract.
    public static WorldMapIncomingPortalPage ReadPage(WorldMapCatalog catalog,uint selectedMapId,
        bool portalWalkAllowed,IReadOnlyCollection<uint>? allowedMaps=null,int pageIndex=0)
    {
        if(catalog.Find(selectedMapId) is null||!portalWalkAllowed||
            allowedMaps is not null&&!allowedMaps.Contains(selectedMapId))
            return new(0,0,0,Array.Empty<WorldMapCatalogPortal>(),"");
        var rows=catalog.Portals.Where(p=>p.TargetMapId==selectedMapId&&p.SourceMapId!=selectedMapId&&
                (allowedMaps is null||allowedMaps.Contains(p.SourceMapId)))
            .OrderBy(p=>p.SourceMapId).ThenBy(p=>p.SpawnId).ThenBy(p=>p.Key,StringComparer.Ordinal).ToArray();
        int pages=Math.Max(1,(rows.Length+PreviewLimit-1)/PreviewLimit);
        int page=Math.Clamp(pageIndex,0,pages-1);
        var entries=rows.Skip(page*PreviewLimit).Take(PreviewLimit).ToArray();
        if(rows.Length<=PreviewLimit)
            return new(page,pages,rows.Length,Array.AsReadOnly(entries),
                Describe(catalog,selectedMapId,portalWalkAllowed,allowedMaps));
        string Number(double value)=>value.ToString("0.0",CultureInfo.InvariantCulture);
        string Origin(WorldMapCatalogPortal p)=>p.Provenance switch
        {
            "NEW-configured-map-guide-network-v1"=>"NEW 导游连接",
            "NEW-worlddb-retained-portal-link-v1"=>"保留的来源连接",
            _=>"目录来源："+(string.IsNullOrWhiteSpace(p.Provenance)?"未标明":p.Provenance)
        };
        string Status(WorldMapCatalogPortal p)=>!p.AvailabilityKnown?"来源图待核验":p.Available?"目录记录可用，仍需复核":
            "目录记录不可用"+(string.IsNullOrWhiteSpace(p.AvailabilityCode)?"":"（"+p.AvailabilityCode+"）");
        var lines=entries.Select(p=>$"• {catalog.Find(p.SourceMapId)!.Name} [{p.SourceMapId}]：{p.Name} [出生点 {p.SpawnId}] · X {Number(p.X)} / Z {Number(p.Z)} · {Origin(p)} · {Status(p)}");
        string text=$"NEW 进入此图的目录入口（第 {page+1}/{pages} 页，本页 {entries.Length}/{rows.Length} 条）：\n"+
            string.Join("\n",lines)+"\n按来源地图/出生点顺序分页，不是推荐排序。"+
            "\n只读来源参考，不是从当前位置出发的路线。需先到来源地图；接近入口后仍须服务器验证，不能远程传送。";
        return new(page,pages,rows.Length,Array.AsReadOnly(entries),text);
    }
}

public sealed record WorldMapIncomingPortalPage(int PageIndex,int PageCount,int Total,
    IReadOnlyList<WorldMapCatalogPortal> Entries,string Text);
