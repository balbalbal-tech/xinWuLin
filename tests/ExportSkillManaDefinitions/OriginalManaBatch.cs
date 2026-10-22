using System.Globalization;
using System.Security.Cryptography;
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
  var bytes=File.ReadAllBytes(path);var sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
  var header=Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0");
  var blob=Convert.ToHexString(SHA1.HashData(header.Concat(bytes).ToArray())).ToLowerInvariant();
  if(bytes.Length!=entry.GetProperty("bytes").GetInt32()||sha!=entry.GetProperty("sha256").GetString()||blob!=entry.GetProperty("gitBlob").GetString())throw new InvalidDataException("mana_source_identity");
  return bytes;
 }
 internal static int Query(byte[] helper,byte[] script)
 {
  // Only the source cost category is queried. Includes are pinned to helper;
  // no damage/missile/state/owner/world operation is available.
  using var reader=new Reader(helper,script);int? amount=null;
  for(int i=1;i<=16;i++)
  {
   var result=reader.Query(i);
   if(result.Length==1&&result[0]==0)return amount??throw new InvalidDataException("mana_source_missing_cost");
   if(result.Any(b=>b is <32 or >126))throw new InvalidDataException("mana_source_non_ascii");
   var fields=Encoding.ASCII.GetString(result).Split(',');
   if(amount is not null||fields.Length!=2||fields[0]!="cost_mana_point"||!int.TryParse(fields[1],NumberStyles.None,CultureInfo.InvariantCulture,out int cost)||cost is <=0 or >1000000)throw new InvalidDataException("mana_source_cost_shape");
   amount=cost;
  }
  throw new InvalidDataException("mana_source_unterminated");
 }
 private sealed class Reader:IDisposable
 {
  private readonly LuaVm vm;private int index,reads;private byte[]? reply;private bool running;
  internal Reader(byte[] helper,byte[] script)
  {
   vm=new LuaVm(Transport,2*1024*1024,100000);
   var prefix="function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\nfunction Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
   var suffix="\nfunction OnDeath() local i=GetTask(1); local r=GetSkillLevelData('SKILL_LEVEL_COST_ATTRIB',i,1); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
   using var output=new MemoryStream();output.Write(Encoding.ASCII.GetBytes(prefix));output.Write(helper);output.Write(Encoding.ASCII.GetBytes("\nend\n"));output.Write(script);output.Write(Encoding.ASCII.GetBytes(suffix));
   try{var loaded=vm.Load(output.ToArray());if(!loaded.Success)throw new InvalidDataException("mana_source_load:"+loaded.Error);}catch{vm.Dispose();throw;}
  }
  internal byte[] Query(int i)
  {
   index=i;reads=0;reply=null;running=true;
   try{var result=vm.Run(1);if(!result.Success||reads!=1||reply is null)throw new InvalidDataException("mana_source_query:"+result.Error);return reply;}finally{running=false;}
  }
  private HostReply Transport(HostCall call)
  {
   if(!running||call.Player!=1)throw new NotSupportedException("mana_source_no_gameplay");
   if(call.Operation==1&&call.A==1&&call.B==0&&call.C==0&&call.D==0&&reads==0&&reply is null){reads++;return new(index);}
   if(call.Operation==4&&reads==1&&reply is null&&call.Message.Length is >0 and <=319){reply=call.Message.ToArray();return new();}
   throw new NotSupportedException("mana_source_no_host_operation");
  }
  public void Dispose()=>vm.Dispose();
 }
}
