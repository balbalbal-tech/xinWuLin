namespace Jianxia2.BusinessScripts;

// Only the actual owning IsolatePreExportScope constructs these synchronous routes.
internal sealed record NpcTalkExecutionRoutes(
    Action<IntPtr,IntPtr,NpcTalkPhase,int,IntPtr> PhaseChanged,
    Func<byte[],byte[],IntPtr,IntPtr,long> SendScript,
    Func<int,int,IntPtr,IntPtr,long> FireNewDayCheck,
    Func<byte[],byte[],int,byte[],IntPtr,IntPtr,long> TriggerMission);

// Native has already returned/unwound. The scope restores the source current
// script ID before observing mandatory failure and retiring the NEW owner.
internal sealed record NpcTalkExecutionResult(int NativeStatus,Exception? MandatoryFailure);
