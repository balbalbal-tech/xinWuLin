using System.Text.Json;
using Jianxia2.Shared;
var rows=MobilePlayerRootWeaponContract.All;
var snapshot=JsonSerializer.Serialize(new {MobilePlayerRootWeaponContract.Sha256,Specs=rows,Definitions=rows.Select(MobilePlayerRootWeaponContract.Definition).ToArray()});
if(args.Length==2&&args[0]=="--snapshot"){File.WriteAllText(args[1],snapshot);return;}
if(args.Length!=1||File.ReadAllText(args[0])!=snapshot)throw new Exception("published_weapon_full_snapshot_changed");
int count=1;void Check(bool ok){count++;if(!ok)throw new Exception("weapon_config_check_"+count);}
foreach(var s in rows){var d=MobilePlayerRootWeaponContract.Definition(s);Check(MobilePlayerRootWeaponContract.MatchesDefinition(d));Check(ReferenceEquals(s,MobilePlayerRootWeaponContract.Find(s.DefinitionId)));Check(ReferenceEquals(s,MobilePlayerRootWeaponContract.FindClient(s.ClientSkillId)));Check(!MobilePlayerRootWeaponContract.MatchesDefinition(d with{ManaCost=d.ManaCost+1}));Check(!MobilePlayerRootWeaponContract.MatchesDefinition(d with{DisplaySkillId=999999}));Check(!MobilePlayerRootWeaponContract.MatchesDefinition(d with{ChantMilliseconds=d.ChantMilliseconds+1}));}
Check(MobilePlayerRootWeaponContract.Find("unknown")==null);
try{MobilePlayerRootWeaponContract.Definition(rows[0] with{GsSkillId=999999});throw new Exception("foreign_accepted");}catch(InvalidDataException){count++;}
Console.WriteLine($"PASS {count} weapon config checks: exact full specs/order/digests/presentation snapshot, lookup and fail-closed unknown definitions");
