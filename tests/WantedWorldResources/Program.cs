using System.Collections;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;

if(args.Length!=3)throw new ArgumentException("maps-package repository-root report-json required");
string package=Path.GetFullPath(args[0]),root=Path.GetFullPath(args[1]),reportPath=Path.GetFullPath(args[2]);
int assertions=0;
List<string> checks=[];
void Check(bool condition,string message){assertions++;if(!condition)throw new Exception(message);}
void Throws<T>(Action action,string? message=null) where T:Exception
{
    assertions++;
    try{action();}catch(T exception){if(message is null||exception.Message==message)return;throw new Exception($"Unexpected {typeof(T).Name} message: {exception.Message}",exception);}
    throw new Exception($"Expected {typeof(T).Name}: {message}");
}

string sourceReportPath=Path.Combine(root,"tests/WantedWorldResources/source-availability.json");
using JsonDocument source=JsonDocument.Parse(File.ReadAllBytes(sourceReportPath));
var expected=source.RootElement.GetProperty("worlds").EnumerateArray().ToDictionary(row=>row.GetProperty("map").GetInt32());
byte[] positions=File.ReadAllBytes(Path.Combine(root,"server-business/Online/MonsterConfiguration/Sources/killer_pos.txt"));
using var positionHash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
positionHash.AppendData(Encoding.ASCII.GetBytes($"blob {positions.Length}\0"));positionHash.AppendData(positions);
Check(Convert.ToHexString(positionHash.GetHashAndReset()).ToLowerInvariant()=="9209288c1d3691be6eb1de6fce4ba900ff6f331d","original position source identity");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding sourceEncoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
string[][] positionRows=sourceEncoding.GetString(positions).Split('\n').Skip(2).Select(line=>line.TrimEnd('\r')).Where(line=>line.Length>0).Select(line=>line.Split('\t')).ToArray();
Check(positionRows.Length==329,"no truncation of 329 original source positions");
var positionCounts=positionRows.GroupBy(row=>int.Parse(row[3],CultureInfo.InvariantCulture)).ToDictionary(group=>group.Key,group=>group.Count());
int[] wanted=positionCounts.Keys.Order().ToArray();
Check(wanted.Length==22,"all 22 original position map IDs retained");
Check(expected.Where(pair=>pair.Value.GetProperty("sourcePositionCount").GetInt32()>0).Select(pair=>pair.Key).Order().SequenceEqual(wanted),"independent audit map IDs match source");
foreach(var pair in positionCounts)
{
    Check(pair.Value==expected[pair.Key].GetProperty("sourcePositionCount").GetInt32(),"position count for map "+pair.Key);
    Check(expected[pair.Key].GetProperty("sourceMapNameMatchesStem").GetBoolean(),"original map name equals package stem final component "+pair.Key);
}
checks.Add("source_identity_and_all_329_positions");

TransferWorldInfo[] originalDefault;
using(var defaults=TransferWorldCatalog.Load(package))
{
    originalDefault=defaults.Snapshot().ToArray();
    Check(originalDefault.Select(world=>world.Map).SequenceEqual(new[]{100,713,718,723}),"default four worlds unchanged");
    Check(defaults.SnapshotAvailability().Count==4,"default availability excludes unrequested worlds");
    Check(wanted.All(map=>!defaults.IsActive(map)),"wanted maps remain opt-in");
    Throws<InvalidOperationException>(()=>defaults.Admit(wanted[0],()=>throw new Exception("unheld callback executed")),"world_not_held");
}
checks.Add("default_four_world_contract");

TransferWorldInfo[] allResources;
TransferWorldAvailability[] allAvailability;
using(var worlds=TransferWorldCatalog.Load(package,wanted))
{
    allResources=worlds.Snapshot().ToArray();
    allAvailability=worlds.SnapshotAvailability().ToArray();
    Check(allResources.Length==26&&allAvailability.Length==26,"all 22 requested plus four defaults held");
    Check(allResources.Where(world=>originalDefault.Any(old=>old.Map==world.Map)).SequenceEqual(originalDefault),"optional loading preserves original default metadata");
    foreach(var world in allResources)
    {
        JsonElement audit=expected[world.Map];
        Check(world.Stem==audit.GetProperty("stem").GetString(),"exact package stem "+world.Map);
        Check(world.WorSha256==audit.GetProperty("worSha256").GetString(),"exact wor resource "+world.Map);
        Check(world.PresentRegions==audit.GetProperty("presentRegions").GetInt32(),"present region count "+world.Map);
        Check(world.MissingRegions==audit.GetProperty("missingRegions").GetInt32(),"missing regions retained "+world.Map);
        Check(world.RegionBytes==audit.GetProperty("declaredRegionBytes").GetInt64(),"held region byte count "+world.Map);
        Check(worlds.IsActive(world.Map),"active held map "+world.Map);
        var availability=allAvailability.Single(row=>row.Map==world.Map);
        Check(availability.Status=="held"&&availability.Resource==world,"availability corresponds to actual held resource "+world.Map);
        Check(availability.MapAssignments==audit.GetProperty("mapAssignments").GetInt32()&&availability.WorldsetAssignments==audit.GetProperty("worldsetAssignments").GetInt32(),"assignment multiplicity retained "+world.Map);
        Check(availability.WorldsetValue=="1","explicit original worldset enable "+world.Map);
        bool borrowed=false;worlds.Admit(world.Map,()=>borrowed=true);Check(borrowed,"trusted resource borrow "+world.Map);
    }
    Check(allResources.Sum(world=>world.PresentRegions)==7142,"all actual region resources held");
    Check(allResources.Sum(world=>world.MissingRegions)==4056,"all missing region resources reported");
    Check(allResources.Sum(world=>world.RegionBytes)==15031977,"bounded total held region bytes");
    Check(allAvailability.Single(world=>world.Map==600).WorldsetAssignments==2,"two byte-identical map-600 enable entries preserved");
    var wudang=allResources.Single(world=>world.Map==312);
    Check(wudang.PresentRegions+wudang.MissingRegions==1160,"verified map 312 rectangle above prior optional-incompatible cap is fully scanned");
    // Returned arrays and immutable records expose no held byte buffers or mutable catalog container.
    var snapshot=(TransferWorldInfo[])worlds.Snapshot();snapshot[0]=snapshot[0] with{Map=int.MaxValue};
    var availabilitySnapshot=(TransferWorldAvailability[])worlds.SnapshotAvailability();availabilitySnapshot[0]=availabilitySnapshot[0] with{Status="tampered"};
    Check(worlds.IsActive(100)&&!worlds.IsActive(int.MaxValue)&&worlds.Snapshot()[0].Map==100,"resource snapshot mutation is isolated");
    Check(worlds.SnapshotAvailability()[0].Status=="held","availability snapshot mutation is isolated");
}
checks.Add("all_22_verified_requested_worlds_and_exact_opaque_resources");
checks.Add("source_missing_region_members_preserved");
checks.Add("identical_source_assignments_normalized_without_selection_order");
checks.Add("detached_immutable_resource_metadata");

using(var normalized=TransferWorldCatalog.Load(package,wanted.Reverse().Concat(new[]{600,312,100,100,713}).ToArray()))
{
    Check(normalized.Snapshot().SequenceEqual(allResources),"duplicate/reordered requested IDs normalize deterministically");
    Check(normalized.SnapshotAvailability().SequenceEqual(allAvailability),"no duplicate requested availability records");
}
using(var empty=TransferWorldCatalog.Load(package,[]))Check(empty.Snapshot().SequenceEqual(originalDefault),"empty optional list preserves default loading");
checks.Add("requested_id_normalization");

// Actual source map 117 is listed but absent from this package's WorldList.
using(var unavailable=TransferWorldCatalog.Load(package,[117,int.MaxValue]))
{
    var status=unavailable.SnapshotAvailability();
    Check(unavailable.Snapshot().SequenceEqual(originalDefault),"unavailable requested maps add no held resources");
    Check(status.Single(row=>row.Map==117) is {Status:"worldset_assignment_missing",WorldsetAssignments:0,Resource:null},"unconfigured source map reported");
    Check(status.Single(row=>row.Map==int.MaxValue) is {Status:"map_assignment_missing",MapAssignments:0,Resource:null},"unknown source map reported");
    Check(!unavailable.IsActive(117)&&!unavailable.IsActive(int.MaxValue),"unavailable maps cannot become active");
    Throws<InvalidOperationException>(()=>unavailable.Admit(117,()=>throw new Exception("unavailable callback executed")),"world_not_held");
}
checks.Add("missing_source_assignments_fail_closed_and_remain_reported");

string deliberatelyMissingPackage=Path.Combine(root,"tests/WantedWorldResources/not-a-source-package.pak");
Throws<ArgumentOutOfRangeException>(()=>TransferWorldCatalog.Load(deliberatelyMissingPackage,[0]));
Throws<ArgumentOutOfRangeException>(()=>TransferWorldCatalog.Load(deliberatelyMissingPackage,[-1]));
Throws<ArgumentOutOfRangeException>(()=>TransferWorldCatalog.Load(deliberatelyMissingPackage,Enumerable.Repeat(100,TransferWorldCatalog.MaxAdditionalWorlds+1).ToArray()));
Throws<ArgumentOutOfRangeException>(()=>TransferWorldCatalog.Load(deliberatelyMissingPackage,new MisreportedCountCollection()));
checks.Add("request_bounds_checked_before_package_access");

using(var borrowed=TransferWorldCatalog.Load(package,[600]))
{
    borrowed.Admit(600,()=>
    {
        Throws<InvalidOperationException>(()=>borrowed.Dispose(),"world_resource_borrow_active");
        Check(borrowed.IsActive(600),"failed reentrant disposal retains resources");
        borrowed.Admit(600,()=>Check(borrowed.IsActive(600),"nested borrow retains resources"));
    });
    Throws<ApplicationException>(()=>borrowed.Admit(600,()=>throw new ApplicationException("callback_failure")),"callback_failure");
    Check(borrowed.IsActive(600),"callback exception leaves catalog usable");
    borrowed.Dispose();borrowed.Dispose();
    Check(!borrowed.IsActive(600)&&!borrowed.IsActive(100),"disposal releases optional and default availability");
    Throws<ObjectDisposedException>(()=>borrowed.Snapshot());
    Throws<ObjectDisposedException>(()=>borrowed.SnapshotAvailability());
    Throws<ObjectDisposedException>(()=>borrowed.Admit(600,()=>throw new Exception("released callback executed")));
}
checks.Add("borrow_release_reentrancy_callback_failure_and_idempotent_disposal");

// Mutate copies only. The actual authorized package is read-only throughout.
string fixtureDirectory=Path.Combine(Path.GetDirectoryName(reportPath)!,"package-fixtures-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(fixtureDirectory);
try
{
    byte[] original=File.ReadAllBytes(package);
    string fixture=Path.Combine(fixtureDirectory,"maps_s.pak");
    File.WriteAllBytes(fixture,original.AsSpan(0,original.Length-1).ToArray());
    Throws<InvalidDataException>(()=>TransferWorldCatalog.Load(fixture,wanted),"map_package_size_mismatch");
    File.WriteAllBytes(fixture,original);
    using(var append=new FileStream(fixture,FileMode.Append,FileAccess.Write))append.WriteByte(0);
    Throws<InvalidDataException>(()=>TransferWorldCatalog.Load(fixture,wanted),"map_package_size_mismatch");
    original[0]^=1;File.WriteAllBytes(fixture,original);
    Throws<InvalidDataException>(()=>TransferWorldCatalog.Load(fixture,wanted),"map_package_hash_mismatch");
    original[0]^=1;File.WriteAllBytes(fixture,original);
    using var held=TransferWorldCatalog.Load(fixture,[600]);
    File.WriteAllText(fixture,"replacement after the verified load");
    Check(held.IsActive(600)&&held.Snapshot().Single(row=>row.Map==600).RegionBytes==279728,"held byte resources survive later source path replacement");
    held.Admit(600,()=>Check(held.IsActive(600),"borrow uses held resources rather than reopened path"));
}
finally{Directory.Delete(fixtureDirectory,true);}
checks.Add("same_handle_package_identity_and_held_resource_lifetime");

var report=new
{
    success=true,assertions,checks,packageSha256=TransferWorldCatalog.PackageSha256,
    wantedPositionCount=positionRows.Length,wantedMapCount=wanted.Length,
    heldWorldCount=allResources.Length,presentRegionMembers=allResources.Sum(world=>world.PresentRegions),
    missingRegionMembers=allResources.Sum(world=>world.MissingRegions),heldRegionBytes=allResources.Sum(world=>world.RegionBytes),
    unavailableWantedMaps=allAvailability.Where(world=>wanted.Contains(world.Map)&&world.Status!="held").ToArray(),
    limits=new{TransferWorldCatalog.MaxAdditionalWorlds,TransferWorldCatalog.MaxOptionalRectangleCells,TransferWorldCatalog.MaxTotalRectangleCells,TransferWorldCatalog.MaxWorldRegionBytes,TransferWorldCatalog.MaxTotalResourceBytes},
    worlds=allAvailability,
    limitsOfEvidence=new[]{"No terrain, collision, coordinate conversion, arrival authorization or original world engine readiness established.","No server region payload internals, NPC records or original Lua executed/parsed.","The pinned worldset has no disabled values; actual missing assignments are tested, while disabled/conflicting assignment cases are fail-closed implementation paths."},
    sourceHashes=new[]{"server-business/ModernLua/TransferWorldCatalog.cs","tests/WantedWorldResources/Program.cs","tests/WantedWorldResources/WantedWorldResources.Tests.csproj","tests/WantedWorldResources/audit_sources.py","tests/WantedWorldResources/source-availability.json"}
        .ToDictionary(path=>path,path=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,path)))).ToLowerInvariant())
};
Directory.CreateDirectory(Path.GetDirectoryName(reportPath)!);
string json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(reportPath,json+"\n");Console.WriteLine(json);

sealed class MisreportedCountCollection:IReadOnlyCollection<int>
{
    public int Count=>0;
    public IEnumerator<int> GetEnumerator()=>Enumerable.Repeat(100,TransferWorldCatalog.MaxAdditionalWorlds+1).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
