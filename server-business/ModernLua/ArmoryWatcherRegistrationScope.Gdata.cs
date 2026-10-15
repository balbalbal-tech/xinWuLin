using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed class ArmoryGdataImportOptions
{
    internal Action<string> Print {get;}
    internal Action<string> WriteLog {get;}
    public ArmoryGdataImportOptions(Action<string> print,Action<string> writeLog)
    {ArgumentNullException.ThrowIfNull(print);ArgumentNullException.ThrowIfNull(writeLog);Print=print;WriteLog=writeLog;}
}
public sealed record ArmoryGdataImportSnapshot(int RoutedImports,int TargetFunctions,bool OptionalImportCallbackPresent,bool ExportCompleted,bool ModuleCompleted);

public sealed partial class ArmoryWatcherRegistrationScope
{
    private readonly ArmoryGdataImportOptions? _gdataOptions;
    private GetGdataCallback? _getGdataCallback;
    private GdataLogCallback? _gdataLogCallback;
    private byte[]? _gdataExpectedCode;
    private bool _gdataImported,_diagnosingGdata;
    private int _gdataRoutes;
    private void PrepareGdataImport(string directory)
    {
        var source=VerifiedArmoryGdataEntry.Read(directory);
        _gdataExpectedCode=[..Encoding.ASCII.GetBytes("gDebug = "),..source.Expression];
        _getGdataCallback=OnGetGdata;_gdataLogCallback=OnGdataLog;
        try
        {
            _center!.PrepareGdataSeed(source.Center,source.Expression);
            Check(GdataModuleNative.Support(_module!,source.Module,(nuint)source.Module.Length,_gdataExpectedCode,(nuint)_gdataExpectedCode.Length,_getGdataCallback,_gdataLogCallback,IntPtr.Zero));
        }
        catch(Exception ex)when(ex is EntryPointNotFoundException or DllNotFoundException)
        {throw new InvalidOperationException("armory_gdata_optional_native_api_unavailable",ex);}
    }
    private void CompleteGdataImport()
    {
        if(_gdataRoutes!=1)throw new InvalidOperationException("armory_gdata_route_count");
        Check(GdataModuleNative.Inspect(_module!,out int functions,out int callback));
        if(functions!=3||callback!=0)throw new InvalidOperationException("armory_gdata_import_domain");
        _gdataImported=true;
    }
    public ArmoryGdataImportSnapshot InspectGdataImport()
    {
        lock(_gate)
        {
            Guard();if(!_gdataImported||_diagnosingGdata)throw new InvalidOperationException("armory_gdata_not_ready");
            Check(GdataModuleNative.Inspect(_module!,out int functions,out int callback));
            return new(_gdataRoutes,functions,callback!=0,false,false);
        }
    }
    // Bounded diagnostic call of the real imported functions, using mandatory
    // real host sinks. It is not event Fire or an arbitrary Lua execution API.
    public void ShowImportedDebugMessage(string message,bool debugEnabled=false)
    {
        ArgumentNullException.ThrowIfNull(message);
        byte[] bytes=new UTF8Encoding(false,true).GetBytes(message);
        if(bytes.Length>4096||bytes.Contains((byte)0))throw new ArgumentOutOfRangeException(nameof(message));
        lock(_gate)
        {
            Guard();if(!_gdataImported||_diagnosingGdata)throw new InvalidOperationException("armory_gdata_not_ready");
            _diagnosingGdata=true;
            try{Check(GdataModuleNative.Show(_module!,bytes,(nuint)bytes.Length,debugEnabled?1:0));}
            finally{_diagnosingGdata=false;GC.KeepAlive(_getGdataCallback);GC.KeepAlive(_gdataLogCallback);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int GetGdataCallback(IntPtr context,IntPtr name,nuint nameLength,IntPtr target,nuint targetLength,IntPtr code,nuint capacity,out nuint length);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int GdataLogCallback(IntPtr context,int channel,IntPtr text,nuint length);
    private int OnGetGdata(IntPtr context,IntPtr name,nuint nl,IntPtr target,nuint tl,IntPtr output,nuint capacity,out nuint length)
    {
        length=0;
        try
        {
            if(context!=IntPtr.Zero||_disposed||!_initializing||_initialized||_gdataRoutes!=0||_module is null||_module.IsInvalid||_module.IsClosed||_center is null)
                throw new InvalidOperationException("armory_gdata_stale_route");
            string key=ReadAscii(name,nl,127),file=ReadAscii(target,tl,255);
            if(key!="gDebug"||file!=TargetFile)throw new InvalidOperationException("armory_gdata_route_domain");
            byte[] code=_center.GetVerifiedGdata(key,file);
            if(_gdataExpectedCode is null||!code.AsSpan().SequenceEqual(_gdataExpectedCode)||output==IntPtr.Zero||(nuint)code.Length>capacity)
                throw new InvalidOperationException("armory_gdata_code_identity");
            Marshal.Copy(code,0,output,code.Length);length=(nuint)code.Length;_gdataRoutes++;return 0;
        }
        catch(Exception ex){_callbackFailure=ex;return 1;}
    }
    private int OnGdataLog(IntPtr context,int channel,IntPtr text,nuint length)
    {
        try
        {
            if(context!=IntPtr.Zero||_disposed||!_diagnosingGdata||_gdataOptions is null||text==IntPtr.Zero||length>4096)
                throw new InvalidOperationException("armory_gdata_log_context");
            byte[] bytes=new byte[(int)length];Marshal.Copy(text,bytes,0,bytes.Length);
            string value=new UTF8Encoding(false,true).GetString(bytes);
            if(channel==1)_gdataOptions.Print(value);else if(channel==2)_gdataOptions.WriteLog(value);else throw new InvalidOperationException("armory_gdata_log_channel");
            return 0;
        }
        catch(Exception ex){_callbackFailure=ex;return 1;}
    }
    private static class GdataModuleNative
    {
        [DllImport("business_lua",EntryPoint="armory_gdata_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(ModuleHandle vm,byte[] source,nuint length,byte[] expected,nuint expectedLength,GetGdataCallback get,GdataLogCallback log,IntPtr context);
        [DllImport("business_lua",EntryPoint="armory_gdata_inspect",CallingConvention=CallingConvention.Cdecl)]internal static extern int Inspect(ModuleHandle vm,out int functions,out int callback);
        [DllImport("business_lua",EntryPoint="armory_gdata_show",CallingConvention=CallingConvention.Cdecl)]internal static extern int Show(ModuleHandle vm,byte[] message,nuint length,int debug);
    }
}
