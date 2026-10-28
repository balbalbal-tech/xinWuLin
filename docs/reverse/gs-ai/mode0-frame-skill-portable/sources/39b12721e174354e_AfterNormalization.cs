namespace GsAiStaticRecovery.AfterNormalization;
public interface IAfterNormalizationActor {byte ReadU8(int offset);void WriteU8(int offset,byte value);}
public static class AfterNormalization {
 public static void Increment5D75D0(IAfterNormalizationActor actor) {
  byte before=actor.ReadU8(0x1441);
  actor.WriteU8(0x1441,unchecked((byte)(before+1)));
  byte fresh=actor.ReadU8(0x1441);
  Set5D75A8(actor,fresh);
 }
 public static void Set5D75A8(IAfterNormalizationActor actor,byte value) {
  actor.WriteU8(0x1441,value);
  actor.WriteU8(0x1442,1);
 }
}
