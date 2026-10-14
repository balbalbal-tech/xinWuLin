using System.Text.Json;
using Jianxia2.Server.GS.MovementProbe;

if (args.Length != 2) throw new ArgumentException("usage: runner source-fixtures.json actual-results.json");
using var source = JsonDocument.Parse(File.ReadAllBytes(args[0]));
var root = source.RootElement;
RequireKeys(root,"schema","sourcePins","cases");
if (root.GetProperty("schema").GetInt32()!=1) throw new FormatException("fixture schema");
RequireKeys(root.GetProperty("sourcePins"),"6da1f2","6cf854");
var ids=new HashSet<string>(StringComparer.Ordinal);
var results=new List<object>();
foreach(var item in root.GetProperty("cases").EnumerateArray())
{
    RequireKeys(item,"id","input","regionCount","fields","expected","anchor");
    string id=item.GetProperty("id").GetString()!;
    if(!ids.Add(id)) throw new FormatException("duplicate case: "+id);
    var values=item.GetProperty("input").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
    if(values.Length!=7) throw new FormatException("input length");
    RequireKeys(item.GetProperty("expected"),"status","code","site","target","reads");
    var terrain=new FixtureTerrain(item.GetProperty("regionCount").GetInt32(),item.GetProperty("fields"));
    // Expectations are never fed into candidate or terrain. Record only actual observable results.
    var result=Recovered_MovementProbe.Probe(new(values[0],values[1],values[2],values[3],values[4],values[5],values[6]),terrain);
    int[]? target=result.Target is { } t ? [t.RegionIndex,t.GridX,t.GridY,t.FixedX,t.FixedY] : null;
    results.Add(new {id,status=result.Status.ToString(),code=result.SourceCode,site=result.SourceSite,target,reads=terrain.Reads.ToArray()});
}
File.WriteAllText(args[1],JsonSerializer.Serialize(new {schema=1,results},new JsonSerializerOptions {WriteIndented=true})+"\n");
Console.WriteLine($"Recorded {results.Count} actual cases. Run verify_source_oracle.py to accept/reject.");

static void RequireKeys(JsonElement e,params string[] keys)
{
    if(e.ValueKind!=JsonValueKind.Object) throw new FormatException("object required");
    string[] actual=e.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal).ToArray();
    if(!actual.SequenceEqual(keys.Order(StringComparer.Ordinal))) throw new FormatException("unexpected/duplicate/missing JSON field");
}

sealed class FixtureTerrain : IReadOnlyMovementTerrain
{
    public int RegionCount {get;}
    public List<string> Reads {get;}=[];
    readonly Dictionary<(int,string),Observed<int>> neighbors=[];
    readonly Dictionary<int,Observed<uint>[]> statics=[];
    readonly Dictionary<int,Observed<byte>[]> first=[];
    readonly Dictionary<int,Observed<byte>[]> second=[];
    public FixtureTerrain(int count,JsonElement fields)
    {
        RegionCount=count;
        var keys=new HashSet<string>();
        foreach(var f in fields.EnumerateArray())
        {
            string[] names=f.EnumerateObject().Select(p=>p.Name).Order(StringComparer.Ordinal).ToArray();
            if(!names.SequenceEqual(new[]{"index","kind","known","region","value"})) throw new FormatException("field schema");
            string kind=f.GetProperty("kind").GetString()!;int r=f.GetProperty("region").GetInt32();
            string index=f.GetProperty("index").ToString();
            if(!keys.Add($"{kind}:{r}:{index}")) throw new FormatException("duplicate terrain field");
            bool known=f.GetProperty("known").GetBoolean();
            if(kind=="neighbor")
            {
                if(!Enum.TryParse<NeighborAxis>(index,false,out var axis)||!Enum.IsDefined(axis)||axis.ToString()!=index)throw new FormatException("axis");
                neighbors[(r,index)]=new(known,f.GetProperty("value").GetInt32());continue;
            }
            int at=f.GetProperty("index").GetInt32();if(at<0||at>=512)throw new FormatException("index");
            if(kind=="static")
            {
                if(!statics.TryGetValue(r,out var data))statics[r]=data=new Observed<uint>[512];
                data[at]=new(known,f.GetProperty("value").GetUInt32());
            }
            else
            {
                var dict=kind switch {"1570"=>first,"1170"=>second,_=>throw new FormatException("field kind")};
                if(!dict.TryGetValue(r,out var data))dict[r]=data=new Observed<byte>[512];
                data[at]=new(known,f.GetProperty("value").GetByte());
            }
        }
    }
    public Observed<int> ReadNeighbor(int regionIndex,NeighborAxis axis)
    {Reads.Add($"neighbor:{regionIndex}:{axis}");return neighbors.GetValueOrDefault((regionIndex,axis.ToString()));}
    public Observed<uint> ReadStaticCell(int regionIndex,int gridX,int gridY)
    {Check(gridX,gridY);int at=gridX*32+gridY;Reads.Add($"static:{regionIndex}:{at}");return statics.TryGetValue(regionIndex,out var a)?a[at]:default;}
    public Observed<byte> ReadOverlay1570(int regionIndex,int gridX,int gridY)=>Read(first,"1570",regionIndex,gridX,gridY);
    public Observed<byte> ReadOverlay1170(int regionIndex,int gridX,int gridY)=>Read(second,"1170",regionIndex,gridX,gridY);
    Observed<byte> Read(Dictionary<int,Observed<byte>[]> dict,string kind,int r,int x,int y)
    {Check(x,y);int at=y*16+x;Reads.Add($"{kind}:{r}:{at}");return dict.TryGetValue(r,out var a)?a[at]:default;}
    static void Check(int x,int y){if(x<0||x>15||y<0||y>31)throw new InvalidOperationException("candidate requested unsafe cell");}
}
