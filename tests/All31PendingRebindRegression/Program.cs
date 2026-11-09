using System.Reflection;
using System.Runtime.Loader;
static class Program
{
 static void Main(string[] args)
 {
  if(args.Length!=2)throw new ArgumentException("verified assembly directory and real registry required");
  var directory=Path.GetFullPath(args[0]);
  AssemblyLoadContext.Default.Resolving+=(_,name)=>{var path=Path.Combine(directory,name.Name+".dll");return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;};
  Probe.Run(args[1]);
 }
}
