using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed partial class SourceWorldStartup
{
    public SourceFixedPublicContract? FixedPublicContract {get;}
    private SourceFixedPublicContract? CreateFixedPublicContract()
    {
        if(PlanV2 is not {} combined||combined.FixedPart.InitializationPolicy is not {} policy)return null;
        var part=combined.FixedPart;
        if(checked(Plan.Budget.DynamicAttemptCapacity+part.SourceRecordCount)>SourceFixedWire.MaximumInstances)
            throw new InvalidDataException("source_fixed_combined_roster_capacity");
        var identity=new SourceFixedIdentity(SourceFixedWire.Version,SourceFixedWire.Profile,part.SourceInventorySha256,
            part.IdentitySha256,part.VisualCatalogSha256,policy.IdentitySha256,part.ProjectionSha256,part.NavigationSha256);
        var templates=part.Entries.Where(e=>e.Preallocation is not null).Select(e=>e.Preallocation!.Plan.Template)
            .GroupBy(t=>t.IdentitySha256,StringComparer.Ordinal).Select(g=>g.First())
            .OrderBy(t=>t.IdentitySha256,StringComparer.Ordinal).Select((t,i)=>
            {
                var visual=t.Visual!.Client;
                return new SourceFixedWireTemplate(i,t.IdentitySha256,t.LookupHash,visual.DescriptorId,visual.PrototypeId,visual.ModelId,
                    t.SourceKind,t.SourceLevel,t.SourceHp,new(NewFixedNoncombatPolicy.Profile,policy.InternalLevel,policy.InternalHp,
                    policy.InternalKind,policy.InternalHpRecoveryGate));
            }).ToArray();
        var contract=new SourceFixedPublicContract(identity,templates);
        SourceFixedWire.ValidatePublicContract(contract);return contract;
    }
    public void ExportFixedPublicContract(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("source_fixed_absolute_contract_required");
        var contract=FixedPublicContract??throw new InvalidDataException("source_fixed_contract_unavailable");
        byte[] bytes=SourceFixedWire.Encode(contract);
        if(File.Exists(path))
        {
            if(!ReadBounded(path,SourceFixedWire.MaximumFramePayloadBytes).AsSpan().SequenceEqual(bytes))
                throw new InvalidDataException("source_fixed_contract_output_exists");
            return;
        }
        string temporary=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {output.Write(bytes);output.Flush(true);}
            File.Move(temporary,path,false); // Never replace a different or concurrently created output.
        }
        finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
}
