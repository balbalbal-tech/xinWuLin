namespace Jianxia2.Shared;

// NEW menu25 convenience placement, not original spawn coordinates or AI.
// Health is independently source-bound; this file does not authorize a multiplier.
public static class MobileBladeEnduranceCampContract
{
    public const string PolicyId="NEW-menu25-near-portal-passive-camp-v2";
    public const int CatalogVersion=2;
    public const int CampTargets=28,MaximumTargets=29;
    public const string LayoutResourceName="Jianxia2.EnduranceCampLayout.v2";
    public const int MaximumLayoutBytes=16384;
    public static readonly IReadOnlyList<MobileOrdinaryDefinition> TargetCatalog=ReadLayout();
    private static IReadOnlyList<MobileOrdinaryDefinition> ReadLayout()
    {
        using var stream=typeof(MobileBladeEnduranceCampContract).Assembly.GetManifestResourceStream(LayoutResourceName)
            ??throw new InvalidDataException("endurance_camp_layout_resource");
        if(stream.Length is <1 or >MaximumLayoutBytes)throw new InvalidDataException("endurance_camp_layout_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("endurance_camp_layout_budget");
        return ValidateLayoutConfiguration(bytes);
    }
    public static IReadOnlyList<MobileOrdinaryDefinition> ValidateLayoutConfiguration(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >MaximumLayoutBytes)throw new InvalidDataException("endurance_camp_layout_budget");
        try
        {
            using var document=System.Text.Json.JsonDocument.Parse(bytes,new System.Text.Json.JsonDocumentOptions{MaxDepth=4});
            var root=document.RootElement;
            Keys(root,"schema","policyId","catalogVersion","targets");
            if(root.GetProperty("schema").GetString()!="NEW-endurance-camp-layout-v2"||root.GetProperty("policyId").GetString()!=PolicyId||root.GetProperty("catalogVersion").GetInt32()!=CatalogVersion)
                throw new InvalidDataException("endurance_camp_layout_header");
            var rows=root.GetProperty("targets");
            if(rows.ValueKind!=System.Text.Json.JsonValueKind.Array||rows.GetArrayLength()!=CampTargets)throw new InvalidDataException("endurance_camp_layout_count");
            // Existing field29 identity capability, not a new ID registry. The
            // root28732 is not a camp member. Source coordinates are not reused.
            var expected=MobileBladeRootFieldContract.TargetCatalog.Where(d=>d.SpawnId!=MobileBladeRootEnduranceContract.TargetUid).ToArray();
            if(expected.Length!=CampTargets)throw new InvalidDataException("endurance_camp_identity_catalog");
            var result=new List<MobileOrdinaryDefinition>();var ids=new HashSet<uint>();var positions=new HashSet<(float,float)>();int index=0;
            foreach(var row in rows.EnumerateArray())
            {
                Keys(row,"mapId","spawnId","prototypeId","modelId","name","x","y","z","headingDegrees","leftWeapon","rightWeapon");
                var value=new MobileOrdinaryDefinition(row.GetProperty("mapId").GetUInt32(),row.GetProperty("spawnId").GetUInt32(),row.GetProperty("prototypeId").GetUInt32(),row.GetProperty("modelId").GetUInt32(),row.GetProperty("name").GetString()!,row.GetProperty("x").GetSingle(),row.GetProperty("y").GetSingle(),row.GetProperty("z").GetSingle(),row.GetProperty("headingDegrees").GetSingle(),row.GetProperty("leftWeapon").GetInt32(),row.GetProperty("rightWeapon").GetInt32());
                var source=expected[index++];
                if(!ids.Add(value.SpawnId)||value.SpawnId!=source.SpawnId||value.MapId!=source.MapId||value.PrototypeId!=source.PrototypeId||value.ModelId!=source.ModelId||value.Name!=source.Name||value.LeftWeapon!=source.LeftWeapon||value.RightWeapon!=source.RightWeapon)
                    throw new InvalidDataException("endurance_camp_layout_identity");
                // NEW defensive coordinate ceiling, not a GS distance/unit claim.
                // Real map navigation admission is still mandatory in the Host.
                if(!float.IsFinite(value.X)||!float.IsFinite(value.Z)||Math.Abs(value.X)>4096||Math.Abs(value.Z)>4096||value.Y!=0||value.HeadingDegrees!=0||!positions.Add((value.X,value.Z)))
                    throw new InvalidDataException("endurance_camp_layout_coordinate");
                result.Add(value);
            }
            return result.AsReadOnly();
        }
        catch(Exception error) when(error is System.Text.Json.JsonException or InvalidOperationException or FormatException or OverflowException)
        {throw new InvalidDataException("endurance_camp_layout_shape",error);}
    }
    private static void Keys(System.Text.Json.JsonElement value,params string[] expected)
    {
        if(value.ValueKind!=System.Text.Json.JsonValueKind.Object)throw new InvalidDataException("endurance_camp_layout_object");
        var keys=value.EnumerateObject().Select(p=>p.Name).ToArray();
        if(keys.Length!=expected.Length||keys.Distinct(StringComparer.Ordinal).Count()!=keys.Length||!keys.ToHashSet(StringComparer.Ordinal).SetEquals(expected))
            throw new InvalidDataException("endurance_camp_layout_keys");
    }
    public static bool IsCampTarget(uint uid)=>TargetCatalog.Any(d=>d.SpawnId==uid);
    public static bool IsTarget(uint uid)=>uid==MobileBladeRootEnduranceContract.TargetUid||IsCampTarget(uid);
    public static bool IsTargetsShapeValid(IReadOnlyList<MobileBladeRootFieldTarget>? values)=>values is not null&&values.Count<=MaximumTargets&&
        values.All(t=>t is not null&&IsTarget(t.Uid)&&t.CreationGeneration>0)&&
        values.Select(t=>t.Uid).SequenceEqual(values.Select(t=>t.Uid).Distinct().OrderBy(uid=>uid));
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&IsTarget(w.TargetUid)&&
        w.CastSerial>0&&w.CastInstance>0&&MobileBladeRootCombatContract.HasImpactOrdinalAndSkip(w)&&
        w.TargetCreationGeneration>0&&MobileBladeRootEnduranceContract.IsTargetHealthValid(w.TargetHealth)&&w.MaximumHp==MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&
        w.HpBefore>0&&w.HpBefore<=MobileBladeRootEnduranceContract.TargetHealth.MaxHp&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&(w.AttackResult!=1||w.Damage==0);
}
