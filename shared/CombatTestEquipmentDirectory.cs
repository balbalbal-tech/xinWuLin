using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Read-only NEW capability discovery. Membership is not permission to mutate an item.
public sealed record CombatTestEquipmentDirectoryRequest([property:JsonRequired]int Page,[property:JsonRequired]string DirectorySha256,[property:JsonRequired]string MenuToken);
public sealed record CombatTestEquipmentDirectoryEntry(int Genre,int Detail,int Particular,string Name,int RequiredLevel,int Weight,int PhysicalMin,int PhysicalMax,int MagicMin,int MagicMax,string Presentation,bool InDefaultGrantPlan);
public sealed record CombatTestEquipmentDirectoryPage(string DirectorySha256,string PlanSha256,int Page,int PageSize,int PageCount,int TotalDefinitions,IReadOnlyList<CombatTestEquipmentDirectoryEntry> Entries);
public static class CombatTestEquipmentDirectoryContract
{
    public const int MaximumPageSize=32,MaximumDefinitions=4096,MaximumPageBytes=16384;
    private static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static bool ValidRequest(CombatTestEquipmentDirectoryRequest? q)=>q is not null&&q.Page is >=0 and <MaximumDefinitions&&Hex(q.MenuToken,32)&&(Hex(q.DirectorySha256,64)||q.Page==0&&q.DirectorySha256=="");
    public static bool ValidPage(CombatTestEquipmentDirectoryPage? p)
    {
        if(p is null||!Hex(p.DirectorySha256,64)||!Hex(p.PlanSha256,64)||p.TotalDefinitions is <1 or >MaximumDefinitions||p.PageSize is <1 or >MaximumPageSize||p.PageCount!=(p.TotalDefinitions+p.PageSize-1)/p.PageSize||p.Page<0||p.Page>=p.PageCount||p.Entries is null||p.Entries.Count!=Math.Min(p.PageSize,p.TotalDefinitions-p.Page*p.PageSize))return false;
        var keys=new HashSet<(int,int,int)>();(int,int,int)? previous=null;
        foreach(var e in p.Entries)
        {
            if(e is null||e.Genre!=0||e.Detail is <0 or >14||e.Particular<0||e.Name is not{Length:>0 and <=256}||e.Name.Any(char.IsControl)||e.RequiredLevel is <1 or >1000||e.Weight is <0 or >100000||e.PhysicalMin<0||e.PhysicalMax<e.PhysicalMin||e.PhysicalMax>1000000||e.MagicMin<0||e.MagicMax<e.MagicMin||e.MagicMax>1000000||e.Presentation is not("registered-binding" or "new-type-fallback" or "unproven")||e.InDefaultGrantPlan&&e.Presentation=="unproven")return false;
            var key=(e.Genre,e.Detail,e.Particular);if(!keys.Add(key)||previous is{} old&&old.CompareTo(key)>=0)return false;previous=key;
        }
        return true;
    }
    public static bool Matches(CombatTestEquipmentDirectoryRequest q,CombatTestEquipmentDirectoryPage p)=>ValidRequest(q)&&ValidPage(p)&&q.Page==p.Page&&(q.DirectorySha256==""||q.DirectorySha256==p.DirectorySha256);
}
