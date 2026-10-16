using System.Text;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private OriginalNpcDialogueRuntime? _mobileOriginalNpcRuntime;
    private void InitializeOriginalNpcDialogueStartup(BusinessServerOptions options)
    {
        if(_mobileOptions?.EnableOriginalNpcDialogue!=true)return;
        try
        {
            lock(_gate)
            {
                string data=Path.GetFullPath(Path.Combine(options.ScriptData,"..","player-events"));
                string runtime=Path.GetFullPath(Path.Combine(options.SaveDirectory,"original-npc"));
                string realm=_mobileOptions.OriginalNpcRealmPath??throw new InvalidOperationException("original_npc_realm_required");
                var owner=OriginalNpcDialogueRuntime.Create(data,runtime,realm,
                    ()=>_time.GetUtcNow().ToUnixTimeSeconds(),TimeZoneInfo.Local,Console.WriteLine);
                _mobileOriginalNpcRuntime=owner;
                BindMobileTaskNotificationEventScope(owner.Scope);
                _=InitializeMobileNpcTalkSubsystemSwitch(Path.Combine(data,"npc-lifengshou"),owner.Globals,
                    bytes=>Console.WriteLine("original_npc_source_print_hex:"+Convert.ToHexString(bytes)));
                string mission=Path.GetFullPath(Path.Combine(data,"..","npc-mission"));
                InstallMobileOriginalNpcDialogue(owner.Scope,owner.Script,mission);
                Console.WriteLine("Original NPC test domain installed: original main and finite issued callbacks; calendar scheduling is not enabled.");
            }
        }
        catch(Exception failure)
        {
            // Construction has not started the listener. Run the real cleanup
            // path, preserving source log/file prefixes rather than rolling back.
            try{DisposeAsync().AsTask().GetAwaiter().GetResult();}
            catch(Exception cleanup){throw new AggregateException("original_npc_startup_failed_cleanup",failure,cleanup);}
            throw;
        }
    }
}
