using Jianxia2.Shared;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewOrdinaryNpcRuntime
{
    // Explicit internal Host capability surface; no wire/request or save loader binds it.
    // Creation/session facts still require a canonical Host owner before ordinary use.
    public void BindLieyangSlow(MobileLieyangSlowTarget target)
    {lock(gate){RequireLive();if(!rootEnemyChase||blocked)throw new InvalidOperationException("lieyang_slow_chase_disabled");authority.NewBindLieyangSlow(root,target);}}
    public MobileLieyangSlowOwner? ReadLieyangSlow()
    {lock(gate){RequireLive();return authority.NewReadLieyangSlow(root);}}
    public NewOrdinaryLieyangSlowPrepared PrepareLieyangSlowSurvivingDamage(MobileLieyangSlowParent parent)
    {lock(gate){RequireLive();if(!rootEnemyChase||blocked)throw new InvalidOperationException("lieyang_slow_chase_disabled");return authority.NewPrepareLieyangSlowDamage(root,parent);}}
    public void ValidateLieyangSlowBeforeHealth(NewOrdinaryLieyangSlowPrepared ticket)
    {lock(gate){RequireLive();authority.NewValidateLieyangSlowBeforeHealth(ticket);}}
    public MobileLieyangSlowOwner CommitLieyangSlowAfterHealth(NewOrdinaryLieyangSlowPrepared ticket)
    {lock(gate){RequireLive();return authority.NewCommitLieyangSlowAfterHealth(ticket);}}
    public MobileLieyangSlowOwner? RetireLieyangSlow(MobileLieyangSlowRetirement reason)
    {lock(gate){RequireLive();return authority.NewRetireLieyangSlow(root,reason);}}
}
