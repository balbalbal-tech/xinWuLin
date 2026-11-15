namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;
// Arithmetic only. Inputs must first be authenticated against the one saved HP
// history and exact owner/target/life/cut. A plan never grants write authority.
internal readonly record struct LethalHitPlan(int HpBefore,int HpAfter,int Damage,bool CreatesDeath);
internal readonly record struct LethalRevivePlan(int LifeBefore,int LifeAfter,int HpBefore,int HpAfter);
internal static class OrdinaryLethalTrainingPlan
{
 internal const int MaximumHits=20,IntervalMs=2000,Range=160;
 internal static bool TryHit(int currentHp,int life,int acceptedHits,bool terminal,out LethalHitPlan plan)
 {
  plan=default;
  if(terminal||life!=1||currentHp is <1 or >100||acceptedHits is <0 or >=MaximumHits)return false;
  int damage=Math.Min(5,currentHp),after=currentHp-damage;
  plan=new(currentHp,after,damage,after==0);return true;
 }
 internal static bool TryRevive(int hp,int life,bool dead,bool terminal,string recordedDeathId,string requestedDeathId,out LethalRevivePlan plan)
 {
  plan=default;
  if(terminal||!dead||hp!=0||life!=1||!Id(recordedDeathId)||!string.Equals(recordedDeathId,requestedDeathId,StringComparison.Ordinal))return false;
  plan=new(1,2,0,1);return true;
 }
 // Terminal reserve remains even after hit capacity is exhausted or death occurs.
 internal static int ReservedCommands(int hits,bool terminal,bool dead)
 {
  if(hits is <0 or >MaximumHits)throw new InvalidDataException("lethal_training_hit_count");
  return terminal?0:dead?1:checked(MaximumHits-hits+1);
 }
 private static bool Id(string? id)=>id is{Length:32}&&id.All(char.IsAsciiHexDigit);
}
