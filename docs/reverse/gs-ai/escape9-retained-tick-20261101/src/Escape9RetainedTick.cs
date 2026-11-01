using GsAiStaticRecovery.Compiled;
namespace GsAiStaticRecovery.Escape9Retained;

// Bounded original E09052 retained-target projection for the EXACT initialized
// 566A70 registry9 image. Caller must admit canonical identity and every member/
// table word before dispatch. Not a mutable-member interpreter or production AI.
// Unknown acquisition/idle/consumer/navigation remain required, never success.
public sealed class Escape9RetainedTick(IActiveAttack2Native native, IEscapeRequestNative request)
{
    readonly ActiveAttack2Core sharedLeaves = new(native);
    static void Clear(IActorImage actor)
    { actor.WriteU32(0xefc,0);actor.WriteI32(0xf00,0);actor.WriteI32(0xf24,1);actor.WriteI32(0xf5c,0); }

    public int TickE09052(IActorImage actor)
    {
        unchecked
        {
            if(native.ActorVirtual10(actor)==0)return 1;
            if(actor.ReadI32(0xf64)>0 && native.ReadGlobalI32(0x1c)-actor.ReadI32(0xf64)>native.ReadGlobalI32(0x126f94)*18)
            {
                native.RestoreBaseline58B2A4(actor);
                actor.WriteI32(0xf64,0);Clear(actor);return 1;
            }
            if(actor.ReadU32(0xefc)==0)
            {
                if(actor.ReadI32(0xf08)>0)
                {actor.WriteI32(0xf08,0);actor.WriteU32(0xf04,0);return 1;}
                throw new InvalidOperationException("required original Escape9 acquisition/idle domain");
            }
            int index=sharedLeaves.ResolveExistingTargetE0B0FA(actor);
            IActorImage? target=null;bool valid=false;
            if(index>0)
            {
                target=native.PoolLookup4BB42E(index); // original second lookup
                if(target!=null &&
                   (actor.ReadI16(0xd6)>native.Attribute4D483A(target,0xc0) ||
                    actor.ReadI16(0xd6)>target.ReadI16(0xd6) ||
                    native.Flags138And2004B9EEE(actor)!=0 || native.Flags1448And4D48E2(actor,0x4000)!=0) &&
                   native.RecursivePredicate5D0C1A(actor)==0)
                    valid=native.Flags1448And4D48E2(actor,0x4000)!=0 ||
                          native.ReadGlobalI32(0x1c)-actor.ReadI32(0xf20)<native.ReadGlobalI32(0x126f88)*18;
                // Exact member20=49/adjustor0 is NOT the generic token41 exception.
            }
            if(!valid){Clear(actor);return 1;}
            // Preserve the later action read: resolver validation does not cache it.
            if(native.ActionEquals4D4906(target!,5)!=0)
            { _=CallEscapeE0B27A(actor,target);return 1; }
            if(native.Flags1448And4D48E2(target!,8)!=0){Clear(actor);return 1;}
            int elapsed=(int)native.Frame4D4A8A()-actor.ReadI32(0xf1c);
            int first=actor.ReadI32(0xf18),second=actor.ReadI32(0xf18);
            int modifier=native.Attribute4D483A(actor,0x2f);
            int threshold=first+(second*modifier)/100;
            if(elapsed>threshold && EscapeDisengageControl.EscapeRequestE0A4C2(request,actor,target)!=0)
            {
                actor.WriteI32(0xf68,0);
                actor.WriteI32(0xf20,native.ReadGlobalI32(0x1c));
                actor.WriteI32(0xf1c,native.ReadGlobalI32(0x1c));
                actor.WriteI32(0xf60,native.ReadGlobalI32(0x1c));
            }
            // Constructor memberC0 is zero: no approach or skill fallback.
            return 1;
        }
    }
    // E0B27A..E0B2C5 captured virtual68 dispatch, only admitted exact table target
    // E0A4C2. Its return value is propagated; no common-loop stamp writes here.
    public int CallEscapeE0B27A(IActorImage? actor,IActorImage? target)
        =>EscapeDisengageControl.EscapeRequestE0A4C2(request,actor,target);
}
