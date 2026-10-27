using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public interface INewConfiguredAll31CombatSession:IDisposable { bool IsFaulted{get;} string InstanceId{get;} string MapSubsetSha256{get;} NewConfiguredAll31AttackResult Attack(NewConfiguredAll31Attack r); bool Tick(); NewConfiguredAll31HealthPage[] Health(); NewConfiguredEntityState[] ProjectRoster(NewConfiguredEntityState[] source); }
