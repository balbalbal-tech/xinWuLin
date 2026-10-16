using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed record IsolateListEntry(Guid Vm,int Id,int Priority,string Name,string Path);
public sealed partial class PlayerEventDefinitions
{
    private bool _isolateListLoaded,_isolateListSorted;private int _isolateListCount,_isolateLoadAttempts,_isolateInitReturns;
    internal void PrepareIsolateList(string directory)
    {
        lock(_gate){Guard();if(_isolateListLoaded)throw new InvalidOperationException("isolate_list_already_owned");
            byte[] b=BoundedFile.Read(Path.Combine(directory,"isolate_center_impl.lua"),65536);
            if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!="d8f04035979ac16903e5e88345500cd5a03cd1dda92dee08f52a8714f71f9e1c")throw new InvalidDataException("isolate_list_source_identity");
            byte[] Lines(int first,int last){var rows=Encoding.Latin1.GetString(b).Split('\n');return Encoding.Latin1.GetBytes(string.Join("\n",rows.Skip(first-1).Take(last-first+1))+"\n");}
            byte[] code=[..Lines(4,23),..Lines(43,76),..Lines(138,156),..Encoding.ASCII.GetBytes("\nfunction __owned_sort_isolate_list() local self=IsolateCenterImpl\n"),..Lines(80,93),..Encoding.ASCII.GetBytes("\nend\nfunction __owned_isolate_load_attempt() local self=IsolateCenterImpl\n"),..Lines(131,131),..Encoding.ASCII.GetBytes("\nend\nfunction __owned_isolate_init_return() local self=IsolateCenterImpl\n"),..Lines(108,108),..Encoding.ASCII.GetBytes("\nend\n")];
            Check(IsolateListNative.Support(_handle,code,(nuint)code.Length));_isolateListLoaded=true;}
    }
    internal void AddIsolateList(int[] fields,string name,byte[] view,string path)
    {
        lock(_gate){Guard();if(!_isolateListLoaded||_isolateListSorted||_isolateListCount>=4||fields.Length!=4||fields[0]<=0||fields.Skip(1).Any(x=>x!=0)||view.Length!=256||Array.IndexOf(view,(byte)0)<0||name.Any(c=>c>127))throw new NotSupportedException("isolate_list_fixed_configuration_domain");
            Check(IsolateListNative.Add(_handle,fields[0],name,view,fields[1],fields[2],fields[3],path));_isolateListCount++;}
    }
    internal void SortIsolateList()
    {lock(_gate){Guard();if(!_isolateListLoaded||_isolateListSorted||_isolateListCount!=4)throw new InvalidOperationException("isolate_list_sort_phase");Check(IsolateListNative.Sort(_handle));_isolateListSorted=true;}}
    internal void CheckIsolateList(int id,string path,byte[] view)
    {lock(_gate){Guard();if(!_isolateListSorted)throw new InvalidOperationException("isolate_list_not_sorted");Check(IsolateListNative.Check(_handle,id,path,view));}}
    internal void BeginIsolateLoad()
    {lock(_gate){Guard();if(!_isolateListLoaded||_isolateListSorted||_isolateLoadAttempts!=_isolateListCount||_isolateLoadAttempts>=4)throw new InvalidOperationException("isolate_load_attempt_phase");Check(IsolateListNative.Stage(_handle,1,new int[3]));_isolateLoadAttempts++;}}
    internal void RecordIsolateInitReturn(int id,string path,byte[] view)
    {lock(_gate){Guard();if(id!=_isolateInitReturns+1||_isolateLoadAttempts!=4)throw new InvalidOperationException("isolate_init_return_phase");CheckIsolateList(id,path,view);Check(IsolateListNative.Stage(_handle,2,new int[3]));_isolateInitReturns++;}}
    internal (int Attempts,int Returns,bool Finished) InspectIsolateStages()
    {lock(_gate){Guard();if(_originalInitializationCompleted){var snapshot=InspectOriginalCenter();return(snapshot[1],snapshot[2],snapshot[3]==1);}int[] values=new int[3];Check(IsolateListNative.Stage(_handle,0,values));if(values[0]!=_isolateLoadAttempts||values[1]!=_isolateInitReturns||values[2]!=0)throw new InvalidOperationException("isolate_stage_registry_disagreement");return(values[0],values[1],false);}}
    private static class IsolateListNative
    {
        private const string Lib="business_lua";
        [DllImport(Lib,EntryPoint="event_lua_isolate_stage",CallingConvention=CallingConvention.Cdecl)]internal static extern int Stage(Handle vm,int operation,[Out]int[] values);
        [DllImport(Lib,EntryPoint="event_lua_isolate_list_support",CallingConvention=CallingConvention.Cdecl)]internal static extern int Support(Handle vm,byte[] source,nuint length);
        [DllImport(Lib,EntryPoint="event_lua_isolate_list_add",CallingConvention=CallingConvention.Cdecl)]internal static extern int Add(Handle vm,int priority,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,byte[] view,int talk,int begin,int end,[MarshalAs(UnmanagedType.LPUTF8Str)]string path);
        [DllImport(Lib,EntryPoint="event_lua_isolate_list_sort",CallingConvention=CallingConvention.Cdecl)]internal static extern int Sort(Handle vm);
        [DllImport(Lib,EntryPoint="event_lua_isolate_list_check",CallingConvention=CallingConvention.Cdecl)]internal static extern int Check(Handle vm,int id,[MarshalAs(UnmanagedType.LPUTF8Str)]string path,byte[] view);
    }
}
public sealed partial class IsolatePreExportScope
{
    private readonly List<IsolateListEntry> _registeredModules=[];
    private readonly Dictionary<Guid,byte[]> _moduleListViews=[];
    private void RegisterModuleList(Module m)
    {
        _center!.BeginIsolateLoad();
        int[] fields=new int[4];byte[] name=new byte[256],view=new byte[256];
        Check(m,ModuleListNative.Configuration(m.Handle,fields,name,view));
        string n=Encoding.Latin1.GetString(name,0,Array.IndexOf(name,(byte)0));
        _center!.AddIsolateList(fields,n,view,m.Path);_moduleListViews.Add(m.Identity,view);_registeredModules.Add(new(m.Identity,m.Id,fields[0],n,m.Path));
    }
    public IReadOnlyList<IsolateListEntry> InspectModuleList()
    {
        lock(_gate){if(_disposed||!_completed)throw new InvalidOperationException("isolate_list_lifetime");GuardReceipts();foreach(var m in _modules)_center!.CheckIsolateList(m.Id,m.Path,_moduleListViews[m.Identity]);return _registeredModules.ToArray();}
    }
    public (int RegistrationAttempts,int InitializationReturns,bool OriginalAllStepsFinished) InspectModuleStages()
    {lock(_gate){if(_disposed||!_completed)throw new InvalidOperationException("isolate_stage_lifetime");GuardReceipts();return _center!.InspectIsolateStages();}}
    private static class ModuleListNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_list_configuration",CallingConvention=CallingConvention.Cdecl)]internal static extern int Configuration(Vm vm,[Out]int[] fields,[Out]byte[] name,[Out]byte[] view);
    }
}
