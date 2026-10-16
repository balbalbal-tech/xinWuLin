using System.Runtime.InteropServices;

namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    // Only the actual module borrow entry owns this delegate's native lifetime.
    // No standalone VM activation or historical-value cache is exposed here.
    private NpcTalkHistoryCallback CreateNpcTalkHistoryCallback(Module target,Action<Exception> recordFailure)
    {
        ArgumentNullException.ThrowIfNull(recordFailure);
        return (IntPtr context,int moduleId,int player,out int value)=>
        {
            value=0;
            try
            {
                if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||_disposed||
                    _current!=target||target.Id!=moduleId||moduleId<1||moduleId>4||
                    target.Handle.IsClosed||player<=0||player>=1800)
                    throw new InvalidOperationException("npc_talk_history_callback_scope");
                value=RequireNpcTalkPlayer(player,NpcTalkPhase.NewDayModule,moduleId).ReadLastLoginTime();
                return 0;
            }
            catch(Exception exception)
            {
                recordFailure(exception);
                return 1;
            }
        };
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcTalkHistoryCallback(IntPtr context,int moduleId,int player,out int value);
}
