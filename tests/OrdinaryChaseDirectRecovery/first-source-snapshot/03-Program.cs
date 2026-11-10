using System.Runtime.Loader;
static class Program
{
 static void Main(string[] args){if(args.Length!=1||args[0] is not("Baseline" or "Candidate"))throw new ArgumentException("fixed phase");var root=Path.GetFullPath("tests/OrdinaryChaseDirectRecovery");AssemblyLoadContext.Default.Resolving+=(_,n)=>n.Name=="Jianxia2.Shared"?AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(root,"donor/Jianxia2.Shared.dll")):null;Identity.Verify(root,args[0]);Probe.Run(root,args[0]);}
}
