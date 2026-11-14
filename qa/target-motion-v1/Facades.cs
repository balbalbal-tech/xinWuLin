// Narrow outer policy/roster facades. Actual assembler, codec and projection are compiled.
namespace Jianxia2.Shared.ConfiguredWorld {
public static class NewConfiguredWorldContract {public static int RuntimeMapId(uint map)=>checked((int)map);}
public sealed record NewConfiguredEntity(uint EntityId,uint ClientMapId,bool IsMonster,string Name);
public sealed record NewConfiguredAll31HealthRow(uint EntityId,long Generation,string LifeId,long TargetRevision,int Hp,int MaxHp);
}
namespace Jianxia2.Client.Business.FieldAi {
using Jianxia2.Shared.ConfiguredWorld;
internal sealed record Identity(uint EntityId);
internal sealed record Attack(uint DisplaySpellId,uint SourceLevelRecordId,string AnimationKey,string SourceAnimation);
internal sealed record Presentation(uint EntityId,uint PrototypeId,uint SourceModelId,double SourceX,double SourceZ,bool SourceRespawn,string MotionKind,string PresentationKind,Attack? Attack);
internal sealed record Member(Identity Identity,Presentation Presentation);
internal sealed class NewMapScopedFieldPolicySet {internal bool Enabled=true;internal uint MapId=3;internal string Identity=new('b',64);internal Dictionary<uint,Member> Actors=new();internal int StaticActors,DynamicActors;}
}
