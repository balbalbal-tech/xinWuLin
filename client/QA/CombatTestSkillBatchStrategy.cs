namespace Jianxia2.Client.QA;

// Source admission recognizes136 existing proxies. This finite runtime cohort
// registers only the same saved type3 weapon, Lv1, three ordered rabbit anchors,
// source range>=1.4 and watermark-only presentation. Admission is not test coverage.
internal static class CombatTestSkillBatchStrategy
{
    internal const string Identity="original-ui-sabre-explicit-route-v2";
    internal static readonly System.Collections.ObjectModel.ReadOnlyCollection<int> RegisteredSkillIds=
        Array.AsReadOnly(new[]{24,25,27,1062,1064,1065,2148,2359,2360,2457,2458});
    internal static void Require(CombatTestSkillBatchManifest batch)
    {
        if(batch.Weapon is not {Action:"equip",Genre:0,Detail:3,Particular:2219,EquipmentSlot:2,EffectiveWeaponType:3})
            throw new InvalidDataException("skill_batch_strategy_weapon_not_registered");
        var expectedRoutes=new List<CombatTestBatchRouteStep>();string previousAnchor="";int previousTargetRank=-1;
        foreach(var skill in batch.Skills)
        {
            string model=skill.TargetModel;int rank=model switch{"monster_10025"=>0,"monster_10026"=>1,"monster_10027"=>2,_=>-1};
            bool mapped=skill.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN"&&skill.IconKey.StartsWith("UI_Skill:",StringComparison.Ordinal);
            bool generic=skill.IconStatus=="UNMAPPED_EXPLICIT_GENERIC_AND_TEXT"&&skill.IconKey.Length==0;
            if(!RegisteredSkillIds.Contains(skill.SkillId)||rank<=previousTargetRank||skill.Presentation!="receipt-watermark-only"||
                skill.Level!=1||skill.WeaponMask!=8||!float.IsFinite(skill.Range)||skill.Range<1.4f||skill.Range>12f||!(mapped||generic))
                throw new InvalidDataException("skill_batch_strategy_skill_target_or_presentation_not_registered");
            previousTargetRank=rank;
            if(model=="monster_10027"&&previousAnchor!="monster_10026")
                expectedRoutes.Add(new(skill.SkillId,"monster_10026","transit"));
            expectedRoutes.Add(new(skill.SkillId,model,"approach"));previousAnchor=model;
        }
        if(!batch.RouteSteps.SequenceEqual(expectedRoutes))throw new InvalidDataException("skill_batch_strategy_route_not_registered");
    }
}
