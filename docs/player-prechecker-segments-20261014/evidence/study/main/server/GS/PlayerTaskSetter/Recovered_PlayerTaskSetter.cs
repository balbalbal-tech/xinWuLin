using System.Buffers.Binary;
using System.Globalization;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.PlayerTaskSetter;

/// Actual configuration initialization/loading remains required. Never return a
/// fabricated zero table. A missing singleton or initialization must throw.
public interface IExternal_PlayerTaskConfiguration
{
    ulong GetConfiguration7e6cd4();
}
/// Mandatory live mappings and synchronous callbacks. Zero/nonpositive returns
/// mean an observed native result, never unavailable data. Unavailable paths throw.
public interface IExternal_PlayerTaskMissions
{
    int Map74401a(ulong mapping,int kind,int slot);
    ulong Resolve4f3e80(ulong pool,int index);
    void DispatchD85c6a(ulong collection,int code,int key,int current,int old);
}
public interface IExternal_PlayerTaskEvents
{
    ulong GetCenterD6d65a();
    void DispatchD6d774(ulong center,ulong capturedOwner,string format,string name,int key,int old,int requested);
}
/// Keep the two reached native calls separate. Diagnostic8d5b38's deeper behavior
/// is unknown; no logging-only or swallowed-success replacement is supplied.
public interface IExternal_PlayerTaskDiagnostics
{
    void LogF6029c(int level,string message);
    void Diagnostic8d5b38(int kind,string message);
}
/// PC native function-pointer boundary ONLY. The implementation must resolve the
/// captured sender, throw if unavailable, and call synchronously. No mobile opcode,
/// socket, Host registration, retry, packet framing or real transport is supplied.
public interface IExternal_PlayerTaskNativeSender
{
    void Invoke(ulong capturedSender,int recipient,ReadOnlySpan<byte> nativePacket);
}
/// Finite GS source wrapper. The caller supplies initialized shared live storage
/// and every reached external behavior. No default providers, task initialization,
/// task-owner binding, scheduler, authorization policy or production wiring.
/// Synchronous callbacks may change live storage; do not snapshot owner/slots.
/// Exceptions propagate with the committed prefix; no rollback or replay.
/// NEW safety: checked opaque-address arithmetic and managed invariant formatting.
public sealed class Recovered_PlayerTaskSetter
{
    public const ulong TaskOwnerOffset=0x40808;
    public const string ChangeEvent="event_player_taskvalue_change";
    public const string ChangeFormat="sddd";
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerTaskConfiguration configuration;
    private readonly IExternal_PlayerTaskMissions missions;
    private readonly IExternal_PlayerTaskEvents events;
    private readonly IExternal_PlayerTaskDiagnostics diagnostics;
    private readonly IExternal_PlayerTaskNativeSender sender;
    public Recovered_PlayerTaskSetter(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerTaskConfiguration configuration,IExternal_PlayerTaskMissions missions,
        IExternal_PlayerTaskEvents events,IExternal_PlayerTaskDiagnostics diagnostics,
        IExternal_PlayerTaskNativeSender sender)
    {
        this.memory=memory??throw new ArgumentNullException(nameof(memory));
        this.configuration=configuration??throw new ArgumentNullException(nameof(configuration));
        this.missions=missions??throw new ArgumentNullException(nameof(missions));
        this.events=events??throw new ArgumentNullException(nameof(events));
        this.diagnostics=diagnostics??throw new ArgumentNullException(nameof(diagnostics));
        this.sender=sender??throw new ArgumentNullException(nameof(sender));
    }
    private static ulong Slot(ulong task,int key)=>checked(task+(ulong)key*4);
    private ulong Owner(ulong task)=>memory.Read64(checked(task+TaskOwnerOffset));
    private ulong Global()=>memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
    private int Signed32(ulong address)=>unchecked((int)memory.Read32(address));
    public int GetSaveVal7e61e2(ulong task,int key)
    {
        if(key<0||key>65535)return 0;
        return Signed32(Slot(task,key));
    }
    // This leaf is reached only with SetSaveVal's valid signed key, exactly stride8.
    private int AccessCode7ed06c(ulong config,int key)=>Signed32(checked(config+(ulong)key*8));
    private static ulong Collection4f246c(ulong mission)=>checked(mission+0x10);
    public int MissionId76997c(ulong child,int slot)
    {
        int mapped=missions.Map74401a(checked(child+0x68),0,slot);
        if(mapped<=0)return 0;
        ulong address=checked(child+0x2a8+(ulong)mapped*20);
        if(Signed32(address)<=0)return 0;
        return Signed32(address); // second source read, not the checked first value
    }
    public int SetSaveVal7e6212(ulong task,int key,int requested,int needSync,int accessCode)
    {
        if(key<0||key>65535)return 0;
        int old=Signed32(Slot(task,key)); // 7e6272, before config provider
        int allowed=AccessCode7ed06c(configuration.GetConfiguration7e6cd4(),key);
        if(allowed!=accessCode)
        {
            int freshAllowed=AccessCode7ed06c(configuration.GetConfiguration7e6cd4(),key);
            // NEW bounded-memory managed alternative to native sprintf. Exact ASCII
            // format and signed integers retained; no native stack-buffer overflow.
            string message=string.Create(CultureInfo.InvariantCulture,$"KPlayerTask::SetSaveVal(nNo={key} nFlag = {requested}, bNeedSync={needSync} nAccessCode={accessCode}) config access code={freshAllowed}, mismatch");
            diagnostics.LogF6029c(3,message);
            diagnostics.Diagnostic8d5b38(1,message);
            return 0;
        }
        memory.Write32(Slot(task,key),unchecked((uint)requested)); // 7e633f, even equal
        if(Owner(task)!=0)
        {
            for(int slot=0;slot<=35;slot++)
            {
                int index=MissionId76997c(checked(Owner(task)+0x3a8),slot);
                if(index<=0)continue;
                ulong pool=memory.Read64(checked(Global()+0x12a9f8));
                ulong mission=missions.Resolve4f3e80(pool,index);
                if(mission==0)continue;
                int current=Signed32(Slot(task,key)); // before object+0x10 accessor
                ulong collection=Collection4f246c(mission);
                missions.DispatchD85c6a(collection,0x20001,key,current,old);
            }
        }
        if(needSync!=0&&old!=requested)
        {
            ulong capturedOwner=Owner(task); // 7e6429, before center getter
            ulong center=events.GetCenterD6d65a();
            events.DispatchD6d774(center,capturedOwner,ChangeFormat,ChangeEvent,key,old,requested);
        }
        // 7e6475 null guard and 7e6488 link owner are DISTINCT live loads.
        // needSync is intentionally checked only after the fresh signed link read.
        if(Owner(task)!=0&&Signed32(checked(Owner(task)+0x2fc))>=0&&needSync!=0)
        {
            Span<byte> packet=stackalloc byte[9];
            packet[0]=0x50; // native PC evidence, never a mobile protocol assertion
            BinaryPrimitives.WriteInt32LittleEndian(packet[1..5],key);
            BinaryPrimitives.WriteInt32LittleEndian(packet[5..9],requested);
            ulong capturedSender=memory.Read64(checked(Global()+0x130b20));
            int recipient=Signed32(checked(Owner(task)+0x2fc));
            sender.Invoke(capturedSender,recipient,packet);
        }
        return 1;
    }
}
