using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Deployment is separate from the unchanged single-impact combat formula.
// Absence is the original five-instance deployment, including historical saves.
public static class CombatTestDeployment
{
    public const string HumanoidSeven = "new-combat-test-gs105-seven-instances-v3";
    public const string HumanoidField = "new-combat-test-gs105-humanoid-field-v4";
    public const string HumanoidDense = "new-combat-test-gs105-all-humanoid-dense-v5";
    public const int DenseCount = 80;
    public static bool IsField(string? value) => value is HumanoidField or HumanoidDense;
    public const int FieldEventTail = 8, FieldRespawnDelayMs = 10000, FieldCount = 40;
    public static bool Known(string? value) => value is null or HumanoidSeven or HumanoidField or HumanoidDense;
    public static int Count(string? value) => value is null ? 5 : value == HumanoidSeven ? 7 : value == HumanoidField ? FieldCount : value == HumanoidDense ? DenseCount : 0;
    public static bool TryBinding(string? deployment,long id,out string template,out string sourceKey,out string model)
    {
        template=sourceKey=model="";
        if(!Known(deployment)||id<105001||id>105000+Count(deployment))return false;
        if(deployment==HumanoidDense)
        {
            template="无赖";model="monster_10019";
            // Keep every existing humanoid source identity, including reusable 105004.
            sourceKey=id==105004?"sort3":id>=105006?"sort3-extra"+(id-105005).ToString(System.Globalization.CultureInfo.InvariantCulture):
                "sort3-replaced"+(id-105000).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return true;
        }
        (template,model)=id switch
        {
            105001=>("小白兔","monster_10025"),105002=>("小灰兔","monster_10026"),
            105003=>("小黑兔","monster_10027"),105004 or >=105006=>("无赖","monster_10019"),
            105005=>("小野猪","monster_10023"),_=>("","")
        };
        sourceKey=id<=105005?"sort"+(id-105001).ToString(System.Globalization.CultureInfo.InvariantCulture):
            "sort3-extra"+(id-105005).ToString(System.Globalization.CultureInfo.InvariantCulture);
        return true;
    }
}

// NEW bounded test-world authority. Damage, HP, RNG and deadlines are outputs only.
public sealed record CombatTestMonsterSnapshot
{
    public long EntityId { get; init; }
    public int Generation { get; init; }
    public long Revision { get; init; }
    public string TemplateKey { get; init; } = "";
    public string SourceKey { get; init; } = "";
    public string Name { get; init; } = "";
    public string ModelResource { get; init; } = "";
    public Vec3 Position { get; init; } = new();
    public int Level { get; init; }
    public int Hp { get; init; }
    public int MaxHp { get; init; }
    public string Lifecycle { get; init; } = "alive";
}
public sealed record CombatTestCombatEvent(long EventId,string OperationId,string Kind,int SkillId,int SkillLevel,
    long TargetId,int TargetGeneration,int Damage,int HpBefore,int HpAfter,int PlayerHpBefore,int PlayerHpAfter,
    int ManaBefore,int ManaAfter,long ServerTimeMs);
public sealed record CombatTestCombatSnapshot
{
    public string PolicyId { get; init; } = "new-source-monster-single-impact-five-models-v2";
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public string? DeploymentId { get; init; }
    public string Epoch { get; init; } = "";
    public string RulesSha256 { get; init; } = "";
    public string SourceCatalogSha256 { get; init; } = "";
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public long ServerTimeMs { get; init; }
    public long CooldownUntilMs { get; init; }
    public long LastEventId { get; init; }
    public IReadOnlyList<CombatTestMonsterSnapshot> Monsters { get; init; } = [];
    public IReadOnlyList<CombatTestCombatEvent> Events { get; init; } = [];
    public string Differences { get; init; } = "NEW单次即时伤害、命中、冷却和资源公式；不等同原版连招、飞弹、范围攻击、AI、掉落。怪物模板与基础属性来自原配置。";
}
