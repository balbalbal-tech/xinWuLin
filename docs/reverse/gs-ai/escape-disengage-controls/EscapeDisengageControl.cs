namespace GsAiStaticRecovery.Compiled;

// Required native boundaries; no position, queue, attribute or reset defaults.
// Implementations must share the same actor backing, including callback effects.
public interface IEscapeRequestNative
{
    Point32 Position5FFC8A(IActorImage actor);
    void Request5ACA52(IActorImage actor, CommandRequest command);
}
public interface IDisengageResetNative
{
    int ReadGlobalI32(int offset);
    int Attribute4D483A(IActorImage actor, int attribute);
    void FullReset5E2022AtChild1240(IActorImage actor);
}
public enum DisengageResetOutcome { OtherStateRequired, CounterNotEqual, ClearedByAttribute, FullResetCompleted }
public static class EscapeDisengageControl
{
    // E0A4C2..E0A5C5. Callers must prove actual strategy member binding.
    // Returns request-path success, NOT queue acceptance or navigation arrival.
    public static int EscapeRequestE0A4C2(IEscapeRequestNative native, IActorImage? self, IActorImage? other)
    {
        if (self is null || other is null) return 0;
        Point32 target = native.Position5FFC8A(other);
        Point32 source = native.Position5FFC8A(self);
        int x = RecoveredAiScalarLeaves.EscapeAxis(source.X, target.X);
        int y = RecoveredAiScalarLeaves.EscapeAxis(source.Y, target.Y);
        int mode = self.ReadI32(0x70);
        native.Request5ACA52(self, new CommandRequest(2, x, y, mode, 0, 0, 0, 0));
        return 1;
    }

    // ONLY 5B0931..5B0A26 F24==1 control. Earlier heartbeat admission/cadence,
    // and F24==2 numeric recovery are required and deliberately not implemented.
    public static DisengageResetOutcome DisengageReset5B0931(IDisengageResetNative native, IActorImage actor)
    {
        if (actor.ReadI32(0xf24) != 1) return DisengageResetOutcome.OtherStateRequired;
        int next = unchecked(actor.ReadI32(0xf5c) + 1);
        actor.WriteI32(0xf5c, next);
        int observed = actor.ReadI32(0xf5c); // native fresh read after write
        int limit = unchecked(native.ReadGlobalI32(0x126f84) * 2);
        if (observed != limit) return DisengageResetOutcome.CounterNotEqual;
        actor.WriteI32(0xf5c, 0);
        if (native.Attribute4D483A(actor, 5) != 0 || native.Attribute4D483A(actor, 6) != 0)
        {
            actor.WriteI32(0xf24, 0);
            return DisengageResetOutcome.ClearedByAttribute;
        }
        native.FullReset5E2022AtChild1240(actor);
        actor.WriteI32(0xf24, 2);
        return DisengageResetOutcome.FullResetCompleted;
    }
}
