using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Emitted only after existing 188 and exact stage validation. No new wire fields.
public sealed record MobileSelfSupportVisualEvent(long Sequence,long ScopeEpoch,object Hero,
    ObjGuid Caster,uint Serial,ulong Instance,ushort Opcode,bool Cancelled);
public sealed partial class MobileBootstrapClient
{
    private readonly List<MobileSelfSupportVisualEvent> _selfSupportVisualEvents=[];
    private long _selfSupportVisualSequence;
    public IReadOnlyList<MobileSelfSupportVisualEvent> SelfSupportVisualEvents=>_selfSupportVisualEvents;
    private void AddSelfSupportVisual(SelfSupportRoot root,ushort opcode,bool cancelled=false)
    {
        if(_selfSupportVisualSequence==long.MaxValue)throw new InvalidDataException("support_visual_capacity");
        _selfSupportVisualEvents.Add(new(++_selfSupportVisualSequence,root.Epoch,root.Hero,HeroGuid,root.Serial,root.Instance,opcode,cancelled));
        if(_selfSupportVisualEvents.Count>64)_selfSupportVisualEvents.RemoveAt(0);
    }
}
