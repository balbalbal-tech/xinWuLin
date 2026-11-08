using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.BusinessHost.SourceItems;

// Original262 prize244 -> exact weapon988 -> original263 condition7000.
// No grant, task authorization, owned-instance receipt or executable combat effects.
public sealed class StarterWeaponSourceCondition
{
 public const string RawRowSha256="010c2e059d3a66c09d7895da4bfa1c089ddd9e77d4beaebe73e36b5c4f1f5b0a";
 public const string PrizeArguments="0,0,10015,1,1,-1,-1,-1,-1,-1,-1";
 public OriginalEquipmentRow Definition{get;}
 public string IdentitySha256{get;}
 public int NativePosition=>2;
 StarterWeaponSourceCondition(OriginalEquipmentRow row)
 {
  Definition=row;
  IdentitySha256=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,OriginalEquipmentSource.SourceCommit,Weapon=row.SourceSha256,Line=988,RawRowSha256,Main=StarterPendantRewardContract.MainSha256,Conditions=StarterPendantRewardContract.ConditionSha256,Prizes=StarterPendantSourceBinding.PrizeTableSha256,Prize=244,PrizeArguments,Condition=7000,Position=2,PositionSource=OriginalEquipmentPositions.SourceSha256,Authority="source-condition-only-no-instance-proof"}));
 }
 public static StarterWeaponSourceCondition Read(byte[] weapon,byte[] main,byte[] conditions,byte[] prizes,byte[] positions)
 {
  var row=OriginalEquipmentSource.Read(OriginalEquipmentFamily.Weapon,weapon,988,0,10015);
  var lines=weapon.AsSpan();for(int n=1;n<988;n++){int end=lines.IndexOf((byte)'\n');if(end<0)throw Bad("line");lines=lines[(end+1)..];}int e=lines.IndexOf((byte)'\n');if(e>=0)lines=lines[..e];if(!lines.IsEmpty&&lines[^1]=='\r')lines=lines[..^1];
  if(Hash(lines)!=RawRowSha256||row.Name!="侠少护腕"||row.RequiredLevel!=1||OriginalEquipmentPositions.Read(positions).Find(row.Detail)!=2)throw Bad("definition");
  var p=Find(prizes,StarterPendantSourceBinding.PrizeTableSha256,0,244);var c=Find(conditions,StarterPendantRewardContract.ConditionSha256,0,7000);var m262=Find(main,StarterPendantRewardContract.MainSha256,1,262);var m263=Find(main,StarterPendantRewardContract.MainSha256,1,263);
  if(!p.Skip(1).Take(3).SequenceEqual(new[]{"Item",PrizeArguments,row.Name})||!c.Skip(1).Take(5).SequenceEqual(new[]{"Equip","2","0","0","10015"})||m262[8]!="243&244"||m263[6]!="7000")throw Bad("task_source_link");
  return new(row);
 }
 // A source-condition comparison, not a live quest predicate. Requires exact
 // verified definition identity, not name, slot alone or caller-supplied tuple.
 // The future authority must separately prove the instance's task receipt/owner,
 // current committed location and contact/quest state under its root lease.
 public bool MatchesSourceCondition(OriginalEquipmentRow source,int currentNativeSlot,bool actuallyEquipped)
 {
  if(source is null)return false;
  return actuallyEquipped&&currentNativeSlot==2&&source.Family==OriginalEquipmentFamily.Weapon&&source.SourceSha256==Definition.SourceSha256&&source.Line==988&&source.Genre==0&&source.Detail==0&&source.Particular==10015&&!source.Cells.IsDefault&&source.Cells.SequenceEqual(Definition.Cells)&&(source with{Cells=Definition.Cells})==Definition;
 }
 static string[] Find(byte[] bytes,string hash,int key,int id)
 {
  if(bytes is null||bytes.Length>4*1024*1024||Hash(bytes)!=hash)throw Bad("source_hash");Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  var rows=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes).Split('\n').Select(x=>x.TrimEnd('\r').Split('\t')).Where(x=>x.Length>key&&x[key]==id.ToString()).ToArray();if(rows.Length!=1)throw Bad("source_row");return rows[0];
 }
 static string Hash(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string reason)=>new("starter_weapon_source_"+reason);
}
