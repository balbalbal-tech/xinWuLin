namespace Jianxia2.Shared.ConfiguredWorld;
// Explicit opt-in receipt display only. IntentId is opaque within the enclosing connection/map/instance.
public sealed record NewFieldWindupHitFeedback(uint EntityId,long Generation,long PlayerLife,long IntentId,string Outcome);
public static class NewFieldWindupFeedback
{
 public const string Mode="NEW-field-windup-hit-feedback-v1",Option="--configured-world-windup-feedback";
 public static void Validate(NewFieldWindupHitFeedback value)
 {if(value is null||value.EntityId==0||value.Generation<1||value.PlayerLife<1||value.IntentId<1||value.Outcome is not ("Interrupted" or "Protected"))throw new InvalidDataException("windup_feedback_shape");}
 public static string Text(NewFieldWindupHitFeedback value)
 {Validate(value);return value.Outcome=="Interrupted"?"NEW 本次命中已打断怪物蓄力":"NEW 本次未打断（蓄力受保护）";}
}
