namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
 private readonly ReceivedRootChantProgress _rootChantProgress=new();
 // No protocol validators, event-ring reconstruction, send or gameplay mutation.
 public MobileRootChantSnapshot RootChantProgress
 {
  get
  {
   if(!BladeRootMode||!CanUseBladeRootPresentation||!CanMutateLivingHero||_tumoStage!=1||_tumoRoot is not{} root||root.Instance==0||
    root.Epoch!=ScopeEpoch||!ReferenceEquals(root.Scope,OrdinaryScope)||!ReferenceEquals(root.Hero,Presentation.Hero)||
    !ReferenceEquals(root.TargetCreation,root.Target.CreationIdentity)||!root.Scope.Current(root.Target)||root.Target.RefreshCount!=root.TargetRefresh||root.Target.Snapshot().Body.Unit.IsDead)return default;
   long remaining=_rootChantProgress.Remaining(root,_milliseconds());
   return remaining<=0?default:new(true,root.Definition.DisplaySkillId,root.Serial,root.Instance,root.Definition.ChantMilliseconds,remaining);
  }
 }
}
