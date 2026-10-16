namespace Jianxia2.Shared;

// Finite original mobile configuration identities. Runtime ownership and attribute
// initialization remain explicit NEW policy; this is not a GS NPC identity map.
public sealed record MobileOrdinaryDefinition(uint MapId,uint SpawnId,uint PrototypeId,uint ModelId,
    string Name,float X,float Y,float Z,float HeadingDegrees,int LeftWeapon,int RightWeapon);

public static class MobileOrdinaryDefinitions
{
    private static readonly MobileOrdinaryDefinition East = new(25,24849,1116,4075,"野叟（游戏指引）",74.41600036621094f,0,79.4822998046875f,270,0,3035);
    private static readonly MobileOrdinaryDefinition EastGuide = new(25,24848,1166,4152,"山河幻境接引人",77.2667007446289f,0,83.0531997680664f,180,0,0);
    private static readonly MobileOrdinaryDefinition Learning = new(25,24860,1449,4134,"李丰收",125.55599975585938f,0,52.40060043334961f,270,0,0);
    private static readonly MobileOrdinaryDefinition Humanoid = new(8,28732,1183,4058,"无赖",34.099998474121094f,0,52.29999923706055f,270,0,0);
    private static readonly MobileOrdinaryDefinition HumanoidSecond = new(8,28733,1183,4058,"无赖",36.590301513671875f,0,52.865699768066406f,90,0,0);
    private static readonly MobileOrdinaryDefinition HumanoidThird = new(8,28734,1183,4058,"无赖",36.97679901123047f,0,55.32600021362305f,0,0,0);
    private static readonly MobileOrdinaryDefinition West = new(8,45132,1797,4300,"明教接引人司行方",14.93239974975586f,0,10.260000228881836f,180,0,0);
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastOnly = System.Array.AsReadOnly(new[]{East});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastPair = System.Array.AsReadOnly(new[]{East,EastGuide});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestOnly = System.Array.AsReadOnly(new[]{West});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> EastWithLearning = System.Array.AsReadOnly(new[]{East,EastGuide,Learning});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithHumanoid = System.Array.AsReadOnly(new[]{West,Humanoid});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithDensity = System.Array.AsReadOnly(new[]{West,Humanoid,HumanoidSecond,HumanoidThird});
    private static readonly System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> WestWithField = System.Array.AsReadOnly(new MobileOrdinaryDefinition[]{West,Humanoid,HumanoidSecond,HumanoidThird,
        new(8,28735,1183,4058,"无赖",40.12269973754883f,0,54.568599700927734f,90,0,0),
        new(8,28736,1183,4058,"无赖",39.67919921875f,0,56.452301025390625f,0,0,0),
        new(8,28742,1183,4058,"无赖",29.30970001220703f,0,52.0343017578125f,270,0,0),
        new(8,28743,1183,4058,"无赖",31.799999237060547f,0,52.599998474121094f,90,0,0),
        new(8,28744,1183,4058,"无赖",32.186500549316406f,0,55.060298919677734f,0,0,0),
        new(8,28745,1183,4058,"无赖",35.332401275634766f,0,54.30289840698242f,90,0,0),
        new(8,28746,1183,4058,"无赖",34.88890075683594f,0,56.18669891357422f,0,0,0),
        new(8,28747,1183,4058,"无赖",28.70240020751953f,0,55.52629852294922f,0,0,0),
        new(8,28748,1183,4058,"无赖",29.14590072631836f,0,53.642601013183594f,90,0,0),
        new(8,28782,1183,4058,"无赖",16.423200607299805f,0,18.874000549316406f,270,0,0),
        new(8,28783,1183,4058,"无赖",18.91349983215332f,0,19.439699172973633f,90,0,0),
        new(8,28784,1183,4058,"无赖",19.299999237060547f,0,21.899999618530273f,0,0,0),
        new(8,28785,1183,4058,"无赖",22.445899963378906f,0,21.14259910583496f,90,0,0),
        new(8,28787,1183,4058,"无赖",29.40239906311035f,0,26.8262996673584f,0,0,0),
        new(8,28788,1183,4058,"无赖",29.84589958190918f,0,24.94260025024414f,90,0,0),
        new(8,28789,1183,4058,"无赖",26.700000762939453f,0,25.700000762939453f,0,0,0),
        new(8,28790,1183,4058,"无赖",26.313499450683594f,0,23.239700317382812f,90,0,0),
        new(8,28791,1183,4058,"无赖",23.823200225830078f,0,22.673999786376953f,270,0,0),
        new(8,28817,1183,4058,"无赖",41.08890151977539f,0,40.78670120239258f,0,0,0),
        new(8,28818,1183,4058,"无赖",41.53239822387695f,0,38.90290069580078f,90,0,0),
        new(8,28819,1183,4058,"无赖",38.38650131225586f,0,39.660301208496094f,0,0,0),
        new(8,28820,1183,4058,"无赖",38.0f,0,37.20000076293945f,90,0,0),
        new(8,28821,1183,4058,"无赖",35.509700775146484f,0,36.634300231933594f,270,0,0),
        new(8,28824,1183,4058,"无赖",47.08649826049805f,0,37.46030044555664f,0,0,0),
        new(8,28825,1183,4058,"无赖",50.232398986816406f,0,36.70289993286133f,90,0,0),
        new(8,28826,1183,4058,"无赖",49.78889846801758f,0,38.586700439453125f,0,0,0),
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
