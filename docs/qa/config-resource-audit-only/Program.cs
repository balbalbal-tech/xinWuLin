global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared.SourceSkills;
class Program
{
 static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine(name);}
 static void Reject(byte[] bytes,string code){try{SkillConfigurationCoverage.Load(new MemoryStream(bytes));throw new Exception("accepted:"+code);}catch(InvalidDataException e){Check(e.Message==code,code);}}
 static void Main()
 {
  // Entirely synthetic empty catalog, real schema; no resource, template or Host input.
  var bytes=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,authority=SkillConfigurationCoverage.Authority,runtimeAdmissionChanged=false,columns="ID|Name|MaxLevel|Faction|Route|Series|ExtraSeries|Type|Style1|Style2|DamageType|TargetType|WeaponLimit|HorseLimit|MoveType|CastInCity|CastInLeftKey|UseAR|Retrusive|FormerSkillID|FollowingSkillID|FollowingSkillBurstMode|FollowingSkillTargetType|NextSkillID|NextSkillWaitTime|MissleID|MissleWaitTime|SubSkill1ID|SubSkill2ID|PoisonFlag|PoisonSeries|MisslesForm|MissleReferenceFrame|MissleGenerateOrder|MissleRelativePosType|MissleGenerateData|MissleClientOnly|MissleStopWhenMove|ValidObject|UseRange|EffectRadius|BurstTime|BurstSpeed|AnkyloseTime|AnkyloseSpeed|MissleNum|LvlSetScript|LevelUpScript|DefaultAttrib1|DefaultValue1|DefaultAttrib2|DefaultValue2|DefaultAttrib3|DefaultValue3|DefaultAttrib4|DefaultValue4|PersistTimeEnhanceCoefficient|PersistTimeUpperLimitSec|SpecialStateLimit||".Split('|'),fieldGroups=new{synthetic=Enumerable.Range(0,59).ToArray()},skills=Array.Empty<object>(),coverage=new{masterRows=0,learnListRows=0,rootCandidates=0,derivedStages=0,configuredCostRecords=0}});
  var digest=SHA256.HashData(bytes);
  var plain=SkillConfigurationCoverage.Load(new MemoryStream(bytes));Check(plain.SourceAuditMatches is null&&plain.DocumentSha256==Convert.ToHexString(digest),"no-pin-actual-identity");
  Check(SkillConfigurationCoverage.Load(new MemoryStream(bytes),new byte[32]).SourceAuditMatches==false,"mismatch-nonblocking");
  Reject(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\"runtimeAdmissionChanged\":false","\"runtimeAdmissionChanged\":true")),"skill_configuration_authority");
  Reject(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(bytes).Replace("\"masterRows\":0","\"masterRows\":1")),"skill_configuration_counts");
  Reject(new byte[16*1024*1024+1],"skill_configuration_budget");
 }
}
