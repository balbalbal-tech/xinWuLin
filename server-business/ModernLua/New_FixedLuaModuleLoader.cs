using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Construction-only owner. Native module graph preserves live Lua references.
// The source provider must return verified fixed sources, not arbitrary user code.
public sealed partial class New_FixedLuaModuleLoader : IDisposable
{
    private readonly object _gate=new();
    private readonly Func<byte[],byte[]> _read;
    private readonly TimeProvider _clock;
    private readonly TimeZoneInfo _zone;
    private readonly SourceCallback _source;
    private readonly DateCallback _date;
    private readonly GlobalCallback _global;
    private readonly New_FreshTaskGlobalValues _globalValues;
    private IntPtr _handle;
    private Exception? _failure;
    private bool _active,_faulted;
    public New_FixedLuaModuleLoader(Func<string,byte[]> read,New_FreshTaskGlobalValues globalValues,TimeProvider? clock=null,TimeZoneInfo? zone=null)
        : this(AsciiCatalog(read),globalValues,clock,zone,true) { }
    // The caller supplies a finite original-byte catalog; no text transcoding occurs.
    public static New_FixedLuaModuleLoader CreateFixedByteCatalog(Func<byte[],byte[]> verifiedRead,New_FreshTaskGlobalValues globalValues,TimeProvider? clock=null,TimeZoneInfo? zone=null)
        => new(verifiedRead,globalValues,clock,zone,true);
    private New_FixedLuaModuleLoader(Func<byte[],byte[]> read,New_FreshTaskGlobalValues globalValues,TimeProvider? clock,TimeZoneInfo? zone,bool fixedCatalog)
    {
        _read=read??throw new ArgumentNullException(nameof(read));_clock=clock??TimeProvider.System;_zone=zone??TimeZoneInfo.Local;
        _globalValues=globalValues??throw new ArgumentNullException(nameof(globalValues));
        _source=ReadSource;_date=ReadDate;_global=AccessGlobal;
        try{_handle=Native.Create(_source,_date,_global,IntPtr.Zero);}
        catch(EntryPointNotFoundException ex){throw new InvalidOperationException("module_loader_native_local_ymd_required: rebuild fixed_module_lua with the matching managed sources; Windows build_native_windows.py requires --with-module-loader",ex);}
        if(_handle==IntPtr.Zero)throw new InvalidOperationException("module_loader_create_failed");
    }
    private static Func<byte[],byte[]> AsciiCatalog(Func<string,byte[]> read)
    {
        ArgumentNullException.ThrowIfNull(read);
        return bytes => {if(bytes.Any(b=>b>127))throw new NotSupportedException("module_dependency_path_domain");return read(Encoding.ASCII.GetString(bytes));};
    }
    public int Load(string exactRoot)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted)throw new InvalidOperationException("module_loader_phase_closed");
            if(string.IsNullOrEmpty(exactRoot)||exactRoot.Length>511||exactRoot.Any(c=>c>127||c==0))throw new NotSupportedException("module_root_path_domain");
            _active=true;
            try{int status=Native.Load(_handle,exactRoot,out int id);if(status!=0){_faulted=true;throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);}_loadedRoots.TryAdd(id,exactRoot);return id;}
            finally{_active=false;GC.KeepAlive(_source);GC.KeepAlive(_date);GC.KeepAlive(_global);}
        }
    }
    public int ModuleCount {get {lock(_gate){ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);if(_active)throw new InvalidOperationException("module_loader_active");return Native.Count(_handle);}}}
    private int ReadSource(IntPtr context,IntPtr path,nuint length,IntPtr output,nuint capacity,out nuint written)
    {
        written=0;
        try
        {
            if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero||path==IntPtr.Zero||output==IntPtr.Zero||length==0||length>511)throw new InvalidOperationException("module_source_owner");
            byte[] name=new byte[(int)length];Marshal.Copy(path,name,0,name.Length);
            if(name.Any(b=>b==0))throw new NotSupportedException("module_dependency_path_domain");
            byte[] bytes=_read(name);
            if((nuint)bytes.Length>capacity)throw new InvalidDataException("module_source_budget");
            Marshal.Copy(bytes,0,output,bytes.Length);written=(nuint)bytes.Length;return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    private int ReadDate(IntPtr context,out long value,out int second,out int weekDay)
    {
        value=0;second=0;weekDay=0;
        try{if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero)throw new InvalidOperationException("module_date_owner");DateTimeOffset local=TimeZoneInfo.ConvertTime(_clock.GetUtcNow(),_zone);value=long.Parse(local.ToString("yyyyMMdd",CultureInfo.InvariantCulture),CultureInfo.InvariantCulture);second=local.Second;weekDay=(int)local.DayOfWeek;return 0;}
        catch(Exception ex){_failure=ex;return 1;}
    }
    private int AccessGlobal(IntPtr context,int write,int key,int value,out int result)
    {
        result=0;
        try{if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero||write is <0 or >1)throw new InvalidOperationException("module_global_owner");result=_globalValues.Access(write!=0,key,value);return 0;}
        catch(Exception ex){_failure=ex;return 1;}
    }
    public void Dispose(){lock(_gate){if(_active)throw new InvalidOperationException("module_loader_active_dispose");if(_handle==IntPtr.Zero)return;Native.Close(_handle);_handle=IntPtr.Zero;GC.KeepAlive(_source);GC.KeepAlive(_date);GC.KeepAlive(_global);}}
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int SourceCallback(IntPtr context,IntPtr path,nuint length,IntPtr output,nuint capacity,out nuint written);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int DateCallback(IntPtr context,out long value,out int second,out int weekDay);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int GlobalCallback(IntPtr context,int write,int key,int value,out int result);
    private static class Native
    {
        private const string Library="fixed_module_lua";
        [DllImport(Library,EntryPoint="module_loader_create_local_ymd",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Create(SourceCallback source,DateCallback date,GlobalCallback global,IntPtr context);
        [DllImport(Library,EntryPoint="module_loader_load",CallingConvention=CallingConvention.Cdecl)]internal static extern int Load(IntPtr vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,out int id);
        [DllImport(Library,EntryPoint="module_loader_error",CallingConvention=CallingConvention.Cdecl)]internal static extern IntPtr Error(IntPtr vm);
        [DllImport(Library,EntryPoint="module_loader_count",CallingConvention=CallingConvention.Cdecl)]internal static extern int Count(IntPtr vm);
        [DllImport(Library,EntryPoint="module_loader_close",CallingConvention=CallingConvention.Cdecl)]internal static extern void Close(IntPtr vm);
    }
}
