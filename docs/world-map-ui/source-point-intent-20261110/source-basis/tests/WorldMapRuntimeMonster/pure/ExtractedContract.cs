namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewConfiguredAll31HealthRow(uint EntityId,long Generation,string LifeId,long TargetRevision,int Hp,int MaxHp);
public static class NewConfiguredWorldContract
{
public static bool Finite(double value)=>double.IsFinite(value)&&Math.Abs(value)<=100000;
}
