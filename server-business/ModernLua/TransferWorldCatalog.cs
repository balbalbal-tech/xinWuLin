using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;

namespace Jianxia2.BusinessScripts;

public sealed record TransferWorldInfo(int Map,string Stem,string WorSha256,int PresentRegions,int MissingRegions,long RegionBytes,string CoordinateSpace);

/// <summary>Four finite, actually held data resources. Not a terrain collision
/// engine, original KSubWorld startup, NPC template parser or ServerReady flag.</summary>
public sealed class TransferWorldCatalog : IDisposable
{
    public const string PackageSha256="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585";
    private const int PackageBytes=27_162_910;
    private readonly object _gate=new();
    private readonly Dictionary<int,HeldWorld> _worlds=[];
    private bool _disposed;
    private int _borrowed;
    private sealed record HeldWorld(TransferWorldInfo Info,byte[] Wor,List<byte[]> Regions);
    private TransferWorldCatalog(){}

    public static TransferWorldCatalog Load(string packagePath)
    {
        byte[] bytes=new byte[PackageBytes];
        using(var stream=new FileStream(packagePath,FileMode.Open,FileAccess.Read,FileShare.Read))
        {stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw new InvalidDataException("map_package_size_mismatch");}
        if(Hash(bytes)!=PackageSha256)throw new InvalidDataException("map_package_hash_mismatch");
        var archive=new Recovered_KapkArchive(bytes);var catalog=new TransferWorldCatalog();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);Encoding gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] list=archive.Read("\\maps\\map_list.ini"u8),worldset=archive.Read("\\maps\\worldset_1.ini"u8);
        var paths=new Dictionary<int,string>{{100,"江南区\\泉州"},{713,"世界地图\\青水村"},{718,"世界地图\\盈民村"},{723,"世界地图\\岚岳村"}};
        foreach(var pair in paths)
        {
            string id=pair.Key.ToString(CultureInfo.InvariantCulture);byte[] stem=IniValue(list,"List",id);
            if(!stem.AsSpan().SequenceEqual(gbk.GetBytes(pair.Value)) || !IniValue(worldset,"WorldList","World_"+id).AsSpan().SequenceEqual("1"u8))
                throw new InvalidDataException("map_source_assignment_mismatch");
            string path="\\maps\\"+pair.Value;byte[] wor=archive.Read(gbk.GetBytes(path+".wor"));
            string rectText=Encoding.ASCII.GetString(IniValue(wor,"MAIN","rect"));int[] rect=rectText.Split(',').Select(v=>int.Parse(v,CultureInfo.InvariantCulture)).ToArray();
            if(rect.Length!=4||rect.Any(n=>n<0||n>999)||rect[2]<rect[0]||rect[3]<rect[1]||(rect[2]-rect[0]+1)*(rect[3]-rect[1]+1)>1024)
                throw new InvalidDataException("map_region_rectangle_invalid");
            List<byte[]> regions=[];int missing=0;long size=0;
            for(int y=rect[1];y<=rect[3];y++)for(int x=rect[0];x<=rect[2];x++)
            {
                byte[] regionPath=gbk.GetBytes(path+string.Create(CultureInfo.InvariantCulture,$"\\v_{y:D3}\\{x:D3}_Region_S.dat"));
                if(!archive.TryFind(regionPath,out var entry)){missing++;continue;}
                byte[] data=archive.Extract(entry);size+=data.Length;if(size>4*1024*1024)throw new InvalidDataException("map_resource_budget_exceeded");regions.Add(data);
            }
            if(regions.Count==0)throw new InvalidDataException("map_has_no_server_regions");
            catalog._worlds.Add(pair.Key,new(new(pair.Key,pair.Value,Hash(wor),regions.Count,missing,size,"GS script coordinates retained; region conversion/collision unproven"),wor,regions));
        }
        return catalog;
    }
    public IReadOnlyList<TransferWorldInfo> Snapshot(){lock(_gate){Guard();return _worlds.Values.Select(w=>w.Info).OrderBy(w=>w.Map).ToArray();}}
    internal bool IsActive(int map){lock(_gate)return !_disposed&&_worlds.ContainsKey(map);}
    internal void Admit(int map,Action action)
    {
        lock(_gate){Guard();if(!_worlds.ContainsKey(map))throw new InvalidOperationException("world_not_held");_borrowed++;try{action();}finally{_borrowed--;}}
    }
    public void Dispose(){lock(_gate){if(_disposed)return;if(_borrowed!=0)throw new InvalidOperationException("world_resource_borrow_active");_worlds.Clear();_disposed=true;}}
    private void Guard(){ObjectDisposedException.ThrowIf(_disposed,this);}
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static byte[] IniValue(byte[] bytes,string section,string key)
    {
        string? current=null;List<string> matches=[];
        foreach(string raw in Encoding.Latin1.GetString(bytes).Split('\n'))
        {
            string line=raw.Trim(' ','\t','\r');if(line.Length==0||line.StartsWith(';'))continue;
            if(line.StartsWith('[')&&line.EndsWith(']')){current=line[1..^1];continue;}
            int equals=line.IndexOf('=');if(current!=section||equals<0||line[..equals].Trim(' ','\t')!=key)continue;
            matches.Add(line[(equals+1)..].Trim(' ','\t','\r'));
        }
        if(matches.Count!=1)throw new InvalidDataException("map_ini_key_missing_or_ambiguous");return Encoding.Latin1.GetBytes(matches[0]);
    }
}
