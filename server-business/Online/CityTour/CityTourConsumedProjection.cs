using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.CityTour;

// NEW finite typed projection of what the CityTour service consumes, not a
// resource byte pin or a claim that original Lua behavior has been recovered.
internal static class CityTourConsumedProjection
{
 internal const string MaleBaseline = "d21d34cad650907988b16320e6c88d62baa16728423fb26184de72268423ba9b";
 internal const string FemaleBaseline = "497c2e690f1b03f3d11a3273299d06d1f097d9cfa3c278e34a419d9b0098b276";
 internal static bool IsIdentity(string value)=>value.Length==64 && value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 internal static void RequireSaved(string gender,string actual,string? saved)
 {
  if(!IsIdentity(actual) || saved is not null && !IsIdentity(saved))throw new InvalidDataException("city_consumed_identity_shape");
  string baseline=gender switch{"male"=>MaleBaseline,"female"=>FemaleBaseline,_=>throw new InvalidDataException("city_consumed_gender_scope")};
  if(saved==actual || saved is null && actual==baseline)return;
  throw new InvalidDataException($"city_consumed_projection_incompatible;gender={gender};actual={actual};saved={saved??"legacy-baseline-only"};baseline={baseline}");
 }
 internal static string Identity(IReadOnlyDictionary<int,CityTourDefinition> defs,string gender)
 {
  using var m=new MemoryStream();using(var w=new BinaryWriter(m,new UTF8Encoding(false,true),true))
  {
   w.Write("NEW-citytour-owned-consumed-v1");w.Write(gender);
   var ids=CityTourPolicy.CityTasks(gender);w.Write(ids.Count);
   foreach(int id in ids)
   {
    var t=defs[id];var s=t.Story;if(s.Actions is not null||s.Conditions is not null)throw new InvalidDataException("city_projection_action_model");
    w.Write(id);w.Write(s.Name);w.Write(s.FromNpc);w.Write(s.ToNpc);w.Write(s.FromKey);w.Write(s.ToKey);
    w.Write(s.AcceptReserve.FreeCells);w.Write(s.AcceptReserve.FreeWeight);w.Write(s.FinishReserve.FreeCells);w.Write(s.FinishReserve.FreeWeight);
    void Lines(IReadOnlyList<string> lines){w.Write(lines.Count);foreach(string line in lines)w.Write(line);}
    Lines(s.AcceptDialogue);Lines(s.FinishDialogue);w.Write(s.AcceptTip);w.Write(s.FinishTip);w.Write(s.AcceptDescription);w.Write(s.FinishDescription);w.Write(s.UnfinishedDialogue);
    w.Write(CityTourPolicy.PreviousTask(id,gender));w.Write(id==268?965:0);w.Write(t.Rewards.Count);
    foreach(var r in t.Rewards)
    {
     w.Write(r.PrizeId);w.Write(r.Kind);w.Write(r.Amount);w.Write(r.Item is not null);
     if(r.Item is{} i){w.Write(i.PrizeId);w.Write(i.Genre);w.Write(i.Detail);w.Write(i.Particular);w.Write(i.Name);w.Write(i.Quantity);w.Write(i.Weight);w.Write(i.RequiredLevel);w.Write(i.EquipmentSlot);w.Write(i.MaximumStack);w.Write(i.SourceArguments);}
    }
   }
  }
  return Convert.ToHexString(SHA256.HashData(m.ToArray())).ToLowerInvariant();
 }
}
