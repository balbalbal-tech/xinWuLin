using Jianxia2.BusinessScripts;
using System.Text;
using System.Security.Cryptography;
using var globals=new New_FreshTaskGlobalValues();
byte[] Read(string p)
{
 if(p==@"\test\pack.lua")return Encoding.ASCII.GetBytes("""
assert(select('#',PackItemId())==1 and PackItemId()==0)
assert(PackItemId(2,1)==0)
assert(PackItemId(2,1,50018)==200150018)
assert(PackItemId('2','1','50018',999)==200150018)
assert(PackItemId(2.9,1.9,50018.9)==200150018)
assert(PackItemId(-1,1,50018)==-99849982)
assert(PackItemId(22,1,50018)==-2094817278)
assert(PackItemId(nil,{},'bad')==0)
assert(PackItemId(0,0,math.huge)==-2147483648)
assert(PackItemId(0,0,0/0)==-2147483648)
assert(PackItemId(0,0,2147483647)==2147483647)
Import("\\script\\ksgvn\\define\\define_item.lua")
assert(g_tbItemPackCfg[200150018].szType=='fashion_orn')
assert(g_tbItemPackCfg[200150019].szType=='fashion_horse')
""");
 var row=p switch {
 @"\script\ksgvn\define\define_item.lua"=>("script__ksgvn__define__define_item.lua","38bf22a6a8693ab2031bb453e555bdbc3050167f28f1e1021ab0b04b0c0cc199"),
 @"\script\ksgvn\constants.lua"=>("script__ksgvn__constants.lua","1b23fedfcbd33b649675148d19832dd1b0f902b4a15e1c23b0dd70110b1f1f0f"),
 _=>throw new NotSupportedException(p)};
 byte[] b=File.ReadAllBytes(Path.Combine(args[0],row.Item1));
 if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=row.Item2)throw new InvalidDataException("original_identity");return b;
}
using(var vm=new New_FixedLuaModuleLoader(Read,globals))
{
 vm.EnableVerifiedItemPacking();vm.Load(@"\test\pack.lua");
 if(vm.ModuleCount!=3)throw new Exception("actual_three_modules");
 try{vm.EnableVerifiedItemPacking();throw new Exception("late_install_allowed");}catch(InvalidOperationException){}
 Console.WriteLine("PASS 13 actual Lua assertions; whole original define_item/constants constructed; late install rejected");
}
using(var vm=new New_FixedLuaModuleLoader(_=>Encoding.ASCII.GetBytes("assert(PackItemId==nil)"),globals))vm.Load(@"\test\no_capability.lua");
Console.WriteLine("PASS capability remains absent unless explicitly installed");
