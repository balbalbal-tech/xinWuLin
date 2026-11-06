using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;

namespace Jianxia2.BusinessHost.StarterStory;

internal enum StarterStoryConditionKind { MinimumLevel, TaskVariableEquals, NoPlayerRoute, PreviousTaskComplete, SourceEquipment, SpecifiedTaskComplete, PlayerSex, TaskVariableGreaterThan, TaskVariableComparison, SourceItemAvailability, SpecifiedTaskNotTaken }
internal sealed record StarterStoryCondition(int SourceId, StarterStoryConditionKind Kind, int Key = 0, int Value = 0, SourceItemKey? Item = null,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] int Comparison = 0);

// Bounded interpretation of verified gtask_condition rows, not general Lua execution.
// Params are cells 3..8; cells 9..10 are original comments, not executable input.
internal sealed class StarterStoryConditionRules
{
    internal IReadOnlyList<StarterStoryCondition> Accept { get; }
    internal IReadOnlyList<StarterStoryCondition> Finish { get; }
    internal GsTaskBooleanExpression? AcceptExpression { get; }
    internal GsTaskBooleanExpression? FinishExpression { get; }
    private StarterStoryConditionRules(StarterStoryCondition[] accept, StarterStoryCondition[] finish,
        GsTaskBooleanExpression? acceptExpression, GsTaskBooleanExpression? finishExpression)
    { Accept = Array.AsReadOnly(accept); Finish = Array.AsReadOnly(finish); AcceptExpression=acceptExpression; FinishExpression=finishExpression; }
    internal bool Evaluate(bool finish, Func<StarterStoryCondition,bool> evaluateLeaf) =>
        (finish?FinishExpression:AcceptExpression) is {} expression ? expression.Evaluate(evaluateLeaf) :
        (finish?Finish:Accept).All(evaluateLeaf);
    internal bool Evaluate(bool finish, StarterStoryConditionContext context) =>
        Evaluate(finish, condition=>StarterStoryConditionEvaluator.One(condition,context));
    internal static StarterStoryConditionRules Compile(string accept, string finish, JsonElement rows, bool allowBooleanExpressions=false,bool allowAcceptItems=false,SourceItemCatalog? itemCatalog=null)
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
                    Tail(5); if(!StarterStoryAdmissionPolicy.Shipping.AllowsVariableText(c[2])) throw Invalid();
                    int comparison=Number(c[4],1,6);
                    var variableKind=comparison switch {1=>StarterStoryConditionKind.TaskVariableEquals,2=>StarterStoryConditionKind.TaskVariableGreaterThan,_=>StarterStoryConditionKind.TaskVariableComparison};
                    condition=new(id,variableKind,Number(c[2],1,int.MaxValue),Number(c[3],0,int.MaxValue),Comparison:comparison>=3?comparison:0); break;
                case "Item":
                    if(!allowAcceptItems||itemCatalog is null)throw Invalid();
                    Tail(7);var itemKey=new SourceItemKey(Number(c[2],0,255),Number(c[3],0,255),Number(c[4],0,65535));
                    if(!itemCatalog.Grants.ContainsKey(itemKey))throw Invalid();
                    condition=new(id,StarterStoryConditionKind.SourceItemAvailability,Value:Number(c[5],1,32767),Item:itemKey);break;
                case "CheckPlayerRoute":
                    Tail(3); if(c[2]!="1") throw Invalid();
                    condition=new(id,StarterStoryConditionKind.NoPlayerRoute); break;
                case "ExTask":
                    Tail(2); condition=new(id,StarterStoryConditionKind.PreviousTaskComplete); break;
                case "TaskID":
                    Tail(4); if(c[3] is not ("0" or "1")) throw Invalid();
                    // Original check_taskid mode0 requires both no active slot and no completion bit.
                    condition=new(id,c[3]=="1"?StarterStoryConditionKind.SpecifiedTaskComplete:StarterStoryConditionKind.SpecifiedTaskNotTaken,Key:Number(c[2],1,1240)); break;
                case "Sex":
                    Tail(3); condition=new(id,StarterStoryConditionKind.PlayerSex,Value:Number(c[2],1,2)); break;
                case "Equip":
                    Tail(6); condition=new(id,StarterStoryConditionKind.SourceEquipment,Number(c[2],0,11),
                        Item:new SourceItemKey(Number(c[3],0,1_000_000),Number(c[4],0,1_000_000),Number(c[5],0,1_000_000))); break;
                default: throw Invalid();
            }
            if(!definitions.TryAdd(id,condition)) throw Invalid();
        }
        GsTaskBooleanExpression? acceptExpression=null, finishExpression=null;
        StarterStoryCondition[] References(string text, bool accepting)
        {
            if(text.Length>512) throw Invalid();
            if(text.Length==0) return [];
            if(allowBooleanExpressions && text.IndexOfAny(['|','(',')'])>=0)
            {
                var expression=GsTaskBooleanExpression.Compile(text,definitions);
                if(accepting)acceptExpression=expression;else finishExpression=expression;
                return expression.ReferencedConditions.ToArray();
            }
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
        var accepted=References(accept,true);var finished=References(finish,false);
        if(finished.Any(x=>x.Kind==StarterStoryConditionKind.SourceItemAvailability))throw Invalid();
        return new(accepted,finished,acceptExpression,finishExpression);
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
    Func<StarterStoryCondition, bool> SourceEquipment,
    Func<int, int, bool>? TaskVariableGreaterThan = null,
    Func<int, int, int, bool>? TaskVariableComparison = null,
    Func<StarterStoryCondition,bool>? SourceItemAvailability = null,
    Func<int,bool>? SpecifiedTaskNotTaken = null)
{
    internal bool CompareVariable(StarterStoryCondition rule)
    {
        int mode=GsTaskVariableComparison.Mode(rule);
        if(mode==0)return false;
        if(TaskVariableComparison is {} compare)return compare(rule.Key,rule.Value,mode);
        // Existing pure/legacy adapters retain their original two callbacks.
        // Missing generic adapters never gain modes3–6 by implication.
        return mode switch {1=>TaskVariableEquals(rule.Key,rule.Value),2=>TaskVariableGreaterThan?.Invoke(rule.Key,rule.Value)==true,_=>false};
    }
}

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
                [StarterStoryConditionKind.TaskVariableEquals] = Variable,
                // Source check_tv mode2 is strictly greater, never >=. Absent adapter fails closed.
                [StarterStoryConditionKind.TaskVariableGreaterThan] = Variable,
                [StarterStoryConditionKind.TaskVariableComparison] = Variable,
                [StarterStoryConditionKind.NoPlayerRoute] = static (_, context) => context.NoPlayerRoute(),
                [StarterStoryConditionKind.PreviousTaskComplete] = static (_, context) => context.PreviousTaskComplete(),
                [StarterStoryConditionKind.SpecifiedTaskComplete] = static (rule, context) => context.SpecifiedTaskComplete(rule.Key),
                // Missing adapters fail closed. Not-completed alone cannot prove mode0.
                [StarterStoryConditionKind.SpecifiedTaskNotTaken] = static (rule, context) => context.SpecifiedTaskNotTaken?.Invoke(rule.Key)==true,
                [StarterStoryConditionKind.PlayerSex] = static (rule, context) => context.PlayerSex(rule.Value),
                [StarterStoryConditionKind.SourceEquipment] = static (rule, context) => context.SourceEquipment(rule),
                [StarterStoryConditionKind.SourceItemAvailability] = static (rule,context)=>context.SourceItemAvailability?.Invoke(rule)==true
            });

    private static bool Variable(StarterStoryCondition rule,StarterStoryConditionContext context)=>context.CompareVariable(rule);

    internal static bool One(StarterStoryCondition? rule, StarterStoryConditionContext context) =>
        rule is not null && Handlers.TryGetValue(rule.Kind,out var handler) && handler(rule,context);

    internal static bool All(IReadOnlyList<StarterStoryCondition> rules, StarterStoryConditionContext context)
    {
        // Same upper bound as the source-reference compiler. Empty means an
        // explicitly compiled empty conjunction, never an absent raw source cell.
        if (rules.Count > 32) return false;
        foreach (var rule in rules)
            if (!One(rule,context)) return false;
        return true;
    }
}

// NEW persistence-owned admission data, not a native GS capability discovery rule.
// Only local deployment configuration supplies this whitelist; never client/save fields.
// Historical SHA is provenance, not a byte gate. Schema and bounded IDs remain enforced.
internal sealed class StarterStoryAdmissionPolicy
{
    internal const string ResourceName="StarterStory.CurrentAdmissionPolicy";
    internal const string Sha256="adeb1b693f948d4e263908a8bc6fb6b7f61af8663c19173bab09e6aebefa3139";
    private static readonly Lazy<StarterStoryAdmissionPolicy> shipping=new(LoadEmbedded);
    internal static StarterStoryAdmissionPolicy Shipping=>shipping.Value;
    private readonly HashSet<int> variables;
    private readonly HashSet<(string Name,int Amount)> statistics;
    private StarterStoryAdmissionPolicy(HashSet<int> variables,HashSet<(string Name,int Amount)> statistics)
    {this.variables=variables;this.statistics=statistics;}
    internal bool AllowsVariable(int id)=>variables.Contains(id);
    // The condition compiler historically requires canonical text; the action
    // compiler parses first. Keep those distinct lexical acceptance domains.
    internal bool AllowsVariableText(string text)=>variables.Any(id=>id.ToString(CultureInfo.InvariantCulture)==text);
    internal bool AllowsStatistic(string name,int amount)=>statistics.Contains((name,amount));
    internal bool AllowsStatisticText(string name,string amount)=>statistics.Any(x=>x.Name==name&&x.Amount.ToString(CultureInfo.InvariantCulture)==amount);
    private static StarterStoryAdmissionPolicy LoadEmbedded()
    {
        using var stream=typeof(StarterStoryAdmissionPolicy).Assembly.GetManifestResourceStream(ResourceName)
            ??throw new InvalidDataException("task_admission_policy_resource_missing");
        if(stream.Length is <2 or >16384)throw new InvalidDataException("task_admission_policy_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("task_admission_policy_changed");
        return Load(bytes);
    }
    internal static StarterStoryAdmissionPolicy Load(byte[] bytes)
    {
        if(bytes.Length is <2 or >16384)throw new InvalidDataException("task_admission_policy_budget");
        bytes=bytes.ToArray();
        using var doc=ResourceAssetBytes.ParseJson(bytes,new JsonDocumentOptions{MaxDepth=5});var root=doc.RootElement;
        Properties(root,"schemaVersion","classification","sourceCommit","taskVariableIds","statistics");
        if(root.GetProperty("schemaVersion").GetInt32()!=1||root.GetProperty("classification").GetString()!="NEW-current-task-admission-policy-not-native-GS"||
            root.GetProperty("sourceCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")throw new InvalidDataException("task_admission_policy_identity");
        var v=root.GetProperty("taskVariableIds");var s=root.GetProperty("statistics");
        if(v.ValueKind!=JsonValueKind.Array||v.GetArrayLength() is <1 or >256||s.ValueKind!=JsonValueKind.Array||s.GetArrayLength() is <1 or >256)
            throw new InvalidDataException("task_admission_policy_shape");
        var variables=new HashSet<int>();var statistics=new HashSet<(string Name,int Amount)>();
        foreach(var item in v.EnumerateArray())if(!item.TryGetInt32(out int id)||id<=0||!variables.Add(id))throw new InvalidDataException("task_admission_policy_variable");
        foreach(var item in s.EnumerateArray())
        {
            Properties(item,"name","amount");string? name=item.GetProperty("name").GetString();
            if(string.IsNullOrEmpty(name)||name.Length>128||!item.GetProperty("amount").TryGetInt32(out int amount)||amount<=0||!statistics.Add((name,amount)))
                throw new InvalidDataException("task_admission_policy_statistic");
        }
        return new(variables,statistics);
    }
    private static void Properties(JsonElement value,params string[] names)
    {
        if(value.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("task_admission_policy_object");
        var remaining=new HashSet<string>(names,StringComparer.Ordinal);
        foreach(var property in value.EnumerateObject())if(!remaining.Remove(property.Name))throw new InvalidDataException("task_admission_policy_property");
        if(remaining.Count!=0)throw new InvalidDataException("task_admission_policy_missing_property");
    }
}
