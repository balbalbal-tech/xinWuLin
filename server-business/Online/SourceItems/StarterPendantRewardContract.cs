using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.SourceItems;

// Source contract and pure candidate-delta checks, NOT quest admission, an instance
// issuer or a Store commit. No caller-supplied task flag can authorize a reward here.
public sealed class StarterPendantRewardContract
{
 public const string MainSha256="7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926";
 public const string ConditionSha256="07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025";
 public int TaskId{get;}
 public int RequiredCompletedTask=>TaskId-2;
 public int AcceptVariable=>3359;
 public int AcceptIncrement=>1; // Accept phase, not another increment at reward time.
 public int Experience=>20;
 public int Quantity=>1;
 public StarterPendantSourceBinding Item{get;}
 public string IdentitySha256{get;}
 StarterPendantRewardContract(int task,StarterPendantSourceBinding item)
 {
  TaskId=task;Item=item;
  IdentitySha256=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,TaskId,RequiredCompletedTask,MainSha256,ConditionSha256,Prize=StarterPendantSourceBinding.PrizeTableSha256,Item=item.IdentitySha256,Quantity,Experience,AcceptVariable,AcceptIncrement,Authority="candidate-delta-only-no-quest-proof"}));
 }
 public static StarterPendantRewardContract Read(int task,byte[] main,byte[] condition,byte[] prize,byte[] ring,byte[] position)
 {
  if(task is not (266 or 267))throw Bad("task");
  var m=Rows(main,MainSha256,1,task);var c=Rows(condition,ConditionSha256,0,task+32);
  var action=Rows(prize,StarterPendantSourceBinding.PrizeTableSha256,0,241);var xp=Rows(prize,StarterPendantSourceBinding.PrizeTableSha256,0,246);
  if(!m.Take(9).SequenceEqual(new[]{"拜见饰品店老板",task.ToString(),"0",task==266?"男装店老板":"女装店老板","饰品店老板",(task+32).ToString(),"","241","254&246"})||!m.Skip(9).Take(5).SequenceEqual(new[]{"3;50","3;50","-1","-1",""}))throw Bad("main");
  if(!c.Skip(1).Take(3).SequenceEqual(new[]{"TaskID",(task-2).ToString(),"1"})||!action.Skip(1).Take(4).SequenceEqual(new[]{"Tv","3359","1",""})||!xp.Skip(1).Take(2).SequenceEqual(new[]{"Exp","20"}))throw Bad("reward_or_prerequisite");
  return new(task,StarterPendantSourceBinding.Read(ring,prize,position));
 }
 // Only validates the equipment and XP portions of a proposed single-root commit.
 // The future authority must ALSO validate completion bitmap, acceptance action,
 // exact live NPC dispatch, operation replay, lease/CAS and all other root fields.
 // A successful return is deliberately void: no reusable grant/capability is issued.
 public void ValidateCandidateDelta(EquipmentPlanState before,EquipmentPlanState after,long experienceBefore,long experienceAfter,string newInstance)
 {
  EquipmentLocationPlanner.Validate(before);EquipmentLocationPlanner.Validate(after);
  if(before.Owner!=after.Owner||before.Capacity!=after.Capacity||before.Revision==long.MaxValue||after.Revision!=before.Revision+1)throw Bad("root_boundary");
  if(experienceBefore<0||experienceBefore>long.MaxValue-Experience||experienceAfter!=experienceBefore+Experience)throw Bad("complete_experience");
  if(!EquipmentLocationPlanner.Identity(newInstance)||before.Instances.ContainsKey(newInstance)||after.Instances.Count!=before.Instances.Count+1||!after.Instances.TryGetValue(newInstance,out var item)||item.Generation!=1||item.NativePosition!=4||after.Locations[newInstance] is not EquipmentPlanBag)throw Bad("one_new_bag_pendant");
  foreach(var (id,old) in before.Instances)
   if(!after.Instances.TryGetValue(id,out var current)||current!=old||!after.Locations.TryGetValue(id,out var location)||location!=before.Locations[id])throw Bad("existing_ownership_or_location_changed");
 }
 static string[] Rows(byte[] bytes,string hash,int key,int id)
 {
  if(bytes is null||bytes.Length>4*1024*1024||Hash(bytes)!=hash)throw Bad("source_hash");
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  var rows=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes).Split('\n').Select(x=>x.TrimEnd('\r').Split('\t')).Where(x=>x.Length>key&&x[key]==id.ToString()).ToArray();
  if(rows.Length!=1)throw Bad("source_row");return rows[0];
 }
 static string Hash(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string reason)=>new("starter_pendant_reward_"+reason);
}
