namespace Jianxia2.BusinessScripts;

// Finite original startup domain: 8A35C3 sets its flag without inserting into
// the freshly constructed Lua_mapFuncLib. No dynamic registration is exposed.
public sealed class New_OriginalStartupFunctionLibraries : IDisposable
{
    private readonly object _gate=new();
    private readonly Dictionary<string,object> _registered=new(StringComparer.Ordinal);
    private bool _closed;
    internal int Lookup(string name)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_closed,this);
            if(name is not ("FILESYS" or "SETTING"))throw new NotSupportedException("startup_library_name_outside_verified_domain");
            if(_registered.TryGetValue(name,out _))throw new NotSupportedException("startup_library_registration_requires_original_provider");
            return 0;
        }
    }
    public void Dispose(){lock(_gate){_closed=true;_registered.Clear();}}
}
