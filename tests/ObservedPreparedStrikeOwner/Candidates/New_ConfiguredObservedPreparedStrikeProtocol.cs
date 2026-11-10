using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Separate explicit v2 component contract. Schema14 owner only; no Host/wire registration or default enablement.
public static class NewConfiguredObservedPreparedStrikeProtocol
{
 public const string Mode="NEW-configured-observed-prepared-ordinary-strike-v2";
 public const string Slot="prepared-ordinary-strike";
 public const int PreparationMilliseconds=300;
 public static void Validate(NewObservedPreparedStrikeScope scope)
 {
  ArgumentNullException.ThrowIfNull(scope);
  if(scope.ConnectionGeneration<1||scope.CharacterId is not{Length:>0 and <=128}||scope.CharacterId.Any(char.IsControl)||
     scope.MapId==0||scope.MapEpoch<1||scope.PlayerLifeSequence<1||!Hex(scope.CombatInstanceId,32))throw new InvalidDataException("prepared_strike_scope");
 }
 public static void Validate(NewObservedPreparedStrikeStart request)
 {
  ArgumentNullException.ThrowIfNull(request);Validate(request.Scope);var r=request.Attack;
  if(request.Version!=1||request.Mode!=Mode||request.Slot!=Slot||request.PreparationSequence<1||r is null||r.Version!=1||r.RequestSequence<1||
     r.MapId!=request.Scope.MapId||r.MapEpoch!=request.Scope.MapEpoch||r.WorldRevision<1||r.EntityId==0||r.Generation<1||r.TargetRevision<1||r.RuntimePoseRevision is not >0)
   throw new InvalidDataException("prepared_strike_start");
 }
 public static void Validate(NewObservedPreparedStrikeControl request)
 {
  ArgumentNullException.ThrowIfNull(request);Validate(request.Scope);
  if(request.Version!=1||request.Mode!=Mode||request.PreparationSequence<1)throw new InvalidDataException("prepared_strike_control");
 }
 public static void Validate(NewObservedPreparedStrikeState state)
 {
  ArgumentNullException.ThrowIfNull(state);Validate(state.Scope);
  if(state.Version!=1||state.Mode!=Mode||state.Slot!=Slot||state.PreparationSequence<1||state.AttackSequence<1||
     state.Phase is not("Preparing" or "Settling" or "Cancelled" or "Committed" or "Rejected" or "OutcomeUnknown")||
     state.Code is not{Length:>0 and <=96}||state.Code.Any(char.IsControl)||state.RemainingMilliseconds is <0 or >PreparationMilliseconds||
     state.Phase!="Preparing"&&state.RemainingMilliseconds!=0)throw new InvalidDataException("prepared_strike_state");
  if(state.Phase is "Preparing" or "Settling" or "Committed"?state.Code!=state.Phase:
     !state.Code.StartsWith(state.Phase+":",StringComparison.Ordinal))throw new InvalidDataException("prepared_strike_phase_code");
  bool resultRequired=state.Phase is "Committed" or "Rejected";
  if(resultRequired!=(state.AttackResult is not null))throw new InvalidDataException("prepared_strike_result_presence");
  if(state.AttackResult is{} result&&(result.Version!=1||result.RequestSequence!=state.AttackSequence||result.MapId!=state.Scope.MapId||result.MapEpoch!=state.Scope.MapEpoch||
     result.WorldRevision<1||result.CombatInstanceId!=state.Scope.CombatInstanceId||result.CombatRevision<0||!Hex(result.Checkpoint,64)||
     result.SourceDamageOutcome is not(null or "hit" or "miss")||
     (state.Phase=="Committed"?result.Code!="Committed":!result.Code.StartsWith("Rejected:",StringComparison.Ordinal))))throw new InvalidDataException("prepared_strike_result");
 }
 private static bool Hex(string? value,int n)=>value is not null&&value.Length==n&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
public sealed record NewObservedPreparedStrikeScope([property:JsonRequired] string CharacterId,[property:JsonRequired] long ConnectionGeneration,[property:JsonRequired] uint MapId,[property:JsonRequired] long MapEpoch,[property:JsonRequired] string CombatInstanceId,[property:JsonRequired] long PlayerLifeSequence);
public sealed record NewObservedPreparedStrikeStart([property:JsonRequired] int Version,[property:JsonRequired] string Mode,[property:JsonRequired] string Slot,[property:JsonRequired] long PreparationSequence,[property:JsonRequired] NewObservedPreparedStrikeScope Scope,[property:JsonRequired] NewConfiguredAll31Attack Attack);
public sealed record NewObservedPreparedStrikeControl([property:JsonRequired] int Version,[property:JsonRequired] string Mode,[property:JsonRequired] long PreparationSequence,[property:JsonRequired] NewObservedPreparedStrikeScope Scope);
public sealed record NewObservedPreparedStrikeState(int Version,string Mode,string Slot,NewObservedPreparedStrikeScope Scope,long PreparationSequence,long AttackSequence,string Phase,string Code,int RemainingMilliseconds,NewConfiguredAll31AttackResult? AttackResult);
public sealed record NewObservedPreparedStrikeReply(bool Accepted,string Code,NewObservedPreparedStrikeState? State);
