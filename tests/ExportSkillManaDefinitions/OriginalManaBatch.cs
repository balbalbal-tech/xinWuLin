// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Globalization;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;

// Offline source-only reader. Manifest never grants runtime skill execution.
internal static class OriginalManaBatch
{
 internal static byte[] Pinned(string root,JsonElement entry)
 {
  var path=Path.GetFullPath(Path.Combine(root,entry.GetProperty("localPath").GetString()!));
  if(!path.StartsWith(Path.GetFullPath(root)+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new InvalidDataException("mana_source_path");
  using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  long length=stream.Length;
  if(length is <1 or >4194304)throw new InvalidDataException("mana_source_size");
  var bytes=new byte[checked((int)length)];
  try{stream.ReadExactly(bytes);}
  catch(EndOfStreamException e){throw new InvalidDataException("mana_source_changed",e);}
  if(stream.ReadByte()!=-1)throw new InvalidDataException("mana_source_changed");
  return bytes.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?bytes[3..]:bytes;
 }
 private static readonly string[] Categories = ["SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_COST_ATTRIB", "SKILL_LEVEL_MISSLE_ATTRIB", "SKILL_MAGIC_DAMAGE_ATTRIB", "SKILL_MAGIC_STATE_ATTRIB", "SKILL_MAGIC_IMME_ATTRIB"];
 // Retain the existing strict L1 MP consumer. Reading more data grants no skill capability.
 internal static int Query(byte[] helper,byte[] script)=>Query(helper,script,1,1);
 // Legal source levels only; identical strict MP shape and 16-query budget.
 internal static int Query(byte[] helper,byte[] script,int level,int sourceMaximumLevel)
  =>ReadManaPointCost(EnumerateCategory(helper,script,"SKILL_LEVEL_COST_ATTRIB",level,sourceMaximumLevel,16),1,1000000,"mana_source_cost_shape")
    ??throw new InvalidDataException("mana_source_missing_cost");
 // Preserve each source reader's own numeric domain and missing-cost policy.
 // Enumerate lazily: malformed/duplicate records stop before any further Lua query.
 internal static int? ReadManaPointCost(IEnumerable<string> records,int minimum,int maximum,string shapeError)
 {
  if(minimum<0||maximum<minimum)throw new ArgumentOutOfRangeException(nameof(minimum));
  int? amount=null;
  foreach(string record in records)
  {
   var fields=record.Split(',');
   if(amount is not null||fields.Length!=2||fields[0]!="cost_mana_point"||!int.TryParse(fields[1],NumberStyles.None,CultureInfo.InvariantCulture,out int cost)||cost<minimum||cost>maximum)
    throw new InvalidDataException(shapeError);
   amount=cost;
  }
  return amount;
 }
 // Caller supplies already bounded source bytes, just like the original Query entry.
 // Records are original helper results, not inferred cooldown milliseconds or damage applications.
 internal static IReadOnlyList<string> ReadCategory(byte[] helper,byte[] script,string category,int level,int sourceMaximumLevel,int maximumRecords=64)
  => EnumerateCategory(helper,script,category,level,sourceMaximumLevel,maximumRecords).ToList().AsReadOnly();
 // One source load and one VM for all six categories, in original category order.
 // At most 64 queries/category (including terminator), 384 total; each query
 // retains the existing Lua instruction budget and no-world-API transport.
 internal static IReadOnlyList<(string Category,int Index,string Value)> ReadLevel(byte[] helper,byte[] script,int level,int sourceMaximumLevel,int maximumRecordsPerCategory=64)
 {
  if(maximumRecordsPerCategory is <1 or >64)
   throw new ArgumentOutOfRangeException(nameof(maximumRecordsPerCategory),"skill_source_query_domain");
  return ReadLevel(helper,script,level,sourceMaximumLevel,Enumerable.Repeat(maximumRecordsPerCategory,6).ToArray());
 }
 internal static IReadOnlyList<(string Category,int Index,string Value)> ReadLevel(byte[] helper,byte[] script,int level,int sourceMaximumLevel,IReadOnlyList<int> maximumRecordsByCategory)
 {
  if(sourceMaximumLevel is <1 or >1000||level<1||level>sourceMaximumLevel||maximumRecordsByCategory is null||maximumRecordsByCategory.Count!=6)
   throw new ArgumentOutOfRangeException(nameof(level),"skill_source_query_domain");
  int[] budgets=maximumRecordsByCategory.ToArray();
  if(budgets.Any(n=>n is <1 or >64)||budgets.Sum()>384)
   throw new ArgumentOutOfRangeException(nameof(maximumRecordsByCategory),"skill_source_query_budget");
  if(helper.Length is <1 or >65536||script.Length is <1 or >262144)
   throw new InvalidDataException("skill_source_input_budget");
  using var reader=new Reader(helper,script,0,level);
  var records=new List<(string Category,int Index,string Value)>();
  for(int category=0;category<Categories.Length;category++)
  {
   bool ended=false;
   for(int index=1;index<=budgets[category];index++)
   {
    byte[] result=reader.Query(category,index);
    if(result.Length==1&&result[0]==0){ended=true;break;}
    if(result.Any(b=>b is <32 or >126))throw new InvalidDataException("mana_source_non_ascii");
    records.Add((Categories[category],index,Encoding.ASCII.GetString(result)));
   }
   if(!ended)throw new InvalidDataException("mana_source_unterminated");
  }
  return records.AsReadOnly();
 }
 private static IEnumerable<string> EnumerateCategory(byte[] helper,byte[] script,string category,int level,int sourceMaximumLevel,int maximumRecords)
 {
  int categoryIndex=Array.IndexOf(Categories,category);
  if(categoryIndex<0||sourceMaximumLevel is <1 or >1000||level<1||level>sourceMaximumLevel||maximumRecords is <1 or >64)
   throw new ArgumentOutOfRangeException(nameof(category),"skill_source_query_domain");
  if(helper.Length is <1 or >65536||script.Length is <1 or >262144)
   throw new InvalidDataException("skill_source_input_budget");
  using var reader=new Reader(helper,script,categoryIndex,level);
  for(int i=1;i<=maximumRecords;i++)
  {
   var result=reader.Query(i);
   if(result.Length==1&&result[0]==0)yield break;
   if(result.Any(b=>b is <32 or >126))throw new InvalidDataException("mana_source_non_ascii");
   yield return Encoding.ASCII.GetString(result);
  }
  throw new InvalidDataException("mana_source_unterminated");
 }
 private sealed class Reader:IDisposable
 {
  private readonly LuaVm vm;private readonly int level;private int category;private int index,reads;private byte[]? reply;private bool running;
  internal Reader(byte[] helper,byte[] script,int category,int level)
  {
   this.category=category;this.level=level;
   vm=new LuaVm(Transport,2*1024*1024,100000);
   var prefix="function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\nfunction Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
   var suffix="\nfunction OnDeath() local categories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}; local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(categories[c+1],i,l); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
   using var output=new MemoryStream();output.Write(Encoding.ASCII.GetBytes(prefix));output.Write(helper);output.Write(Encoding.ASCII.GetBytes("\nend\n"));output.Write(script);output.Write(Encoding.ASCII.GetBytes(suffix));
   try{var loaded=vm.Load(output.ToArray());if(!loaded.Success)throw new InvalidDataException("mana_source_load:"+loaded.Error);}catch{vm.Dispose();throw;}
  }
  internal byte[] Query(int i)=>Query(category,i);
  internal byte[] Query(int category,int i)
  {
   if(running||category is <0 or >5||i is <1 or >64)
    throw new InvalidOperationException("skill_source_query_domain");
   this.category=category;
   index=i;reads=0;reply=null;running=true;
   try{var result=vm.Run(1);if(!result.Success||reads!=3||reply is null)throw new InvalidDataException("mana_source_query:"+result.Error);return reply;}finally{running=false;}
  }
  private HostReply Transport(HostCall call)
  {
   if(!running||call.Player!=1)throw new NotSupportedException("mana_source_no_gameplay");
   if(call.Operation==1&&call.A==reads+1&&call.B==0&&call.C==0&&call.D==0&&reads<3&&reply is null){reads++;return new(reads switch{1=>category,2=>index,3=>level,_=>throw new InvalidDataException("skill_source_argument_count")});}
   if(call.Operation==4&&reads==3&&reply is null&&call.Message.Length is >0 and <=319){reply=call.Message.ToArray();return new();}
   throw new NotSupportedException("mana_source_no_host_operation");
  }
  public void Dispose()=>vm.Dispose();
 }
}
