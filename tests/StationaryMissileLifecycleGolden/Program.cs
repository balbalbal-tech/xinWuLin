using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
var path=Path.GetFullPath(args[0]);var directory=Path.GetDirectoryName(path)!;
AssemblyLoadContext.Default.Resolving += (context,name)=>File.Exists(Path.Combine(directory,name.Name+".dll"))?context.LoadFromAssemblyPath(Path.Combine(directory,name.Name+".dll")):null;
var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
var lines=new List<string>();
foreach(var name in new[]{"Jianxia2.BusinessHost.ActiveSkills.WeituoMissileSource","Jianxia2.BusinessHost.MobileWenshuCollision","Jianxia2.BusinessHost.ActiveSkills.DaxumiMissileSource"})
{
 var method=assembly.GetType(name,true)!.GetMethod("InspectTick",BindingFlags.Static|BindingFlags.NonPublic)!;
 foreach(int s in new[]{-1,0,1,2})foreach(int o in new[]{-1,0,1,2})foreach(long d in new[]{-1L,0L,10L,long.MaxValue-20})
 foreach(long offset in new[]{-1L,0L,1L,2L,3L,4L,5L,6L,7L,8L,9L,10L,12L,13L,14L,15L,16L,19L,20L})
 {
  long f=checked(d+offset);long?[] states={null,-1,d,d+1,f-1,f,f==long.MaxValue?f:f+1};
  foreach(long? a in states)foreach(long? c in states)
  {
   string result;try{result="value:"+method.Invoke(null,new object?[]{s,o,d,f,a,c});}catch(TargetInvocationException e){result=e.InnerException!.GetType().FullName+":"+e.InnerException.Message;}
   lines.Add($"{name}|{s}|{o}|{d}|{f}|{a}|{c}|{result}\n");
  }
 }
}
Console.WriteLine($"{lines.Count} {Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Concat(lines)))).ToLowerInvariant()}");
