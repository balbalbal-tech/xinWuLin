using System.Security.Cryptography;

namespace Jianxia2.BusinessScripts;

internal sealed record NormalSubsystemInitializationReceipt(string SourceBlob,string SourceSha256,uint Word,int SetterCalls);

// Recovered normal +18 word only. The separate +1C special switches are not
// represented by this owner. Readiness is NEW explicit finite-host admission.
internal sealed class RecoveredNormalSubsystemSwitch : IDisposable
{
    internal const string SourcePath=@"\script\system_switch_config.lua";
    internal const string SourceBlob="860467f047e1d1417d237bb230b218ddc4008504";
    internal const string SourceSha256="e8aba782e0b8e3dff1ef18374d0c37ef51e5c0de6151c321ce139b78ca981eee";
    private readonly object _gate=new();
    private readonly New_FixedLuaModuleLoader _loader;
    private readonly FixedLuaFunctionReference _initializer;
    private readonly Action<byte[]> _print;
    private uint _word; // BABCCE clears exactly the normal four-byte word.
    private bool _ready,_faulted,_disposed,_initializing;

    private RecoveredNormalSubsystemSwitch(New_FixedLuaModuleLoader loader,FixedLuaFunctionReference initializer,Action<byte[]> print)
    {_loader=loader;_initializer=initializer;_print=print;}

    internal static RecoveredNormalSubsystemSwitch Create(string directory,New_FreshTaskGlobalValues globals,Action<byte[]> print)
    {
        ArgumentNullException.ThrowIfNull(globals);ArgumentNullException.ThrowIfNull(print);
        byte[] source=BoundedFile.Read(Path.Combine(directory,"system_switch_config.lua"),6989);
        if(source.Length!=6989||!Convert.ToHexString(SHA256.HashData(source)).Equals(SourceSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("normal_subsystem_source_identity");
        var loader=new New_FixedLuaModuleLoader(path=>path==SourcePath?(byte[])source.Clone():
            throw new NotSupportedException("normal_subsystem_source_path"),globals);
        try
        {
            int module=loader.Load(SourcePath);
            return new(loader,loader.CaptureFunction(module,"SystemSwitchInitialize"),print);
        }
        catch{loader.Dispose();throw;}
    }

    internal NormalSubsystemInitializationReceipt Initialize()
    {
        lock(_gate)
        {
            RequireLive();
            if(_initializing||_faulted)throw new InvalidOperationException("normal_subsystem_initialization_closed");
            _ready=false;_initializing=true;int calls=0;
            try
            {
                _loader.ExecuteNormalSubsystemInitialization(_initializer,(index,status)=>
                {
                    if(!Monitor.IsEntered(_gate)||!_initializing)throw new InvalidOperationException("normal_subsystem_setter_scope");
                    calls=checked(calls+1);return SetFromSource(index,status);
                },bytes=>
                {
                    if(!Monitor.IsEntered(_gate)||!_initializing)throw new InvalidOperationException("normal_subsystem_print_scope");
                    _print(bytes);
                });
                _ready=true;return new(SourceBlob,SourceSha256,_word,calls);
            }
            catch{_faulted=true;throw;}
            finally{_initializing=false;}
        }
    }

    // BABDCE: every nonzero signed status sets, zero clears; invalid index is a
    // successful API invocation returning zero, without changing any bit.
    private int SetFromSource(int index,int status)
    {
        if(index<1||index>32)return 0;
        uint mask=1u<<(index-1);
        _word=status!=0?_word|mask:_word&~mask;
        return 1;
    }

    internal int Read(int index)
    {
        lock(_gate)
        {
            RequireLive();
            if(!_ready||_initializing||_faulted)throw new InvalidOperationException("normal_subsystem_not_ready");
            return index>=1&&index<=32&&(_word&(1u<<(index-1)))!=0?1:0;
        }
    }
    private void RequireLive()=>ObjectDisposedException.ThrowIf(_disposed,this);
    public void Dispose(){lock(_gate){if(_disposed)return;if(_initializing)throw new InvalidOperationException("normal_subsystem_active_dispose");_loader.Dispose();_disposed=true;_ready=false;}}
}
