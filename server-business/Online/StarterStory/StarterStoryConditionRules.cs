using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;

namespace Jianxia2.BusinessHost.StarterStory;

internal enum StarterStoryConditionKind { MinimumLevel, TaskVariableEquals, NoPlayerRoute, PreviousTaskComplete, SourceEquipment, SpecifiedTaskComplete, PlayerSex }
internal sealed record StarterStoryCondition(int SourceId, StarterStoryConditionKind Kind, int Key = 0, int Value = 0, SourceItemKey? Item = null);

// Bounded interpretation of verified gtask_condition rows, not general Lua execution.
// Params are cells 3..8; cells 9..10 are original comments, not executable input.
internal sealed class StarterStoryConditionRules
{
    internal IReadOnlyList<StarterStoryCondition> Accept { get; }
    internal IReadOnlyList<StarterStoryCondition> Finish { get; }
    private StarterStoryConditionRules(StarterStoryCondition[] accept, StarterStoryCondition[] finish)
    { Accept = Array.AsReadOnly(accept); Finish = Array.AsReadOnly(finish); }
    internal static StarterStoryConditionRules Compile(string accept, string finish, JsonElement rows)
    {
        if(rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() >4096) throw Invalid();
        var definitions = new Dictionary<int,StarterStoryCondition>();
        foreach(var row in rows.EnumerateArray())
        {
            if(row.ValueKind != JsonValueKind.Object || !row.TryGetProperty("cells",out var cells) ||
                cells.ValueKind != JsonValueKind.Array || cells.GetArrayLength()!=10 ||
                cells.EnumerateArray().Any(c=>c.ValueKind!=JsonValueKind.String)) throw Invalid();
            string[] c=cells.EnumerateArray().Select(x=>x.GetString()!).ToArray();
            int id=Number(c[0],1,int.MaxValue);
            void Tail(int from) { if(c.Skip(from).Take(8-from).Any(x=>x.Length!=0)) throw Invalid(); }
            StarterStoryCondition condition;
            switch(c[1])
            {
                case "Lv":
                    // Rebirth is not modeled by this admitted first slice.
                    Tail(3); condition=new(id,StarterStoryConditionKind.MinimumLevel,Value:Number(c[2],1,100)); break;
                case "Tv":
                    Tail(5); if(c[2] is not("3359" or "3378") || c[4]!="1") throw Invalid();
                    condition=new(id,StarterStoryConditionKind.TaskVariableEquals,Number(c[2],1,int.MaxValue),Number(c[3],0,int.MaxValue)); break;
                case "CheckPlayerRoute":
                    Tail(3); if(c[2]!="1") throw Invalid();
                    condition=new(id,StarterStoryConditionKind.NoPlayerRoute); break;
                case "ExTask":
                    Tail(2); condition=new(id,StarterStoryConditionKind.PreviousTaskComplete); break;
                case "TaskID":
                    Tail(4); if(c[3]!="1") throw Invalid();
                    condition=new(id,StarterStoryConditionKind.SpecifiedTaskComplete,Key:Number(c[2],1,1240)); break;
                case "Sex":
                    Tail(3); condition=new(id,StarterStoryConditionKind.PlayerSex,Value:Number(c[2],1,2)); break;
                case "Equip":
                    Tail(6); condition=new(id,StarterStoryConditionKind.SourceEquipment,Number(c[2],0,11),
                        Item:new SourceItemKey(Number(c[3],0,1_000_000),Number(c[4],0,1_000_000),Number(c[5],0,1_000_000))); break;
                default: throw Invalid();
            }
            if(!definitions.TryAdd(id,condition)) throw Invalid();
        }
        StarterStoryCondition[] References(string text, bool accepting)
        {
            if(text.Length>512) throw Invalid();
            if(text.Length==0) return [];
            string[] tokens=text.Split('&');
            if(tokens.Length>32) throw Invalid();
            var result=new List<StarterStoryCondition>(); var seen=new HashSet<int>();
            foreach(string token in tokens)
            {
                int id=Number(token,1,int.MaxValue);
                if(!seen.Add(id)||!definitions.TryGetValue(id,out var condition)) throw Invalid();
                result.Add(condition);
            }
            return result.ToArray();
        }
        return new(References(accept,true),References(finish,false));
    }
    // Original GetSex source values: 1 male, 2 female. Do not accept aliases,
    // missing identity, or a mutable client supplied sex field.
    internal static bool MatchesPlayerSex(int sourceSex,string? canonicalGender) =>
        sourceSex switch { 1 => canonicalGender == "male", 2 => canonicalGender == "female", _ => false };
    private static int Number(string s,int min,int max) =>
        s.Length>0 && s.All(char.IsAsciiDigit) && int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out int n) && n>=min && n<=max && n.ToString(CultureInfo.InvariantCulture)==s ? n : throw Invalid();
    private static InvalidDataException Invalid()=>new("starter_condition_domain");
}


// Server-owned read adapters, not client callbacks or new source capabilities.
// Profile differences are deliberate: ordinary rejects absent variables and uses
// stricter pinned weapon identity; mobile retains its existing proof/catalog gate.
internal sealed record StarterStoryConditionContext(int Level,
    Func<int, int, bool> TaskVariableEquals,
    Func<bool> NoPlayerRoute,
    Func<bool> PreviousTaskComplete,
    Func<int, bool> SpecifiedTaskComplete,
    Func<int, bool> PlayerSex,
    Func<StarterStoryCondition, bool> SourceEquipment);

// Shared bounded runtime dispatcher for the already compiled conjunction vocabulary.
// No source expression text, script, OR/group AST or task admission is accepted here.
internal static class StarterStoryConditionEvaluator
{
    private static readonly IReadOnlyDictionary<StarterStoryConditionKind,
        Func<StarterStoryCondition, StarterStoryConditionContext, bool>> Handlers =
        new System.Collections.ObjectModel.ReadOnlyDictionary<StarterStoryConditionKind,
            Func<StarterStoryCondition, StarterStoryConditionContext, bool>>(
            new Dictionary<StarterStoryConditionKind, Func<StarterStoryCondition, StarterStoryConditionContext, bool>>
            {
                [StarterStoryConditionKind.MinimumLevel] = static (rule, context) => context.Level >= rule.Value,
                [StarterStoryConditionKind.TaskVariableEquals] = static (rule, context) => context.TaskVariableEquals(rule.Key, rule.Value),
                [StarterStoryConditionKind.NoPlayerRoute] = static (_, context) => context.NoPlayerRoute(),
                [StarterStoryConditionKind.PreviousTaskComplete] = static (_, context) => context.PreviousTaskComplete(),
                [StarterStoryConditionKind.SpecifiedTaskComplete] = static (rule, context) => context.SpecifiedTaskComplete(rule.Key),
                [StarterStoryConditionKind.PlayerSex] = static (rule, context) => context.PlayerSex(rule.Value),
                [StarterStoryConditionKind.SourceEquipment] = static (rule, context) => context.SourceEquipment(rule)
            });

    internal static bool All(IReadOnlyList<StarterStoryCondition> rules, StarterStoryConditionContext context)
    {
        // Same upper bound as the source-reference compiler. Empty means an
        // explicitly compiled empty conjunction, never an absent raw source cell.
        if (rules.Count > 32) return false;
        foreach (var rule in rules)
            if (rule is null || !Handlers.TryGetValue(rule.Kind, out var handler) || !handler(rule, context)) return false;
        return true;
    }
}
