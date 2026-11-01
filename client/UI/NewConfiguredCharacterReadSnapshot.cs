using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;

public sealed record NewCharacterTrainingDamageRead(int Owned,bool Equipped,int BaseDamage,int SourceMinimum,int SourceMaximum,string PolicySha256)
{
 public bool Valid=>Owned is 0 or 1&&(!Equipped||Owned==1)&&PolicySha256==NewTrainingEquipmentProtocol.DamagePolicySha256&&BaseDamage==(Equipped?NewTrainingEquipmentProtocol.EquippedBaseDamage:NewTrainingEquipmentProtocol.UnarmedBaseDamage)&&SourceMinimum==NewTrainingEquipmentProtocol.SourceWeaponMinimum&&SourceMaximum==NewTrainingEquipmentProtocol.SourceWeaponMaximum;
}


// Presentation identity, not a capability. Only Main's already-admitted ledger
// and health states may construct this read-only projection; no network requests.
public sealed record NewCharacterReadOwner(object Transport,int LocalGeneration,int ReceiveGeneration,
 string CharacterId,long ServerGeneration,uint MapId,long MapEpoch)
{
 public bool Same(NewCharacterReadOwner other)=>ReferenceEquals(Transport,other.Transport)&&
  LocalGeneration==other.LocalGeneration&&ReceiveGeneration==other.ReceiveGeneration&&
  CharacterId==other.CharacterId&&ServerGeneration==other.ServerGeneration&&MapId==other.MapId&&MapEpoch==other.MapEpoch;
}
public sealed record NewConfiguredCharacterReadSnapshot(NewCharacterReadOwner Owner,int Level,
 long Earned,long Spent,long Available,int? Hp,int? MaxHp,NewCharacterTrainingDamageRead? TrainingDamage=null,bool TrainingDamageNegotiated=false)
{
 public bool Valid=>Owner is not null&&Owner.Transport is not null&&Owner.LocalGeneration>0&&Owner.ReceiveGeneration>0&&
  !string.IsNullOrWhiteSpace(Owner.CharacterId)&&Owner.CharacterId.Length<=128&&Owner.ServerGeneration>0&&Owner.MapId>0&&Owner.MapEpoch>0&&
  Level is >=1 and <=120&&Earned>=0&&Spent>=0&&Spent<=Earned&&Available==Earned-Spent&&
  (Hp is null&&MaxHp is null||Hp is >=0&&MaxHp is >0&&Hp<=MaxHp)&&
  (TrainingDamage is null||TrainingDamageNegotiated&&TrainingDamage.Valid);
}
