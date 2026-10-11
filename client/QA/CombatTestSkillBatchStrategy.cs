namespace Jianxia2.Client.QA;

// Finite QA runtime strategies. Source parser136 is not a blanket runtime policy.
// Each branch retains an exact equipment transition, skill set and presentation.
internal static class CombatTestSkillBatchStrategy
{
    internal const string Identity="original-ui-sabre-explicit-route-v2";
    internal const string SwordIdentity="original-ui-sword-explicit-route-v1";
    internal const string WenshuIdentity="original-ui-glove39-white-impact-v1";
    internal static readonly System.Collections.ObjectModel.ReadOnlyCollection<int> SabreSkillIds=
        Array.AsReadOnly(new[]{24,25,27,1062,1064,1065,2148,2359,2360,2457,2458});
    internal static readonly System.Collections.ObjectModel.ReadOnlyCollection<int> SwordSkillIds=Array.AsReadOnly(new[]{78,126,127,128,129,130,131,136,1020,1021,1024,1030,2314,2315,2343,2344,2345,2410,2411});
    internal static readonly System.Collections.ObjectModel.ReadOnlyCollection<int> RegisteredSkillIds=
        Array.AsReadOnly(new[]{24,25,27,39,78,126,127,128,129,130,131,136,1020,1021,1024,1030,1062,1064,1065,2148,2314,2315,2343,2344,2345,2359,2360,2410,2411,2457,2458});
    internal static string IdentityFor(CombatTestSkillBatchManifest batch)=>batch.Weapon switch
    {
        {Action:"equip",Genre:0,Detail:3,Particular:2219,EquipmentSlot:2,EffectiveWeaponType:3}=>Identity,
        {Action:"none",Genre:0,Detail:0,Particular:0,EquipmentSlot:2,EffectiveWeaponType:2}=>SwordIdentity,
        {Action:"equip",Genre:0,Detail:0,Particular:4219,EquipmentSlot:2,EffectiveWeaponType:0}=>WenshuIdentity,
        _=>throw new InvalidDataException("skill_batch_strategy_weapon_not_registered")
    };
    internal static void Require(CombatTestSkillBatchManifest batch)
    {
        string identity=IdentityFor(batch);
        if(identity==WenshuIdentity&&batch.Skills.Count!=1)throw new InvalidDataException("skill_batch_strategy39_single_target_only");
        if(identity==SwordIdentity&&batch.Skills.Any(x=>x.SkillId==131)&&batch.Skills.Count!=1)throw new InvalidDataException("skill_batch_strategy131_single_target_only");
        var expectedRoutes=new List<CombatTestBatchRouteStep>();string previousAnchor="";int previousTargetRank=-1;
        foreach(var skill in batch.Skills)
        {
            string model=skill.TargetModel;int rank=model switch{"monster_10025"=>0,"monster_10026"=>1,"monster_10027"=>2,_=>-1};
            bool mapped=skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"&&skill.IconKey.StartsWith("UI_Skill:",StringComparison.Ordinal);
            bool generic=skill.IconStatus=="UNMAPPED_EXPLICIT_GENERIC_AND_TEXT"&&skill.IconKey.Length==0;
            bool registered=identity switch
            {
                Identity=>SabreSkillIds.Contains(skill.SkillId)&&skill.WeaponMask==8&&skill.Range>=1.4f&&skill.Range<=12f&&skill.Presentation=="receipt-watermark-only"&&(mapped||generic),
                SwordIdentity=>SwordSkillIds.Contains(skill.SkillId)&&skill.WeaponMask==4&&skill.Range==6f&&skill.Presentation=="receipt-watermark-only"&&(skill.SkillId==131?generic:mapped),
                WenshuIdentity=>skill.SkillId==39&&skill.WeaponMask==1&&skill.Range==.96f&&model=="monster_10025"&&skill.Presentation=="original39-white-impact"&&mapped,
                _=>false
            };
            if(!registered||rank<=previousTargetRank||skill.Level!=1||!float.IsFinite(skill.Range))
                throw new InvalidDataException("skill_batch_strategy_skill_target_or_presentation_not_registered");
            previousTargetRank=rank;
            if(model=="monster_10027"&&previousAnchor!="monster_10026")expectedRoutes.Add(new(skill.SkillId,"monster_10026","transit"));
            expectedRoutes.Add(new(skill.SkillId,model,"approach"));previousAnchor=model;
        }
        if(!batch.RouteSteps.SequenceEqual(expectedRoutes))throw new InvalidDataException("skill_batch_strategy_route_not_registered");
    }
}
