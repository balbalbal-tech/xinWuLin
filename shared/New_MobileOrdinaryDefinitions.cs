namespace Jianxia2.Shared;

// Finite original mobile configuration identities. Runtime ownership and attribute
// initialization remain explicit NEW policy; this is not a GS NPC identity map.
public sealed record MobileOrdinaryDefinition(uint MapId,uint SpawnId,uint PrototypeId,uint ModelId,
    string Name,float X,float Y,float Z,float HeadingDegrees,int LeftWeapon,int RightWeapon);

public static class MobileOrdinaryDefinitions
{
// BEGIN GENERATED ORDINARY SPAWNS V1
    private static MobileOrdinaryDefinition Spawn(uint id) => id switch
    {
        24848u => new(25u, 24848u, 1166u, 4152u, "山河幻境接引人", 77.2667007446289f, 0.0f, 83.0531997680664f, 180.0f, 0, 0),
        24849u => new(25u, 24849u, 1116u, 4075u, "野叟（游戏指引）", 74.41600036621094f, 0.0f, 79.4822998046875f, 270.0f, 0, 3035),
        24860u => new(25u, 24860u, 1449u, 4134u, "李丰收", 125.55599975585938f, 0.0f, 52.40060043334961f, 270.0f, 0, 0),
        28732u => new(8u, 28732u, 1183u, 4058u, "无赖", 34.099998474121094f, 0.0f, 52.29999923706055f, 270.0f, 0, 0),
        28733u => new(8u, 28733u, 1183u, 4058u, "无赖", 36.590301513671875f, 0.0f, 52.865699768066406f, 90.0f, 0, 0),
        28734u => new(8u, 28734u, 1183u, 4058u, "无赖", 36.97679901123047f, 0.0f, 55.32600021362305f, 0.0f, 0, 0),
        28735u => new(8u, 28735u, 1183u, 4058u, "无赖", 40.12269973754883f, 0.0f, 54.568599700927734f, 90.0f, 0, 0),
        28736u => new(8u, 28736u, 1183u, 4058u, "无赖", 39.67919921875f, 0.0f, 56.452301025390625f, 0.0f, 0, 0),
        28742u => new(8u, 28742u, 1183u, 4058u, "无赖", 29.30970001220703f, 0.0f, 52.0343017578125f, 270.0f, 0, 0),
        28743u => new(8u, 28743u, 1183u, 4058u, "无赖", 31.799999237060547f, 0.0f, 52.599998474121094f, 90.0f, 0, 0),
        28744u => new(8u, 28744u, 1183u, 4058u, "无赖", 32.186500549316406f, 0.0f, 55.060298919677734f, 0.0f, 0, 0),
        28745u => new(8u, 28745u, 1183u, 4058u, "无赖", 35.332401275634766f, 0.0f, 54.30289840698242f, 90.0f, 0, 0),
        28746u => new(8u, 28746u, 1183u, 4058u, "无赖", 34.88890075683594f, 0.0f, 56.18669891357422f, 0.0f, 0, 0),
        28747u => new(8u, 28747u, 1183u, 4058u, "无赖", 28.70240020751953f, 0.0f, 55.52629852294922f, 0.0f, 0, 0),
        28748u => new(8u, 28748u, 1183u, 4058u, "无赖", 29.14590072631836f, 0.0f, 53.642601013183594f, 90.0f, 0, 0),
        28782u => new(8u, 28782u, 1183u, 4058u, "无赖", 16.423200607299805f, 0.0f, 18.874000549316406f, 270.0f, 0, 0),
        28783u => new(8u, 28783u, 1183u, 4058u, "无赖", 18.91349983215332f, 0.0f, 19.439699172973633f, 90.0f, 0, 0),
        28784u => new(8u, 28784u, 1183u, 4058u, "无赖", 19.299999237060547f, 0.0f, 21.899999618530273f, 0.0f, 0, 0),
        28785u => new(8u, 28785u, 1183u, 4058u, "无赖", 22.445899963378906f, 0.0f, 21.14259910583496f, 90.0f, 0, 0),
        28787u => new(8u, 28787u, 1183u, 4058u, "无赖", 29.40239906311035f, 0.0f, 26.8262996673584f, 0.0f, 0, 0),
        28788u => new(8u, 28788u, 1183u, 4058u, "无赖", 29.84589958190918f, 0.0f, 24.94260025024414f, 90.0f, 0, 0),
        28789u => new(8u, 28789u, 1183u, 4058u, "无赖", 26.700000762939453f, 0.0f, 25.700000762939453f, 0.0f, 0, 0),
        28790u => new(8u, 28790u, 1183u, 4058u, "无赖", 26.313499450683594f, 0.0f, 23.239700317382812f, 90.0f, 0, 0),
        28791u => new(8u, 28791u, 1183u, 4058u, "无赖", 23.823200225830078f, 0.0f, 22.673999786376953f, 270.0f, 0, 0),
        28817u => new(8u, 28817u, 1183u, 4058u, "无赖", 41.08890151977539f, 0.0f, 40.78670120239258f, 0.0f, 0, 0),
        28818u => new(8u, 28818u, 1183u, 4058u, "无赖", 41.53239822387695f, 0.0f, 38.90290069580078f, 90.0f, 0, 0),
        28819u => new(8u, 28819u, 1183u, 4058u, "无赖", 38.38650131225586f, 0.0f, 39.660301208496094f, 0.0f, 0, 0),
        28820u => new(8u, 28820u, 1183u, 4058u, "无赖", 38.0f, 0.0f, 37.20000076293945f, 90.0f, 0, 0),
        28821u => new(8u, 28821u, 1183u, 4058u, "无赖", 35.509700775146484f, 0.0f, 36.634300231933594f, 270.0f, 0, 0),
        28824u => new(8u, 28824u, 1183u, 4058u, "无赖", 47.08649826049805f, 0.0f, 37.46030044555664f, 0.0f, 0, 0),
        28825u => new(8u, 28825u, 1183u, 4058u, "无赖", 50.232398986816406f, 0.0f, 36.70289993286133f, 90.0f, 0, 0),
        28826u => new(8u, 28826u, 1183u, 4058u, "无赖", 49.78889846801758f, 0.0f, 38.586700439453125f, 0.0f, 0, 0),
        45132u => new(8u, 45132u, 1797u, 4300u, "明教接引人司行方", 14.93239974975586f, 0.0f, 10.260000228881836f, 180.0f, 0, 0),
        _ => throw new System.IO.InvalidDataException("ordinary_spawn_not_configured")
    };
// END GENERATED ORDINARY SPAWNS V1
    private static readonly MobileOrdinaryDefinition East = Spawn(24849u);
    private static readonly MobileOrdinaryDefinition EastGuide = Spawn(24848u);
    private static readonly MobileOrdinaryDefinition Learning = Spawn(24860u);
    private static readonly MobileOrdinaryDefinition Humanoid = Spawn(28732u);
    private static readonly MobileOrdinaryDefinition HumanoidSecond = Spawn(28733u);
    private static readonly MobileOrdinaryDefinition HumanoidThird = Spawn(28734u);
    private static readonly MobileOrdinaryDefinition West = Spawn(45132u);
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastOnly = System.Array.AsReadOnly(new[]{East});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastPair = System.Array.AsReadOnly(new[]{East,EastGuide});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestOnly = System.Array.AsReadOnly(new[]{West});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastWithLearning = System.Array.AsReadOnly(new[]{East,EastGuide,Learning});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithHumanoid = System.Array.AsReadOnly(new[]{West,Humanoid});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithDensity = System.Array.AsReadOnly(new[]{West,Humanoid,HumanoidSecond,HumanoidThird});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithField = System.Array.AsReadOnly(new MobileOrdinaryDefinition[]{West,Humanoid,HumanoidSecond,HumanoidThird,
        Spawn(28735u),
        Spawn(28736u),
        Spawn(28742u),
        Spawn(28743u),
        Spawn(28744u),
        Spawn(28745u),
        Spawn(28746u),
        Spawn(28747u),
        Spawn(28748u),
        Spawn(28782u),
        Spawn(28783u),
        Spawn(28784u),
        Spawn(28785u),
        Spawn(28787u),
        Spawn(28788u),
        Spawn(28789u),
        Spawn(28790u),
        Spawn(28791u),
        Spawn(28817u),
        Spawn(28818u),
        Spawn(28819u),
        Spawn(28820u),
        Spawn(28821u),
        Spawn(28824u),
        Spawn(28825u),
        Spawn(28826u),
    });
    public static bool IsCombatPracticeTarget(uint mapId,uint sourceId,bool includeCombatDensity=false,bool includeCombatField=false) => mapId==8 && (sourceId==28732 || (includeCombatDensity && (sourceId is 28733 or 28734 || (includeCombatField && sourceId is (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)))));
    public static System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> ForMap(uint mapId,bool crossMap,bool includeLearningNpc=false,bool includeCombatNpc=false,bool includeCombatDensity=false,bool includeCombatField=false)
    {
        if(includeCombatField && !includeCombatDensity)throw new System.ArgumentException("combat_field_requires_density");
        if(includeCombatDensity && (!includeCombatNpc || !crossMap))throw new System.ArgumentException("combat_density_requires_combat_crossmap");
        return mapId switch
    {
        25 => crossMap ? (includeLearningNpc ? EastWithLearning : EastPair) : EastOnly,
        8 => includeCombatNpc ? (crossMap ? (includeCombatField ? WestWithField : includeCombatDensity ? WestWithDensity : WestWithHumanoid) : throw new System.ArgumentException("combat_npc_requires_crossmap")) : crossMap ? WestOnly : System.Array.Empty<MobileOrdinaryDefinition>(),
        _ => throw new System.ArgumentOutOfRangeException(nameof(mapId))
        };
    }
}
