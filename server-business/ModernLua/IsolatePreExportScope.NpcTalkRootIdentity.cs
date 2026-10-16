using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    // NEW finite identity attachment to this already-initialized VM. The original
    // root's guard/two print calls and general ScriptManager loading are not run.
    // Never replay its Includes/_init over the live registration tables.
    private sealed record NpcTalkRootIdentity(Guid Scope,PlayerEventDefinitions Center,uint ScriptId);
    private NpcTalkRootIdentity? _npcTalkRootIdentity;
    private void BindNpcTalkRootIdentity(string directory)
    {
        RequireNpcTalkIdle();
        if(_npcTalkRootIdentity is not null)
        {
            if(_npcTalkRootIdentity.Scope!=_identity||!ReferenceEquals(_npcTalkRootIdentity.Center,_center))
                throw new InvalidOperationException("npc_talk_center_root_replaced");
            return;
        }
        (string Name,string Hash)[] pins=[
            ("script_data_center.lua","f24322afda7c7716a48e7c572838a45b141af3ffccbb8c2f8959edcf883cfc8f"),
            ("gdata_impl.lua","689cfc827240a28e62ebd34065f162f6729241a1573f4137e3dad5fe0f65a4d0"),
            ("event_impl.lua","49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6"),
            ("isolate_center_impl.lua","d8f04035979ac16903e5e88345500cd5a03cd1dda92dee08f52a8714f71f9e1c")];
        foreach(var pin in pins)
        {
            byte[] source=BoundedFile.Read(Path.Combine(directory,pin.Name),65536);
            if(!Convert.ToHexString(SHA256.HashData(source)).Equals(pin.Hash,StringComparison.OrdinalIgnoreCase)||
               (pin.Name=="script_data_center.lua"&&source.Length!=1069))
                throw new InvalidDataException("npc_talk_root_component_identity: "+pin.Name);
        }
        var receipt=InspectOriginalInitialization();
        if(!receipt.Finished||receipt.Owner!=_identity||receipt.Modules.Count!=4||receipt.LoadDates.Count!=4)
            throw new InvalidOperationException("npc_talk_original_initialization_required");
        // Native inspections validate the actual event registry, Gdata object and
        // completed IsolateCenter state, not a new sidecar's claimed identities.
        _=_center!.Inspect();_=_center.InspectInitCounts();
        foreach(string key in new[]{"gDebug","gVal2String","gInherit"})
            if(_center.InspectStoredGdata(key).Expression.Length==0)
                throw new InvalidOperationException("npc_talk_root_gdata_component");
        byte[] path=Encoding.ASCII.GetBytes(@"\settings\static_script\isolate\base\script_data_center.lua");
        // D6D6FC uses the recovered resource-path hash F5680B, not the
        // distinct Lua String2Hash/F566E9 used for event string interning.
        uint id=Recovered_KapkArchive.FilenameHash(path);
        if(path.Length!=59||id!=0xE5435101)throw new InvalidOperationException("npc_talk_source_center_id");
        _npcTalkRootIdentity=new(_identity,_center,id);
    }
    private void RequireNpcTalkIdle()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("npc_talk_scope_gate");
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(!_originalInitializationQualified||!_completed||!_oldSysCompleted||_phaseFaulted||
           _originalInitializing||_current!=null||_importing||_exporting||_completing||_oldSysCompleting||
           _diagnosticRunning||_calendarAdvancing||_newdayFiring||_newdayLifecycle||_npcTalkBorrow is {Active:true})
            throw new InvalidOperationException("npc_talk_scope_incomplete_or_busy");
        GuardReceipts();ValidateExternalRoutes();
        if(_phase3Host==null)throw new InvalidOperationException("npc_talk_phase_host_missing");
        _=_phase3Host.LastUpdate;
    }
}
