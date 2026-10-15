using Jianxia2.BusinessScripts;
using Recovered.GS.Configuration;
using System.Text;
using System.Security.Cryptography;
byte[] path=Convert.FromHexString("5C7363726970745C6F6E6C696E655CB4BABDDABBEEB6AF5C6E6577796561725F686561642E6C7561");
byte[] original=File.ReadAllBytes(args[5]);
if(original.Length!=1795||Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant()!="b2619639b19e7e8d8089400397e7559aa3e90215ee6dbccc708bf315b4042d06")throw new InvalidDataException("original_newyear_source_identity");
byte[] QuotePath(byte[] value)=>value.SelectMany(b=>b==92?new byte[]{92,92}:new byte[]{b}).ToArray();
byte[] root=Encoding.ASCII.GetBytes("Include(\"").Concat(QuotePath(path)).Concat(Encoding.ASCII.GetBytes("\"); Include(\"")).Concat(QuotePath(path)).Concat(Encoding.ASCII.GetBytes("\"); assert(NEWYEAR_SWITCH==1); assert(type(Check_Date)=='function')")).ToArray();
var prior=new New_FixedConstructionSources(args[0],args[1],args[2],args[3]);
using var globals=new New_FreshTaskGlobalValues();
using var ini=new New_VnChangeIniCache(args[4]);
int reads=0;
using var vm=New_FixedLuaModuleLoader.CreateFixedByteCatalog(p=>{
 if(p.SequenceEqual(Encoding.ASCII.GetBytes(@"\test\fixed-newyear.lua")))return root;
 if(p.SequenceEqual(path)){reads++;return original;}
 if(p.Any(b=>b>127||b==0))throw new NotSupportedException("unlisted_original_byte_path");
 return prior.Read(Encoding.ASCII.GetString(p));
},globals);
vm.EnableVerifiedIni(ini);
vm.Load(@"\test\fixed-newyear.lua");
if(reads!=1)throw new InvalidDataException("original_include_hash_dedup");
Console.WriteLine($"PASS full original GBK newyear Include / exact source identity / bytes retained / dedup / real global dependencies ({vm.ModuleCount} modules); no business function invoked");
