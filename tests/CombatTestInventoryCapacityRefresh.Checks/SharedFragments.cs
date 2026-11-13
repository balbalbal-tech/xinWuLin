namespace Jianxia2.Shared;
public record Versioned { public int Version {get;init;}=1; public string RequestId {get;init;}=""; }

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
