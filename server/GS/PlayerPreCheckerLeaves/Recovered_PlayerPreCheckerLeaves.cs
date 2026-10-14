using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;

namespace Jianxia2.Server.GS.PlayerPreCheckerLeaves;

/// <summary>Three isolated source leaves over mandatory synchronous shared storage.
/// Uses the published task getter/setter unchanged, including access checks,
/// mission callbacks, late owner/link reads and committed-prefix exceptions.
/// No chat lifecycle, host clock, whole Player segment or visit eligibility.
/// Caller serializes execution; live provider callbacks may mutate storage.
/// NEW safety: checked opaque-address formation, never checked 32-bit arithmetic.</summary>
public sealed class Recovered_PlayerPreCheckerLeaves
{
    public const ulong ChatControllerInstanceGot = 0x1e8bc38;
    public const ulong PlayerTaskMemberOffset = 0x68f8;
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly Recovered_PlayerTaskSetter tasks;

    // Construct the genuine task component with this exact same memory instance.
    // This is NEW binding plumbing, not a second task dictionary or weaker setter.
    // The underlying component enforces the mandatory provider references; their
    // external operations remain lazy and occur only on reached source paths.
    public Recovered_PlayerPreCheckerLeaves(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerTaskConfiguration configuration, IExternal_PlayerTaskMissions missions,
        IExternal_PlayerTaskEvents events, IExternal_PlayerTaskDiagnostics diagnostics,
        IExternal_PlayerTaskNativeSender sender)
    {
        this.memory = memory ?? throw new ArgumentNullException(nameof(memory));
        tasks = new Recovered_PlayerTaskSetter(memory, configuration, missions, events, diagnostics, sender);
    }

    // The GOT value is the static KChatCtrl::ms_inst OBJECT address. Do not add
    // a dereference, null skip, lazy constructor, allocation, or key read here.
    public ulong GetChatController4ba3c7() => memory.Read64(ChatControllerInstanceGot);

    public void IncrementConfiguredTask9e6a6a(ulong manager, ulong player)
    {
        int firstKey = unchecked((int)memory.Read32(manager)); // K1: zero-only gate.
        if (firstKey == 0) return;
        int getterKey = unchecked((int)memory.Read32(manager)); // K2: fresh read.
        ulong getterTask = checked(player + PlayerTaskMemberOffset); // saved P, first formation.
        int capturedValue = tasks.GetSaveVal7e61e2(getterTask, getterKey);
        if (capturedValue == 0) return;
        int requested = unchecked(capturedValue + 1); // low32, even when this becomes zero.
        int setterKey = unchecked((int)memory.Read32(manager)); // K3: fresh read.
        ulong setterTask = checked(player + PlayerTaskMemberOffset); // same saved P, re-formed.
        _ = tasks.SetSaveVal7e6212(setterTask, setterKey, requested, needSync: 0, accessCode: 0);
        // Normal zero/one return is ignored by the source caller. No retry/rollback.
    }

    public void StoreElapsedRawCounter4e22ae(ulong player)
    {
        ulong global = memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        uint rawCounter = memory.Read32(checked(global + 0x24));
        uint prior = memory.Read32(checked(player + 0x300));
        memory.Write32(checked(player + 0x8717c), unchecked(rawCounter - prior));
        // +24 units/epoch remain unknown. Not accepted-frame +1c or wall-clock time.
    }
}
