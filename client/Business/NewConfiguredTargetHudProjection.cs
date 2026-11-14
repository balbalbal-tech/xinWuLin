using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Display projection only: never grants selection, attacks or health authority.
public sealed record NewTargetHudOwner(object Transport,int LocalGeneration,int ReceiveGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,string InstanceId);
public sealed record NewTargetHudSelection(NewTargetHudOwner Owner,uint EntityId,long LifeGeneration);
public sealed record NewTargetHudPresentation(uint EntityId,long LifeGeneration,string Name,int Hp,int MaxHp,bool AwaitingConfirmation)
{
 public string? ConfirmedMotion { get; init; }
}
public static class NewConfiguredTargetHudProjection
{
 // Only the already validated current pose supplies these facts. Motion kind is
 // a capability classification, not proof of chasing, returning or attacking.
 public static string? DescribeConfirmedMotion(string? kind,bool moving) => kind switch
 {
  "Static" when !moving => "最近确认：固定位置",
  "NEW-Chase" => moving ? "最近确认：移动中" : "最近确认：未移动",
  _ => null
 };
 public static NewTargetHudPresentation? FromConfirmed(NewTargetHudOwner? owner,NewTargetHudSelection? selected,NewConfiguredEntity? source,NewConfiguredAll31HealthRow? health,bool admitted,bool hasCompletePublishedHealth,bool awaitingConfirmation)
 {
  if(!admitted||!hasCompletePublishedHealth||owner is null||selected is null||selected.Owner is null||source is null||health is null)return null;
  var bound=selected.Owner;
  if(owner.Transport is null||owner.LocalGeneration<1||owner.ReceiveGeneration<1||owner.MapId==0||owner.RuntimeMapId==0||owner.MapEpoch<1||owner.InstanceId is not {Length:32}||owner.InstanceId.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f'))||
   !ReferenceEquals(owner.Transport,bound.Transport)||owner.LocalGeneration!=bound.LocalGeneration||owner.ReceiveGeneration!=bound.ReceiveGeneration||owner.MapId!=bound.MapId||owner.RuntimeMapId!=bound.RuntimeMapId||owner.MapEpoch!=bound.MapEpoch||owner.InstanceId!=bound.InstanceId)return null;
  if(selected.EntityId==0||selected.LifeGeneration<1||source.EntityId!=selected.EntityId||source.ClientMapId!=owner.MapId||!source.IsMonster||string.IsNullOrWhiteSpace(source.Name)||
   health.EntityId!=selected.EntityId||health.Generation!=selected.LifeGeneration||health.LifeId!=$"{owner.InstanceId}:{selected.EntityId}:{selected.LifeGeneration}"||health.TargetRevision<1||health.MaxHp<=0||health.Hp<=0||health.Hp>health.MaxHp)return null;
  return new(selected.EntityId,selected.LifeGeneration,source.Name,health.Hp,health.MaxHp,awaitingConfirmation);
 }
}
