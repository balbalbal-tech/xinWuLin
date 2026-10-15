using Jianxia2.BusinessScripts;
using System.Text;
using System.Security.Cryptography;
const string Empty=@"\script\ksgvn\define\define_award.lua";
byte[] original=File.ReadAllBytes(args[0]);
if(original.Length!=0||Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant()!="e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")throw new Exception("original_empty_identity");
using var globals=new New_FreshTaskGlobalValues();int reads=0;
using(var vm=new New_FixedLuaModuleLoader(p=>{
 if(p==Empty){reads++;return original;}
 if(p==@"\test\empty.lua")return Encoding.ASCII.GetBytes("""
value=7
Include("\\script\\ksgvn\\define\\define_award.lua")
Include("\\script\\ksgvn\\define\\define_award.lua")
assert(value==7)
Import("\\script\\ksgvn\\define\\define_award.lua")
Import("\\script\\ksgvn\\define\\define_award.lua")
assert(value==7)
""");
 throw new FileNotFoundException(p);
},globals))
{
 vm.Load(@"\test\empty.lua");
 if(reads!=2||vm.ModuleCount!=2)throw new Exception("include_import_empty_identity");
 vm.Load(Empty);if(reads!=2)throw new Exception("root_empty_cache");
}
using(var vm=new New_FixedLuaModuleLoader(p=>p==@"\test\missing.lua"?Encoding.ASCII.GetBytes("Include('missing.lua')"):throw new FileNotFoundException(p),globals))
{
 try{vm.Load(@"\test\missing.lua");throw new Exception("missing_accepted");}catch(InvalidOperationException){}
 try{vm.Load(Empty);throw new Exception("failed_owner_reused");}catch(InvalidOperationException){}
}
Console.WriteLine("PASS actual zero-byte original Include/Import/root cache; two source reads; existing state unchanged; missing source and failed-owner reuse rejected");
