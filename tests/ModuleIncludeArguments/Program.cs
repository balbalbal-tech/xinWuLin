using Jianxia2.BusinessScripts;
using System.Text;
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
using var globals=new New_FreshTaskGlobalValues();
var reads=new List<string>();
string root=@"\fixture\root.lua";
string code="""
assert(select('#',Include())==0)
assert(select('#',Include(nil))==0)
assert(select('#',Include(false))==0)
assert(select('#',Include(true))==0)
assert(select('#',Include({}))==0)
assert(select('#',Include(function() end))==0)
assert(select('#',Include(''))==0)
assert(select('#',Include(string.char(0)..'ignored'))==0)
for i=1,300 do Include(nil); Include(''); Include({}) end
Include('VALID.LUA')
Include('valid.lua')
assert(child==1)
Include(123)
Include('123')
assert(number_child==1)
function verified() end
""";
using(var vm=new New_FixedLuaModuleLoader(path=>
{
 reads.Add(path);
 return Encoding.ASCII.GetBytes(path==root?code:path=="valid.lua"?"child=(child or 0)+1":path=="123"?"number_child=(number_child or 0)+1":throw new Exception("unexpected source read: "+path));
},globals))
{
 int id=vm.Load(root);vm.ValidateFunction(vm.CaptureFunction(id,"verified"));
 Check(true,"zero-result argument branches and valid continuation execute");
 Check(reads.SequenceEqual(new[]{root,"valid.lua","123"}),"no invalid-argument source reads; valid seen/lowercase/numeric behavior preserved");
 Check(vm.ModuleCount==1,"include does not construct extra module owners");
}
foreach(string bad in new[]{"Import(nil)","Include('x'..string.char(0)..'y')","Include('valid.lua',1)"})
{
 int calls=0;
 using var vm=new New_FixedLuaModuleLoader(_=>{calls++;return Encoding.ASCII.GetBytes(bad);},globals);
 bool rejected=false;try{vm.Load(root);}catch(InvalidOperationException){rejected=true;}
 Check(rejected&&calls==1,"existing Import/nonempty path subset rejection: "+bad);
}
Console.WriteLine($"PASS {checks} Include argument checks");
