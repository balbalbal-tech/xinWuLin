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
    public static bool IsCombatPracticeTarget(uint mapId,uint sourceId,bool includeCombatDensity=false) => mapId==8 && (sourceId==28732 || (includeCombatDensity && sourceId is 28733 or 28734));
    public static System.Collections.Generic.IReadOnlyList<MobileOrdinaryDefinition> ForMap(uint mapId,bool crossMap,bool includeLearningNpc=false,bool includeCombatNpc=false,bool includeCombatDensity=false)
    {
        if(includeCombatDensity && (!includeCombatNpc || !crossMap))throw new System.ArgumentException("combat_density_requires_combat_crossmap");
        return mapId switch
    {
        25 => crossMap ? (includeLearningNpc ? EastWithLearning : EastPair) : EastOnly,
        8 => includeCombatNpc ? (crossMap ? (includeCombatDensity ? WestWithDensity : WestWithHumanoid) : throw new System.ArgumentException("combat_npc_requires_crossmap")) : crossMap ? WestOnly : System.Array.Empty<MobileOrdinaryDefinition>(),
        _ => throw new System.ArgumentOutOfRangeException(nameof(mapId))
        };
    }
}
