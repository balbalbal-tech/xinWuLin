using System.Security.Cryptography;
using System.Text.Json;
namespace XinWuLin.NewWorldCombat.Health;

// NEW server->client view only. Never use these serializable rows as quest kill authority.
public sealed record HealthRow(uint EntityId,long Generation,long LifeId,long TargetRevision,int Hp,int MaxHp);
public sealed record HealthPage(int Version,string CombatInstanceId,long MapEpoch,long CombatRevision,string RegistrySha256,string SnapshotSha256,int Page,int Pages,HealthRow[] Rows);
public static class HealthReplication
{
    internal static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
    public const int PopulationCount=210,RowsPerPage=32,MaximumPages=7;
    public static HealthPage[] Build(string combat,long epoch,long revision,string registry,IReadOnlyCollection<HealthRow> rows)
    {
        if(!Hex(combat,32)||epoch<1||revision<0||!Hex(registry,64)||rows.Count!=PopulationCount)throw new InvalidDataException("health_snapshot_scope");
        var ordered=rows.OrderBy(r=>r.EntityId).ToArray();if(ordered.Select(r=>r.EntityId).Distinct().Count()!=PopulationCount||ordered.Any(r=>!Valid(r)))throw new InvalidDataException("health_snapshot_rows");
        string hash=HealthReplication.Hash(ordered);return Enumerable.Range(0,MaximumPages).Select(p=>new HealthPage(1,combat,epoch,revision,registry,hash,p,MaximumPages,ordered.Skip(p*RowsPerPage).Take(RowsPerPage).ToArray())).ToArray();
    }
    internal static bool Valid(HealthRow? r)=>r is not null&&r.EntityId>0&&r.Generation>0&&r.LifeId>0&&r.TargetRevision>0&&r.Hp>=0&&r.Hp<=r.MaxHp&&r.MaxHp==100;
    internal static bool Hex(string? x,int size)=>x is not null&&x.Length==size&&x.All(char.IsAsciiHexDigit);
}
public sealed class HealthAssembler
{
    private readonly HashSet<uint> ids;private readonly string combat,registry;private readonly long epoch;
    private List<HealthRow>? pending;private string pendingHash="";private long pendingRevision;private int nextPage;
    public long PublishedRevision{get;private set;}=-1;
    public IReadOnlyList<HealthRow> Published{get;private set;}=Array.Empty<HealthRow>();
    public HealthAssembler(IEnumerable<uint> entityIds,string combatInstanceId,long mapEpoch,string registrySha256)
    {
        ids=entityIds.ToHashSet();if(ids.Count!=HealthReplication.PopulationCount||!HealthReplication.Hex(combatInstanceId,32)||mapEpoch<1||!HealthReplication.Hex(registrySha256,64))throw new ArgumentException("health_receiver_scope");
        combat=combatInstanceId;epoch=mapEpoch;registry=registrySha256;
    }
    public bool Accept(HealthPage p)
    {
        try
        {
            if(p.Version!=1||p.CombatInstanceId!=combat||p.MapEpoch!=epoch||p.RegistrySha256!=registry||p.CombatRevision<=PublishedRevision||!HealthReplication.Hex(p.SnapshotSha256,64)||p.Pages!=HealthReplication.MaximumPages||p.Page is <0 or >=HealthReplication.MaximumPages||p.Rows is null||p.Rows.Length!=(p.Page==6?18:32)||p.Rows.Any(r=>!HealthReplication.Valid(r)||!ids.Contains(r.EntityId)))throw new InvalidDataException("health_page_shape_or_scope");
            if(pending is null){if(p.Page!=0)throw new InvalidDataException("health_first_page");pending=new(210);pendingHash=p.SnapshotSha256;pendingRevision=p.CombatRevision;nextPage=0;}
            if(p.Page!=nextPage||p.SnapshotSha256!=pendingHash||p.CombatRevision!=pendingRevision)throw new InvalidDataException("health_page_correlation");
            foreach(var row in p.Rows){if(pending.Count>0&&row.EntityId<=pending[^1].EntityId)throw new InvalidDataException("health_row_order_duplicate");pending.Add(row);}
            nextPage++;if(nextPage<7)return false;
            if(pending.Count!=210||HealthReplication.Hash(pending.ToArray())!=pendingHash)throw new InvalidDataException("health_snapshot_hash");
            var completed=Array.AsReadOnly(pending.ToArray());Published=completed;PublishedRevision=pendingRevision;pending=null;return true;
        }
        catch{pending=null;pendingHash="";pendingRevision=0;nextPage=0;throw;}
    }
    public void CancelPending(){pending=null;pendingHash="";pendingRevision=0;nextPage=0;}
}
