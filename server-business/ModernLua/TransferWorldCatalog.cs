using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;

namespace Jianxia2.BusinessScripts;

public sealed record TransferWorldInfo(int Map,string Stem,string WorSha256,int PresentRegions,int MissingRegions,long RegionBytes,string CoordinateSpace);

/// <summary>Source lookup outcome, including requested worlds whose resources are not held.
/// Repeated identical optional INI assignments are counted; conflicting values are unavailable.</summary>
public sealed record TransferWorldAvailability(int Map,string? Stem,string Status,int MapAssignments,int WorldsetAssignments,string? WorldsetValue,TransferWorldInfo? Resource);

/// <summary>Four default held worlds, plus explicitly requested bounded source resources.
/// Not a terrain collision engine, original KSubWorld startup, NPC parser or ServerReady flag.</summary>
public sealed class TransferWorldCatalog : IDisposable
{
    // Historical WorldProfile/save compatibility ID, not a digest attestation of loaded package bytes.
    public const string PackageSha256="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585";
    private const int MaxPackageBytes=128*1024*1024;
    // Operational safety budgets, not recovered per-world engine limits.
    public const int MaxAdditionalWorlds=64;
    public const int MaxOptionalRectangleCells=2048;
    public const int MaxTotalRectangleCells=32768;
    public const int MaxWorldRegionBytes=4*1024*1024;
    public const int MaxTotalResourceBytes=64*1024*1024;
    private const int MaxMetadataBytes=64*1024;
    private static readonly (int Map,string Stem)[] DefaultWorlds=
        [(100,"江南区\\泉州"),(713,"世界地图\\青水村"),(718,"世界地图\\盈民村"),(723,"世界地图\\岚岳村")];
    private readonly object _gate=new();
    private readonly Dictionary<int,HeldWorld> _worlds=[];
    private readonly Dictionary<int,TransferWorldAvailability> _availability=[];
    private bool _disposed;
    private int _borrowed;
    private sealed record HeldWorld(TransferWorldInfo Info,byte[] Wor,List<byte[]> Regions);
    private TransferWorldCatalog(){}

    /// <summary>Default loading remains the original four worlds. Optional positive map IDs are
    /// normalized to unique ascending IDs and read from the supplied bounded package only.
    /// Missing/disabled/conflicting optional assignments appear in SnapshotAvailability and
    /// never become active. Missing individual region members are counted, never synthesized.</summary>
    public static TransferWorldCatalog Load(string packagePath,IReadOnlyCollection<int>? additionalWorlds=null)
        => LoadCore(ReadPackage(packagePath), additionalWorlds, null);

    // Same bounded package snapshot; a single-map Host must not silently retain the four legacy worlds.
    public static TransferWorldCatalog LoadSingleMapSnapshot(ReadOnlyMemory<byte> package, int sourceMapId,
        string sourceStem, string expectedWorSha256)
    {
        if (sourceMapId <= 0 || string.IsNullOrWhiteSpace(sourceStem) || expectedWorSha256.Length != 64)
            throw new ArgumentException("single_map_catalog_identity");
        var result = LoadCore(package, [sourceMapId], (sourceMapId, sourceStem));
        if (result.Snapshot() is not { Count: 1 } worlds || worlds[0].Map != sourceMapId || worlds[0].WorSha256 != expectedWorSha256)
        { result.Dispose(); throw new InvalidDataException("single_map_catalog_world_identity"); }
        return result;
    }
    private static byte[] ReadPackage(string packagePath)
    {
        using var stream=new FileStream(packagePath,FileMode.Open,FileAccess.Read,FileShare.Read);
        return ReadPackageSnapshot(stream);
    }
    private static byte[] ReadPackageSnapshot(Stream stream)
    {
        // One handle, bounded before allocation; EOF checks reject growth/truncation.
        long length=stream.Length;
        if(length is <32 or >MaxPackageBytes)throw new InvalidDataException("map_package_budget");
        byte[] bytes=new byte[(int)length];
        stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("map_package_changed_while_reading");
        return bytes;
    }
    private static TransferWorldCatalog LoadCore(ReadOnlyMemory<byte> package, IReadOnlyCollection<int>? additionalWorlds,
        (int Map, string Stem)? singleWorld)
    {
        int[] requested=NormalizeAdditionalWorlds(additionalWorlds);
        if(package.Length is <32 or >MaxPackageBytes)throw new InvalidDataException("map_package_budget");
        // The parser owns one private snapshot and checks package structure/CRC/decode bounds.
        var archive=new Recovered_KapkArchive(package.Span);
        var catalog=new TransferWorldCatalog();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        long resourceBytes=0;
        int rectangleCells=0;
        byte[] list=ReadMetadata(archive,"\\maps\\map_list.ini"u8,ref resourceBytes);
        byte[] worldset=ReadMetadata(archive,"\\maps\\worldset_1.ini"u8,ref resourceBytes);
        try
        {
            if(singleWorld is {} single) LoadWorld(single.Map, single.Stem);
            else foreach(var world in DefaultWorlds) LoadWorld(world.Map,world.Stem);
            foreach(int map in requested)
                if(!catalog._worlds.ContainsKey(map))LoadWorld(map,null);
            return catalog;
        }
        catch
        {
            catalog.Dispose();
            throw;
        }

        void LoadWorld(int map,string? expectedStem)
        {
            bool required=expectedStem is not null;
            string id=map.ToString(CultureInfo.InvariantCulture);
            byte[][] stems=IniValues(list,"List",id);
            byte[][] enabled=IniValues(worldset,"WorldList","World_"+id);
            string? stem=null;
            string? flag=OneValue(enabled)?Encoding.ASCII.GetString(enabled[0]):null;
            string? unavailable=stems.Length==0?"map_assignment_missing":!OneValue(stems)?"map_assignment_ambiguous":null;
            if(unavailable is null)
            {
                stem=gbk.GetString(stems[0]);
                unavailable=enabled.Length==0?"worldset_assignment_missing":!OneValue(enabled)?"worldset_assignment_ambiguous":
                    !enabled[0].AsSpan().SequenceEqual("1"u8)?"world_disabled":null;
            }
            if(required&&(unavailable is not null||stems.Length!=1||enabled.Length!=1||stem!=expectedStem))
                throw new InvalidDataException("map_source_assignment_mismatch");
            if(unavailable is not null){RecordUnavailable(unavailable);return;}
            string path="\\maps\\"+stem;
            byte[] worPath=gbk.GetBytes(path+".wor");
            // Validate path components without filesystem lookup or worlddb fallback.
            Recovered_KapkArchive.ValidateAbsolutePath(worPath);
            if(!archive.TryFind(worPath,out var worEntry))
            {
                if(required)throw new InvalidDataException("map_wor_missing");
                RecordUnavailable("wor_missing");return;
            }
            CheckBudget(worEntry.DecodedSize,MaxMetadataBytes,ref resourceBytes);
            byte[] wor=archive.Extract(worEntry);
            byte[][] rectangleValues=IniValues(wor,"MAIN","rect");
            if(rectangleValues.Length!=1)throw new InvalidDataException("map_ini_key_missing_or_ambiguous");
            string[] coordinates=Encoding.ASCII.GetString(rectangleValues[0]).Split(',');
            int[] rectangle=new int[4];
            if(coordinates.Length!=4)throw new InvalidDataException("map_region_rectangle_invalid");
            for(int i=0;i<rectangle.Length;i++)
                if(!int.TryParse(coordinates[i],NumberStyles.Integer,CultureInfo.InvariantCulture,out rectangle[i])||rectangle[i] is <0 or >999)
                    throw new InvalidDataException("map_region_rectangle_invalid");
            int cells=(rectangle[2]-rectangle[0]+1)*(rectangle[3]-rectangle[1]+1);
            if(rectangle[2]<rectangle[0]||rectangle[3]<rectangle[1]||cells>(required?1024:MaxOptionalRectangleCells))
                throw new InvalidDataException("map_region_rectangle_invalid");
            if(cells>MaxTotalRectangleCells-rectangleCells)throw new InvalidDataException("map_rectangle_budget_exceeded");
            rectangleCells+=cells;
            List<byte[]> regions=[];
            int missing=0;
            long size=0;
            for(int y=rectangle[1];y<=rectangle[3];y++)for(int x=rectangle[0];x<=rectangle[2];x++)
            {
                byte[] regionPath=gbk.GetBytes(path+string.Create(CultureInfo.InvariantCulture,$"\\v_{y:D3}\\{x:D3}_Region_S.dat"));
                if(!archive.TryFind(regionPath,out var entry)){missing++;continue;}
                if(entry.DecodedSize>MaxWorldRegionBytes-size)throw new InvalidDataException("map_resource_budget_exceeded");
                CheckBudget(entry.DecodedSize,MaxWorldRegionBytes,ref resourceBytes);
                byte[] data=archive.Extract(entry);
                size+=data.Length;
                regions.Add(data); // Opaque held bytes only: no region payload parsing.
            }
            if(regions.Count==0)
            {
                if(required)throw new InvalidDataException("map_has_no_server_regions");
                RecordUnavailable("server_regions_missing");return;
            }
            var info=new TransferWorldInfo(map,stem!,Hash(wor),regions.Count,missing,size,
                "GS script coordinates retained; region conversion/collision unproven");
            catalog._worlds.Add(map,new(info,wor,regions));
            catalog._availability.Add(map,new(map,stem,"held",stems.Length,enabled.Length,flag,info));

            void RecordUnavailable(string status)=>catalog._availability.Add(map,new(map,stem,status,stems.Length,enabled.Length,flag,null));
        }
    }

    public IReadOnlyList<TransferWorldInfo> Snapshot(){lock(_gate){Guard();return _worlds.Values.Select(w=>w.Info).OrderBy(w=>w.Map).ToArray();}}
    public IReadOnlyList<TransferWorldAvailability> SnapshotAvailability(){lock(_gate){Guard();return _availability.Values.OrderBy(w=>w.Map).ToArray();}}
    internal bool IsActive(int map){lock(_gate)return !_disposed&&_worlds.ContainsKey(map);}
    internal void Admit(int map,Action action)
    {
        lock(_gate){Guard();if(!_worlds.ContainsKey(map))throw new InvalidOperationException("world_not_held");_borrowed++;try{action();}finally{_borrowed--;}}
    }
    public void Dispose(){lock(_gate){if(_disposed)return;if(_borrowed!=0)throw new InvalidOperationException("world_resource_borrow_active");_worlds.Clear();_availability.Clear();_disposed=true;}}
    private void Guard(){ObjectDisposedException.ThrowIf(_disposed,this);}
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static bool OneValue(byte[][] values)=>values.Length>0&&values.All(value=>value.AsSpan().SequenceEqual(values[0]));

    private static int[] NormalizeAdditionalWorlds(IReadOnlyCollection<int>? additionalWorlds)
    {
        if(additionalWorlds is null)return [];
        if(additionalWorlds.Count>MaxAdditionalWorlds)throw new ArgumentOutOfRangeException(nameof(additionalWorlds),"map_request_count_exceeded");
        HashSet<int> normalized=[];
        int count=0;
        foreach(int map in additionalWorlds)
        {
            if(++count>MaxAdditionalWorlds)throw new ArgumentOutOfRangeException(nameof(additionalWorlds),"map_request_count_exceeded");
            if(map<=0)throw new ArgumentOutOfRangeException(nameof(additionalWorlds),"map_request_id_invalid");
            normalized.Add(map);
        }
        return normalized.Order().ToArray();
    }
    private static byte[] ReadMetadata(Recovered_KapkArchive archive,ReadOnlySpan<byte> path,ref long resourceBytes)
    {
        if(!archive.TryFind(path,out var entry))throw new InvalidDataException("map_metadata_missing");
        CheckBudget(entry.DecodedSize,MaxMetadataBytes,ref resourceBytes);
        return archive.Extract(entry);
    }
    private static void CheckBudget(uint bytes,long memberLimit,ref long resourceBytes)
    {
        if(bytes>memberLimit||bytes>MaxTotalResourceBytes-resourceBytes)throw new InvalidDataException("map_resource_budget_exceeded");
        resourceBytes+=bytes;
    }
    private static byte[][] IniValues(byte[] bytes,string section,string key)
    {
        string? current=null;
        List<byte[]> matches=[];
        // Match byte-preserving text first; unrelated source comments may not be valid GBK.
        ReadOnlySpan<byte> text=bytes;
        if(text.StartsWith(new byte[]{0xef,0xbb,0xbf}))text=text[3..];
        foreach(string raw in Encoding.Latin1.GetString(text).Split('\n'))
        {
            string line=raw.Trim(' ','\t','\r');if(line.Length==0||line.StartsWith(';'))continue;
            if(line.StartsWith('[')&&line.EndsWith(']')){current=line[1..^1];continue;}
            int equals=line.IndexOf('=');if(current!=section||equals<0||line[..equals].Trim(' ','\t')!=key)continue;
            matches.Add(Encoding.Latin1.GetBytes(line[(equals+1)..].Trim(' ','\t','\r')));
        }
        return matches.ToArray();
    }
}

