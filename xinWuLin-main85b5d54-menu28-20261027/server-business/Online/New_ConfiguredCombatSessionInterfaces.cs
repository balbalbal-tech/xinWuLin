using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Protocol-only facade: old1202 and freshschema2 guide stores remain distinct typed authorities.
public interface INewConfiguredCombatSession:IDisposable
{
 bool IsFaulted{get;} NewConfiguredCombatResult Attack(NewConfiguredCombatAttack request);bool Tick();NewConfiguredCombatHealthPage[] Health();NewConfiguredEntityState[] ProjectRoster(NewConfiguredEntityState[] source);
}
public interface INewConfiguredKillQuestSession
{
 void Invalidate();NewConfiguredQuest1202Result Handle(NewConfiguredQuest1202Action request);NewConfiguredQuest1202Result Progress();
}
