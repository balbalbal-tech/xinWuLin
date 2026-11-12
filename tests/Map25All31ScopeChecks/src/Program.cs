using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;

// Every navigation/configuration byte is deliberately synthetic and memory-only.
// IDs168/170 are synthetic native rows here, NOT the default two road artifacts.
// Tests the exact scope helper via real Catalog.Compile and restriction, not assets or startup.
internal static class Program
{
    private static readonly uint[] ExpectedMaps = [1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134,168,170];
    private static readonly string Revision = new('0',40);
    private static readonly string WorldDigest = new('1',64);
    private static readonly string Population = new('2',64);
    private static readonly string WrongPopulation = new('f',64);
    private static readonly HashSet<string> Seen = new(StringComparer.Ordinal);
    private const int ExpectedChecks = 43;

    public static int Main(string[] args)
    {
        try
        {
            if(args.Length!=0)throw new InvalidOperationException("no_external_inputs_allowed");
            var full=Compile(ExpectedMaps);
            Check("catalog_complete_members",()=>
            {
                Require(All31Registry.AllowedMaps.SequenceEqual(ExpectedMaps),"fixed_allowed_maps_changed");
                Require(full.PlayableMaps.Select(x=>x.ClientMapId).SequenceEqual(ExpectedMaps),"compiled_members");
                Require(full.NativeNavigationCount==31,"synthetic_native_count");
            });
            Check("complete_set_admitted",()=>Gate(full,Population));
            foreach(uint omitted in ExpectedMaps)
            {
                uint id=omitted;
                Check("missing_"+id,()=>ExpectGateRejection(
                    full.WithPlayableRestriction(ExpectedMaps.Where(x=>x!=id).ToHashSet()),Population,
                    ExpectedMaps.Where(x=>x!=id).ToArray(),[id],[]));
            }
            Check("empty_set_rejected",()=>ExpectGateRejection(
                full.WithPlayableRestriction(new HashSet<uint>()),Population,[],ExpectedMaps,[]));
            Check("only_29_expected_nonroad_ids_rejected",()=>ExpectGateRejection(
                full.WithPlayableRestriction(ExpectedMaps.Where(x=>x!=168&&x!=170).ToHashSet()),Population,
                ExpectedMaps.Where(x=>x!=168&&x!=170).ToArray(),[168,170],[]));
            Check("reversed_configuration_members_admitted",()=>Gate(Compile(ExpectedMaps.Reverse().ToArray()),Population));
            Check("extra_6_rejected",()=>
            {
                var ids=ExpectedMaps.Append(6u).Order().ToArray();var extra=Compile(ids);
                Require(extra.PlayableMaps.Count==32,"extra_catalog_really_compiled");
                ExpectGateRejection(extra,Population,ids,[],[6]);
            });
            Check("same_count_replace_8_with_6_rejected",()=>
            {
                var ids=ExpectedMaps.Where(x=>x!=8).Append(6u).Order().ToArray();var replaced=Compile(ids);
                Require(replaced.PlayableMaps.Count==31,"replacement_catalog_really_compiled");
                ExpectGateRejection(replaced,Population,ids,[8],[6]);
            });
            Check("restriction_cannot_add_6",()=>ExpectInvalidData(
                ()=>{_=full.WithPlayableRestriction(ExpectedMaps.Append(6u).ToHashSet());},
                "configured_world_restriction_cannot_add_maps"));
            // populationSha is a diagnostic parameter in the unchanged helper, not authentication.
            Check("wrong_population_complete_set_not_an_admission_gate",()=>Gate(full,WrongPopulation));
            Check("wrong_population_preserved_in_missing_diagnostic",()=>ExpectGateRejection(
                full.WithPlayableRestriction(ExpectedMaps.Where(x=>x!=8).ToHashSet()),WrongPopulation,
                ExpectedMaps.Where(x=>x!=8).ToArray(),[8],[]));
            Check("empty_population_complete_set_not_an_admission_gate",()=>Gate(full,""));
            Check("complete_catalog_reusable_after_rejections",()=>Gate(full,Population));
            Require(Seen.Count==ExpectedChecks,"unexpected_check_count:"+Seen.Count);
            Console.WriteLine("PASS "+ExpectedChecks+" pure synthetic catalog scope checks; no Entry, Store, Host, assets, default-road input or player execution");
            return 0;
        }
        catch(Exception error)
        {
            Console.Error.WriteLine("FAIL after="+Seen.Count+" type="+error.GetType().Name+" message="+error.Message);
            return 1;
        }
    }

    private static void Gate(NewConfiguredWorldCatalog catalog,string population)
        =>NewConfiguredManualLevelWorldSave.RequireCompleteAll31Catalog(catalog,population);

    private static void ExpectGateRejection(NewConfiguredWorldCatalog catalog,string population,
        uint[] actual,uint[] missing,uint[] extra)
    {
        string expected=$"all31_exact_catalog_population_scope:catalogHistoricalId={All31Registry.MapConfigurationSha256};catalogContentIdentity={catalog.IdentitySha256};populationHistoricalId={All31Registry.PopulationSha256};populationContentIdentity={population};mapIdsExpected=[{string.Join(",",ExpectedMaps)}];mapIdsActual=[{string.Join(",",actual)}];missingMapIds=[{string.Join(",",missing)}];extraMapIds=[{string.Join(",",extra)}]";
        ExpectInvalidData(()=>Gate(catalog,population),expected);
    }

    private static void ExpectInvalidData(Action action,string expected)
    {
        try{action();}
        catch(InvalidDataException error)
        {
            Require(error.Message==expected,"unexpected_diagnostic:"+error.Message);return;
        }
        throw new InvalidOperationException("expected_InvalidDataException");
    }

    private static void Check(string name,Action action)
    {
        Require(!Seen.Contains(name),"duplicate_check:"+name);action();Seen.Add(name);
        Console.WriteLine("CHECK "+name);
    }
    private static void Require(bool condition,string code)
    {if(!condition)throw new InvalidOperationException(code);}

    private static NewConfiguredWorldCatalog Compile(IReadOnlyList<uint> ids)
    {
        var payloads=new Dictionary<uint,byte[]>();var maps=new List<NewConfiguredMap>();
        foreach(uint id in ids)
        {
            string resource="pure_scope_fixture_"+id;
            byte[] raw=JsonSerializer.SerializeToUtf8Bytes(new
            {
                schemaVersion=1,
                navigation=new
                {
                    kind="unity-native-navmesh-v16",
                    source=new{scene="Assets/AssetUse/Scene/"+resource+".unity",commit=Revision},
                    vertices=new float[]{-2,-2,2,-2,2,2,-2,2},
                    polygons=new[]{new{vertices=new[]{0,1,2,3}}},
                    portals=Array.Empty<float[]>()
                }
            });
            using var compressed=new MemoryStream();
            using(var gzip=new GZipStream(compressed,CompressionLevel.SmallestSize,true))gzip.Write(raw);
            byte[] bytes=compressed.ToArray();payloads.Add(id,bytes);
            maps.Add(new(id,NewConfiguredWorldContract.RuntimeMapId(id),id,resource,"Synthetic "+id,false,
                NewConfiguredWorldContract.NavigationReady,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),
                0,0,"NEW-largest-native-polygon-center-v1"));
        }
        var configuration=new NewConfiguredWorldConfiguration(1,NewConfiguredWorldContract.Profile,Revision,WorldDigest,
            "NEW-client-resource-namespace-not-original-GS",false,maps.ToArray());
        byte[] encoded=JsonSerializer.SerializeToUtf8Bytes(configuration,NewConfiguredWorldContract.Json);
        return NewConfiguredWorldCatalog.Compile(encoded,row=>payloads[row.ClientMapId],
            readExperimentalNavigation:null,use:NewConfiguredWorldNavigationUse.NativeOnly,semanticIdentity:true);
    }
}
