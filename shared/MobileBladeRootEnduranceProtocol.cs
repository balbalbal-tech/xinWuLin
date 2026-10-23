namespace Jianxia2.Shared;

// Current source-health domain reads the pinned GS descriptor; historical
// single-root and Field29 contracts are separate and never imply a multiplier.
public sealed record MobileBladeTargetHealthPolicy(string Id,int Version,int BaseHp,int Multiplier,int MaxHp);
public static class MobileBladeRootEnduranceContract
{
    public const string RuntimeMode="gs-mobile-root-source-health-25-8-v2";
    public const string PolicyId="gs-root-source-health-v2";
    public const int ActionCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion;
    public const uint TargetUid=28732;
    public static readonly MobileBladeTargetHealthPolicy StandardHealth=new("NEW-single28732-test144-v1",1,144,1,144);
    public static readonly MobileBladeTargetHealthPolicy TargetHealth=SourceTargetHealth.Policy;
    public static bool IsTargetHealthValid(MobileBladeTargetHealthPolicy? value)=>value==TargetHealth;
    public static bool IsKnownHealthPolicy(MobileBladeTargetHealthPolicy? value)=>value==StandardHealth||value==TargetHealth||value==RegisteredSkillTargets.Health;
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>MobileBladeRootCombatContract.IsCatalogShapeValid(values);
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&
        w.CastSerial>0&&w.CastInstance>0&&MobileBladeRootCombatContract.HasImpactOrdinalAndSkip(w)&&
        w.TargetCreationGeneration>0&&IsTargetHealthValid(w.TargetHealth)&&w.MaximumHp==TargetHealth.MaxHp&&
        w.HpBefore>0&&w.HpBefore<=TargetHealth.MaxHp&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
}

// Derived GS scalar plus complete provenance. Display IDs are the existing
// explicit adapter, not a recovered GS/worlddb foreign key. Host validates the
// real complete table again before a source-health creature can be allocated.
public sealed record SourceTargetHealthDescriptor(string SourceRevision,string SourcePath,string SourceSha256,int SourceBytes,
    string TemplateKey,int PhysicalLine,string RowSha256,int Column,string Header,string Value,uint DisplayPrototypeId,uint DisplayModelId);
public static class SourceTargetHealth
{
    public const string ResourceName="Jianxia2.SourceTargetHealth.v2";
    public const string ConfigurationSha256="6f98aa6898d853e056fad15915ea60c3f955ca142852b2b77e0af9c7c96a4f40";
    private static readonly Lazy<SourceTargetHealthDescriptor> current=new(Read);
    public static SourceTargetHealthDescriptor Descriptor=>current.Value;
    public static MobileBladeTargetHealthPolicy Policy {get;}=CreatePolicy();
    private static MobileBladeTargetHealthPolicy CreatePolicy()
    {
        var d=Descriptor;int hp=int.Parse(d.Value,System.Globalization.CultureInfo.InvariantCulture);
        return new("gs-source-health-v2:"+ConfigurationSha256,2,hp,1,hp);
    }
    private static SourceTargetHealthDescriptor Read()
    {
        using var stream=typeof(SourceTargetHealth).Assembly.GetManifestResourceStream(ResourceName)??throw new InvalidDataException("source_health_resource_missing");
        if(stream.Length is <1 or >4096)throw new InvalidDataException("source_health_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("source_health_budget");
        return Parse(bytes);
    }
    public static SourceTargetHealthDescriptor Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >4096)throw new InvalidDataException("source_health_budget");
        if(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()!=ConfigurationSha256)throw new InvalidDataException("source_health_identity");
        using var doc=System.Text.Json.JsonDocument.Parse(bytes,new System.Text.Json.JsonDocumentOptions{MaxDepth=2});var r=doc.RootElement;
        var keys=new[]{"schema","sourceRevision","sourcePath","sourceSha256","sourceBytes","templateKey","physicalLine","rowSha256","column","header","value","displayPrototypeId","displayModelId"};
        var names=r.EnumerateObject().Select(x=>x.Name).ToArray();
        if(names.Length!=keys.Length||!names.ToHashSet(StringComparer.Ordinal).SetEquals(keys)||r.GetProperty("schema").GetString()!="gs-source-target-health-v2")throw new InvalidDataException("source_health_schema");
        string S(string name)=>r.GetProperty(name).GetString()??throw new InvalidDataException("source_health_string");
        var d=new SourceTargetHealthDescriptor(S("sourceRevision"),S("sourcePath"),S("sourceSha256"),r.GetProperty("sourceBytes").GetInt32(),S("templateKey"),r.GetProperty("physicalLine").GetInt32(),S("rowSha256"),r.GetProperty("column").GetInt32(),S("header"),S("value"),r.GetProperty("displayPrototypeId").GetUInt32(),r.GetProperty("displayModelId").GetUInt32());
        if(!int.TryParse(d.Value,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int hp)||hp is <1 or >1000000||hp.ToString(System.Globalization.CultureInfo.InvariantCulture)!=d.Value||d.Column!=5||d.Header!="生命")throw new InvalidDataException("source_health_value");
        return d;
    }
}
