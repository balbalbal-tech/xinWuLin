using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableManualLevelUp { get; }
    private bool _manualLevelUpAccepted;
    public bool ManualLevelUpAccepted => EnableManualLevelUp && _manualLevelUpAccepted &&
        WorldOwnerCurrent && Connection.Connected && Phase == MobileBootstrapPhase.InMap;
    // NEW finite GS-cost adapter. This is not mobile tblPalyLevelinfo equivalence.
    public long? NextLevelExperienceCost => EnableManualLevelUp && _manualLevelUpAccepted &&
        Presentation.CurrentLevel == 1 ? 10L : null;
    public bool CanRequestManualLevelUp => CanMutateLivingHero && EnableManualLevelUp && _manualLevelUpAccepted &&
        EnableEquipmentCrossMap && WorldOwnerCurrent && Connection.Connected && Phase == MobileBootstrapPhase.InMap &&
        Presentation is { Entered:true, Hero:{} } && HeroAttributes is { Active:true } attributes &&
        ReferenceEquals(attributes.Scope.CreationIdentity,Presentation.Hero) &&
        attributes.Scope.FacadeId==InstanceId && attributes.Scope.Guid==HeroGuid &&
        attributes.Scope.ConnectionGeneration==ConnectionGeneration && attributes.Scope.MapEpoch==ScopeEpoch &&
        Presentation.CurrentLevel==1;

    public bool TryRequestManualLevelUp()
    {
        if(!CanRequestManualLevelUp)return false;
        var packet=MobileWorldCodec.EncodeManualLevelUpRequest();
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_movementScope.Token);
        // Original622 has no RPC SN/ACK. True is submission only. The actual
        // role-page button has no EXP gate; server admission owns refusal.
        return true;
    }
    private Versioned PrepareManualLevelUpAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest auth)
        { if(auth.ManualLevelUp && !EnableManualLevelUp)throw new InvalidOperationException("mobile_manual_level_not_enabled");
          _manualLevelUpAccepted=false;return auth with { ManualLevelUp=EnableManualLevelUp }; }
        if(opcode==Op.AuthResume && value is ResumeRequest resume)
        { if(resume.ManualLevelUp && !EnableManualLevelUp)throw new InvalidOperationException("mobile_manual_level_not_enabled");
          _manualLevelUpAccepted=false;return resume with { ManualLevelUp=EnableManualLevelUp }; }
        return value;
    }
}
