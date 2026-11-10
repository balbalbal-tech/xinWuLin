using GsAiStaticRecovery;
namespace GsAiStaticRecovery.Compiled;

// Same actor backing is mandatory across every callback. No default native adapter.
public interface IDisengageRecoveryNative
{
    int Attribute4D483A(IActorImage actor, int attribute); // actor + 1C0
    int ReadGlobalI32(int offset);
    void Attribute60ABE0(IActorImage actor, int attribute, int value, int mode);
}
public enum RecoveryOutcome { OtherState, NotAboveCap, CappedAndCleared }
public static class DisengageState2
{
    // Isolated 5B0A26..5B0BB0. NOT heartbeat admission, cadence or HP semantics.
    public static RecoveryOutcome Run(IDisengageRecoveryNative native, IActorImage actor)
    {
        if (actor.ReadI32(0xf24) != 2) return RecoveryOutcome.OtherState;
        bool divideFirst = native.Attribute4D483A(actor, 1) > 200000;
        int operand = native.Attribute4D483A(actor, 1);
        int config = native.ReadGlobalI32(0x126f80);
        // Reuse frozen stable-branch leaf. Only crossing callbacks require a fixed
        // branch projection: never re-decide the native branch from the operand.
        int increment = divideFirst == (operand > 200000)
            ? RecoveredAiCategoryLeaves.DisengageRecoveryIncrement(operand, config)
            : divideFirst ? unchecked((operand / 10000) * config)
                          : unchecked(operand * config) / 10000;
        native.Attribute60ABE0(actor, 2, increment, 1);
        int observed = native.Attribute4D483A(actor, 2);
        int cap = native.Attribute4D483A(actor, 1);
        if (observed <= cap) return RecoveryOutcome.NotAboveCap;
        int freshCap = native.Attribute4D483A(actor, 1);
        native.Attribute60ABE0(actor, 2, freshCap, 0);
        actor.WriteI32(0xf24, 0);
        return RecoveryOutcome.CappedAndCleared;
    }
}
