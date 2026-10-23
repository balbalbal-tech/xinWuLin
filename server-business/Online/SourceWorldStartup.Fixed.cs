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
        var identity=new SourceFixedIdentity(part.UsesPresentationContractV2 ? SourceFixedWire.PresentationVersion : SourceFixedWire.Version,
            part.UsesPresentationContractV2 ? SourceFixedWire.PresentationProfile : SourceFixedWire.Profile,part.SourceInventorySha256,
            part.IdentitySha256,part.VisualCatalogSha256,policy.IdentitySha256,part.ProjectionSha256,part.NavigationSha256);
        var templates=part.Entries.Where(e=>e.Preallocation is not null).Select(e=>e.Preallocation!.Plan.Template)
            .GroupBy(t=>t.IdentitySha256,StringComparer.Ordinal).Select(g=>g.First())
            .OrderBy(t=>t.IdentitySha256,StringComparer.Ordinal).Select((t,i)=>
            {
                var effective=part.Entries.First(e=>e.Preallocation?.Plan.Template.IdentitySha256==t.IdentitySha256).Preallocation!.Policy;
                effective.RequireResolvedFor(t);
                if(part.Entries.Where(e=>e.Preallocation?.Plan.Template.IdentitySha256==t.IdentitySha256)
                    .Any(e=>e.Preallocation!.Policy.IdentitySha256!=effective.IdentitySha256))throw new InvalidDataException("source_fixed_template_initialization_conflict");
                var visual=t.PresentationDescriptor ?? throw new InvalidDataException("source_fixed_presentation_missing");
                return new SourceFixedWireTemplate(i,t.IdentitySha256,t.LookupHash,visual.DescriptorId,visual.PrototypeId,visual.ModelId,
                    t.SourceKind,t.SourceLevel,t.SourceHp,new(effective.SelectedProfile,effective.InternalLevel,effective.InternalHp,
                    effective.InternalKind,effective.InternalHpRecoveryGate,effective.HpSourceRule,effective.LevelSourceRule),t.VisualBindingKind,t.MappedVisualIdentitySha256,
                    t.PresentationFallbackPolicy?.IdentitySha256);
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
