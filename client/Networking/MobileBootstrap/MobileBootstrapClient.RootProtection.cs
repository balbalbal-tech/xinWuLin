namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
 private readonly ReceivedRootProtection _rootProtection=new();
 public MobileRootProtectionSnapshot RootProtection
 {
  get
  {
   // This is the already accepted current-owner state, never a state created
   // from a cast click, animation, skill table or local resource change.
   if(!BladeRootMode||!CanUseBladeRootPresentation||OrdinaryScope is not{} scope||Presentation.Hero is not{} hero||_tumoState is not{} state)
   {_rootProtection.Clear();return default;}
   return _rootProtection.Observe(scope,hero,ScopeEpoch,HeroLife.DeathIdentity,
    CanMutateLivingHero&&Presentation.CurrentHp is>0,state,_milliseconds());
  }
 }
}
