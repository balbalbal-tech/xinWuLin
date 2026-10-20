using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
int count=0;
void Check(bool condition,string label){if(!condition)throw new Exception(label);Console.WriteLine("PASS "+label);count++;}
void Reject(Action action,string reason,string label)
{
    try{action();throw new Exception("unexpected_accept_"+label);}
    catch(InvalidDataException e) when(e.Message==reason){Check(true,label);}
}
var baseline=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"catalog20-definitions.json")))!;
foreach(var (name,definitions) in baseline)
{
    bool endurance=name.Contains("ndurance");
    foreach(var d in definitions)
    {
        var current=endurance?BladeRootEnduranceDefinitions.Find(d.DefinitionId):BladeRootCombatDefinitions.Find(d.DefinitionId);
        Check(current==d,"historical_exact_"+name+"_"+d.DefinitionId);
    }
}
Check(BladeRootCombatDefinitions.All.Count==18&&BladeRootEnduranceDefinitions.All.Count==18,"catalog21_eighteen_direct_roots");
Check(BladeRootCombatDefinitions.All.Select(x=>x.DisplaySkillId).Distinct().Count()==18,"unique_current_display");
Check(MobileBladeRootCombatContract.IsCatalogShapeValid(BladeRootCombatDefinitions.All),"ordinary_complete_shape");
Check(BladeRootCombatDefinitions.All.All(MobileBladeObserverContract.IsDefinitionValid),"every_current_ordinary_root_has_exact_observer_admission");
Check(BladeRootEnduranceDefinitions.All.All(MobileBladeObserverContract.IsDefinitionValid),"every_current_endurance_root_has_exact_observer_admission");
Check(MobileBladeRootEnduranceContract.IsCatalogShapeValid(BladeRootEnduranceDefinitions.All),"endurance_complete_shape");
foreach(var s in MobilePlayerRootWeaponContract.All)
{
    var d=BladeRootCombatDefinitions.Find(s.ClientSkillId)!;
    var e=BladeRootEnduranceDefinitions.Find(s.ClientSkillId)!;
    Check(d==MobilePlayerRootWeaponContract.Definition(s),"new_exact_definition_"+s.GsSkillId);
    Check(e.ConfigurationDigest!=d.ConfigurationDigest&&(e with{ConfigurationDigest=d.ConfigurationDigest})==d,"world_digest_distinct_"+s.GsSkillId);
    Check(MobilePlayerRootWeaponContract.MatchesDefinition(e),"endurance_shape_"+s.GsSkillId);
    var old=new StoredMobileTumoCasts{Casts=[new(){Sequence=1,DefinitionId="unrelated-history"}],NextSequence=2};
    MobilePlayerRootWeaponPolicy.Validate(old);
    Check(!JsonSerializer.Serialize(old).Contains("PlayerWeaponSkill"),"old_json_omits_markers_"+s.GsSkillId);
    var receipt=new StoredMobileTumoCast{Sequence=2,DefinitionId=d.DefinitionId,SourceSkillId=d.SourceSkillId,DisplaySkillId=d.DisplaySkillId};
    var pending=old with{Casts=[..old.Casts,receipt],NextSequence=3};
    Reject(()=>MobilePlayerRootWeaponPolicy.Validate(pending),"player_weapon_skill_receipt_policy","new_receipt_missing_marker_"+s.GsSkillId);
    var activated=MobilePlayerRootWeaponPolicy.Activated(pending,d);
    MobilePlayerRootWeaponPolicy.Validate(activated);
    Check(activated.PlayerWeaponSkillFirstSequence==2,"activation_exact_first_sequence_"+s.GsSkillId);
    Check(MobilePlayerRootWeaponPolicy.Activated(activated,d)==activated,"activation_replay_unchanged_"+s.GsSkillId);
    var round=JsonSerializer.Deserialize<StoredMobileTumoCasts>(JsonSerializer.Serialize(activated))!;
    MobilePlayerRootWeaponPolicy.Validate(round);
    Check(JsonSerializer.Serialize(round)==JsonSerializer.Serialize(activated),"marker_json_roundtrip_"+s.GsSkillId);
    foreach(var corrupted in new[]{
        activated with{PlayerWeaponSkillPolicyId="wrong"},activated with{PlayerWeaponSkillSha256=new string('0',64)},
        activated with{PlayerWeaponSkillFirstSequence=1},activated with{PlayerWeaponSkillFirstSequence=null}})
        Reject(()=>MobilePlayerRootWeaponPolicy.Validate(corrupted),"player_weapon_skill_receipt_policy","marker_tamper_"+s.GsSkillId+"_"+count);
    foreach(var badReceipt in new[]{receipt with{SourceSkillId=242},receipt with{DisplaySkillId=11076}})
        Reject(()=>MobilePlayerRootWeaponPolicy.Validate(activated with{Casts=[..old.Casts,badReceipt]}),
            "player_weapon_skill_receipt_identity","identity_tamper_"+s.GsSkillId+"_"+count);
    Reject(()=>MobilePlayerRootWeaponPolicy.Validate(activated with{Casts=[..old.Casts]}),
        "player_weapon_skill_marker_without_receipt","orphan_marker_"+s.GsSkillId);
    Check(MobilePlayerRootWeaponPolicy.Activated(old,BladeRootCombatDefinitions.Find(11076)!)==old,
        "wuying_not_weapon_activation_"+s.GsSkillId);
}
Check(MobilePlayerRootWeaponContract.FindClient(11807) is null&&MobilePlayerRootWeaponContract.FindClient(11028) is null,"no_internal_child_as_player_root");
Console.WriteLine("ROOT_WEAPON_POLICY_PASS "+count);
