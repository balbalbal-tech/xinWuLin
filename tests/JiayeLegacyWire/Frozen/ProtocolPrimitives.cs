namespace Jianxia2.Shared;
public record Versioned { public int Version {get;init;}=1; public string RequestId {get;init;}=""; }
public sealed record EmptyRequest : Versioned;
public readonly record struct Vec3(float X=0,float Y=0,float Z=0)
{
    [System.Text.Json.Serialization.JsonIgnore] public bool IsFinite=>float.IsFinite(X)&&float.IsFinite(Y)&&float.IsFinite(Z);
    public static float Distance(Vec3 a,Vec3 b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}

public sealed record CombatLearnedSkill([property:System.Text.Json.Serialization.JsonRequired]int Id,[property:System.Text.Json.Serialization.JsonRequired]int BaseLevel,[property:System.Text.Json.Serialization.JsonRequired]int EffectiveLevel);
