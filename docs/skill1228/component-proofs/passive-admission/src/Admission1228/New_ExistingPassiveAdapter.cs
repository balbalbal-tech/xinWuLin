using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.Server.GS.PassiveAdmission1228;

public interface IExistingPassiveActorPort : ISelfAdmissionActorPort, IRegenerationHpHost
{
    int CurrentHp { get; }
    //6c1328..6c1394 binds PlayerIndex in the pinned common script. Its Type3
    //effect callback body is empty. Preserve both independent context writes.
    //NEW host script identity represents the original path, not the native
    //numeric tag at player+875a8. The adapter does not implement a Lua4 VM.
    void SetEmptySkillEffectCallbackPlayerIndex(int playerIndex);
    void SetEmptySkillEffectCallbackScriptIdentity(string originalScriptPath);
}

public sealed record ExistingRefreshResult(SelfAdmissionResult Admission, OwnerResult? RecordChange);

/// <summary>Concrete connection for an actual actor already owning1228. No
/// skill grant, teacher bypass, automatic relogin rebuild or private timer.
/// Use the business server's lock, current native profile producer, shared RNG,
/// existing StoredAdventurePlayer.Hp port and dirty/save mechanism.</summary>
public sealed class New_ExistingPassiveAdapter
{
    public const string CommonEffectScriptIdentity = @"\script\global\skill_process_callback_s.lua";
    private readonly Pinned1228Catalog _catalog;
    private readonly New_Passive1228Owner _owner;
    private readonly Recovered_GlobalLcg _globalRandom;
    private readonly IExistingPassiveActorPort _actor;
    public OwnerState State => _owner.State;

    public New_ExistingPassiveAdapter(Pinned1228Catalog catalog, New_Passive1228Owner owned,
        Recovered_GlobalLcg globalRandom, IExistingPassiveActorPort actor)
    {
        ArgumentNullException.ThrowIfNull(catalog); ArgumentNullException.ThrowIfNull(owned);
        ArgumentNullException.ThrowIfNull(globalRandom); ArgumentNullException.ThrowIfNull(actor);
        if (owned.State.Learned is null) throw new Unsupported1228Input("actual_learned1228_owner_required");
        _catalog = catalog; _owner = owned; _globalRandom = globalRandom; _actor = actor;
    }

    public ExistingRefreshResult RefreshExisting(NativeSelfProfile current, OwnerInputs host)
    {
        PreflightOwner(host);
        if (current.CurrentHpSlot2 is null || current.CurrentHpSlot2.Value != _actor.CurrentHp)
            throw new Unsupported1228Input("profile_not_same_current_host_hp");
        var learned = _owner.State.Learned ?? throw new Unsupported1228Input("actual_learned1228_owner_required");
        var levels = Recovered_Level1228.Resolve(learned.BaseLevel, current.SkillLevelModifier1228, _owner.Purpose);
        if (levels.ReturnedEffective != learned.EffectiveLevel)
            throw new Unsupported1228Input("host_effective_byte_not_refreshed_from_native_producer");
        int playerIndex = NativeFact.Read(current.PlayerIndex, _owner.Purpose, "player_index");
        if (playerIndex <= 0) throw new Unsupported1228Input("invalid_player_index");
        var admission = New_FiniteSelfAdmission.Evaluate(_catalog, current, learned.BaseLevel,
            _globalRandom, _actor, _owner.Purpose);
        OwnerResult? change = admission.Disposition == ReceiverDisposition.Admitted
            ? _owner.RefreshRecord(levels.ReturnedEffective, host, admission.Activation!) : null;
        //6a7be2 returns1 after invoking the receiver even if it rejected. Hence
        //the outer6a3163 effect callback still runs for those receiver outcomes.
        //Pinned Type3 effect callback is empty. First bind PlayerIndex, then
        //represent the independent player+875a8 write at6c17d9..6c17e9 with
        //its exact script identity. Port failures retain the completed prefix.
        _actor.SetEmptySkillEffectCallbackPlayerIndex(playerIndex);
        _actor.SetEmptySkillEffectCallbackScriptIdentity(CommonEffectScriptIdentity);
        return new(admission, change);
    }

    public HpResult ConsumeAcceptedSharedFrame() => New_HpHostBoundary.Apply(_actor, _owner.Purpose);
    public OwnerResult Forget(OwnerInputs host) => _owner.Forget(host);
    public OwnerCheckpoint Capture() => _owner.Capture();

    private void PreflightOwner(OwnerInputs host)
    {
        ArgumentNullException.ThrowIfNull(host);
        CheckHost(host.ExclusiveActorOwner, "exclusive_actor_owner");
        CheckHost(host.CurrentActorBinding, "current_actor_binding");
        if (!NativeFact.Read(host.LifecycleHookAdmitted, _owner.Purpose, "existing_refresh_hook"))
            throw new Unsupported1228Input("source_refresh_hook_not_admitted");
    }
    private void CheckHost(Known<bool>? input, string name)
    {
        if (input is null || !input.Value || string.IsNullOrWhiteSpace(input.Evidence) || !Enum.IsDefined(input.Origin) ||
            _owner.Purpose == ExecutionPurpose.SourceFaithfulHost && input.Origin == InputOrigin.OracleFixture)
            throw new Unsupported1228Input("invalid_host_" + name);
    }
}
