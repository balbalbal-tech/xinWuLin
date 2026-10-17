using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.ActiveEnemySearch;
[assembly: InternalsVisibleTo("GsFoundation.WalkStep")]
[assembly: InternalsVisibleTo("GsFoundation.NpcFreshConstruction")]
namespace Jianxia2.Server.GS.ActiveAiOwnership;

// NEW internal typed bridge. No public offset writer, supplied delegate or root token.
internal interface IAiCommonPrefixContext
{
    AiCommonPrefixState ReadState();
    AiBindingResult RestoreBaseline();
    void ApplyWrites(IReadOnlyList<AiCommonFieldWrite> writes);
    AiCommonPrefixResult ContinueExisting(AiResolvedMember member,AiCommonPrefixGlobals globals) =>
        new(false,0xe091dd,"No actual held region existing-target resolver is bound.",Array.Empty<AiCommonFieldWrite>(),member);
    AiCommonPrefixResult ContinueProactive(AiResolvedMember member,AiCommonPrefixGlobals globals) =>
        new(false,0xe09991,"No actual owned native region/pool producer is bound.",Array.Empty<AiCommonFieldWrite>(),member);
}
internal static class Recovered_Table5CommonPrefix
{
    internal static AiCommonPrefixResult Continue(Table5StrategyHandle strategyThis,
        IAiCommonPrefixContext context, AiCommonPrefixGlobals globals)
    {
        lock (strategyThis.Registry.Sync)
        {
            if (strategyThis.Released) return new(false, 0x58b3f2, "NEW released strategy guard.", Array.Empty<AiCommonFieldWrite>());
            AiCommonPrefixResult Stop(uint pc, string why, AiResolvedMember? member = null) =>
                new(false, pc, why, Array.Empty<AiCommonFieldWrite>(), member);
            var s = context.ReadState();
            // e0907c calls OWNER virtual+10, not AI virtual+10 a second time.
            if (!s.OwnerVirtual10Result.IsKnown) return Stop(0xe0907c, "Unknown owner virtual+10 result; detached identity proves no real KNpc vtable.");
            if (s.OwnerVirtual10Result.Value == 0)
                return new(true, 0xe09b32, "Source owner virtual gate returned0; common loop returns1.", Array.Empty<AiCommonFieldWrite>());
            if (!s.TimerF64.IsKnown) return Stop(0xe0909e, "Unknown NPC+f64 timer.");
            if (s.TimerF64.Value > 0)
            {
                if (!globals.FrameAtGlobal1C.IsKnown) return Stop(0xe090b3, "Unknown common-loop global frame read.");
                if (!globals.Config126F94.IsKnown) return Stop(0xe090cb, "Unknown original global+126f94 config.");
                int elapsed = unchecked((int)globals.FrameAtGlobal1C.Value - s.TimerF64.Value);
                int limit = unchecked(globals.Config126F94.Value * 18); // shift/add/add e090d3..d8
                if (elapsed > limit)
                {
                    var restore = context.RestoreBaseline();
                    if (restore.Disposition != AiBindingDisposition.Applied)
                        return Stop(restore.BoundaryPc, "Baseline restoration stopped: " + restore.Detail);
                    var writes = Array.AsReadOnly(new[] { new AiCommonFieldWrite(0xe090f4, 0xf64, 0), new AiCommonFieldWrite(0xe09102, 0xefc, 0),
                        new AiCommonFieldWrite(0xe09110, 0xf00, 0), new AiCommonFieldWrite(0xe0911e, 0xf24, 1), new AiCommonFieldWrite(0xe0912c, 0xf5c, 0) });
                    context.ApplyWrites(writes);
                    return new(true, 0xe0913b, "Source timeout restored baseline and performed five ordered NPC writes; returns1.", writes);
                }
            }
            if (!s.TargetUidEFC.IsKnown) return Stop(0xe09144, "Unknown NPC+efc target UID.");
            if (!strategyThis.Registry.TryCopyScalarObservations(strategyThis, out var raw) || raw is null)
                return Stop(0xe09165, "NEW owned strategy image is unavailable.");

            // All member data comes from the held registry allocation's source image.
            // No caller-supplied token/adjustor or arbitrary callback is accepted.
            ulong Token(int offset)
            {
                Span<byte> bytes = stackalloc byte[8];
                for (int i = 0; i < 8; i++) bytes[i] = raw[offset + i]!.Value;
                return BinaryPrimitives.ReadUInt64LittleEndian(bytes);
            }
            AiResolvedMember? Resolve(int offset)
            {
                ulong token = Token(offset); long adjustor = unchecked((long)Token(offset + 8));
                var described = Recovered_Table5Strategy.Resolve(SearchObserved<short>.Of(5)).Strategy!.Members.SingleOrDefault(m => m.ObjectOffset == offset);
                if (token == 0 || (token & 1) == 0 || adjustor != 0 || token != described.EncodedToken || described.ThisAdjustment != 0) return null;
                return new(offset, token, adjustor, checked((int)(token - 1)), described.VirtualEntry);
            }
            if (s.TargetUidEFC.Value != 0)
            {
                if (Token(0xa0) == 0) return Stop(0xe09319, "Null existing-target resolver reaches unimplemented target validation.");
                var member = Resolve(0xa0);
                if (member is null) return Stop(0xe091dd, "Unsupported existing-target token/adjustor; no fabricated dispatch.");
                return context.ContinueExisting(member,globals);
            }
            if (!s.ObjectIndexF08.IsKnown) return Stop(0xe096a2, "Unknown NPC+f08 object index.");
            if (s.ObjectIndexF08.Value > 0)
            {
                if (Token(0x90) != 0) return Stop(0xe096ca, "Unexpected object-action member needs original object-pool producer.");
                // Table5 ctor left member90 null: source short-circuits object lookup.
                var writes = Array.AsReadOnly(new[] { new AiCommonFieldWrite(0xe0977b, 0xf08, 0), new AiCommonFieldWrite(0xe09789, 0xf04, 0) });
                context.ApplyWrites(writes);
                return new(true, 0xe09b32, "Source null object-action member cleared f08/f04 and returns1.", writes);
            }
            if (Token(0x60) != 0) return Stop(0xe097fe, "Object search member is outside this table5 prefix.");
            if (Token(0x70) != 0) return Stop(0xe098be, "Alternate target member is outside this table5 prefix.");
            if (Token(0x50) == 0) return Stop(0xe09ab8, "Null proactive member reaches unimplemented idle member.");
            var proactive = Resolve(0x50);
            if (proactive is null) return Stop(0xe09991, "Unsupported proactive token/adjustor; no fabricated dispatch.");
            return context.ContinueProactive(proactive,globals);
        }
    }
}
