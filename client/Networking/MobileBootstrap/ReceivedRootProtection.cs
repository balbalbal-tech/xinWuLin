using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Read-only display, not a Buff ledger or capability. Expiry only hides a row.
public readonly record struct MobileRootProtectionEntry(int DisplaySkillId,long EstimatedRemainingMs,int? LastConfirmedPool);
public readonly record struct MobileRootProtectionSnapshot(MobileRootProtectionEntry? Jinzhong,MobileRootProtectionEntry? Wuxiang)
{public bool Any=>Jinzhong is not null||Wuxiang is not null;}

internal sealed class ReceivedRootProtection
{
 private object? scope,hero,life;
 private long epoch=-1,sequence=-1,blockedThrough=-1,serverHighWater=-1,serverSample=-1,sampledAt,lastLocal;
 private MobileTumoDemoState? accepted;
 private bool initialized;
 internal void Clear(){scope=hero=life=null;epoch=sequence=blockedThrough=serverHighWater=serverSample=-1;accepted=null;initialized=false;sampledAt=lastLocal=0;}
 internal MobileRootProtectionSnapshot Observe(object currentScope,object currentHero,long currentEpoch,object? deathIdentity,
  bool alive,MobileTumoDemoState state,long now)
 {
  if(!initialized||!ReferenceEquals(scope,currentScope)||!ReferenceEquals(hero,currentHero)||epoch!=currentEpoch)
  {
   Clear();initialized=true;scope=currentScope;hero=currentHero;epoch=currentEpoch;life=deathIdentity;lastLocal=now;
  }
  bool lifeChanged=!ReferenceEquals(life,deathIdentity);life=deathIdentity;
  if(lifeChanged||!alive||now<0||now<lastLocal)
  {blockedThrough=Math.Max(blockedThrough,Math.Max(sequence,state.StateSequence));accepted=null;lastLocal=now;return default;}
  lastLocal=now;
  if(state.StateSequence<=blockedThrough||state.StateSequence<=0||state.StateSequence<sequence||
   !state.Saved||state.CooldownClockValid!=true||state.ServerTimeMs<0||state.ServerTimeMs<serverHighWater)
  {blockedThrough=Math.Max(blockedThrough,Math.Max(sequence,state.StateSequence));accepted=null;return default;}
  if(state.StateSequence==sequence&&!ReferenceEquals(accepted,state))
  {blockedThrough=Math.Max(blockedThrough,sequence);accepted=null;return default;}
  if(!ReferenceEquals(accepted,state))
  {
   // Pool/status-only updates can share one server timestamp. They must not
   // restart a timer already sampled from that same timestamp.
   if(serverSample!=state.ServerTimeMs){serverSample=state.ServerTimeMs;sampledAt=now;}
   serverHighWater=Math.Max(serverHighWater,state.ServerTimeMs);sequence=state.StateSequence;accepted=state;
  }
  decimal elapsed=(decimal)now-sampledAt;
  MobileRootProtectionEntry? jinzhong=null,wuxiang=null;
  if(state.SelfSupport is{Granted:true,Revision:>0,ActiveUntilMs:>0} support&&MobileSelfSupportContract.Valid(support)&&
   support.Available==(support.Status=="ready")&&support.Status is("save_pending" or "dead" or "busy" or "weapon_required" or "cooldown" or "moving" or "mana_insufficient" or "ready" or "capacity_exhausted")&&
   (decimal)support.ReadyAtMs-support.LastAcceptedMs==MobileSelfSupportContract.CooldownMs&&
   (decimal)support.ActiveUntilMs-support.LastAcceptedMs==MobileSelfSupportContract.DurationMs&&
   Remaining(support.ActiveUntilMs,MobileSelfSupportContract.DurationMs,elapsed) is>0 and var supportRemaining)
   jinzhong=new(MobileSelfSupportContract.DisplaySkillId,supportRemaining,null);
  if(state.Wuxiang is{Granted:true,ActiveUntilMs:>0,RemainingPool:>0} shield&&MobileWuxiangState.Valid(shield)&&
   Remaining(shield.ActiveUntilMs,MobileWuxiangContract.DurationMs,elapsed) is>0 and var shieldRemaining)
   wuxiang=new(MobileWuxiangContract.UnitySpellId,shieldRemaining,shield.RemainingPool);
  return new(jinzhong,wuxiang);
 }
 private long Remaining(long until,int duration,decimal elapsed)
 {
  decimal confirmed=(decimal)until-serverSample;
  if(confirmed<=0||confirmed>duration||elapsed<0||elapsed>=confirmed)return 0;
  return (long)(confirmed-elapsed);
 }
}
