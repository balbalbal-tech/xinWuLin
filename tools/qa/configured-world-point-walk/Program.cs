using System.Reflection;
using System.Runtime.Loader;
internal static class Program
{
    public static async Task Main()
    {
        string bin=Environment.GetEnvironmentVariable("HOST_BIN")??throw new Exception("HOST_BIN required");
        AssemblyLoadContext.Default.Resolving+=(_,name)=>
        {
            string path=Path.Combine(bin,name.Name+".dll");
            return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;
        };
        await SceneHost.Run();
    }
}
