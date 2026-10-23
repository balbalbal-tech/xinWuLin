using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=5||args.Any(p=>!Path.IsPathFullyQualified(p)))throw new ArgumentException("envelope, maps, navigation, new output, old launch: absolute paths required");
int checks=0;void Check(bool value,string code){if(!value)throw new InvalidDataException(code);checks++;}
SourceWorldContractPreparation.PrepareBundle(args[0],args[1],args[2],args[3],true);
var current=SourceWorldStartup.Load(Path.Combine(args[3],"launch.json"),args[1],args[2]);
var again=current.Revalidate(args[1],args[2]);
var old=SourceWorldStartup.Load(args[4],args[1],args[2]);
var part=current.FixedPopulation!;var contract=current.FixedPublicContract!;
Check(current.Identity==again.Identity&&contract.Identity==again.FixedPublicContract!.Identity,"revalidate");
Check(part.SourceRecordCount==38&&part.ReadyCount==38,"all_real_source_records_ready");
Check(part.Entries.All(e=>e.Plan!.Template.Visual is null&&e.Plan.Template.PresentationFallbackPolicy is not null),"null_mapping_not_synthetic_binding");
Check(current.ShopPreview is null,"no_placeholder_shop_grant");
Check(contract.Identity.Version==2&&contract.Templates.Length==20,"explicit_identity_and_source_template_count");
foreach(var e in part.Entries){var prior=old.FixedPopulation!.Entries.Single(x=>x.RegionPath==e.RegionPath&&x.RecordIndex==e.RecordIndex);Check(e.Plan!.OriginIdentitySha256==prior.Plan!.OriginIdentitySha256&&e.Plan.Native==prior.Plan.Native&&e.Plan.ScriptRawHex==prior.Plan.ScriptRawHex&&e.Plan.DisplayName==prior.Plan.DisplayName,"source_unchanged");}
var bytes=SourceFixedWire.Encode(contract);var round=SourceFixedWire.Decode<SourceFixedPublicContract>(bytes);SourceFixedWire.ValidatePublicContract(round);
Check(round.Identity==contract.Identity&&round.Templates.SequenceEqual(contract.Templates),"contract_roundtrip");
Check(contract.Templates.All(t=>t.VisualBindingKind=="UnmappedClientPlaceholder"&&t.MappedVisualIdentitySha256 is null&&t.FallbackPolicySha256 is not null&&t.SourceHp is null&&t.SourceLevel is null),"presentation_and_source_separate");
// Real recovered managed root leases and actual shared pool. No native executable, listener, game, or world membership.
var nav=MetricNavigation.Load(args[2],current.RuntimeMapBinding.MobileMap);
int rootsCreated=0,rootsRetired=0;
using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(current.Budget()))
using(var registry=pool.CreateRegistry(nav))
{
    var leases=new List<SourceFixedRootLease>();var slots=new List<int>();var owner=new object();
    try
    {
        foreach(var entry in part.Entries)
        {
            var admission=entry.Preallocation!;
            var lease=SourceFixedRootLease.Create(admission,checked((uint)(100000+rootsCreated)),owner,registry,p=>nav.Contains(new(p.X,p.Z)));
            leases.Add(lease);rootsCreated++;
            var state=lease.InspectEngine();slots.Add(state.PoolIndex);
            Check(state.PoolResolvesSame&&state.SameFifo&&state.AttributeOwnerIsSelf&&ReferenceEquals(state.PrivateShimOwner,owner),"real_pool_root_lease");
            Check(checked(state.PrivateShimLocation.BaseX+(state.PrivateShimLocation.OffsetX>>10))==admission.Plan.Native.X&&checked(state.PrivateShimLocation.BaseY+(state.PrivateShimLocation.OffsetY>>10))==admission.Plan.Native.Y,"actual_root_source_position");
            Check(lease.SourceKind==admission.Plan.Template.SourceKind&&lease.SourceHp is null&&lease.SourceLevel is null,"root_source_attributes_not_placeholder");
            Check(state.Kind==admission.Policy.InternalKind&&state.Hp==admission.Policy.InternalHp&&current.ShopPreview is null,"explicit_noncombat_initialization_only");
        }
        Check(slots.Distinct().Count()==38,"unique_actual_pool_slots");
    }
    finally
    {
        var errors=new List<Exception>();foreach(var lease in leases){try{lease.Dispose();rootsRetired++;}catch(Exception e){errors.Add(e);}}
        if(errors.Count>0)throw new AggregateException(errors);
    }
    Check(slots.All(slot=>registry.InspectActualNpcPoolRoot(slot) is null),"all_actual_pool_slots_released");
}
// Synthetic transport UID/generation only. No root allocation or world membership is performed.
var instances=part.Entries.Select((e,i)=>{var p=e.Plan!;var a=e.Preallocation!;int ordinal=contract.Templates.Single(t=>t.FixedTemplateIdentitySha256==p.Template.IdentitySha256).Ordinal;return new SourceFixedWireInstance(i,(uint)(90000+i),ordinal,1,SourceFixedWire.FixedOriginKind,p.OriginIdentitySha256,p.Region.VirtualPath,p.Region.Sha256,p.RecordIndex,p.RecordOffset,p.RecordSha256,p.DisplayName,p.Native.X,p.Native.Y,a.Display.X,0,a.Display.Z,0);}).ToArray();
File.WriteAllBytes(Path.Combine(args[3],"synthetic-wire-instances.json"),JsonSerializer.SerializeToUtf8Bytes(instances));
Console.WriteLine(JsonSerializer.Serialize(new{checks,sourceRecords=part.SourceRecordCount,ready=part.ReadyCount,templates=contract.Templates.Length,placeholderRecords=38,recoveredManagedRootsCreated=rootsCreated,recoveredManagedRootsRetired=rootsRetired,worldMembershipActivated=false,syntheticTransportUids=true,sourceIdentityUnchanged=true,shopGranted=false,gameRun=false,deployed=false,contract.Identity}));
