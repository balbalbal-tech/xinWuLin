using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
if(args.Length is not(2 or 3))throw new ArgumentException("Host.dll output");
string bin=Path.GetDirectoryName(Path.GetFullPath(args[0]))!;
AssemblyLoadContext.Default.Resolving+=(context,name)=>File.Exists(Path.Combine(bin,name.Name+".dll"))?context.LoadFromAssemblyPath(Path.Combine(bin,name.Name+".dll")):null;
var asm=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
var output=new SortedDictionary<string,JsonElement>();
foreach(string name in new[]{"BladeRootCombatDefinitions","BladeRootEnduranceDefinitions"})
{
 var type=asm.GetType("Jianxia2.BusinessHost.ActiveSkills."+name,true)!;
 var properties=type.GetProperties(BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public);
 bool has44=properties.Any(p=>p.Name=="Catalog44All");
 foreach(var property in properties.Where(p=>p.Name.StartsWith("Catalog")&&p.Name.EndsWith("All")||p.Name=="All"&&!has44))
 {
  object value=property.GetValue(null)!;output.Add(name+"."+(property.Name=="All"?"Catalog44All":property.Name),JsonSerializer.SerializeToElement(value,value.GetType()));
 }
}
File.WriteAllText(args[1],JsonSerializer.Serialize(output,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("PASS exported "+output.Count+" frozen full catalog records");

if(args.Length==3)
{
 var type=asm.GetType("Jianxia2.BusinessHost.MobileBladeRootCombatPolicy",true)!;
 var fields=type.GetFields(BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public).Where(f=>f.Name.StartsWith("Legacy")||f.Name is "Hash" or "FieldHash" or "EnduranceHash" or "Version" or "FieldVersion" or "EnduranceVersion");
 var frozen=new SortedDictionary<string,object?>();foreach(var f in fields)frozen.Add(f.Name,f.GetValue(null));
 File.WriteAllText(args[2],JsonSerializer.Serialize(frozen,new JsonSerializerOptions{WriteIndented=true})+"\n");
}
