using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatSkills;

// Finite managed model of the historically reviewed teacher and helper. It is
// independent of NPC placement. Full Include/master_main UI is not executed.
internal sealed class CombatTeacher1228
{
    internal CombatTeacher1228(string root)
    {
        // These local scripts are bounded provenance only. The finite C# NEW adapter
        // below is versioned independently; loading them never executes arbitrary Lua.
        foreach(var name in new[]{"teacher.lua","skill_tree.lua","faction_head.lua"})
        {
            var bytes=ResourceAssetBytes.ReadFile(Path.Combine(root,name),1048576);
            if(bytes.Any(x=>x==0))throw new InvalidDataException("combat_teacher_source_text:"+name);
        }
    }
    // The integer zero returned for an unlearned skill is a number, not nil.
    // Lua's `not skillLevel` must not treat zero as absent. Calfroskill has an
    // implicit nil fallthrough for a failed OR; source compares its result ==1.
    internal static long ExperienceCost(int currentLevel)
    {
        if(currentLevel is <0 or >7)throw new ArgumentOutOfRangeException(nameof(currentLevel));
        return Jianxia2.BusinessHost.ActiveSkills.ConfiguredLearningExperience.Existing1228.Cost(currentLevel);
    }
    internal static int RequiredLevel(int nextLevel)
    {
        if(nextLevel is <1 or >8)throw new ArgumentOutOfRangeException(nameof(nextLevel));
        return Jianxia2.BusinessHost.ActiveSkills.ConfiguredLearningExperience.Existing1228.RequiredPlayerLevel(nextLevel);
    }
    internal CombatLearningQuote Quote(OnlineState state,uint id,StoredCombatSkills? skills)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        // Actual native Lua GetSkillLevel registration e63469 passes true to
        //4f24e6: it reads effective byte(+9), not learned base byte(+8).
        int current=skills?.Learned.GetValueOrDefault(1228)?.EffectiveLevel??0;
        if(current>=8)return new(0,53,0,0,700,false,false,"combat_skill_at_maximum");
        int next=current+1,required=RequiredLevel(next);long exp=ExperienceCost(current),cash=exp/2;
        string code=p.Sect!=10||p.Route!=30?"teacher_faction10_route30_required":
            a.Level<required?"teacher_player_level_insufficient":p.Experience<exp?"teacher_experience_insufficient":
            skills?.Learned.ContainsKey(1228)!=true&&!(skills?.Learned.GetValueOrDefault(1223)?.EffectiveLevel>=1||skills?.Learned.GetValueOrDefault(1224)?.EffectiveLevel>=1)?"teacher_prerequisite1223_or1224_required":
            a.Economy?.Cash is not long balance||balance<cash?"teacher_cash_insufficient":"";
        return new(next,required,exp,cash,700,false,code.Length==0,code);
    }
}
