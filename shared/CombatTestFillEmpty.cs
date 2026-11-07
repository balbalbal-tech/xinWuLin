namespace Jianxia2.Shared;
// NEW deterministic convenience; no claim of best stats or original gameplay.
public static class CombatTestFillEmpty
{
 public const string Action="fill-empty-equipment";
 public static IReadOnlyList<long> Select(IEnumerable<int> occupied,IEnumerable<(long Id,int Cell,int Slot,bool Eligible)> candidates)
 {
  var filled=occupied.ToHashSet();var result=new List<long>();
  foreach(var i in candidates.OrderBy(x=>x.Cell).ThenBy(x=>x.Id))
   if(i.Eligible&&i.Id>0&&i.Cell is >=0 and <64&&i.Slot is >=1 and <=5&&filled.Add(i.Slot))result.Add(i.Id);
  return result;
 }
}
