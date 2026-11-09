using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

// Explicit NEW presentation capability. Relative durations, never server wall/monotonic timestamps.
public sealed record NewFieldWindupPresentationRow(
 [property:JsonRequired] uint EntityId,[property:JsonRequired] long Generation,
 [property:JsonRequired] long TargetRevision,[property:JsonRequired] long PoseRevision,
 [property:JsonRequired] long PlayerLife,[property:JsonRequired] long IntentId,
 [property:JsonRequired] long StartCueSequence,[property:JsonRequired] int ElapsedMilliseconds,
 [property:JsonRequired] int RemainingMilliseconds);
public static class NewFieldWindupPresentation
{
 public const string Mode="NEW-field-windup-presentation-v1",Option="--configured-world-windup-presentation";
 public static void Validate(NewFieldWindupPresentationRow r)
 {if(r is null||r.EntityId==0||r.Generation<1||r.TargetRevision<1||r.PoseRevision<1||r.PlayerLife<1||r.IntentId<1||r.StartCueSequence<1||r.ElapsedMilliseconds<0||r.RemainingMilliseconds<1||r.ElapsedMilliseconds>10000||r.RemainingMilliseconds>10000||r.ElapsedMilliseconds+r.RemainingMilliseconds>10000)throw new InvalidDataException("windup_presentation_shape");}
}
